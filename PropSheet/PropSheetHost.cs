using PropSheetHostWithAttributteEditor.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Windows.Forms;

namespace PropSheetHostWithAttributteEditor.PropSheet
{
    /// <summary>
    /// Based on https://github.com/microsoft/Windows-classic-samples/tree/main/Samples/Win7Samples/netds/adsi/activedir/propsheethost
    /// </summary>
    class PropSheetHost : System.Runtime.InteropServices.ComTypes.IDataObject, IMarshal
    {
        public static int PropertiesWindowCount { get; private set; } = 0;
        public static string ConfigurationNamingContext = null;
        readonly static IntPtr M1Pointer = new IntPtr(-1);
        readonly static short ClipboardFormatDSPropSheetConfig = (short)DataFormats.GetFormat(Native.CFSTR_DS_PROPSHEETCONFIG).Id;
        readonly static short ClipboardFormatDSObjectNames = (short)DataFormats.GetFormat(Native.CFSTR_DSOBJECTNAMES).Id;
        readonly static short ClipboardFormatDSDispSpecOptions = (short)DataFormats.GetFormat(Native.CFSTR_DS_DISPLAY_SPEC_OPTIONS).Id;
        readonly static short ClipboardFormatDSAdminAdvancedViewClipFormat = (short)DataFormats.GetFormat(Native.CFSTR_DS_ADMIN_ADVANCED_VIEW_CLIP_FORMAT).Id;
        // "DsAdminMultiSelectClipFormat"

        internal delegate bool CallbackAddPage([MarshalAs(UnmanagedType.SysUInt)] IntPtr hPage, [MarshalAs(UnmanagedType.SysUInt)] IntPtr lParam);
        readonly CallbackAddPage _cdCallBack = new CallbackAddPage(AddPage);

        readonly string _sTitle;
        readonly string _sLdapPath;
        readonly string _sObjectClass;
        readonly static List<IntPtr> _liPages = new List<IntPtr>();
        readonly IMarshal _imFTM = null;

        private PropSheetHost() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="title"></param>
        /// <param name="ldapPath"></param>
        /// <param name="objectClass"></param>
        public PropSheetHost(string title, string ldapPath, string objectClass)
        {
            _sTitle = title;
            _sLdapPath = ldapPath;
            _sObjectClass = objectClass;

            if (ConfigurationNamingContext is null)
                ConfigurationNamingContext = GetObjectProperties.GetConfigurationNamingContextLdapPath(ldapPath);

            Native.CoCreateFreeThreadedMarshaler(null, out var obj);
            _imFTM = (IMarshal)obj;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Show()
        {
            CLSID_DsPropertyPages coPropertyPages = null;

            try
            {
                coPropertyPages = new CLSID_DsPropertyPages();
                var ifShellExtInit = (IShellExtInit)coPropertyPages;
                System.Runtime.InteropServices.ComTypes.IDataObject ifData = this;
                ifShellExtInit.Initialize(IntPtr.Zero, ifData, 0);
                var ifShellPropSheetExt = (IShellPropSheetExt)ifShellExtInit;
                _liPages.Clear();
                ifShellPropSheetExt.AddPages(_cdCallBack, 0);

                if (_liPages.Count == 0)
                    throw new Exception("Invalid credentials or an ADMINPAK/RSAT is not installed!");

                Thread thr = new Thread(ShowInternal);
                var ss = thr.TrySetApartmentState(ApartmentState.STA);
                thr.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Property pages show failed\r\n{ex}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (coPropertyPages != null)
                    Marshal.ReleaseComObject(coPropertyPages);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ShowInternal()
        {
            var gchHandles = new GCHandle();

            try
            {
                gchHandles = GCHandle.Alloc(_liPages.ToArray(), GCHandleType.Pinned);

                var pshPropSheetHeader = new Native.PROPSHEETHEADER
                {
                    dwSize = (uint)Marshal.SizeOf(typeof(Native.PROPSHEETHEADER)),
                    dwFlags = 0,
                    hwndParent = FormMain.MainWndHandle,
                    hInstance = IntPtr.Zero,
                    hIcon = IntPtr.Zero,
                    pszCaption = _sTitle + " admin Properties",
                    nPages = (uint)_liPages.Count,
                    phpage = gchHandles.AddrOfPinnedObject(),
                    pfnCallback = IntPtr.Zero,
                    nStartPage = IntPtr.Zero
                }; 

                PropertiesWindowCount++;
                if (Native.PropertySheet(ref pshPropSheetHeader) == M1Pointer)
                {
                    int iLastWin32Error = Marshal.GetLastWin32Error();
                    throw (new Win32Exception(iLastWin32Error, "The PropertySheet dialog failed."));
                }
            }
            finally
            {
                PropertiesWindowCount--;
                if (gchHandles.IsAllocated)
                    gchHandles.Free();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hPage"></param>
        /// <param name="lParam"></param>
        /// <returns></returns>
        private static bool AddPage(IntPtr hPage, IntPtr lParam)
        {
            _liPages.Add(hPage);
            return (true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="title"></param>
        /// <param name="objectDistinguishedName"></param>
        /// <param name="objectClass"></param>
        public static void NewPropertiesWindow(string title, string ldapPath, string objectClass)
        {
            new PropSheetHost(title, ldapPath, objectClass).Show();
        }


        #region IMarshal implementation.
        // IMarshal implementation
        public Guid GetUnmarshalClass([In] ref Guid iid, [MarshalAs(UnmanagedType.Interface)] Object pvInterface, int dwDestContext, IntPtr pvDestContext, int mshflags)
        {
            return _imFTM.GetUnmarshalClass(ref iid, pvInterface, dwDestContext, pvDestContext, mshflags);
        }

        public uint GetMarshalSizeMax([In] ref Guid iid, [MarshalAs(UnmanagedType.Interface)] Object pvInterface, int dwDestContext, IntPtr pvDestContext, int mshflags)
        {
            return _imFTM.GetMarshalSizeMax(ref iid, pvInterface, dwDestContext, pvDestContext, mshflags);
        }

        public void MarshalInterface(IStream pstm, [In] ref Guid iid, [MarshalAs(UnmanagedType.Interface)] Object pvInterface,
                int dwDestContext, IntPtr pvDestContext, int mshflags)
        {
            _imFTM.MarshalInterface(pstm, ref iid, pvInterface, dwDestContext, pvDestContext, mshflags);
            // Safety Net
            Marshal.ReleaseComObject(pstm);
        }

        [return: MarshalAs(UnmanagedType.Interface)]
        public Object UnmarshalInterface(IStream pstm, [In] ref Guid iid)
        {
            var obj = _imFTM.UnmarshalInterface(pstm, ref iid);
            Marshal.ReleaseComObject(pstm);
            return obj;
        }

        public void ReleaseMarshalData(IStream pstm)
        {
            _imFTM.ReleaseMarshalData(pstm);
            Marshal.ReleaseComObject(pstm);
        }

        public void DisconnectObject(int dwReserved)
        {
            _imFTM.DisconnectObject(dwReserved);
        }
        #endregion


        #region IDataObject implementation.
        /// <summary>
        ///
        /// </summary>
        public void GetData(ref FORMATETC format, out STGMEDIUM medium)
        {
            medium = new STGMEDIUM
            {
                pUnkForRelease = null,
                tymed = TYMED.TYMED_HGLOBAL
            };

            if (format.cfFormat == ClipboardFormatDSPropSheetConfig)
                medium.unionmember = FillDSPropSheetConfig();
            else
            {
                if (format.cfFormat == ClipboardFormatDSObjectNames)
                    medium.unionmember = FillDSObjectNames();
                else
                {
                    if (format.cfFormat == ClipboardFormatDSDispSpecOptions)
                        medium.unionmember = FillDSDisplaySpecOption(true);
                    else
                    {
                        if (format.cfFormat == ClipboardFormatDSAdminAdvancedViewClipFormat)
                            medium.unionmember = FillDSObjectNames();
                        else
                        {
                            // Don't be afraid to skip the COMException in the debug mode:-)
                            Marshal.ThrowExceptionForHR(Native.DV_E_FORMATETC);
                        }
                    }
                }
            }
        }

        /// <summary>
        ///
        /// </summary>
        public int QueryGetData(ref FORMATETC format)
        {
            if ((ClipboardFormatDSPropSheetConfig == format.cfFormat) ||
                (ClipboardFormatDSObjectNames == format.cfFormat) ||
                (ClipboardFormatDSDispSpecOptions == format.cfFormat) ||
                (ClipboardFormatDSAdminAdvancedViewClipFormat == format.cfFormat))
                return (Native.S_OK);
            else
                return (Native.DV_E_FORMATETC);
        }

        /// <summary>
        ///
        /// </summary>
        public void GetDataHere(ref FORMATETC format, ref STGMEDIUM medium) => Marshal.ThrowExceptionForHR(Native.E_NOTIMPL);

        /// <summary>
        ///
        /// </summary>
        public int GetCanonicalFormatEtc(ref FORMATETC formatIn, out FORMATETC formatOut)
        {
            formatOut = new FORMATETC();
            return (Native.E_NOTIMPL);
        }

        /// <summary>
        ///
        /// </summary>
        public void SetData(ref FORMATETC formatIn, ref STGMEDIUM medium, [MarshalAs(UnmanagedType.Bool)] bool release) => Marshal.ThrowExceptionForHR(Native.E_NOTIMPL);

        /// <summary>
        ///
        /// </summary>
        public IEnumFORMATETC EnumFormatEtc(DATADIR direction)
        {
            Marshal.ThrowExceptionForHR(Native.E_NOTIMPL);
            return (null);
        }

        /// <summary>
        ///
        /// </summary>
        public int DAdvise(ref FORMATETC pFormatetc, ADVF advf, IAdviseSink adviseSink, out int connection)
        {
            connection = 0;
            return (Native.E_NOTIMPL);
        }

        /// <summary>
        ///
        /// </summary>
        public void DUnadvise(int connection) => Marshal.ThrowExceptionForHR(Native.E_NOTIMPL);

        /// <summary>
        ///
        /// </summary>
        public int EnumDAdvise(out IEnumSTATDATA enumAdvise)
        {
            enumAdvise = null;
            return (Native.E_NOTIMPL);
        }

        IntPtr FillDSObjectNames()
        {
            var buffer = IntPtr.Zero;

            var dso = new Native.DSOBJECTNAMES
            {
                clsidNamespace = Native.ClsidNamespace,
                cItems = 1,
            };
            dso.aObjects.dwFlags = 0;
            dso.aObjects.dwProviderFlags = Native.DSPROVIDER_ADVANCED;
            dso.aObjects.offsetName = (uint)Marshal.SizeOf(dso);
            dso.aObjects.offsetClass = (uint)(dso.aObjects.offsetName + sizeof(char) * (_sLdapPath.Length + 1));

            int iSize = (int)(dso.aObjects.offsetClass + sizeof(char) * (_sObjectClass.Length + 1));
            try
            {
                buffer = Marshal.AllocHGlobal(iSize);
                Native.ZeroMemory(buffer, iSize);
                Marshal.StructureToPtr(dso, buffer, false);

                var ptr = buffer + (int)dso.aObjects.offsetName;
                Marshal.Copy(_sLdapPath.ToCharArray(), 0, ptr, _sLdapPath.Length);
                ptr = buffer + (int)dso.aObjects.offsetClass;
                Marshal.Copy(_sObjectClass.ToCharArray(), 0, ptr, _sObjectClass.Length);
            }
            catch
            {
                if (buffer != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(buffer);
                    buffer = IntPtr.Zero;
                }
            }
            return (buffer);
        }



        IntPtr FillDSDisplaySpecOption(bool adminAttribute)
        {
            var uri = new Uri(_sLdapPath);

            //var sPath = uri.LocalPath.Substring(1);
            //var index = sPath.IndexOf("DC=");
            //var dmnComponents = sPath.Substring(index);

            var attribute = adminAttribute ? Native.AttributeAdmin : Native.AttributeShell;
            var userName = String.Empty;
            var password = String.Empty;
            var configPath = ConfigurationNamingContext;// "LDAP://cen.jpek.cz/CN=Configuration,DC=jpek,DC=cz";// $"LDAP://{uri.DnsSafeHost}/{Native.ConfigurationNamingContext},{dmnComponents}";

            var buffer = IntPtr.Zero;
            var dso = new Native.DSDISPLAYSPECOPTIONS();

            dso.dwSize = (uint)Marshal.SizeOf(dso);
            dso.dwFlags = Native.DSDSOF_HASUSERANDSERVERINFO | Native.DSDSOF_DSAVAILABLE;
            var offset = (int)dso.dwSize;
            dso.offsetAttribPrefix = (uint)offset;
            offset += (sizeof(char) * (attribute.Length + 1));

            if (userName.Length > 0)
            {
                dso.offsetUserName = (uint)offset;
                offset += sizeof(char) * (userName.Length + 1);
            }
            else
                dso.offsetUserName = 0;

            if (password.Length > 0)
            {
                dso.offsetPassword = (uint)offset;
                offset += sizeof(char) * (password.Length + 1);
            }
            else
                dso.offsetPassword = 0;

            dso.offsetServer = (uint)offset;
            offset += sizeof(char) * (uri.DnsSafeHost.Length + 1);

            dso.offsetServerConfigPath = (uint)offset;
            offset += sizeof(char) * (configPath.Length + 1);

            try
            {
                buffer = Marshal.AllocHGlobal(offset);
                Native.ZeroMemory(buffer, offset);
                Marshal.StructureToPtr(dso, buffer, false);

                var ptr = buffer + (int)dso.offsetAttribPrefix;
                Marshal.Copy(attribute.ToCharArray(), 0, ptr, attribute.Length);

                if (userName.Length > 0)
                {
                    ptr = buffer + (int)dso.offsetUserName;
                    Marshal.Copy(userName.ToCharArray(), 0, ptr, userName.Length);

                    ptr = buffer + (int)dso.offsetPassword;
                    Marshal.Copy(password.ToCharArray(), 0, ptr, password.Length);
                }

                ptr = buffer + (int)dso.offsetServer;
                Marshal.Copy(uri.DnsSafeHost.ToCharArray(), 0, ptr, uri.DnsSafeHost.Length);

                ptr = buffer + (int)dso.offsetServerConfigPath;
                Marshal.Copy(configPath.ToCharArray(), 0, ptr, configPath.Length);
            }
            catch
            {
                if (buffer != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(buffer);
                    buffer = IntPtr.Zero;
                }
            }
            return (buffer);
        }

        IntPtr FillDSPropSheetConfig()
        {
            var buffer = IntPtr.Zero;

            var psc = new Native.PROPSHEETCFG
            {
                hwndParentSheet = FormMain.MainWndHandle,
                hwndHidden = FormMain.MainWndHandle,
                wParamSheetClose = 0,
                lNotifyHandle = IntPtr.Zero
            };

            try
            {
                buffer = Marshal.AllocHGlobal(Marshal.SizeOf(psc));
                Marshal.StructureToPtr(psc, buffer, false);
            }
            catch
            {
                if (buffer != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(buffer);
                    buffer = IntPtr.Zero;
                }
            }
            return (buffer);
        }
        #endregion
    }
}
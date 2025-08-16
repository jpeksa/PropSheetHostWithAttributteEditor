using System;
using System.Runtime.InteropServices;

namespace PropSheetHostWithAttributteEditor.PropSheet
{
    internal static class Native
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="punkOuter"></param>
        /// <param name="ppunkMarshaler"></param>
        [DllImport("ole32.dll", PreserveSig = false)]
        internal static extern void CoCreateFreeThreadedMarshaler([MarshalAs(UnmanagedType.IUnknown)] object punkOuter, [MarshalAs(UnmanagedType.IUnknown)] out object ppunkMarshaler);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lppsph"></param>
        /// <returns></returns>
        [DllImport("comctl32.dll", CharSet = CharSet.Auto, EntryPoint = "PropertySheet")]
        internal static extern IntPtr PropertySheet([In] ref PROPSHEETHEADER lppsph);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pDest"></param>
        /// <param name="iSize"></param>
        [DllImport("Kernel32.dll", EntryPoint = "RtlZeroMemory")]
        internal static extern void ZeroMemory([In] IntPtr pDest, [In] int iSize);


        internal readonly static Guid ClsidNamespace = new Guid(0xfe1290f0, 0xcfbd, 0x11cf, 0xa3, 0x30, 0x0, 0xaa, 0x0, 0xc1, 0x6e, 0x65);

        /// <summary>
        /// 
        /// </summary>
        internal const string CFSTR_DS_PROPSHEETCONFIG = "DsPropSheetCfgClipFormat";

        /// <summary>
        /// 
        /// </summary>
        internal const string CFSTR_DSOBJECTNAMES = "DsObjectNames";

        /// <summary>
        /// 
        /// </summary>
        internal const string CFSTR_DS_DISPLAY_SPEC_OPTIONS = "DsDisplaySpecOptions";

        /// <summary>
        /// 
        /// </summary>
        internal const string CFSTR_DS_ADMIN_ADVANCED_VIEW_CLIP_FORMAT = "DsAdminAdvancedViewClipFormat";

        /// <summary>
        /// 
        /// </summary>
        internal const string ConfigurationNamingContext = "CN=Configuration";

        /// <summary>
        /// 
        /// </summary>
        public const uint DSDSOF_HASUSERANDSERVERINFO = 0x00000001;

        /// <summary>
        /// 
        /// </summary>
        internal const uint DSDSOF_DSAVAILABLE = 0x40000000;

        /// <summary>
        /// 
        /// </summary>
        internal const string AttributeAdmin = "admin";

        /// <summary>
        /// 
        /// </summary>
        internal const string AttributeShell = "shell";

        /// <summary>
        /// 
        /// </summary>
        internal const uint DSPROVIDER_ADVANCED = 0x00000010;

        /// <summary>
        /// 
        /// </summary>
        internal const int DV_E_FORMATETC = unchecked((int)0x80040064);

        /// <summary>
        /// 
        /// </summary>
        internal const int E_NOTIMPL = unchecked((int)0x80004001);

        /// <summary>
        ///
        /// </summary>
        internal const int S_OK = 0x00000000;

        /// <summary>
        /// 
        /// </summary>
        internal const int WM_USER = 0x0400;

        /// <summary>
        ///
        /// </summary>
        internal const int WM_DSA_SHEET_CREATE_NOTIFY = (WM_USER + 6);

        /// <summary>
        ///
        /// </summary>
        internal const int WM_ADSPROP_NOTIFY_CHANGE = (WM_USER + 1103);

        /// <summary>
        /// 
        /// </summary>
        internal const int WM_DSA_SHEET_CLOSE_NOTIFY = (WM_USER + 5);

        /// <summary>
        ///
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct DSDISPLAYSPECOPTIONS
        {
            public uint dwSize;                             // size of struct, for versioning
            public uint dwFlags;                            // invocation flags
            public uint offsetAttribPrefix;                 // offset to attribute prefix string.
            public uint offsetUserName;                     // offset to UNICODE user name
            public uint offsetPassword;                     // offset to UNICODE password
            public uint offsetServer;
            public uint offsetServerConfigPath;
        }

        /// <summary>
        ///
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct DSOBJECT
        {
            public uint dwFlags;                    // item flags
            public uint dwProviderFlags;            // flags for item provider
            public uint offsetName;                 // offset to ADS path of the object
            public uint offsetClass;
        }

        /// <summary>
        ///
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct DSOBJECTNAMES
        {
            public Guid clsidNamespace;            // namespace identifier (indicates which namespace selection from)
            public uint cItems;                    // number of objects
            public DSOBJECT aObjects;
        }

        /// <summary>
        ///
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct PROPSHEETHEADER
        {
            public uint dwSize;
            public uint dwFlags;
            public IntPtr hwndParent;
            public IntPtr hInstance;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string pszCaption;
            public uint nPages;
            public IntPtr nStartPage;
            public IntPtr phpage;
            public IntPtr pfnCallback;
            public IntPtr pszbmWatermark;
            public IntPtr hplWatermark;
            public IntPtr pszbmHeader;
        }

        /// <summary>
        ///
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct PROPSHEETCFG
        {
            public IntPtr lNotifyHandle;
            public IntPtr hwndParentSheet;
            public IntPtr hwndHidden;
            public Int32  wParamSheetClose;
        }

        /// <summary>
        ///
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct DSA_SEC_PAGE_INFO_WIN2K
        {
            public uint offsetTitle;
            public DSOBJECTNAMES dsObjectNames;
        }

        /// <summary>
        ///
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct DSA_SEC_PAGE_INFO
        {
            public IntPtr hwndParentSheet;
            public uint offsetTitle;
            public DSOBJECTNAMES dsObjectNames;
        }
    }
}

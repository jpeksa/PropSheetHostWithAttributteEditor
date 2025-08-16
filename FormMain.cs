using PropSheetHostWithAttributteEditor.Helpers;
using PropSheetHostWithAttributteEditor.PropSheet;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace PropSheetHostWithAttributteEditor
{
    public partial class FormMain : Form
    {
        readonly static bool BeforeWXP =
               (Environment.OSVersion.Platform != PlatformID.Win32NT) ||
               (Environment.OSVersion.Version.Major < 5) ||
               ((Environment.OSVersion.Version.Major == 5) && (Environment.OSVersion.Version.Minor == 0));

        public static IntPtr MainWndHandle;

        public FormMain()
        {
            InitializeComponent();
            MainWndHandle = Handle;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                buttonShow.Enabled = false;

                var ldapPath = LdapPathBuilder.Buid(textBoxLdapPath.Text);
                var (objectClass, objectName) = GetObjectProperties.Get(ldapPath);

                var psh = new PropSheetHost(objectName, ldapPath, objectClass);
                psh.Show();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                buttonShow.Enabled = true;
            }
        }

        private void textBoxLdapPath_TextChanged(object sender, EventArgs e)
        {
            buttonShow.Enabled = textBoxLdapPath.Text.Length > 0;
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (PropSheetHost.PropertiesWindowCount > 0)
            {
                e.Cancel = true;
                MessageBox.Show("Close all property windows.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            MessageBox.Show(this, "Do not use this application in a production environment.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        protected override void WndProc(ref Message msg)
        {
            msg.Result = IntPtr.Zero;

            switch (msg.Msg)
            {
                case Native.WM_DSA_SHEET_CREATE_NOTIFY:
                    var (title, distinguishedName, objectClass) = ParseDsaSheetCreateNotifyMsg(ref msg);
                    Marshal.FreeHGlobal(msg.WParam);
                    var ldapPath = LdapPathBuilder.Buid($"LDAP://{DNParser.GetDomainDNSFromObjectDN(distinguishedName)}/{distinguishedName}");
                    PropSheetHost.NewPropertiesWindow(title, ldapPath, objectClass);
                    break;

                //case Native.WM_ADSPROP_NOTIFY_CHANGE:
                //    break;

                case Native.WM_DSA_SHEET_CLOSE_NOTIFY:
                    return;

                default:
                    base.WndProc(ref msg);
                    break;
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="msg">Window message.</param>
        private (string title, string distinguishedName, string objectClass) ParseDsaSheetCreateNotifyMsg(ref Message msg)
        {
            uint uiTitleOffset;
            uint uiDNOffset;
            uint uiClassOffset;
            uint uiDsObjectNamesOffset;

            if (BeforeWXP)
            {
                var dspiW2K = (Native.DSA_SEC_PAGE_INFO_WIN2K)Marshal.PtrToStructure(msg.WParam, typeof(Native.DSA_SEC_PAGE_INFO_WIN2K));

                uiTitleOffset = dspiW2K.offsetTitle;
                uiDsObjectNamesOffset = (uint)Marshal.OffsetOf(typeof(Native.DSA_SEC_PAGE_INFO_WIN2K), "dsObjectNames").ToInt32();
                uiDNOffset = dspiW2K.dsObjectNames.aObjects.offsetName;
                uiClassOffset = dspiW2K.dsObjectNames.aObjects.offsetClass;
            }
            else
            {
                var dspi = (Native.DSA_SEC_PAGE_INFO)Marshal.PtrToStructure(msg.WParam, typeof(Native.DSA_SEC_PAGE_INFO));

                _ = dspi.hwndParentSheet;
                uiTitleOffset = dspi.offsetTitle;
                uiDsObjectNamesOffset = (uint)Marshal.OffsetOf(typeof(Native.DSA_SEC_PAGE_INFO), "dsObjectNames").ToInt32();
                uiDNOffset = dspi.dsObjectNames.aObjects.offsetName;
                uiClassOffset = dspi.dsObjectNames.aObjects.offsetClass;
            }

            uiDsObjectNamesOffset += (uint)Marshal.OffsetOf(typeof(Native.DSOBJECTNAMES), "aObjects").ToInt32();
            uiDNOffset += uiDsObjectNamesOffset;
            uiClassOffset += uiDsObjectNamesOffset;

            return (
                Marshal.PtrToStringUni(msg.WParam + (int)uiTitleOffset),
                Marshal.PtrToStringUni(msg.WParam + (int)uiDNOffset),
                Marshal.PtrToStringUni(msg.WParam + (int)uiClassOffset));
        }
    }
}

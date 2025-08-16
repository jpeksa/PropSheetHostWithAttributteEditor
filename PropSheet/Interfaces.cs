using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace PropSheetHostWithAttributteEditor.PropSheet
{
    /// <summary>
    /// Viz MSDN.
    /// </summary>
    [ComImport, Guid("0D45D530-764B-11d0-A1CA-00AA00C16E65")]
    internal class CLSID_DsPropertyPages
    {
    }

    /// <summary>
    /// Viz MSDN.
    /// </summary>
    [ComImport, Guid("000214E8-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IShellExtInit
    {
        [PreserveSig()]
        int Initialize(
            [In()] IntPtr pidlFolder,
            [In()] IDataObject pdtobj,
            [In()] uint hkeyProgID);
    }

    /// <summary>
    /// Viz MSDN.
    /// </summary>
    [ComImport, Guid("000214e9-0000-0000-c000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IShellPropSheetExt
    {
        [PreserveSig()]
        int AddPages([MarshalAs(UnmanagedType.FunctionPtr)] PropSheetHost.CallbackAddPage lpfnAddPage, uint lParam);
        [PreserveSig()]
        int ReplacePage(uint uPageID, [MarshalAs(UnmanagedType.FunctionPtr)] PropSheetHost.CallbackAddPage lpfnAddPage, [In()] uint lParam);
    }

    [ComImport, Guid("00000003-0000-0000-c000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMarshal
    {
        Guid GetUnmarshalClass([In] ref Guid iid, [MarshalAs(UnmanagedType.Interface)] Object pvInterface, int dwDestContext, IntPtr pvDestContext, int mshflags);
        uint GetMarshalSizeMax([In] ref Guid iid, [MarshalAs(UnmanagedType.Interface)] Object pvInterface, int dwDestContext, IntPtr pvDestContext, int mshflags);
        void MarshalInterface(IStream pstm, [In] ref Guid iid, [MarshalAs(UnmanagedType.Interface)] Object pvInterface, int dwDestContext, IntPtr pvDestContext, int mshflags);
        [return: MarshalAs(UnmanagedType.Interface)]
        Object UnmarshalInterface(IStream pstm, [In] ref Guid iid);
        void ReleaseMarshalData(IStream pstm);
        void DisconnectObject(int dwReserved);
    }
}

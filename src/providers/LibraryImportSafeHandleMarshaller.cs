#if NET7_0_OR_GREATER
namespace SQLitePCL
{
    using System;
    using System.Runtime.InteropServices;
    using System.Runtime.InteropServices.Marshalling;

    [CustomMarshaller(typeof(sqlite3), MarshalMode.ManagedToUnmanagedIn, typeof(LibraryImportSafeHandleMarshaller.ManagedToUnmanagedIn))]
    [CustomMarshaller(typeof(sqlite3_stmt), MarshalMode.ManagedToUnmanagedIn, typeof(LibraryImportSafeHandleMarshaller.ManagedToUnmanagedIn))]
    [CustomMarshaller(typeof(sqlite3_blob), MarshalMode.ManagedToUnmanagedIn, typeof(LibraryImportSafeHandleMarshaller.ManagedToUnmanagedIn))]
    [CustomMarshaller(typeof(sqlite3_backup), MarshalMode.ManagedToUnmanagedIn, typeof(LibraryImportSafeHandleMarshaller.ManagedToUnmanagedIn))]
    [CustomMarshaller(typeof(sqlite3_snapshot), MarshalMode.ManagedToUnmanagedIn, typeof(LibraryImportSafeHandleMarshaller.ManagedToUnmanagedIn))]
    internal static class LibraryImportSafeHandleMarshaller
    {
        public struct ManagedToUnmanagedIn
        {
            private SafeHandleMarshaller<SafeHandle>.ManagedToUnmanagedIn _marshaller;

            private void FromManagedCore(SafeHandle managed)
            {
                ArgumentNullException.ThrowIfNull(managed, "pHandle");
                _marshaller.FromManaged(managed);
            }

            public void FromManaged(sqlite3 managed) => FromManagedCore(managed);
            public void FromManaged(sqlite3_stmt managed) => FromManagedCore(managed);
            public void FromManaged(sqlite3_blob managed) => FromManagedCore(managed);
            public void FromManaged(sqlite3_backup managed) => FromManagedCore(managed);
            public void FromManaged(sqlite3_snapshot managed) => FromManagedCore(managed);

            public IntPtr ToUnmanaged() => _marshaller.ToUnmanaged();
            public void Free() => _marshaller.Free();
        }
    }
}
#endif

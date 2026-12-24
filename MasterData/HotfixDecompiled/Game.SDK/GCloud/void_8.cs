namespace GCloud
{
	internal delegate void GCloudSendResultBufferDelegate(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, int result, IntPtr buffer, int size);
}

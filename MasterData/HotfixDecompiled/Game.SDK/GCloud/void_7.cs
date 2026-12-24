namespace GCloud
{
	internal delegate void GCloudSendBufferDelegate(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr buffer, int size);
}

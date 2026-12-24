namespace GCloud
{
	internal delegate void GCloudSendResultStructBufferDelegate(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr resultBuffer, int resultSize, IntPtr buffer, int size);
}

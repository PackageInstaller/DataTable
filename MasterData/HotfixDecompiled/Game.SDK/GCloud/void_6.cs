namespace GCloud
{
	internal delegate void GCloudSendResultStructDelegate(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr resultBuffer, int size);
}

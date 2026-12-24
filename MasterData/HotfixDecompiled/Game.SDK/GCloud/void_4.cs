namespace GCloud
{
	internal delegate void GCloudSendStructDelegate(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, IntPtr param);
}

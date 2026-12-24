namespace GCloud
{
	internal delegate void GCloudSendMessageDelegate(ulong objectId, [MarshalAs(UnmanagedType.LPStr)] string function, [MarshalAs(UnmanagedType.LPStr)] string param);
}

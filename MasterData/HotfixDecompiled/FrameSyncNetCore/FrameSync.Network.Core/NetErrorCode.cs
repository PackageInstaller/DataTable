namespace FrameSync.Network.Core
{
	public enum NetErrorCode
	{
		UnkownError = -1,
		NoError,
		SocketError,
		Timeout,
		Disconnected,
		SessionExpire,
		DeserializeError,
		ReconnectFailed
	}
}

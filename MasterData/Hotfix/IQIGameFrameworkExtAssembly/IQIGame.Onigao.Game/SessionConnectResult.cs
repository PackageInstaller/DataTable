namespace IQIGame.Onigao.Game;

public readonly struct SessionConnectResult
{
	public readonly string ReconnectToken;

	public readonly string ConnectId;

	public readonly int LastMsgOrder;

	public readonly bool IsCanceled;

	public readonly bool IsFailureHandled;

	public bool IsSuccess
	{
		get
		{
			if (ReconnectToken != null)
			{
				return ConnectId != null;
			}
			return false;
		}
	}

	public static SessionConnectResult Canceled => new SessionConnectResult(canceled: true);

	public static SessionConnectResult HandledFailure => new SessionConnectResult(canceled: false, failureHandled: true);

	public SessionConnectResult(string reconnectToken, string connectId, int lastMsgOrder = -1)
	{
		ReconnectToken = reconnectToken;
		ConnectId = connectId;
		LastMsgOrder = lastMsgOrder;
		IsCanceled = false;
		IsFailureHandled = false;
	}

	private SessionConnectResult(bool canceled, bool failureHandled = false)
	{
		ReconnectToken = null;
		ConnectId = null;
		LastMsgOrder = -1;
		IsCanceled = canceled;
		IsFailureHandled = failureHandled;
	}
}

namespace HttpProto;

public static class SessionVarify
{
	private static string _sessionId = string.Empty;

	private static string _token = string.Empty;

	public static void SetSession(string in_session)
	{
		_sessionId = "/" + in_session;
	}

	public static void SetToken(string in_token)
	{
		_token = "@" + in_token;
	}

	public static string Get()
	{
		return _sessionId + _token;
	}

	public static void Reset()
	{
		_sessionId = string.Empty;
		_token = string.Empty;
	}
}

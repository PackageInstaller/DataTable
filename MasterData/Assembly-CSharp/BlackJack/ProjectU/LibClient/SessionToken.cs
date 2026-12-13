using System;

namespace BlackJack.ProjectU.LibClient;

public class SessionToken
{
	public string AuthId;

	public string ServerAddress;

	public int ServerPort;

	public string ServerDomain;

	public DateTime TimeStamp = DateTime.MinValue;

	public string SessionTokenOriginal;

	public static SessionToken GetSessionObject(string _1)
	{
		if (_1 == null)
		{
			return null;
		}
		try
		{
			SessionToken sessionToken = new SessionToken();
			string[] array = _1.Split('|');
			if (array.Length < 6)
			{
				return null;
			}
			sessionToken.AuthId = array[3];
			sessionToken.ServerAddress = array[0];
			sessionToken.ServerPort = int.Parse(array[1]);
			if (sessionToken.ServerPort < 1 || sessionToken.ServerPort > 65535)
			{
				return null;
			}
			string[] array2 = array[4].Split('-');
			if (array2.Length != 5)
			{
				return null;
			}
			int year = int.Parse(array2[0]);
			int month = int.Parse(array2[1]);
			int day = int.Parse(array2[2]);
			int hour = int.Parse(array2[3]);
			int minute = int.Parse(array2[4]);
			sessionToken.TimeStamp = new DateTime(year, month, day, hour, minute, 0);
			sessionToken.SessionTokenOriginal = _1;
			if (array.Length > 8)
			{
				sessionToken.ServerDomain = array[7];
			}
			return sessionToken;
		}
		catch (Exception)
		{
			return null;
		}
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBottedInfo
{
	[CompilerGenerated]
	private ulong _0024WaA;

	public Dictionary<string, int> BotUserInfos = new Dictionary<string, int>();

	[CompilerGenerated]
	private int _0024xaA;

	public Dictionary<string, int> BeBottedUserInfos = new Dictionary<string, int>();

	[CompilerGenerated]
	private string _0024XaA;

	[CompilerGenerated]
	private int _0024yaA;

	public ulong MyReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024WaA;
		}
		[CompilerGenerated]
		set
		{
			_0024WaA = value;
		}
	}

	public int BeBottedPointTotal
	{
		[CompilerGenerated]
		get
		{
			return _0024xaA;
		}
		[CompilerGenerated]
		set
		{
			_0024xaA = value;
		}
	}

	public string BeBottedScoreMaxUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024XaA;
		}
		[CompilerGenerated]
		set
		{
			_0024XaA = value;
		}
	}

	public int BeBottedScoreMax
	{
		[CompilerGenerated]
		get
		{
			return _0024yaA;
		}
		[CompilerGenerated]
		set
		{
			_0024yaA = value;
		}
	}

	public BotGameBottedInfo()
	{
		BeBottedPointTotal = 0;
		BeBottedScoreMaxUserId = "";
		BeBottedScoreMax = 0;
		MyReportId = 0uL;
	}

	public BotGameBottedInfo _0024lfb()
	{
		BotGameBottedInfo botGameBottedInfo = new BotGameBottedInfo();
		foreach (KeyValuePair<string, int> botUserInfo in BotUserInfos)
		{
			botGameBottedInfo.BotUserInfos.set_Item(botUserInfo.Key, botUserInfo.Value);
		}
		botGameBottedInfo.BeBottedPointTotal = BeBottedPointTotal;
		foreach (KeyValuePair<string, int> beBottedUserInfo in BeBottedUserInfos)
		{
			botGameBottedInfo.BeBottedUserInfos.set_Item(beBottedUserInfo.Key, beBottedUserInfo.Value);
		}
		botGameBottedInfo.BeBottedScoreMaxUserId = BeBottedScoreMaxUserId;
		botGameBottedInfo.BeBottedScoreMax = BeBottedScoreMax;
		botGameBottedInfo.MyReportId = MyReportId;
		return botGameBottedInfo;
	}

	public IEnumerable<string> _0024Lfb()
	{
		foreach (KeyValuePair<string, int> botUserInfo in BotUserInfos)
		{
			yield return botUserInfo.Key;
		}
	}

	public int _0024mfb(string _1)
	{
		int value = 0;
		BotUserInfos.TryGetValue(_1, out value);
		return value;
	}

	public IEnumerable<string> _0024Mfb()
	{
		foreach (KeyValuePair<string, int> beBottedUserInfo in BeBottedUserInfos)
		{
			yield return beBottedUserInfo.Key;
		}
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBottedInfo
{
	[CompilerGenerated]
	private ulong _0024TaA;

	public Dictionary<string, int> BotUserInfos = new Dictionary<string, int>();

	[CompilerGenerated]
	private int _0024uaA;

	public Dictionary<string, int> BeBottedUserInfos = new Dictionary<string, int>();

	[CompilerGenerated]
	private string _0024UaA;

	[CompilerGenerated]
	private int _0024vaA;

	public ulong MyReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024TaA;
		}
		[CompilerGenerated]
		set
		{
			_0024TaA = value;
		}
	}

	public int BeBottedPointTotal
	{
		[CompilerGenerated]
		get
		{
			return _0024uaA;
		}
		[CompilerGenerated]
		set
		{
			_0024uaA = value;
		}
	}

	public string BeBottedScoreMaxUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024UaA;
		}
		[CompilerGenerated]
		set
		{
			_0024UaA = value;
		}
	}

	public int BeBottedScoreMax
	{
		[CompilerGenerated]
		get
		{
			return _0024vaA;
		}
		[CompilerGenerated]
		set
		{
			_0024vaA = value;
		}
	}

	public BotGameBottedInfo()
	{
		BeBottedPointTotal = 0;
		BeBottedScoreMaxUserId = "";
		BeBottedScoreMax = 0;
		MyReportId = 0uL;
	}

	public BotGameBottedInfo _0024Jfb()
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

	public IEnumerable<string> _0024kfb()
	{
		foreach (KeyValuePair<string, int> botUserInfo in BotUserInfos)
		{
			yield return botUserInfo.Key;
		}
	}

	public int _0024Kfb(string _1)
	{
		int value = 0;
		BotUserInfos.TryGetValue(_1, out value);
		return value;
	}

	public IEnumerable<string> _0024lfb()
	{
		foreach (KeyValuePair<string, int> beBottedUserInfo in BeBottedUserInfos)
		{
			yield return beBottedUserInfo.Key;
		}
	}
}

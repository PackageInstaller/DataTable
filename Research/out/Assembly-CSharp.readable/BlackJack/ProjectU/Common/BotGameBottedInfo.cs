using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameBottedInfo
{
	[CompilerGenerated]
	private ulong _0024OAA;

	public Dictionary<string, int> BotUserInfos = new Dictionary<string, int>();

	[CompilerGenerated]
	private int _0024pAA;

	public Dictionary<string, int> BeBottedUserInfos = new Dictionary<string, int>();

	[CompilerGenerated]
	private string _0024PAA;

	[CompilerGenerated]
	private int _0024qAA;

	public ulong MyReportId
	{
		[CompilerGenerated]
		get
		{
			return _0024OAA;
		}
		[CompilerGenerated]
		set
		{
			_0024OAA = value;
		}
	}

	public int BeBottedPointTotal
	{
		[CompilerGenerated]
		get
		{
			return _0024pAA;
		}
		[CompilerGenerated]
		set
		{
			_0024pAA = value;
		}
	}

	public string BeBottedScoreMaxUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024PAA;
		}
		[CompilerGenerated]
		set
		{
			_0024PAA = value;
		}
	}

	public int BeBottedScoreMax
	{
		[CompilerGenerated]
		get
		{
			return _0024qAA;
		}
		[CompilerGenerated]
		set
		{
			_0024qAA = value;
		}
	}

	public BotGameBottedInfo()
	{
		BeBottedPointTotal = 0;
		BeBottedScoreMaxUserId = "";
		BeBottedScoreMax = 0;
		MyReportId = 0uL;
	}

	public BotGameBottedInfo _0024rFb()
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

	public IEnumerable<string> _0024RFb()
	{
		foreach (KeyValuePair<string, int> botUserInfo in BotUserInfos)
		{
			yield return botUserInfo.Key;
		}
	}

	public int _0024sFb(string p1)
	{
		int value = 0;
		BotUserInfos.TryGetValue(p1, out value);
		return value;
	}

	public IEnumerable<string> _0024SFb()
	{
		foreach (KeyValuePair<string, int> beBottedUserInfo in BeBottedUserInfos)
		{
			yield return beBottedUserInfo.Key;
		}
	}
}

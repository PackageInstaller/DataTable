using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameDisplayInfo
{
	[CompilerGenerated]
	private string _0024ZaA;

	public List<int> MissionTitles = new List<int>();

	public Dictionary<int, BotGameJoinModeInfo> JoinModeInfos = new Dictionary<int, BotGameJoinModeInfo>();

	[CompilerGenerated]
	private int _0024aAA;

	public List<CharSimplestInfo> FormationPosInfos = new List<CharSimplestInfo>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZaA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZaA = value;
		}
	}

	public int JoinModeWeight
	{
		[CompilerGenerated]
		get
		{
			return _0024aAA;
		}
		[CompilerGenerated]
		set
		{
			_0024aAA = value;
		}
	}

	public BotGameDisplayInfo _0024Mfb()
	{
		BotGameDisplayInfo botGameDisplayInfo = new BotGameDisplayInfo();
		botGameDisplayInfo.UserId = UserId;
		botGameDisplayInfo.MissionTitles.AddRange(MissionTitles);
		foreach (KeyValuePair<int, BotGameJoinModeInfo> joinModeInfo in JoinModeInfos)
		{
			BotGameJoinModeInfo botGameJoinModeInfo = joinModeInfo.Value._0024nfb();
			botGameDisplayInfo.JoinModeInfos.set_Item(botGameJoinModeInfo.Id, botGameJoinModeInfo);
		}
		botGameDisplayInfo.JoinModeWeight = JoinModeWeight;
		foreach (CharSimplestInfo formationPosInfo in FormationPosInfos)
		{
			botGameDisplayInfo.FormationPosInfos.Add(formationPosInfo._0024agb());
		}
		return botGameDisplayInfo;
	}
}

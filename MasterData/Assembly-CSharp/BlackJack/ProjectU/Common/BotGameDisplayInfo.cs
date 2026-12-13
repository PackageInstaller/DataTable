using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameDisplayInfo
{
	[CompilerGenerated]
	private string _0024CAA;

	public List<int> MissionTitles = new List<int>();

	public Dictionary<int, BotGameJoinModeInfo> JoinModeInfos = new Dictionary<int, BotGameJoinModeInfo>();

	[CompilerGenerated]
	private int _0024dAA;

	public List<CharSimplestInfo> FormationPosInfos = new List<CharSimplestInfo>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024CAA;
		}
		[CompilerGenerated]
		set
		{
			_0024CAA = value;
		}
	}

	public int JoinModeWeight
	{
		[CompilerGenerated]
		get
		{
			return _0024dAA;
		}
		[CompilerGenerated]
		set
		{
			_0024dAA = value;
		}
	}

	public BotGameDisplayInfo _0024ofb()
	{
		BotGameDisplayInfo botGameDisplayInfo = new BotGameDisplayInfo();
		botGameDisplayInfo.UserId = UserId;
		botGameDisplayInfo.MissionTitles.AddRange(MissionTitles);
		foreach (KeyValuePair<int, BotGameJoinModeInfo> joinModeInfo in JoinModeInfos)
		{
			BotGameJoinModeInfo botGameJoinModeInfo = joinModeInfo.Value._0024Ofb();
			botGameDisplayInfo.JoinModeInfos.set_Item(botGameJoinModeInfo.Id, botGameJoinModeInfo);
		}
		botGameDisplayInfo.JoinModeWeight = JoinModeWeight;
		foreach (CharSimplestInfo formationPosInfo in FormationPosInfos)
		{
			botGameDisplayInfo.FormationPosInfos.Add(formationPosInfo._0024Cgb());
		}
		return botGameDisplayInfo;
	}
}

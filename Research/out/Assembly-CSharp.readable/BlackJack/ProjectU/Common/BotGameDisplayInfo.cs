using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameDisplayInfo
{
	[CompilerGenerated]
	private string _0024UAA;

	public List<int> MissionTitles = new List<int>();

	public Dictionary<int, BotGameJoinModeInfo> JoinModeInfos = new Dictionary<int, BotGameJoinModeInfo>();

	[CompilerGenerated]
	private int _0024vAA;

	public List<CharSimplestInfo> FormationPosInfos = new List<CharSimplestInfo>();

	public List<int> HiddenCharIds = new List<int>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024UAA;
		}
		[CompilerGenerated]
		set
		{
			_0024UAA = value;
		}
	}

	public int JoinModeWeight
	{
		[CompilerGenerated]
		get
		{
			return _0024vAA;
		}
		[CompilerGenerated]
		set
		{
			_0024vAA = value;
		}
	}

	public BotGameDisplayInfo _0024uFb()
	{
		BotGameDisplayInfo botGameDisplayInfo = new BotGameDisplayInfo();
		botGameDisplayInfo.UserId = UserId;
		botGameDisplayInfo.MissionTitles.AddRange(MissionTitles);
		foreach (KeyValuePair<int, BotGameJoinModeInfo> joinModeInfo in JoinModeInfos)
		{
			BotGameJoinModeInfo botGameJoinModeInfo = joinModeInfo.Value._0024UFb();
			botGameDisplayInfo.JoinModeInfos.set_Item(botGameJoinModeInfo.Id, botGameJoinModeInfo);
		}
		botGameDisplayInfo.JoinModeWeight = JoinModeWeight;
		botGameDisplayInfo.HiddenCharIds.AddRange(HiddenCharIds);
		foreach (CharSimplestInfo formationPosInfo in FormationPosInfos)
		{
			botGameDisplayInfo.FormationPosInfos.Add(formationPosInfo._0024IGb());
		}
		return botGameDisplayInfo;
	}
}

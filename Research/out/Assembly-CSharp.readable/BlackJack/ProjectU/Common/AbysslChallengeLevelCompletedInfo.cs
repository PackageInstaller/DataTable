using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeLevelCompletedInfo
{
	public List<CharSimpleInfo> CompletedCharSimpleInfos = new List<CharSimpleInfo>();

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> ReInforceSkills = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();

	public Dictionary<int, List<CharSimpleInfo>> OldCompletedCharSimpleInfos = new Dictionary<int, List<CharSimpleInfo>>();

	public Dictionary<int, List<PlayerTeamBattleFormationInfo.ReInforceItem>> OldReInforceSkills = new Dictionary<int, List<PlayerTeamBattleFormationInfo.ReInforceItem>>();

	[CompilerGenerated]
	private int _0024cy;

	public int RankIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024cy;
		}
		[CompilerGenerated]
		set
		{
			_0024cy = value;
		}
	}

	public bool _0024Deb()
	{
		return RankIndex == ConfigDataAbysslChallengeInfo.Default.CurRankIndex;
	}
}

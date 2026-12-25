using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public struct TeamPlayerContext
{
	public string playerName;

	public string userId;

	public int level;

	public long headIconId;

	public bool isEmpty;

	public bool isLeader;

	public bool isHost;

	public int secretBuffId;

	public bool isReady;

	public SecretsCopyType secretType;

	public UnchartedDailyGroupItemInfo groupItemInfo;

	public int seasonId;

	public bool isHeadFrameSet;

	public int nameplateId;

	public void Adapt(ISectionTeam p1, ISectionTeamMember p2)
	{
		UserSummary sumamry = p2.Summary.Sumamry;
		playerName = sumamry.Name;
		userId = p2.UserId;
		level = sumamry.Level;
		headIconId = sumamry.HeadIcon;
		isReady = p2.IsReady;
		isEmpty = false;
		isHost = p2.UserId == GameStaticVar.gamePlayer._0024qkD();
		secretBuffId = 0;
		secretType = SecretsCopyType.SecretsCopyType_None;
		groupItemInfo = null;
		isLeader = false;
		nameplateId = p2.Summary.Sumamry.EquipTitleId;
		seasonId = sumamry._0024zIb();
		isHeadFrameSet = sumamry._0024ZIb(PeakArenaFlag.HeadIcon);
		if (p1 == null)
		{
			return;
		}
		isLeader = p1._0024Kjd(p2.UserId);
		secretType = UnchartedUIUtility.AdaptSecretsCopyType(p1.FunctionType);
		if (p2.Summary.HaveSecretsBuff)
		{
			groupItemInfo = Singleton<UnchartedManager>.Instance.GetGroupItem(p1.FunctionType, p1.SectionId) as UnchartedDailyGroupItemInfo;
			if (groupItemInfo != null)
			{
				secretBuffId = groupItemInfo.raidBuffId;
			}
		}
	}
}

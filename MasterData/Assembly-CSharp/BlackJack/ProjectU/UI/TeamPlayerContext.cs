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

	public void Adapt(ISectionTeam _1, ISectionTeamMember _1)
	{
		UserSummary sumamry = _1.Summary.Sumamry;
		playerName = sumamry.Name;
		userId = _1.UserId;
		level = sumamry.Level;
		headIconId = sumamry.HeadIcon;
		isReady = _1.IsReady;
		isEmpty = false;
		isHost = _1.UserId == GameStaticVar.gamePlayer._0024ojD();
		secretBuffId = 0;
		secretType = SecretsCopyType.SecretsCopyType_None;
		groupItemInfo = null;
		isLeader = false;
		nameplateId = _1.Summary.Sumamry.EquipTitleId;
		seasonId = sumamry._0024tib();
		isHeadFrameSet = sumamry._0024Tib(PeakArenaFlag.HeadIcon);
		if (_1 == null)
		{
			return;
		}
		isLeader = _1._0024Iid(_1.UserId);
		secretType = UnchartedUIUtility.AdaptSecretsCopyType(_1.FunctionType);
		if (_1.Summary.HaveSecretsBuff)
		{
			groupItemInfo = Singleton<UnchartedManager>.Instance.GetGroupItem(_1.FunctionType, _1.SectionId) as UnchartedDailyGroupItemInfo;
			if (groupItemInfo != null)
			{
				secretBuffId = groupItemInfo.raidBuffId;
			}
		}
	}
}

using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class XuanYuanSwordTalentTreeUIUtil
{
	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool CanEnterTalentTree(int _1)
	{
		bool result = !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_XuanYuanSwordTalentTree, _1: false);
		if (XuanYuanSwordMainUtil.IsClimbingTower(_1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XuanYuanSwordCanNotEnterTalentTreeTip);
			result = false;
		}
		if (!PlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_ClimbTowerTalent, out var _))
		{
			result = false;
		}
		if (!XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			result = false;
		}
		return result;
	}

	public static int GetTalentNodeLevel(int _1)
	{
		ConfigDataClimbTowerTalentTreeNodeInfo configDataClimbTowerTalentTreeNodeInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentTreeNodeInfo(_1);
		if (configDataClimbTowerTalentTreeNodeInfo != null)
		{
			int num = 0;
			foreach (int talentID in configDataClimbTowerTalentTreeNodeInfo.TalentIDList)
			{
				ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(talentID);
				if (configDataClimbTowerTalentInfo != null && configDataClimbTowerTalentInfo.NextID == 0)
				{
					num = talentID;
					break;
				}
			}
			int num2 = ((configDataClimbTowerTalentTreeNodeInfo.TalentIDList != null) ? configDataClimbTowerTalentTreeNodeInfo.TalentIDList.Count : 0);
			while (num > 0)
			{
				ConfigDataClimbTowerTalentInfo configDataClimbTowerTalentInfo2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerTalentInfo(num);
				if (configDataClimbTowerTalentInfo2 == null)
				{
					num = 0;
					break;
				}
				if (PlayerContext.GamePlayer._0024Nqd(num))
				{
					break;
				}
				num2--;
				num = configDataClimbTowerTalentInfo2.PreID;
			}
			return num2;
		}
		return 0;
	}
}

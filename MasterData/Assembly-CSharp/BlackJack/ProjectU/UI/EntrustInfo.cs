using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class EntrustInfo
{
	public int id;

	public int actorId;

	public int cliqueId;

	public int dialogId;

	public int battleSceneId;

	public UnchartedGroupItemInfo groupItemInfo;

	private List<string> m_targetStrList;

	private List<ItemInfo> m_itemList;

	public string nameStr => ConfigDataUtils._0024MGb(config.NameStrKey);

	public string descStr => ConfigDataUtils._0024MGb(config.DesStrKey);

	public bool needShowDialog => ConfigDataLoader.Instance.GetConfigDataDialogueInfo(dialogId) != null;

	public List<string> targetStrList
	{
		get
		{
			if (m_targetStrList != null)
			{
				return m_targetStrList;
			}
			m_targetStrList = new List<string>();
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in configDataBattleSceneInfo.BattleAchievementInfos)
				{
					targetStrList.Add(ConfigDataUtils._0024MGb(battleAchievementInfo.DescStrKey));
				}
			}
			return m_targetStrList;
		}
	}

	public List<ItemInfo> itemList
	{
		get
		{
			if (m_itemList != null)
			{
				return m_itemList;
			}
			m_itemList = new List<ItemInfo>();
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in configDataBattleSceneInfo.BattleAchievementInfos)
				{
					UIUtility.AddItemInfoToListByDropGroup(battleAchievementInfo.Reward, itemList);
				}
			}
			return m_itemList;
		}
	}

	private ConfigDataCliqueMission config => ConfigDataLoader.Instance.GetConfigDataCliqueMission(id);

	public void Init(ConfigDataCliqueMission _1)
	{
		id = _1.ID;
		actorId = _1.ActorId;
		dialogId = _1.MissionDlg;
		cliqueId = _1.CliqueId;
		if (_1.MissionType.Count > 0)
		{
			CliqueMissionTypeInfo cliqueMissionTypeInfo = _1.MissionType.get_Item(0);
			GameFunctionType gameFunctionType = UnchartedUIUtility.AdaptGameFunctionType(cliqueMissionTypeInfo.CondType);
			if (gameFunctionType != GameFunctionType.GameFunctionType_None)
			{
				int p = cliqueMissionTypeInfo.P1;
				battleSceneId = cliqueMissionTypeInfo.P2;
				groupItemInfo = Singleton<UnchartedManager>.Instance.GetGroupItem(gameFunctionType, p);
			}
		}
	}
}

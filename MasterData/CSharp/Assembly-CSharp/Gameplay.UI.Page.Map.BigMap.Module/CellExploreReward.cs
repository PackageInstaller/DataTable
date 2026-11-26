using System.Collections.Generic;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Common;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellExploreReward : UIModule
{
	private const string LIST_REWARD = "list_reward";

	private const string GO_CUR_LEVEL = "go_curLevel";

	private const string LEVEL_ICON = "levelIcon";

	private const string GO_REWARD = "go_reward";

	private const string GO_REWARD_IFFLY = "go_reward_iffly";

	private LListBinderModuleWrap<CellBasicItem> m_listReward;

	private GameObjectBinderWrapBool m_goCurLevel;

	private LImageBinderWrap<string> m_levelIcon;

	private GameObjectBinderWrapBool m_goReward;

	private GameObjectBinderWrapBool m_goRewardIffly;

	private readonly List<CellEntrustRewardData> m_rewardItems = new List<CellEntrustRewardData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listReward = new LListBinderModuleWrap<CellBasicItem>("list_reward", bind, this);
		m_goCurLevel = new GameObjectBinderWrapBool("go_curLevel", bind);
		m_levelIcon = new LImageBinderWrap<string>("levelIcon", bind);
		m_goReward = new GameObjectBinderWrapBool("go_reward", bind);
		m_goRewardIffly = new GameObjectBinderWrapBool("go_reward_iffly", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		m_listReward.SetOnAddAction(OnAddRewardItem);
	}

	public void SetDataContent(ExploreRewardCellData data, int index = -1)
	{
		if (data == null)
		{
			data = new ExploreRewardCellData();
		}
		m_rewardItems.Clear();
		if (data.rewardList != null)
		{
			m_rewardItems.AddRange(data.rewardList);
		}
		bool flag = !data.ifFly;
		m_goCurLevel.Value = data.go_curLevel;
		m_levelIcon.Value = data.levelIcon ?? string.Empty;
		m_goReward.Value = flag;
		m_goRewardIffly.Value = !flag;
		m_listReward.Count = (flag ? m_rewardItems.Count : 0);
	}

	public void setDataContent(ExploreRewardCellData data, int index = -1)
	{
		SetDataContent(data, index);
	}

	private void OnAddRewardItem(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		if (cell != null && index >= 0 && index < m_rewardItems.Count)
		{
			CellEntrustRewardData cellEntrustRewardData = m_rewardItems.get_Item(index);
			cell.SetDataContent(new CellBasicItemParams
			{
				itemType = cellEntrustRewardData.itemType,
				itemId = cellEntrustRewardData.itemId,
				itemNum = ((cellEntrustRewardData.num > 0) ? cellEntrustRewardData.num : cellEntrustRewardData.itemNum),
				noReddot = true,
				qualityLineActive = true
			}, index);
		}
	}
}

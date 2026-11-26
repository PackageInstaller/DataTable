using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Common;

public class CellCommonRewardsItem : UIModule
{
	private const string GO_REWARD_NUMBER = "go_reward_number";

	private const string GO_REWARD_STAR = "go_reward_star";

	private const string TXT_REWARD_STAR = "txt_reward_star";

	private const string CELL_LIST = "cell_list";

	private const string REWARD_ICON = "reward_icon";

	private const string GO_CUR_LEVEL = "go_curLevel";

	private const string TXT_CONTENT = "txt_content";

	private const string GO_REWARD_CONTENT = "go_reward_content";

	private const string REWARD_CONTENT = "reward_content";

	private GameObjectBinderWrapBool m_goRewardNumber;

	private GameObjectBinderWrapBool m_goRewardStar;

	private LTextMeshProUGUIBinderWrap<string> m_txtRewardStar;

	private LListBinderModuleWrap<CellEntrustReward> m_cellList;

	private LImageBinderWrap<string> m_rewardIcon;

	private GameObjectBinderWrapBool m_goCurLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private GameObjectBinderWrapBool m_goRewardContent;

	private LTextMeshProUGUIBinderWrap<string> m_rewardContent;

	private List<CellEntrustRewardData> m_rewardItems = new List<CellEntrustRewardData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_goRewardNumber = new GameObjectBinderWrapBool("go_reward_number", bind);
		m_goRewardStar = new GameObjectBinderWrapBool("go_reward_star", bind);
		m_txtRewardStar = new LTextMeshProUGUIBinderWrap<string>("txt_reward_star", bind);
		m_cellList = new LListBinderModuleWrap<CellEntrustReward>("cell_list", bind, this);
		m_rewardIcon = new LImageBinderWrap<string>("reward_icon", bind);
		m_goCurLevel = new GameObjectBinderWrapBool("go_curLevel", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_goRewardContent = new GameObjectBinderWrapBool("go_reward_content", bind);
		m_rewardContent = new LTextMeshProUGUIBinderWrap<string>("reward_content", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellList.Dispose();
	}

	public override void Created()
	{
		m_cellList.SetOnAddAction(OnAddRewardItem);
	}

	public void SetDataContent(CommonRewardsItemData data, int index = -1)
	{
		if (data == null)
		{
			data = new CommonRewardsItemData();
		}
		m_rewardItems = data.rewardList ?? new List<CellEntrustRewardData>();
		ShowStarOrNumber(data.isStar);
		RefreshNumber(data.isStar, data.number);
		RefreshList(m_rewardItems);
		RefreshIcon(data.reward_icon);
		RefreshSelect(data.isSelect);
		RefreshContent(data.txt_content);
		RefreshRewardContent(GetRewardContent(data));
	}

	public void setDataContent(CommonRewardsItemData data, int index = -1)
	{
		SetDataContent(data, index);
	}

	private void OnAddRewardItem(GameObject obj, int index, bool flag, CellEntrustReward cell)
	{
		if (m_rewardItems != null && index >= 0 && index < m_rewardItems.Count)
		{
			cell.SetDataContent(m_rewardItems.get_Item(index), index);
		}
	}

	private void ShowStarOrNumber(bool isStar)
	{
		m_goRewardStar.Value = isStar;
		m_goRewardNumber.Value = !isStar;
	}

	private void RefreshNumber(bool isStar, int number)
	{
		if (isStar)
		{
			m_txtRewardStar.Value = number.ToString();
		}
	}

	private void RefreshList(List<CellEntrustRewardData> list)
	{
		m_cellList.Count = 0;
		if (list != null && list.Count > 0)
		{
			m_cellList.Count = list.Count;
		}
	}

	private void RefreshIcon(string icon)
	{
		m_rewardIcon.Value = icon ?? string.Empty;
	}

	private void RefreshSelect(bool isSelect)
	{
		m_goCurLevel.Value = isSelect;
	}

	private void RefreshContent(string content)
	{
		m_txtContent.Value = content ?? string.Empty;
	}

	private void RefreshRewardContent(string content)
	{
		bool flag = !string.IsNullOrEmpty(content);
		m_goRewardContent.Value = flag;
		m_rewardContent.Value = (flag ? content : string.Empty);
	}

	private static string GetRewardContent(CommonRewardsItemData data)
	{
		if (!string.IsNullOrEmpty(data.reward_content))
		{
			return data.reward_content;
		}
		return data.reward_tips ?? string.Empty;
	}
}

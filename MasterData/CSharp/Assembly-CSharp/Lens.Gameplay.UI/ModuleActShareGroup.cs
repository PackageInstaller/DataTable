using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleActShareGroup : UIModule
{
	protected const string ONCLICK_SHARE = "onclick_share";

	protected const string REWARD_LIST = "rewardList";

	protected const string ACTIVE_REWARD_CONTENT = "active_rewardContent";

	protected LButtonBinderWrap<UnityAction> m_onclickShare;

	protected LListBinderModuleWrap<CellActShareRewardPrev> m_rewardList;

	protected GameObjectBinderWrapBool m_activeRewardContent;

	private List<RewardData> m_rewardDatas = new List<RewardData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_onclickShare = new LButtonBinderWrap<UnityAction>("onclick_share", bind);
		m_rewardList = new LListBinderModuleWrap<CellActShareRewardPrev>("rewardList", bind, this);
		m_activeRewardContent = new GameObjectBinderWrapBool("active_rewardContent", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
	}

	public override void Created()
	{
		RegistEvent();
	}

	public override void OnClose()
	{
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_rewardList.SetOnAddAction(OnRewardCellAdd);
	}

	private void UnregistEvent()
	{
	}

	public void InitContent(List<RewardData> rewardDatas, bool hasGetReward)
	{
		m_rewardDatas = rewardDatas;
		m_rewardList.Count = rewardDatas.Count;
		ToggleShowRewardContent(!hasGetReward);
	}

	private void OnRewardCellAdd(GameObject go, int index, bool isAnim, CellActShareRewardPrev cell)
	{
		RewardData content = m_rewardDatas.get_Item(index);
		cell.SetContent(content);
	}

	public void ToggleShowRewardContent(bool toggle)
	{
		m_activeRewardContent.Value = toggle;
	}
}

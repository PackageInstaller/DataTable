using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCommonRewardPanel : UIModule
{
	private const string LIST_REWARD = "list_reward";

	private const string TXT_TITLE = "txt_title";

	private const string TXT_EN = "txt_en";

	private const string BTN_CLOSE_REWARD = "btn_closeReward";

	private const string GO_CLOSE_REWARD = "go_closeReward";

	private LListBinderModuleWrap<CellIconBag> m_listReward;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtEn;

	private LButtonBinderWrap<UnityAction> m_btnCloseReward;

	private GameObjectBinderWrapBool m_goCloseReward;

	private ModuleCommonRewardPanelParams m_params;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listReward = new LListBinderModuleWrap<CellIconBag>("list_reward", bind, this);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtEn = new LTextMeshProUGUIBinderWrap<string>("txt_en", bind);
		m_btnCloseReward = new LButtonBinderWrap<UnityAction>("btn_closeReward", bind);
		m_goCloseReward = new GameObjectBinderWrapBool("go_closeReward", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		BindUIEvents();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void BindUIEvents()
	{
		m_listReward.SetOnAddAction(OnRefreshRewardList);
	}

	public override void SetOptions(UIModuleOptions options)
	{
		if (options != null && options is ModuleCommonRewardPanelParams)
		{
			m_params = options as ModuleCommonRewardPanelParams;
			m_btnCloseReward.Add = CloseModule;
			m_goCloseReward.Value = m_params.useCloseBgBtn;
			m_txtTitle.Value = m_params.title;
			m_txtEn.Value = m_params.title_eng_key;
			m_listReward.Count = m_params.rewardList.Count;
		}
	}

	private void OnRefreshRewardList(GameObject go, int index, bool isAnim, CellIconBag cell)
	{
		if (m_params.rewardList != null && m_params.rewardList.Count > index)
		{
			RewardData rewardData = m_params.rewardList.get_Item(index);
			cell.SetGeneralContent(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
			cell.SetReceiveActive(m_params.rewardState == DataConst.RewardState.HasRewarded);
		}
	}

	private void CloseModule()
	{
		m_params.closeCallback?.Invoke();
	}
}

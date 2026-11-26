using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellExplorationMilestone : UIModule
{
	protected const string TXT_LEVEL = "txt_level";

	protected const string REWARD_LIST = "rewardList";

	protected const string ON_CLICK_RECEIVE = "onClick_receive";

	protected const string RECEIVED = "received";

	protected const string TIPS_ICON = "tips_icon";

	protected const string TIPS_DESC = "tips_desc";

	protected const string M_GO_NEXT_TIP = "m_goNextTip";

	protected const string M_GOTIP = "m_gotip";

	protected const string GO_NEED_REVICE = "go_needRevice";

	protected const string ON_CLICK_GAMEPAD = "onClick_gamepad";

	protected const string GAMEPAD_BTN = "gamepadBtn";

	private const string TXT_NEXT_LEVEL = "txt_nextLevel";

	private const string TXT_EXPLORE_LEVEL = "txt_exploreLevel";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LListBinderModuleWrap<CellBasicItem> m_rewardList;

	protected LButtonBinderWrap<UnityAction> m_onClickReceive;

	protected GameObjectBinderWrapBool m_received;

	protected LImageBinderWrap<string> m_tipsIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_tipsDesc;

	protected GameObjectBinderWrapBool m_mGoNextTip;

	protected GameObjectBinderWrapBool m_mGotip;

	protected GameObjectBinderWrapBool m_goNeedRevice;

	protected LButtonBinderWrap<UnityAction> m_onClickGamepad;

	protected GameObjectBinderWrapBool m_gamepadBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNextLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtExploreLevel;

	protected const string BTN_GAMEPAD = "btn_gamepad";

	protected LButton m_btnGamepad;

	private ExplorationRewardCellData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnGamepad = bind.GetComponent<LButton>("btn_gamepad");
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_rewardList = new LListBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
		m_onClickReceive = new LButtonBinderWrap<UnityAction>("onClick_receive", bind);
		m_received = new GameObjectBinderWrapBool("received", bind);
		m_tipsIcon = new LImageBinderWrap<string>("tips_icon", bind);
		m_tipsDesc = new LTextMeshProUGUIBinderWrap<string>("tips_desc", bind);
		m_mGoNextTip = new GameObjectBinderWrapBool("m_goNextTip", bind);
		m_mGotip = new GameObjectBinderWrapBool("m_gotip", bind);
		m_goNeedRevice = new GameObjectBinderWrapBool("go_needRevice", bind);
		m_onClickGamepad = new LButtonBinderWrap<UnityAction>("onClick_gamepad", bind);
		m_gamepadBtn = new GameObjectBinderWrapBool("gamepadBtn", bind);
		m_txtNextLevel = new LTextMeshProUGUIBinderWrap<string>("txt_nextLevel", bind);
		m_txtExploreLevel = new LTextMeshProUGUIBinderWrap<string>("txt_exploreLevel", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
	}

	public override void Created()
	{
		m_rewardList.SetOnAddAction(OnAddRewardItem);
		m_onClickReceive.Add = OnClickReceive;
		m_onClickGamepad.Add = OnClickGamepad;
		m_btnGamepad.onSelected.AddListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.AddListener(OnDeselectGamepad);
		SetTxtContent();
	}

	public void SetDataContent(ExplorationRewardCellData data, int index, int currentExploreLevel = 0)
	{
		m_data = data;
		if (data == null)
		{
			m_txtLevel.Value = string.Empty;
			m_received.Value = false;
			m_tipsIcon.Value = string.Empty;
			m_tipsDesc.Value = string.Empty;
			m_mGoNextTip.Value = false;
			m_mGotip.Value = false;
			m_goNeedRevice.Value = false;
			m_rewardList.Count = 0;
		}
		else
		{
			m_txtLevel.Value = data.Level.ToString();
			m_received.Value = data.IsReceived;
			m_goNeedRevice.Value = data.CanReceive;
			RefreshReceiveButton(data.CanReceive);
			m_tipsIcon.Value = data.SystemUnlockIcon;
			m_tipsDesc.Value = data.SystemUnlockText;
			bool flag = data.Level == currentExploreLevel + 1;
			m_mGoNextTip.Value = flag;
			m_mGotip.Value = !flag;
			m_rewardList.Count = data.RewardItems.Count;
		}
	}

	private void RefreshReceiveButton(bool canReceive)
	{
		if (m_onClickReceive.bindData.obj is LButton lButton)
		{
			lButton.interactable = canReceive;
		}
	}

	private void OnAddRewardItem(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		if (m_data != null && cell != null && index >= 0 && index < m_data.RewardItems.Count)
		{
			cell.SetDataContent(m_data.RewardItems.get_Item(index), index);
		}
	}

	private void OnClickReceive()
	{
		if (m_data != null && m_data.CanReceive)
		{
			m_data.OnReceive?.Invoke(m_data);
		}
	}

	public override void Destroy()
	{
		m_btnGamepad.onSelected.RemoveListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.RemoveListener(OnDeselectGamepad);
		base.Destroy();
	}

	private void OnClickGamepad()
	{
		ExplorationRewardCellData data = m_data;
		if (data != null && data.CanReceive && InputManager.IsEnableGamePad)
		{
			m_data.OnReceive?.Invoke(m_data);
		}
	}

	private void OnSelectGamepad()
	{
		if (GetSourcePage() is PageExplorationRewards pageExplorationRewards)
		{
			pageExplorationRewards.canSwitchToReward = !m_data.IsReceived;
		}
		if (!m_data.IsReceived)
		{
			navigationBinding.enabled = true;
			inputActionBinding.enabled = true;
		}
	}

	private void OnDeselectGamepad()
	{
		if (!m_data.IsReceived && !UIPageAreaStateMachine.instance.isPushing)
		{
			navigationBinding.enabled = false;
			inputActionBinding.enabled = false;
		}
	}

	private void SetTxtContent()
	{
		m_txtNextLevel.Value = TDWordsTable.Get("ui_explore_reward_text_03");
		m_txtExploreLevel.Value = TDWordsTable.Get("ui_explore_reward_text_02");
	}
}

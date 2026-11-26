using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class cellAbbysRewardsItem : UIModule
{
	private const string CELL_LIST = "cell_list";

	private const string REWARD_CONTENT = "reward_content";

	private const string ON_CLICKBTN = "on_clickBtn";

	private const string BTN_REWARD = "btn_reward";

	private const string TXT_STARCONTENT = "txt_starContent";

	private const string TXT_STARNUM = "txt_starNum";

	private const string GO_RECEICE = "go_receive";

	private const string GO_RECEICED = "go_received";

	private const string GO_INPROGRESS = "go_inProgress";

	private const string GO_FX = "go_fx";

	private const string GO_RECEIVEDBG = "go_receivedBg";

	private const string GO_COMMONBG = "go_commonBg";

	protected const string NAV_BINDING = "nav_binding";

	protected const string BTN_GAMEPAD = "btn_gamepad";

	private LListBinderModuleWrap<cellAbbysRewardItem> m_cellList;

	private LTextMeshProUGUIBinderWrap<string> m_rewardContent;

	private LButtonBinderWrap<UnityAction> m_onClickBtn;

	private LButtonBinderWrap<UnityAction> m_onRewardBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtStarContent;

	private LTextMeshProUGUIBinderWrap<string> m_txtStarNum;

	private GameObjectBinderWrapBool m_goReceive;

	private GameObjectBinderWrapBool m_goReceived;

	private GameObjectBinderWrapBool m_goInProgress;

	private GameObjectBinderWrapBool m_goFx;

	private GameObjectBinderWrapBool m_goReceivedBg;

	private GameObjectBinderWrapBool m_goCommonBg;

	protected UINavigationBinding m_navBinding;

	protected LButton m_btnGamepad;

	private const string ANIM = "anim";

	private Animation m_anim;

	private bool m_isCanReward;

	private int m_allStar;

	private Action<float> m_getRewardAction;

	private List<AbbysLevelRewardItemData> m_rewardList;

	public bool IsCanReward => m_isCanReward;

	public UINavigationBinding navBinding => m_navBinding;

	public override void BindComponent()
	{
		base.BindComponent();
		m_navBinding = bind.GetComponent<UINavigationBinding>("nav_binding");
		m_btnGamepad = bind.GetComponent<LButton>("btn_gamepad");
		m_cellList = new LListBinderModuleWrap<cellAbbysRewardItem>("cell_list", bind, this);
		m_rewardContent = new LTextMeshProUGUIBinderWrap<string>("reward_content", bind);
		m_onClickBtn = new LButtonBinderWrap<UnityAction>("on_clickBtn", bind);
		m_onRewardBtn = new LButtonBinderWrap<UnityAction>("btn_reward", bind);
		m_txtStarContent = new LTextMeshProUGUIBinderWrap<string>("txt_starContent", bind);
		m_txtStarNum = new LTextMeshProUGUIBinderWrap<string>("txt_starNum", bind);
		m_goReceive = new GameObjectBinderWrapBool("go_receive", bind);
		m_goReceived = new GameObjectBinderWrapBool("go_received", bind);
		m_goInProgress = new GameObjectBinderWrapBool("go_inProgress", bind);
		m_goFx = new GameObjectBinderWrapBool("go_fx", bind);
		m_goReceivedBg = new GameObjectBinderWrapBool("go_receivedBg", bind);
		m_goCommonBg = new GameObjectBinderWrapBool("go_commonBg", bind);
		m_anim = bind.GetComponent<Animation>("anim");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellList.Dispose();
	}

	public override void Created()
	{
		m_cellList.SetOnAddAction(OnRefreshCell);
		m_onClickBtn.Add = OnClickBtn;
		m_onRewardBtn.Add = OnClickBtn;
		navBinding.runtimePageName = GetParentPageName();
		m_btnGamepad.onSelected.AddListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.AddListener(OnDeselectGamepad);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_anim.Play("anim_AbbysRewards_show");
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, cellAbbysRewardItem cell)
	{
		cell.Refresh(m_rewardList.get_Item(index));
	}

	public void OnInit(AbbysLevelRewardData data, Action<float> getRewardAction)
	{
		bool isStar = data.isStar;
		string number = data.number;
		m_rewardList = data.rewardList;
		_ = data.reward_icon;
		string reward_tips = data.reward_tips;
		m_isCanReward = data.isCanReward;
		m_allStar = data.allStar;
		m_getRewardAction = getRewardAction;
		m_goReceivedBg.Value = false;
		RefreshNumber(isStar, int.Parse(number));
		RefreshList(m_rewardList);
		RefreshSelect(data.isSelect, data.received);
		RefreshRewardContent(reward_tips);
	}

	private void RefreshNumber(bool isStar, int number)
	{
		if (isStar)
		{
			m_txtStarContent.Value = string.Format(TDWordsTable.GetData("ui_abbys_rewardname").words.value, number.ToString());
			int num = ((m_allStar > number) ? number : m_allStar);
			m_txtStarNum.Value = "（" + num + "/" + number + "）";
		}
	}

	private void RefreshList(List<AbbysLevelRewardItemData> list)
	{
		m_cellList.Count = 0;
		if (list != null && list.Count > 0)
		{
			m_cellList.Count = list.Count;
		}
	}

	private void RefreshSelect(bool isSelect, bool received)
	{
		m_goInProgress.Value = !isSelect && !received;
		m_goReceived.Value = received;
		m_goCommonBg.Value = received;
		m_goFx.Value = !received;
		m_goReceive.Value = (isSelect | received) && !m_goReceived.Value;
	}

	private void RefreshRewardContent(string content)
	{
		if (!string.IsNullOrEmpty(content))
		{
			m_rewardContent.Value = content;
		}
	}

	private void OnClickBtn()
	{
		if (m_isCanReward)
		{
			m_getRewardAction?.Invoke(m_anim.get_Item("anim_AbbysRewards_Receivedshow").clip.length);
		}
	}

	public override void Destroy()
	{
		m_btnGamepad.onSelected.RemoveListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.RemoveListener(OnDeselectGamepad);
		base.Destroy();
	}

	private void OnSelectGamepad()
	{
		if (GetSourcePage() is pageAbbysRewardsTip)
		{
			navBinding.enabled = true;
			inputActionBinding.enabled = true;
		}
	}

	private void OnDeselectGamepad()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			navBinding.enabled = false;
			inputActionBinding.enabled = false;
		}
	}

	public void PlayRewardAnim()
	{
		m_anim.Play("anim_AbbysRewards_Receivedshow");
	}
}

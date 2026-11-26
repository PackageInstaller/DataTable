using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using LitJson;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellRewardsGuideItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected const string IMG_BANNER = "img_banner";

	protected const string TXT_TIME = "txt_time";

	protected const string GO_TIME = "go_time";

	protected const string ON_CLICK_GOTO = "onClick_goto";

	protected const string TXT_LOCK_TIP = "txt_lockTip";

	protected const string GO_LOCK_TIP = "go_lockTip";

	protected const string GO_BTN_GOTO = "go_btn_goto";

	protected const string GO_BTN_LOCK = "go_btn_lock";

	protected const string ON_CLICK_LOCK = "onClick_lock";

	protected const string LIST_REWARD = "list_reward";

	protected const string CELL_REWARD = "cell_reward";

	protected const string GO_BTN_CLOSED = "go_btn_closed";

	protected const string ON_CLICK_CLOSED = "onClick_closed";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LImageBinderWrap<string> m_imgBanner;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected GameObjectBinderWrapBool m_goTime;

	protected LButtonBinderWrap<UnityAction> m_onClickGoto;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockTip;

	protected GameObjectBinderWrapBool m_goLockTip;

	protected GameObjectBinderWrapBool m_goBtnGoto;

	protected GameObjectBinderWrapBool m_goBtnLock;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected LListBinderModuleWrap<CellBasicRewards> m_listReward;

	protected UIBindingBinderWrap<CellBasicRewards> m_cellReward;

	protected GameObjectBinderWrapBool m_goBtnClosed;

	protected LButtonBinderWrap<UnityAction> m_onClickClosed;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected const string DARK_SAFE_HELPER = "dark_safe_helper";

	protected const string RECT_RED_DOT = "rect_redDot";

	protected const string BTN = "btn";

	protected const string BTN_CANVAS_GROUP = "btn_canvasGroup";

	protected UIDarkenSafeHelper m_darkSafeHelper;

	protected RectTransform m_rectRedDot;

	protected LButton m_btn;

	protected CanvasGroup m_btnCanvasGroup;

	private static readonly Regex s_richTextTagRegex = new Regex("<[^<>]+>", RegexOptions.Compiled);

	private RewardsGuideCardData m_data;

	private List<RewardData> m_rewardData = new List<RewardData>();

	private string m_redDotName;

	private int m_interactionTimerId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_darkSafeHelper = bind.GetComponent<UIDarkenSafeHelper>("dark_safe_helper");
		m_rectRedDot = bind.GetComponent<RectTransform>("rect_redDot");
		m_btn = bind.GetComponent<LButton>("btn");
		m_btnCanvasGroup = bind.GetComponent<CanvasGroup>("btn_canvasGroup");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_imgBanner = new LImageBinderWrap<string>("img_banner", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_goTime = new GameObjectBinderWrapBool("go_time", bind);
		m_onClickGoto = new LButtonBinderWrap<UnityAction>("onClick_goto", bind);
		m_txtLockTip = new LTextMeshProUGUIBinderWrap<string>("txt_lockTip", bind);
		m_goLockTip = new GameObjectBinderWrapBool("go_lockTip", bind);
		m_goBtnGoto = new GameObjectBinderWrapBool("go_btn_goto", bind);
		m_goBtnLock = new GameObjectBinderWrapBool("go_btn_lock", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("onClick_lock", bind);
		m_listReward = new LListBinderModuleWrap<CellBasicRewards>("list_reward", bind, this);
		m_cellReward = new UIBindingBinderWrap<CellBasicRewards>("cell_reward", bind, this);
		m_goBtnClosed = new GameObjectBinderWrapBool("go_btn_closed", bind);
		m_onClickClosed = new LButtonBinderWrap<UnityAction>("onClick_closed", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
		m_cellReward.Dispose();
	}

	public override void Created()
	{
		m_listReward.SetOnAddAction(OnRewardCellAdd);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		StopInteractionTimer();
		SetButtonInteractionEnabled(enabled: false);
		m_interactionTimerId = TimerMgr.instance.Once(OnTimer, 0.1f);
		m_onClickGoto.Add = OnClickGoto;
		m_onClickLock.Add = OnClickLock;
		m_onClickClosed.Add = OnClickClosed;
		m_onClickBg.Add = OnClickBg;
	}

	public override void OnClose()
	{
		StopInteractionTimer();
		SetButtonInteractionEnabled(enabled: false);
		UnBindRedDot();
		m_onClickGoto.Remove = OnClickGoto;
		m_onClickLock.Remove = OnClickLock;
		m_onClickClosed.Remove = OnClickClosed;
		m_onClickBg.Remove = OnClickBg;
		base.OnClose();
	}

	private void OnTimer(float t)
	{
		m_interactionTimerId = -1;
		SetButtonInteractionEnabled(enabled: true);
	}

	private void StopInteractionTimer()
	{
		if (m_interactionTimerId >= 0)
		{
			TimerMgr.instance.Stop(m_interactionTimerId);
			m_interactionTimerId = -1;
		}
	}

	private void SetButtonInteractionEnabled(bool enabled)
	{
		if (m_btn != null)
		{
			m_btn.interactable = enabled;
		}
		if (m_btnCanvasGroup != null)
		{
			m_btnCanvasGroup.blocksRaycasts = enabled;
		}
	}

	public void SetData(RewardsGuideCardData data)
	{
		m_data = data;
		RefreshCell();
	}

	private void RefreshCell()
	{
		if (m_data == null)
		{
			return;
		}
		bool flag = m_data.State == ERewardsGuideCardState.Normal;
		bool flag2 = m_data.State == ERewardsGuideCardState.Closed;
		bool flag3 = m_data.State == ERewardsGuideCardState.Locked;
		m_txtName.Value = m_data.Name;
		m_txtDesc.Value = (flag2 ? RemoveRichTextTags(m_data.Desc) : m_data.Desc);
		if (m_data.BannerBg != null && m_data.BannerBg.Length != 0)
		{
			m_imgBanner.Value = m_data.BannerBg[0];
		}
		bool flag4 = m_data.Timelimit > 0;
		m_goTime.Value = flag4;
		if (flag4)
		{
			AzurWorld.CommonTimeManager.TryGetEndTime(m_data.Timelimit, out var endTime);
			m_txtTime.Value = TimeUtility.GetLeftTimeString2(endTime);
		}
		m_goBtnGoto.Value = flag && m_data.JumpId > 0;
		m_goBtnLock.Value = flag3;
		m_goBtnClosed.Value = flag2;
		m_goLockTip.Value = flag3;
		m_txtLockTip.Value = (flag3 ? m_data.LockTip : string.Empty);
		m_rewardData.Clear();
		if (!string.IsNullOrEmpty(m_data.RewardShow))
		{
			m_rewardData = DataUtil.ParseRewardConfig(m_data.RewardShow);
		}
		CellBasicRewards value = m_cellReward.Value;
		if (value != null)
		{
			value.gameObject.ActiveTrans(m_rewardData.Count > 0);
			if (m_rewardData.Count > 0)
			{
				RewardData rewardData = m_rewardData.get_Item(0);
				value.SetRewardData(rewardData.itemType, rewardData.itemId, rewardData.itemNum, ERewardsCellStyle.Big, 0uL);
			}
		}
		m_listReward.Count = Mathf.Max(0, m_rewardData.Count - 1);
		RefreshRedDot();
		if (flag2)
		{
			m_darkSafeHelper.SetGray();
		}
		else
		{
			m_darkSafeHelper.ResetColors();
		}
	}

	private static string RemoveRichTextTags(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		return s_richTextTagRegex.Replace(text, string.Empty);
	}

	private void OnRewardCellAdd(GameObject go, int index, bool isReload, CellBasicRewards cell)
	{
		int num = index + 1;
		if (num >= 0 && num < m_rewardData.Count)
		{
			RewardData rewardData = m_rewardData.get_Item(num);
			cell.SetRewardData(rewardData.itemType, rewardData.itemId, rewardData.itemNum, ERewardsCellStyle.Small, 0uL);
		}
	}

	private void RefreshRedDot()
	{
		UnBindRedDot();
		if (m_rectRedDot == null)
		{
			return;
		}
		m_rectRedDot.gameObject.SetActive(value: false);
		if (m_data != null && m_data.State == ERewardsGuideCardState.Normal)
		{
			if (m_data.ActId > 0)
			{
				m_redDotName = $"GameAct_Events_{m_data.ActId}";
			}
			else if (!string.IsNullOrEmpty(m_data.RedDotName))
			{
				m_redDotName = m_data.RedDotName;
			}
			if (!string.IsNullOrEmpty(m_redDotName))
			{
				AzurWorld.RedDotMgr.BindRedDotRenderer(m_redDotName, m_rectRedDot.gameObject);
				AzurWorld.RedDotMgr.RefreshRedDot(m_redDotName);
			}
		}
	}

	private void UnBindRedDot()
	{
		if (!string.IsNullOrEmpty(m_redDotName))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_redDotName);
			m_redDotName = null;
		}
	}

	private void OnClickGoto()
	{
		if (m_data != null && m_data.State == ERewardsGuideCardState.Normal)
		{
			JsonData jsonData = new JsonData();
			jsonData.set_Item("module_id", (JsonData)m_data.Id);
			jsonData.set_Item("module_order", (JsonData)m_data.Sort);
			jsonData.set_Item("custom_data", (JsonData)"");
			GameUtil.LogEvent("welfare_module_click", jsonData);
			if (m_data.JumpId > 0)
			{
				AzurWorld.JumpMgr.JumpToCs(m_data.JumpId);
			}
		}
	}

	private void OnClickLock()
	{
		if (m_data != null && m_data.State == ERewardsGuideCardState.Locked)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("rewardsguide_activity_locked"));
		}
	}

	private void OnClickClosed()
	{
		if (m_data != null && m_data.State == ERewardsGuideCardState.Closed)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("rewardsguide_activity_closed"));
		}
	}

	private void OnClickBg()
	{
		if (m_data != null)
		{
			switch (m_data.State)
			{
			case ERewardsGuideCardState.Normal:
				OnClickGoto();
				break;
			case ERewardsGuideCardState.Locked:
				OnClickLock();
				break;
			case ERewardsGuideCardState.Closed:
				OnClickClosed();
				break;
			}
		}
	}
}

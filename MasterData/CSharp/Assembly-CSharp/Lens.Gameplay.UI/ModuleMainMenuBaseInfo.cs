using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Modules;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMainMenuBaseInfo : UIModule
{
	protected const string ACTIVE_HELP_CONTENT = "active_help_content";

	protected const string TXT_PLAYER_LEVEL = "txt_player_level";

	protected const string TXT_PLAYER_NAME = "txt_player_name";

	protected const string TXT_HELP_DESC = "txt_help_desc";

	protected const string VALUE_EXP_SLIDER = "value_exp_slider";

	protected const string ONCLICK_HELP_BTN = "onclick_help_btn";

	protected const string TXT_CONNECT = "txt_connect";

	protected const string ONCLICK_PLAYER_CARD_BTN = "onclick_playerCard_btn";

	protected const string ACTIVE_PLAYER_CARD_SHINE = "active_player_card_shine";

	protected const string ONCLICK_HELP_BTN1 = "onclick_help_btn1";

	protected const string ACTIVE_HELP_CONTENT2 = "active_help_content2";

	protected const string TXT_HELP_DESC2 = "txt_help_desc2";

	protected const string ACTIVE_EXP = "active_exp";

	protected GameObjectBinderWrapBool m_activeHelpContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPlayerLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPlayerName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHelpDesc;

	protected LSliderBinderWrapFloat m_valueExpSlider;

	protected LButtonBinderWrap<UnityAction> m_onclickHelpBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtConnect;

	protected LButtonBinderWrap<UnityAction> m_onclickPlayerCardBtn;

	protected GameObjectBinderWrapBool m_activePlayerCardShine;

	protected LButtonBinderWrap<UnityAction> m_onclickHelpBtn1;

	protected GameObjectBinderWrapBool m_activeHelpContent2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHelpDesc2;

	protected GameObjectBinderWrapBool m_activeExp;

	protected const string RECT_PLAYER_CARD = "rect_playerCard";

	protected const string CELL_HEAD_PIC = "cellHeadPic";

	protected const string RECT_PLAYER_CARD_REDDOT = "rect_playerCardReddot";

	protected RectTransform m_rectPlayerCard;

	protected RectTransform m_cellHeadPic;

	protected RectTransform m_rectPlayerCardReddot;

	private ModuleHeadPic m_HeadPic;

	private LReddotCtrl m_playerCardReddotCtrl;

	private readonly Dictionary<int, RectTransform> m_systemToTrans = new Dictionary<int, RectTransform>();

	private readonly Dictionary<int, SystemLocker> m_systemLockers = new Dictionary<int, SystemLocker>();

	private bool m_refreshedInPreOpen;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectPlayerCard = bind.GetComponent<RectTransform>("rect_playerCard");
		m_cellHeadPic = bind.GetComponent<RectTransform>("cellHeadPic");
		m_rectPlayerCardReddot = bind.GetComponent<RectTransform>("rect_playerCardReddot");
		m_activeHelpContent = new GameObjectBinderWrapBool("active_help_content", bind);
		m_txtPlayerLevel = new LTextMeshProUGUIBinderWrap<string>("txt_player_level", bind);
		m_txtPlayerName = new LTextMeshProUGUIBinderWrap<string>("txt_player_name", bind);
		m_txtHelpDesc = new LTextMeshProUGUIBinderWrap<string>("txt_help_desc", bind);
		m_valueExpSlider = new LSliderBinderWrapFloat("value_exp_slider", bind);
		m_onclickHelpBtn = new LButtonBinderWrap<UnityAction>("onclick_help_btn", bind);
		m_txtConnect = new LTextMeshProUGUIBinderWrap<string>("txt_connect", bind);
		m_onclickPlayerCardBtn = new LButtonBinderWrap<UnityAction>("onclick_playerCard_btn", bind);
		m_activePlayerCardShine = new GameObjectBinderWrapBool("active_player_card_shine", bind);
		m_onclickHelpBtn1 = new LButtonBinderWrap<UnityAction>("onclick_help_btn1", bind);
		m_activeHelpContent2 = new GameObjectBinderWrapBool("active_help_content2", bind);
		m_txtHelpDesc2 = new LTextMeshProUGUIBinderWrap<string>("txt_help_desc2", bind);
		m_activeExp = new GameObjectBinderWrapBool("active_exp", bind);
	}

	public override void Created()
	{
		m_systemToTrans.set_Item(19, m_rectPlayerCard);
		m_HeadPic = AddModule<ModuleHeadPic, GameObject>(this, bind.GetComponent<RectTransform>("cellHeadPic")?.gameObject);
		m_onclickHelpBtn.Add = OnHelpBtnClick;
		m_onclickHelpBtn1.Add = OnHelpBtn1Click;
		m_onclickPlayerCardBtn.Add = OnHeadBtnClick;
		m_HeadPic.SetOnClickCallback(OnHeadBtnClick);
		m_activePlayerCardShine.Value = false;
	}

	public override void UnBindComponent()
	{
		m_onclickHelpBtn.Remove = OnHelpBtnClick;
		m_onclickHelpBtn1.Remove = OnHelpBtn1Click;
		m_onclickPlayerCardBtn.Remove = OnHeadBtnClick;
		base.UnBindComponent();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
		LuaShitManager.L_ReddotManager.DoAction("registerReddot", m_rectPlayerCardReddot, "PlayerInfo");
		BindPlayerCardReddotState();
		RefreshButtonVisible(19);
		Refresh();
		m_refreshedInPreOpen = true;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!m_refreshedInPreOpen)
		{
			Refresh();
		}
		m_refreshedInPreOpen = false;
	}

	private void Refresh()
	{
		bool systemIsOpen = AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(3004);
		m_activeExp.Value = systemIsOpen;
		if (systemIsOpen)
		{
			RefreshPlayerDetails();
		}
		else
		{
			RefreshDefaultDetails();
		}
		RefreshConnect();
		GenericItemInfo itemConfig = ItemHelper.GetItemConfig(EItemType.Currency, 22);
		int num = TDGameExtend.intVal(TDGameTable.GetData("CONNECT_POWER"));
		int num2 = ((itemConfig.itemNum <= 0) ? num : itemConfig.itemNum);
		TDWords data = TDWordsTable.GetData("connectpower_tips");
		if (data != null)
		{
			string value = StringTool.Format(data.words.value, num2, num2);
			m_txtHelpDesc.Value = value;
		}
		m_txtHelpDesc2.Value = TDWordsTable.GetData("level_tips").words.value;
	}

	private void RefreshConnect()
	{
		ItemHelper.GetItemConfig(EItemType.Currency, 22);
		m_txtConnect.Value = StringTool.Format(TDWordsTable.GetValue("ui_starlink_board_text_01"), AzurWorld.ItemMgr.GetItemNum(DataConst.ResType.currency, 22));
	}

	public override void OnClose()
	{
		UnbindPlayerCardReddotState();
		base.OnClose();
		foreach (KeyValuePair<int, SystemLocker> systemLocker in m_systemLockers)
		{
			if (systemLocker.Value != null)
			{
				AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(systemLocker.Value);
			}
		}
		m_systemLockers.Clear();
		m_systemToTrans.Clear();
		m_refreshedInPreOpen = false;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
	}

	private void OnHelpBtnClick()
	{
		ShowHelpContent(showSecondContent: false);
	}

	private void OnHelpBtn1Click()
	{
		AzurWorld.JumpMgr.JumpToCs(80101);
	}

	private void ShowHelpContent(bool showSecondContent)
	{
		m_activeHelpContent.Value = !showSecondContent;
		m_activeHelpContent2.Value = showSecondContent;
		if (parent is PageMainMenu pageMainMenu)
		{
			pageMainMenu.ShowFullOverlayBtn("FullOverlayBtnReasonShowHelpContent");
		}
	}

	public void HideHelpContent()
	{
		m_activeHelpContent.Value = false;
		m_activeHelpContent2.Value = false;
	}

	private void BindPlayerCardReddotState()
	{
		UnbindPlayerCardReddotState();
		m_playerCardReddotCtrl = m_rectPlayerCardReddot?.GetComponent<LReddotCtrl>();
		if (m_playerCardReddotCtrl == null)
		{
			m_activePlayerCardShine.Value = false;
			return;
		}
		m_playerCardReddotCtrl.StateChanged += OnPlayerCardReddotStateChanged;
		OnPlayerCardReddotStateChanged(m_playerCardReddotCtrl.State);
	}

	private void UnbindPlayerCardReddotState()
	{
		if (!(m_playerCardReddotCtrl == null))
		{
			m_playerCardReddotCtrl.StateChanged -= OnPlayerCardReddotStateChanged;
			m_playerCardReddotCtrl = null;
		}
	}

	private void OnPlayerCardReddotStateChanged(bool show)
	{
		m_activePlayerCardShine.Value = show;
	}

	private void RefreshPlayerDetails()
	{
		m_HeadPic.ShowSelf();
		m_HeadPic.RegisterBaseInfoChangedCallback(m_HeadPic.ShowSelf);
		m_txtPlayerName.Value = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
		int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		m_txtPlayerLevel.Value = $"Lv.{level}";
		if (LuaShitManager.L_PlayerStore.DoFunc<bool>("checkIsMaxLv"))
		{
			m_valueExpSlider.Value = 1f;
			return;
		}
		TDPlayerLevel data = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(level);
		int num = LuaShitManager.L_PlayerStore.DoFunc<int>("getExp");
		m_valueExpSlider.Value = (float)num / (float)data.exp;
	}

	private void RefreshDefaultDetails()
	{
		m_txtPlayerName.Value = string.Empty;
		m_txtPlayerLevel.Value = string.Empty;
		m_valueExpSlider.Value = 0f;
		m_HeadPic.SetHeadPicByTpl(10110, 10201, hideFrame: false, hideHead: false);
	}

	private void RefreshButtonVisible(int systemId)
	{
		SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(systemId);
		if (systemLocker != null)
		{
			if (m_systemLockers.TryGetValue(systemId, out var value))
			{
				AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(value);
			}
			m_systemLockers.set_Item(systemId, systemLocker);
			RefreshSystem(systemId, isUnlock: false);
			systemLocker.SetCallback(RefreshSystem, null, gameObject);
		}
	}

	private void RefreshSystem(int systemId, bool isUnlock)
	{
		if (m_systemToTrans.TryGetValue(systemId, out var value) && m_systemLockers.TryGetValue(systemId, out var value2) && value2 != null && value != null)
		{
			value2.TryShowOrHide(value, isUnlock);
		}
	}

	private void OnHeadBtnClick()
	{
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", 19);
	}

	private void OnEventPlayerLevelChange(EPlayerEvent id, VarList args = null)
	{
		bool systemIsOpen = AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(3004);
		m_activeExp.Value = systemIsOpen;
		if (systemIsOpen)
		{
			m_txtPlayerName.Value = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
			int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
			m_txtPlayerLevel.Value = $"Lv.{level}";
			if (LuaShitManager.L_PlayerStore.DoFunc<bool>("checkIsMaxLv"))
			{
				m_valueExpSlider.Value = 1f;
				return;
			}
			TDPlayerLevel data = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(level);
			int num = LuaShitManager.L_PlayerStore.DoFunc<int>("getExp");
			m_valueExpSlider.Value = (float)num / (float)data.exp;
		}
	}
}

using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellMainMenuButton : UIModule
{
	protected const string ONC = "onc";

	protected const string DECORATE_TEXT_NORMAL = "decorateText_normal";

	protected const string TXT_EXIT = "txt_exit";

	protected const string DECORATE_TEXT_EXIT = "decorateText_exit";

	protected const string TXT_LOCK = "txt_lock";

	protected const string DECORATE_TEXT_LOCK = "decorateText_lock";

	protected const string IMG_LOCK_ICON = "img_lockIcon";

	protected const string IMG_UNLOCK_ICON = "img_unlockIcon";

	protected const string GO_IMG_BG = "go_imgBg";

	protected const string GO_LOCK = "go_lock";

	protected const string GO_UNLOCK = "go_unlock";

	protected const string GO_NORMAL_TEXT = "go_normalText";

	protected const string GO_EXIT_TEXT = "go_exitText";

	protected const string GO_BUTTON = "go_Button";

	protected const string ON_CLICK_BTN = "onClick_btn";

	protected const string IMG_LOCK_ICON_BG = "img_lockIconBg";

	protected const string IMG_UNLOCK_ICON_BG = "img_unlockIconBg";

	protected const string TXT_NORMAL = "txt_normal";

	protected const string ACTIVE_LIMIT = "active_limit";

	protected const string MODULE_LIMIT = "module_limit";

	protected LButtonBinderWrap<UnityAction> m_onc;

	protected LTextMeshProUGUIBinderWrap<string> m_decorateTextNormal;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExit;

	protected LTextMeshProUGUIBinderWrap<string> m_decorateTextExit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLock;

	protected LTextMeshProUGUIBinderWrap<string> m_decorateTextLock;

	protected LImageBinderWrap<string> m_imgLockIcon;

	protected LImageBinderWrap<string> m_imgUnlockIcon;

	protected GameObjectBinderWrapBool m_goImgBg;

	protected GameObjectBinderWrapBool m_goLock;

	protected GameObjectBinderWrapBool m_goUnlock;

	protected GameObjectBinderWrapBool m_goNormalText;

	protected GameObjectBinderWrapBool m_goExitText;

	protected GameObjectBinderWrapBool m_goButton;

	protected LButtonBinderWrap<UnityAction> m_onClickBtn;

	protected LImageBinderWrap<string> m_imgLockIconBg;

	protected LImageBinderWrap<string> m_imgUnlockIconBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormal;

	protected GameObjectBinderWrapBool m_activeLimit;

	protected UIBindingBinderWrap<moduleLimitTime> m_moduleLimit;

	protected const string RED_DOT = "redDot";

	protected const string R_TRANS = "rTrans";

	protected const string ANIM_ROOT_SORT_ORDER = "AnimRootSortOrder";

	protected RectTransform m_redDot;

	protected RectTransform m_rTrans;

	protected LSortingOrderFromCanvas m_animRootSortOrder;

	public int m_systemId;

	public static Dictionary<int, string> m_systemId2RedDotDic = new Dictionary<int, string>
	{
		{ 17, "Friend" },
		{ 19, "PlayerInfo" },
		{ 3, "Hero" },
		{ 5, "Pet" },
		{ 59, "Announcement" },
		{ 15, "Mail" },
		{ 702, "HomeScience" },
		{ 680, "SpecialShop" },
		{ 172, "PetCatalog" },
		{ 173, "EntrustTaskEnter" },
		{ 31, "Adventure" },
		{ 12, "Achieve" },
		{ 11, "Activity" },
		{ 57, "JourneyTaskMainMenu" },
		{ 65, "BattlePassMainMenu" },
		{ 33, "HandBook" },
		{ 1401, "Rogue" },
		{ 13, "Bag" }
	};

	public static Dictionary<int, string> m_systemId2CppRedDotDic = new Dictionary<int, string>
	{
		{ 60, "PamiMailbox" },
		{ 165, "HomeCenter" }
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_redDot = bind.GetComponent<RectTransform>("redDot");
		m_rTrans = bind.GetComponent<RectTransform>("rTrans");
		m_animRootSortOrder = bind.GetComponent<LSortingOrderFromCanvas>("AnimRootSortOrder");
		m_onc = new LButtonBinderWrap<UnityAction>("onc", bind);
		m_decorateTextNormal = new LTextMeshProUGUIBinderWrap<string>("decorateText_normal", bind);
		m_txtExit = new LTextMeshProUGUIBinderWrap<string>("txt_exit", bind);
		m_decorateTextExit = new LTextMeshProUGUIBinderWrap<string>("decorateText_exit", bind);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txt_lock", bind);
		m_decorateTextLock = new LTextMeshProUGUIBinderWrap<string>("decorateText_lock", bind);
		m_imgLockIcon = new LImageBinderWrap<string>("img_lockIcon", bind);
		m_imgUnlockIcon = new LImageBinderWrap<string>("img_unlockIcon", bind);
		m_goImgBg = new GameObjectBinderWrapBool("go_imgBg", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goUnlock = new GameObjectBinderWrapBool("go_unlock", bind);
		m_goNormalText = new GameObjectBinderWrapBool("go_normalText", bind);
		m_goExitText = new GameObjectBinderWrapBool("go_exitText", bind);
		m_goButton = new GameObjectBinderWrapBool("go_Button", bind);
		m_onClickBtn = new LButtonBinderWrap<UnityAction>("onClick_btn", bind);
		m_imgLockIconBg = new LImageBinderWrap<string>("img_lockIconBg", bind);
		m_imgUnlockIconBg = new LImageBinderWrap<string>("img_unlockIconBg", bind);
		m_txtNormal = new LTextMeshProUGUIBinderWrap<string>("txt_normal", bind);
		m_activeLimit = new GameObjectBinderWrapBool("active_limit", bind);
		m_moduleLimit = new UIBindingBinderWrap<moduleLimitTime>("module_limit", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleLimit.Dispose();
	}

	public override void Created()
	{
		m_onClickBtn.Add = OnBtnClick;
		m_animRootSortOrder.parentCanvas = m_animRootSortOrder.transform.parent.GetComponentInParent<Canvas>();
	}

	public void Refresh(int systemId, bool isOpen, bool showBtn)
	{
		m_systemId = systemId;
		if (m_systemId == -1)
		{
			m_goButton.Value = false;
			if (!AppConfigManager.IsPcPlatformForUI)
			{
				m_rTrans.sizeDelta = new Vector2(0f, 71f);
			}
			else
			{
				m_rTrans.sizeDelta = new Vector2(59.5f, 71f);
			}
			gameObject.GetComponent<LButton>().SetShouldBeManaged(shouldBeNavigated: false);
			return;
		}
		if (m_systemId == 0)
		{
			m_goButton.Value = false;
			if (!AppConfigManager.IsPcPlatformForUI)
			{
				m_rTrans.sizeDelta = new Vector2(77f, 71f);
			}
			else
			{
				m_rTrans.sizeDelta = new Vector2(59.5f, 71f);
			}
			gameObject.GetComponent<LButton>().SetShouldBeManaged(shouldBeNavigated: false);
			return;
		}
		TDMainBottomButtons data = TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetData(systemId);
		bool flag = CheckExitEnable();
		m_imgLockIconBg.Value = data.icon[0];
		m_imgLockIcon.Value = data.icon[0];
		m_imgUnlockIconBg.Value = data.icon[0];
		m_imgUnlockIcon.Value = data.icon[0];
		m_txtNormal.Value = (flag ? data.exitText.value : data.text.value);
		m_txtLock.Value = data.text.value;
		m_goImgBg.Value = false;
		m_goButton.Value = true;
		m_goNormalText.Value = true;
		m_goExitText.Value = false;
		m_goUnlock.Value = isOpen;
		m_goLock.Value = !isOpen;
		InitRedDot();
		if (m_systemId == 13)
		{
			m_activeLimit.Value = AzurWorld.BagMgr.isHasLimitItems();
			if (m_activeLimit.Value)
			{
				moduleLimitTimeOptions moduleLimitTimeOptions2 = ClassManager.Get<moduleLimitTimeOptions>();
				moduleLimitTimeOptions2.bShowLimitTxt = false;
				m_moduleLimit.Value.refreshView(moduleLimitTimeOptions2);
			}
		}
	}

	private bool CheckExitEnable()
	{
		if (m_systemId == 7)
		{
			return LuaShitManager.L_WorldManager.DoFunc<EWorldType>("getCurModule") == EWorldType.Home;
		}
		return false;
	}

	private void OnBtnClick()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(m_systemId))
		{
			switch (m_systemId)
			{
			case 680:
			{
				LuaTable luaTable4 = LuaManager.GetLuaEnv().NewTable();
				luaTable4.Set("shopId", 9999);
				LuaShitManager.SystemBreakManager.DoAction("jumpTo", 680, luaTable4);
				break;
			}
			case 165:
				HomeConst.MarkHomeCenterRedPointRead();
				AzurWorld.RedDotMgr.MarkDirty("HomeCenter");
				UIManager.Open("pageHomeCenterNew");
				break;
			case 7:
				HomeUtil.SwitchInOutHome();
				break;
			case 5:
				UIManager.Open("pagePetBox");
				break;
			case 172:
				UIManager.Open("pagePetCatalogue");
				break;
			case 173:
				UIManager.Open("pageDungeonEntrustEntrance");
				break;
			case 12:
				UIManager.Open("pageAchieveGroup");
				break;
			case 1401:
				UIManager.Open("pageRogueEntry");
				break;
			case 33:
				UIManager.Open("pageIllustratedbookMain");
				break;
			case 4:
			{
				LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
				luaTable2.Set("isSubFormation", value: true);
				luaTable2.Set("dontBack2RootWhenClose", value: true);
				LuaTable luaTable3 = LuaShitManager.SystemConst.Get<LuaTable>("enum");
				LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable3.Get<int>("formation"), luaTable2);
				break;
			}
			case 1504:
				UIManager.Open("pageWishlist");
				break;
			case 702:
				HomeUtil.OpenHomeTechnology();
				break;
			case 1505:
				UIManager.Open("pageHomeLevelInfo");
				break;
			case 2000:
				UIManager.Open("pageMultiTeamHub");
				break;
			case 65:
				UIManager.Open("pageBattlePassMain");
				break;
			case 13:
			{
				LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
				LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("bag"));
				break;
			}
			case 60:
				UIManager.Open<PagePamiMailbox>();
				break;
			case 1007:
				UIManager.Open("pageTutorial");
				break;
			case 14:
				UIManager.Open("pageTask");
				break;
			case 3008:
				Application.OpenURL(TDGameTable.GetData("CLOUD_GAME_URL").stringVal);
				break;
			}
		}
	}

	private void InitRedDot()
	{
		if (m_systemId2RedDotDic.TryGetValue(m_systemId, out var value))
		{
			LuaShitManager.L_ReddotManager.DoAction("registerReddot", m_redDot, value);
		}
		if (m_systemId2CppRedDotDic.TryGetValue(m_systemId, out var value2))
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(value2, m_redDot.gameObject);
		}
	}
}

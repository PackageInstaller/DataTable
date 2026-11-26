using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRogueSkillLearn : UIModule
{
	private const string TXT_DESC = "txt_desc";

	private const string GO_UNLOCK = "go_unlock";

	private const string GO_LOCK = "go_lock";

	private const string IMG_CURRENCY = "img_currency";

	private const string TXT_CURRENCY = "txt_currency";

	private const string BTN_ACTIVITE = "btn_activite";

	private const string GO_CAN_ACTIVE = "go_canActive";

	private const string GO_CANT_ACTIVE = "go_cantActive";

	private const string BTN_CLOSE_COMMON = "btn_close_common";

	private const string TXT_NAME = "txt_name";

	private const string COLOR_CURRENCY = "color_currency";

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private GameObjectBinderWrapBool m_goUnlock;

	private GameObjectBinderWrapBool m_goLock;

	private LImageBinderWrap<string> m_imgCurrency;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurrency;

	private LButtonBinderWrap<UnityAction> m_btnActivite;

	private GameObjectBinderWrapBool m_goCanActive;

	private GameObjectBinderWrapBool m_goCantActive;

	private LButtonBinderWrap<UnityAction> m_btnCloseCommon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrapColor m_colorCurrency;

	private RogueSkill m_skillData;

	private Action m_onCloseCallback;

	private bool PointEnough => AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.GetPointEnoughUnlock(m_skillData.cfg.id);

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_goUnlock = new GameObjectBinderWrapBool("go_unlock", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_imgCurrency = new LImageBinderWrap<string>("img_currency", bind);
		m_txtCurrency = new LTextMeshProUGUIBinderWrap<string>("txt_currency", bind);
		m_btnActivite = new LButtonBinderWrap<UnityAction>("btn_activite", bind);
		m_goCanActive = new GameObjectBinderWrapBool("go_canActive", bind);
		m_goCantActive = new GameObjectBinderWrapBool("go_cantActive", bind);
		m_btnCloseCommon = new LButtonBinderWrap<UnityAction>("btn_close_common", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_colorCurrency = new LTextMeshProUGUIBinderWrapColor("color_currency", bind);
	}

	public override void Created()
	{
		BindUIEvents();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
		UnRegisterEvents();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void BindUIEvents()
	{
		m_btnActivite.Add = OnClickActive;
		m_btnCloseCommon.Add = OnClickClose;
	}

	public void RefreshByData(ModuleRogueSkillLearnParams opts)
	{
		m_skillData = opts.skillData;
		m_onCloseCallback = opts.onCloseCallback;
		RefreshBaseUI();
		RefreshStateShow();
		RefreshCoinShow();
	}

	private void RegisterEvents()
	{
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueSkillRefresh, RefreshShow);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueSkillRefresh, RefreshShow);
	}

	private void RefreshBaseUI()
	{
		TDRogueSkillTree cfg = m_skillData.cfg;
		m_txtName.Value = cfg.name.value;
		m_txtDesc.Value = cfg.description.value;
	}

	private void RefreshShow(ERogueEvent id, VarList args)
	{
		RefreshStateShow();
		RefreshCoinShow();
	}

	private void RefreshStateShow()
	{
		bool hasUnlocked = m_skillData.hasUnlocked;
		m_goLock.Value = !hasUnlocked;
		m_goUnlock.Value = hasUnlocked;
		if (!hasUnlocked)
		{
			bool flag = AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.SkillCanUnlock(m_skillData.cfg.id);
			m_goCanActive.Value = flag;
			m_goCantActive.Value = !flag;
		}
	}

	private void RefreshCoinShow()
	{
		int skillCurrencyId = AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.SkillCurrencyId;
		if (skillCurrencyId != 0)
		{
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(skillCurrencyId);
			if (!(data == default(TDCurrency)))
			{
				m_imgCurrency.Value = data.iconSmall[0];
				m_txtCurrency.Value = m_skillData.cfg.cost.ToString();
				m_colorCurrency.Value = (PointEnough ? Color.white : Color.red);
			}
		}
	}

	private void OnClickActive()
	{
		if (m_skillData.hasUnlocked)
		{
			return;
		}
		if (!PointEnough)
		{
			string value = TDWordsTable.GetValue("ui_rogue_skill_coin_lack");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
		}
		else
		{
			AzurWorld.rogueMgr.netReq.ReqActiveRogueSkill(m_skillData.cfg.id);
		}
	}

	private void OnClickClose()
	{
		if (m_onCloseCallback != null)
		{
			m_onCloseCallback();
		}
		SetActive(isActive: false);
	}
}

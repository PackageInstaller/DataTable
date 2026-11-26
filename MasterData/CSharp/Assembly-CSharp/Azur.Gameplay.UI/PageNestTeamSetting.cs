using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

[CSPage("pageNestTeamSetting")]
public class PageNestTeamSetting : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	private const string TXT_GROUP_NAME1 = "txt_groupName1";

	private const string TXT_GROUP_NAME2 = "txt_groupName2";

	private const string BTN_CONFIRM = "btn_confirm";

	private const string BTN_CANCEL = "btn_cancel";

	private LTextMeshProUGUIBinderWrap<string> m_txtGroupName1;

	private LTextMeshProUGUIBinderWrap<string> m_txtGroupName2;

	private LButtonBinderWrap<UnityAction> m_btnConfirm;

	private LButtonBinderWrap<UnityAction> m_btnCancel;

	private const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	private const string M_MODUEL_ENTRANCE_CONDITION = "m_moduelEntranceCondition";

	private const string M_MODULE_NO_LEVEL_LIMIT = "m_moduleNoLevelLimit";

	private const string M_MODULE_LEVEL_LIMIT1 = "m_moduleLevelLimit1";

	private const string M_MODULE_LEVEL_LIMIT2 = "m_moduleLevelLimit2";

	private UIBinding m_moduleCommonTipMedium;

	private RectTransform m_mModuelEntranceCondition;

	private RectTransform m_mModuleNoLevelLimit;

	private RectTransform m_mModuleLevelLimit1;

	private RectTransform m_mModuleLevelLimit2;

	private ModuleCommonTip moduleCommonTip;

	private ModuleSortFilterOption m_moduelEntranceCondition;

	private ModuleSortFilterOption m_moduleNoLevelLimit;

	private ModuleSortFilterOption m_moduleLevelLimit1;

	private ModuleSortFilterOption m_moduleLevelLimit2;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMedium = bind.GetComponent<UIBinding>("moduleCommonTipMedium");
		m_mModuelEntranceCondition = bind.GetComponent<RectTransform>("m_moduelEntranceCondition");
		m_mModuleNoLevelLimit = bind.GetComponent<RectTransform>("m_moduleNoLevelLimit");
		m_mModuleLevelLimit1 = bind.GetComponent<RectTransform>("m_moduleLevelLimit1");
		m_mModuleLevelLimit2 = bind.GetComponent<RectTransform>("m_moduleLevelLimit2");
		m_txtGroupName1 = new LTextMeshProUGUIBinderWrap<string>("txt_groupName1", bind);
		m_txtGroupName2 = new LTextMeshProUGUIBinderWrap<string>("txt_groupName2", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btn_cancel", bind);
	}

	public override void Created()
	{
		moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<UIBinding>("moduleCommonTipMedium").gameObject);
		m_moduelEntranceCondition = AddModuleMulti<ModuleSortFilterOption, GameObject>(this, bind.GetComponent<RectTransform>("m_moduelEntranceCondition")?.gameObject);
		m_moduleNoLevelLimit = AddModuleMulti<ModuleSortFilterOption, GameObject>(this, bind.GetComponent<RectTransform>("m_moduleNoLevelLimit")?.gameObject);
		m_moduleLevelLimit1 = AddModuleMulti<ModuleSortFilterOption, GameObject>(this, bind.GetComponent<RectTransform>("m_moduleLevelLimit1")?.gameObject);
		m_moduleLevelLimit2 = AddModuleMulti<ModuleSortFilterOption, GameObject>(this, bind.GetComponent<RectTransform>("m_moduleLevelLimit2")?.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("nestcoop_teamup_setting_title_1");
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.hideConfirm = true;
		moduleCommonTip.InitModule(pageCommonTipParams);
		m_btnConfirm.Add = OnClick_Confirm;
		m_btnCancel.Add = OnClick_ResetCondition;
		m_txtGroupName1.Value = TDWordsTable.GetValue("nestcoop_teamup_setting_title_2");
		m_txtGroupName2.Value = TDWordsTable.GetValue("nestcoop_teamup_setting_title_3");
		m_moduelEntranceCondition.InitNestSettingMode(TDWordsTable.GetValue("nestcoop_teamup_setting_text_invite"), null, 0);
		m_moduleNoLevelLimit.InitNestSettingMode(TDWordsTable.GetValue("nestcoop_teamup_setting_text_nolimit"), OnClickCondition, 1);
		m_moduleLevelLimit1.InitNestSettingMode(TDWordsTable.GetValue("nestcoop_teamup_setting_text_1"), OnClickCondition, 1);
		m_moduleLevelLimit2.InitNestSettingMode(TDWordsTable.GetValue("nestcoop_teamup_setting_text_2"), OnClickCondition, 1);
		InitConditions();
		int nestTeamSettingSrc = StoreManager.GetStore<MultiTeamStore>().GetNestTeamSettingSrc();
		RefreshEntranceLimit(nestTeamSettingSrc);
		int nestTeamSettingLevelLimit = StoreManager.GetStore<MultiTeamStore>().GetNestTeamSettingLevelLimit();
		RefreshLevelLimit(nestTeamSettingLevelLimit);
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("list_group"));
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickClose:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickConfirm:
		case EModuleCommonTipEvent.ClickCancel:
			break;
		}
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	private void OnClick_Confirm()
	{
		bool isOn = m_moduelEntranceCondition.GetIsOn();
		bool isOn2 = m_moduleNoLevelLimit.GetIsOn();
		bool isOn3 = m_moduleLevelLimit1.GetIsOn();
		bool isOn4 = m_moduleLevelLimit2.GetIsOn();
		int level = 0;
		if (!isOn2)
		{
			if (isOn3)
			{
				level = TDGameTable.GetData("NESTCOOP_TEAMUP_SETTING_1").intVal;
			}
			else if (isOn4)
			{
				level = TDGameTable.GetData("NESTCOOP_TEAMUP_SETTING_2").intVal;
			}
		}
		int src = (isOn ? 6 : 14);
		AzurWorld.MultiTeamMgr.ReqNestTeamLimitSetting(src, level);
		OnClick_Close();
	}

	private void OnClick_ResetCondition()
	{
		InitConditions();
	}

	private void InitConditions()
	{
		m_moduelEntranceCondition.SetActive(isActive: false);
		m_moduleNoLevelLimit.SetActive(isActive: true);
		m_moduleLevelLimit1.SetActive(isActive: false);
		m_moduleLevelLimit2.SetActive(isActive: false);
	}

	private void OnClickCondition()
	{
		m_moduleNoLevelLimit.SetActive(isActive: false);
		m_moduleLevelLimit1.SetActive(isActive: false);
		m_moduleLevelLimit2.SetActive(isActive: false);
	}

	private void RefreshEntranceLimit(int src)
	{
		switch (src)
		{
		case 0:
		case 14:
			m_moduelEntranceCondition.SetActive(isActive: false);
			break;
		case 6:
			m_moduelEntranceCondition.SetActive(isActive: true);
			break;
		}
	}

	private void RefreshLevelLimit(int level)
	{
		OnClickCondition();
		if (level == 0)
		{
			m_moduleNoLevelLimit.SetActive(isActive: true);
		}
		else if (level == TDGameTable.GetData("NESTCOOP_TEAMUP_SETTING_1").intVal)
		{
			m_moduleLevelLimit1.SetActive(isActive: true);
		}
		else if (level == TDGameTable.GetData("NESTCOOP_TEAMUP_SETTING_2").intVal)
		{
			m_moduleLevelLimit2.SetActive(isActive: true);
		}
	}
}

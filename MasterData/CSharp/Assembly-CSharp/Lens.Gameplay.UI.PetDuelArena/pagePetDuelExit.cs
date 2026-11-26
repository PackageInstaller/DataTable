using System;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.PetDuel;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PetDuelArena;

[CSPage("pagePetDuelExit")]
public class pagePetDuelExit : Page
{
	protected const string TARGET_LIST = "targetList";

	protected const string TXT_CONTENT = "txtContent";

	protected const string SETTING_BTN = "settingBtn";

	protected LListBinderModuleWrap<CellPetDuelTarget> m_targetList;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected LButtonBinderWrap<UnityAction> m_settingBtn;

	protected const string MODULE_COMMON_TIP_SMALL = "moduleCommonTipSmall";

	protected RectTransform m_moduleCommonTipSmall;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private PagePetDuelExitParams m_params;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipSmall = bind.GetComponent<RectTransform>("moduleCommonTipSmall");
		m_targetList = new LListBinderModuleWrap<CellPetDuelTarget>("targetList", bind, this);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txtContent", bind);
		m_settingBtn = new LButtonBinderWrap<UnityAction>("settingBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_targetList.Dispose();
	}

	public override void Created()
	{
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_moduleCommonTipSmall.gameObject);
		m_settingBtn.Add = OnClick_Setting;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ParseOptions();
		InitCommonTipModule();
		RefreshPage();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_params?.pageClosedCallback?.Invoke();
	}

	public void OnEsc()
	{
		m_params?.closeCallbackTemp?.Invoke();
		UIManager.Close(name);
	}

	private void ParseOptions()
	{
		if (options is PagePetDuelExitParams pagePetDuelExitParams)
		{
			m_params = pagePetDuelExitParams;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			if (m_params == null)
			{
				m_params = new PagePetDuelExitParams();
			}
			m_params.txtTitle = luaUIOptions.Get<string>("txtTitle");
			m_params.txtConfirm = luaUIOptions.Get<string>("txtConfirm");
			m_params.txtCancel = luaUIOptions.Get<string>("txtCancel");
			m_params.txtContent = luaUIOptions.Get<string>("txtContent");
			m_params.confirmCallback = luaUIOptions.Get<Action>("confirmCallback");
			m_params.cancelCallback = luaUIOptions.Get<Action>("cancelCallback");
			m_params.closeCallbackTemp = luaUIOptions.Get<Action>("closeCallbackTemp");
			m_params.pageClosedCallback = luaUIOptions.Get<Action>("pageClosedCallback");
			m_params.duelId = luaUIOptions.Get<int>("duelId");
			m_params.leftTime = luaUIOptions.Get<int>("leftTime");
			m_params.isFull = luaUIOptions.Get<bool>("isFull");
		}
	}

	private void RefreshPage()
	{
		if (m_params == null)
		{
			return;
		}
		m_txtContent.Value = TDWordsTable.GetValue("notice_kibo_duel_in_battle_11");
		if (m_params.isFull)
		{
			LBlurBackground component = bind.GetComponent<LBlurBackground>("blur");
			if (component != null)
			{
				component.enabled = true;
			}
		}
	}

	private void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = m_params.txtTitle;
		moduleCommonTipBaseParams.txtConfirm = m_params.txtConfirm;
		moduleCommonTipBaseParams.txtCancel = m_params.txtCancel;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClick_Close, OnClick_Confirm, OnClick_Close, OnClick_Cancel);
	}

	private void OnClick_Setting()
	{
		GameSettingUtil.OpenPageOptionCoexist();
	}

	private void OnClick_Close()
	{
		m_params?.closeCallbackTemp?.Invoke();
		UIManager.Close(name);
	}

	private void OnClick_Cancel()
	{
		m_params?.cancelCallback?.Invoke();
		UIManager.Close(name);
	}

	private void OnClick_Confirm()
	{
		m_params?.confirmCallback?.Invoke();
		UIManager.Close(name);
	}
}

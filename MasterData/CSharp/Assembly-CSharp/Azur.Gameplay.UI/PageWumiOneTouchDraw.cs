using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageWumiOneTouchDraw")]
public class PageWumiOneTouchDraw : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string BTN_RESET = "btn_reset";

	private LButtonBinderWrap<UnityAction> m_btnReset;

	private const string MODULE_WUMI_ONE_TOUCH_DRAW_MAIN = "moduleWumiOneTouchDrawMain";

	private RectTransform m_moduleWumiOneTouchDrawMain;

	public const string PAGE_NAME = "pageWumiOneTouchDraw";

	private ModuleWumiOneTouchDrawMain m_moduleMain;

	private bool m_HasDispatchSucess;

	private PageWumiOneTouchDrawOptions m_Options => options as PageWumiOneTouchDrawOptions;

	public bool inExitConfirm { get; private set; }

	public int playableId => m_Options?.playableId ?? 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleWumiOneTouchDrawMain = bind.GetComponent<RectTransform>("moduleWumiOneTouchDrawMain");
		m_btnReset = new LButtonBinderWrap<UnityAction>("btn_reset", bind);
	}

	public override void Created()
	{
		if (m_Options?.mainOptions == null)
		{
			MJLog.LogError("[乌咪一笔画]PageWumiOneTouchDraw 初始化失败,ui option不合法", ELogModule.Playable);
			return;
		}
		m_moduleMain = AddModule<ModuleWumiOneTouchDrawMain, GameObject, ModuleWumiOneTouchDrawMainOptions>(this, m_moduleWumiOneTouchDrawMain.gameObject, m_Options.mainOptions);
		m_HasDispatchSucess = false;
		inExitConfirm = false;
	}

	public void OnEsc()
	{
		StartExitConfirm();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(StartExitConfirm);
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarMainBtnFunc(StartExitConfirm);
	}

	public override void OnShow()
	{
		m_btnReset.Add = OnResetBtnClick;
		if (m_moduleMain != null)
		{
			ModuleWumiOneTouchDrawMain moduleMain = m_moduleMain;
			moduleMain.onOneTouchSuccess = (Action)Delegate.Remove(moduleMain.onOneTouchSuccess, new Action(OnModuleSuccess));
			ModuleWumiOneTouchDrawMain moduleMain2 = m_moduleMain;
			moduleMain2.onOneTouchSuccess = (Action)Delegate.Combine(moduleMain2.onOneTouchSuccess, new Action(OnModuleSuccess));
		}
	}

	public override void OnHide()
	{
		if (m_moduleMain != null)
		{
			ModuleWumiOneTouchDrawMain moduleMain = m_moduleMain;
			moduleMain.onOneTouchSuccess = (Action)Delegate.Remove(moduleMain.onOneTouchSuccess, new Action(OnModuleSuccess));
		}
	}

	public override void OnClose()
	{
		if (!m_HasDispatchSucess)
		{
			VarList args = VarList.Get() < (m_Options?.playableId ?? 0);
			AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnWumiOneTouchDrawCancel, args);
		}
		m_HasDispatchSucess = false;
		inExitConfirm = false;
		base.OnClose();
	}

	private void OnResetBtnClick()
	{
		m_moduleMain?.ResetWumiOneTouchShow();
	}

	private void OnModuleSuccess()
	{
		if (m_Options != null && m_Options.playableId != 0)
		{
			m_HasDispatchSucess = true;
			VarList args = VarList.Get() < m_Options.playableId;
			AzurWorld.PlayableUnitMgr.Dispatch(EPlayableEvent.OnWumiOneTouchDrawSuccess, args);
		}
	}

	private void StartExitConfirm()
	{
		inExitConfirm = true;
		m_moduleMain.Pause();
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.Get("wumi_one_touch_draw_exit_confirm");
		pageCommonTipParams.txtContent = TDWordsTable.Get("wumi_one_touch_draw_exit_warning");
		pageCommonTipParams.confirmCallback = OnExitConfirm;
		pageCommonTipParams.pageClosedCallback = OnExitConfirmCancel;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnExitConfirm()
	{
		UIManager.Close<PageWumiOneTouchDraw>();
	}

	private void OnExitConfirmCancel()
	{
		inExitConfirm = false;
		m_moduleMain.Resume();
	}
}

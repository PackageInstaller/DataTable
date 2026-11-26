using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.SkipTip;
using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageMiniGameDragonPlate")]
public class PageRotatePlate : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string ON_CLICK_RESET = "onClick_reset";

	protected const string ON_CLICK_LEFT = "onClick_left";

	protected const string ON_CLICK_RIGHT = "onClick_right";

	protected const string ON_CLICK_START = "onClick_start";

	protected const string ON_CLICK_CHANGE_CIRCLE = "onClick_change_circle";

	protected const string IS_ACTIVE_MAIN = "isActive_main";

	protected const string IS_ACTIVE_SHORTCUT_ROTATE_LEFT = "isActive_shortcut_rotateLeft";

	protected const string IS_ACTIVE_SHORTCUT_ROTATE_RIGHT = "isActive_shortcut_rotateRight";

	protected const string IS_ACTIVE_SHORTCUT_CHANGE_CIRCLE = "isActive_shortcut_change_circle";

	protected LButtonBinderWrap<UnityAction> m_onClickReset;

	protected LButtonBinderWrap<UnityAction> m_onClickLeft;

	protected LButtonBinderWrap<UnityAction> m_onClickRight;

	protected LButtonBinderWrap<UnityAction> m_onClickStart;

	protected LButtonBinderWrap<UnityAction> m_onClickChangeCircle;

	protected GameObjectBinderWrapBool m_isActiveMain;

	protected GameObjectBinderWrapBool m_isActiveShortcutRotateLeft;

	protected GameObjectBinderWrapBool m_isActiveShortcutRotateRight;

	protected GameObjectBinderWrapBool m_isActiveShortcutChangeCircle;

	protected const string MODULE_MAIN_PLAYABLE_SKIP_TIP = "moduleMainPlayableSkipTip";

	protected RectTransform m_moduleMainPlayableSkipTip;

	private int m_SkipTipOpThreshold = 10;

	private bool m_IsFlowing;

	private bool m_IsRotating;

	private bool m_IsSuccess;

	private int m_OperationCount;

	private ModuleMainPlayableSkipTip m_SkipTipModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleMainPlayableSkipTip = bind.GetComponent<RectTransform>("moduleMainPlayableSkipTip");
		m_onClickReset = new LButtonBinderWrap<UnityAction>("onClick_reset", bind);
		m_onClickLeft = new LButtonBinderWrap<UnityAction>("onClick_left", bind);
		m_onClickRight = new LButtonBinderWrap<UnityAction>("onClick_right", bind);
		m_onClickStart = new LButtonBinderWrap<UnityAction>("onClick_start", bind);
		m_onClickChangeCircle = new LButtonBinderWrap<UnityAction>("onClick_change_circle", bind);
		m_isActiveMain = new GameObjectBinderWrapBool("isActive_main", bind);
		m_isActiveShortcutRotateLeft = new GameObjectBinderWrapBool("isActive_shortcut_rotateLeft", bind);
		m_isActiveShortcutRotateRight = new GameObjectBinderWrapBool("isActive_shortcut_rotateRight", bind);
		m_isActiveShortcutChangeCircle = new GameObjectBinderWrapBool("isActive_shortcut_change_circle", bind);
	}

	public override void OnPreOpen()
	{
		m_SkipTipOpThreshold = TDGameTable.GetData("WORLDGAME_SANDBOX_ERROR_COUNT").intVal;
		m_isActiveMain.Value = true;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_isActiveShortcutRotateLeft.Value = true;
			m_isActiveShortcutRotateRight.Value = true;
			m_isActiveShortcutChangeCircle.Value = true;
			AddInputListeners();
		}
		else
		{
			m_isActiveShortcutRotateLeft.Value = false;
			m_isActiveShortcutRotateRight.Value = false;
			m_isActiveShortcutChangeCircle.Value = false;
		}
		UIManager.GetPage(name).overrideInputMap = EInputMapType.PlayableRotatePlate;
		RegisterWorldEventCallbacks();
		m_OperationCount = 0;
	}

	public override void Created()
	{
		BindBtnActions();
		InitSkipTipModule();
	}

	public override void OnClose()
	{
		UnregisterWorldEventCallbacks();
		RemoveInputListeners();
		base.OnClose();
	}

	public void OnEsc()
	{
		if (m_isActiveMain.Value)
		{
			QuitGameAndCloseSelf();
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(QuitGameAndCloseSelf);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnFunc(QuitGameAndCloseSelf);
	}

	private void BindBtnActions()
	{
		m_onClickLeft.Add = CallRotateLeft;
		m_onClickReset.Add = CallReset;
		m_onClickRight.Add = CallRotateRight;
		m_onClickStart.Add = CallFlow;
		m_onClickChangeCircle.Add = CallChangeCircle;
	}

	private void CallRotateLeft()
	{
		if (!m_IsFlowing && !m_IsRotating)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateRotate, VarList.Get() < 1);
			IncrementOperationCount();
		}
	}

	private void CallRotateRight()
	{
		if (!m_IsFlowing && !m_IsRotating)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateRotate, VarList.Get() < -1);
			IncrementOperationCount();
		}
	}

	private void CallReset()
	{
		if (!m_IsFlowing && !m_IsRotating)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateReset);
			IncrementOperationCount();
		}
	}

	private void CallFlow()
	{
		if (!m_IsFlowing && !m_IsRotating)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateFlow);
		}
	}

	private void CallChangeCircle()
	{
		if (!m_IsFlowing)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateChangeCircle);
		}
	}

	private void CallQuit()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotatePlateQuit);
	}

	private void QuitGameAndCloseSelf()
	{
		CallQuit();
		UIManager.Close(name);
	}

	private void RegisterWorldEventCallbacks()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateRotateBegin, OnRotateStartHandle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateRotateEnd, OnRotateEndHandle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateFlowBegin, OnFlowStartHandle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnRotatePlateFlowEnd, OnFlowEndHandle);
	}

	private void UnregisterWorldEventCallbacks()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateRotateBegin, OnRotateStartHandle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateRotateEnd, OnRotateEndHandle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateFlowBegin, OnFlowStartHandle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnRotatePlateFlowEnd, OnFlowEndHandle);
	}

	private void OnRotateStartHandle(EWorldEvent id, VarList args)
	{
		m_IsRotating = true;
	}

	private void OnRotateEndHandle(EWorldEvent id, VarList args)
	{
		m_IsRotating = false;
	}

	private void OnFlowStartHandle(EWorldEvent id, VarList args)
	{
		m_IsFlowing = true;
		m_isActiveMain.Value = false;
	}

	private void OnFlowEndHandle(EWorldEvent id, VarList args)
	{
		m_IsFlowing = true;
		if (args == null || args.GetInt(0) == 0)
		{
			m_isActiveMain.Value = true;
			return;
		}
		m_IsSuccess = true;
		UIManager.Close(name);
	}

	private void AddInputListeners()
	{
		InputManager.AddKeyListener(EInputKeyType.ERotatePlateRotateLeft, CallRotateLeftInputKey);
		InputManager.AddKeyListener(EInputKeyType.ERotatePlateRotateRight, CallRotateRightInputKey);
		InputManager.AddKeyListener(EInputKeyType.ERotatePlateChangeCircle, CallChangeCircleInputKey);
	}

	private void RemoveInputListeners()
	{
		InputManager.RemoveKeyListener(EInputKeyType.ERotatePlateRotateLeft, CallRotateLeftInputKey);
		InputManager.RemoveKeyListener(EInputKeyType.ERotatePlateRotateRight, CallRotateRightInputKey);
		InputManager.RemoveKeyListener(EInputKeyType.ERotatePlateChangeCircle, CallChangeCircleInputKey);
	}

	private void CallRotateLeftInputKey(bool isPress)
	{
		if (isPress)
		{
			CallRotateLeft();
		}
	}

	private void CallRotateRightInputKey(bool isPress)
	{
		if (isPress)
		{
			CallRotateRight();
		}
	}

	private void CallChangeCircleInputKey(bool isPress)
	{
		if (isPress)
		{
			CallChangeCircle();
		}
	}

	private void InitSkipTipModule()
	{
		if (!(m_moduleMainPlayableSkipTip == null))
		{
			m_moduleMainPlayableSkipTip.gameObject.SetActive(value: false);
			m_SkipTipModule = AddModule<ModuleMainPlayableSkipTip, GameObject>(this, m_moduleMainPlayableSkipTip.gameObject);
		}
	}

	private void IncrementOperationCount()
	{
		m_OperationCount++;
		if (m_OperationCount >= m_SkipTipOpThreshold)
		{
			ShowSkipTip();
		}
	}

	private void ShowSkipTip()
	{
		if (!m_IsSuccess && m_SkipTipModule != null && !m_moduleMainPlayableSkipTip.gameObject.activeSelf)
		{
			PlayableSkipTipUIOptions playableSkipTipUIOptions = ClassManager.Get<PlayableSkipTipUIOptions>();
			playableSkipTipUIOptions.visible = true;
			playableSkipTipUIOptions.OnConfirm = OnSkipTipConfirm;
			playableSkipTipUIOptions.OnCancel = null;
			playableSkipTipUIOptions.skipTipTextList = new List<string> { "ui_worldgame_sandbox_help_text1", "ui_worldgame_sandbox_help_text2", "ui_worldgame_sandbox_help_text3" };
			playableSkipTipUIOptions.skipTipMainText = "ui_worldgame_sandbox_helpconfirm_desc";
			m_SkipTipModule.SetOptions(playableSkipTipUIOptions);
			m_moduleMainPlayableSkipTip.gameObject.SetActive(value: true);
		}
	}

	private void OnSkipTipConfirm()
	{
		m_IsSuccess = true;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnRotateHelpGameEnd);
	}
}

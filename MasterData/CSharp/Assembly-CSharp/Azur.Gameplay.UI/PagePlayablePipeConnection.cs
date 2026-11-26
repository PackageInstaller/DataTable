using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayablePipePuzzle")]
public class PagePlayablePipeConnection : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string MODULE_PLAYABLE_PIPELINE_MAIN = "modulePlayablePipelineMain";

	private RectTransform m_modulePlayablePipelineMain;

	private const string BOTTOM_CUTS_NORMAL = "Normal";

	private const string BOTTOM_CUTS_BLOCK = "Block";

	private PlayablePipelineMain m_PipelineModule;

	private bool m_IsFocusInputRegistered;

	public override void BindComponent()
	{
		base.BindComponent();
		m_modulePlayablePipelineMain = bind.GetComponent<RectTransform>("modulePlayablePipelineMain");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		UIManager.GetPage(name).overrideInputMap = EInputMapType.MainPlayableInputMap;
	}

	public override void OnShow()
	{
		base.OnShow();
		RegisterFocusInput();
	}

	public override void OnHide()
	{
		UnregisterFocusInput();
		base.OnHide();
	}

	public override void OnClose()
	{
		UnregisterFocusInput();
		if (m_PipelineModule != null)
		{
			m_PipelineModule.FocusRotateStateChanged -= RefreshButtonCuts;
		}
		base.OnClose();
	}

	public override void Created()
	{
		if (canvas != null)
		{
			canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
		}
		m_PipelineModule = AddModule<PlayablePipelineMain, GameObject>(this, m_modulePlayablePipelineMain.gameObject);
		m_PipelineModule.FocusRotateStateChanged += RefreshButtonCuts;
		PlayablePipeConnectionUIOptions playablePipeConnectionUIOptions = options as PlayablePipeConnectionUIOptions;
		m_PipelineModule.playableID = playablePipeConnectionUIOptions.playableIdOverride;
		m_PipelineModule.Init(playablePipeConnectionUIOptions.intParam);
	}

	private void OnClickCancel()
	{
		UIManager.Close("pagePlayablePipePuzzle");
	}

	private void OnClickHelp()
	{
	}

	private void OnClickEdit()
	{
	}

	public void OnEsc()
	{
		OnExitShortCut();
	}

	private void OnExitShortCut()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_title_hint");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("puzzle_jenga_common_exit");
		pageCommonTipParams.confirmCallback = OnClickCancel;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnExitShortCut);
	}

	private void RegisterFocusInput()
	{
		if (!m_IsFocusInputRegistered && AppConfigManager.IsPcPlatformForUI)
		{
			InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateUp, OnFocusUp);
			InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateDown, OnFocusDown);
			InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnFocusLeft);
			InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnFocusRight);
			UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.ESubmit, OnSubmit);
			m_IsFocusInputRegistered = true;
		}
	}

	private void UnregisterFocusInput()
	{
		if (m_IsFocusInputRegistered)
		{
			InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateUp, OnFocusUp);
			InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateDown, OnFocusDown);
			InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnFocusLeft);
			InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnFocusRight);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.ESubmit, OnSubmit);
			m_IsFocusInputRegistered = false;
		}
	}

	private void OnFocusUp(bool isPressed)
	{
		if (isPressed)
		{
			m_PipelineModule?.MoveFocus(-1, 0);
		}
	}

	private void OnFocusDown(bool isPressed)
	{
		if (isPressed)
		{
			m_PipelineModule?.MoveFocus(1, 0);
		}
	}

	private void OnFocusLeft(bool isPressed)
	{
		if (isPressed)
		{
			m_PipelineModule?.MoveFocus(0, -1);
		}
	}

	private void OnFocusRight(bool isPressed)
	{
		if (isPressed)
		{
			m_PipelineModule?.MoveFocus(0, 1);
		}
	}

	private void OnSubmit(bool isPressed)
	{
		m_PipelineModule?.SubmitFocusedCell();
	}

	private void RefreshButtonCuts(bool canRotate)
	{
		inputActionBinding?.SetBottomCutsGroupInitName(canRotate ? "Normal" : "Block", "Default", bDispatchEvent: true);
	}
}

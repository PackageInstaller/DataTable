using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class BtnHUDChatPanelController : BattleBasePanelController
{
	private MonoBtnHUDChatPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	private const string SelfPanelScreenId = "IngameChatPanelController";

	public Button _button;

	protected override void OnOpen()
	{
		base.OnOpen();
		_button?.onClick.AddListener(OnClickBtn);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		Signals.Get<GMEOnOpenAudioPanel>().AddListener(OnOpenAudioPanel);
	}

	protected override void OnClose()
	{
		_button?.onClick.RemoveListener(OnClickBtn);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		Signals.Get<GMEOnOpenAudioPanel>().RemoveListener(OnOpenAudioPanel);
		base.OnClose();
	}

	protected override void OnShow()
	{
		base.OnShow();
		RefreshBtnState();
		Signals.Get<OnOpenChatPanel>().AddListener(RefreshBtnState);
		Signals.Get<OnBtnChatTransChange>().Dispatch(transform as RectTransform);
	}

	protected override void OnHide()
	{
		base.OnHide();
		Signals.Get<OnOpenChatPanel>().RemoveListener(RefreshBtnState);
	}

	public override void OnSettingChange()
	{
		Signals.Get<OnBtnChatTransChange>().Dispatch(transform as RectTransform);
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameChatPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameChatPanelController");
			}
		}
		else
		{
			Show();
		}
	}

	private void RefreshBtnState()
	{
		bool isUIOpen = MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameChatPanelController");
		RefreshBtnState(isUIOpen);
	}

	private void RefreshBtnState(bool isUIOpen)
	{
		UIUtils.SetActive(monoData.goNormal, !isUIOpen);
		UIUtils.SetActive(monoData.goClose, isUIOpen);
	}

	private void OnOpenAudioPanel(string targetScreenId)
	{
		if (!(targetScreenId == "IngameChatPanelController") && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameChatPanelController"))
		{
			RefreshBtnState(isUIOpen: false);
			MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameChatPanelController");
		}
	}

	private void OnClickBtn()
	{
		bool flag = MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameChatPanelController");
		RefreshBtnState(!flag);
		if (flag)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameChatPanelController");
			return;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("IngameChatPanelController", new InGameChatPanelParam(transform as RectTransform));
		Signals.Get<GMEOnOpenAudioPanel>().Dispatch("IngameChatPanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBtnHUDChatPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

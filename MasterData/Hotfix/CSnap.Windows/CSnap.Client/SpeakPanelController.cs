using CSnap.Core;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class SpeakPanelController : LobbyBasePanelController
{
	private MonoSpeakPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	private const string SelfPanelScreenId = "IngameMicModePanelController";

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		Signals.Get<GMEOnSwitchMicMode>().AddListener(OnSwitchMicMode);
		Signals.Get<GMEOnOpenAudioPanel>().AddListener(OnOpenAudioPanel);
		Signals.Get<OnGMEPlayerMicStatusChanged>().AddListener(RefreshIcon);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		Signals.Get<GMEOnSwitchMicMode>().RemoveListener(OnSwitchMicMode);
		Signals.Get<GMEOnOpenAudioPanel>().RemoveListener(OnOpenAudioPanel);
		Signals.Get<OnGMEPlayerMicStatusChanged>().RemoveListener(RefreshIcon);
		base.OnClose();
	}

	protected override void OnShow()
	{
		base.OnShow();
		RefreshBtnState(isUIOpen: false);
		RefreshIcon();
	}

	protected override void OnHide()
	{
		base.OnHide();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameMicModePanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameMicModePanelController");
			}
		}
		else
		{
			Show();
		}
	}

	private void RefreshBtnState(bool isUIOpen)
	{
		UIUtils.SetActive(monoData.goNormal, !isUIOpen);
		UIUtils.SetActive(monoData.goClose, isUIOpen);
	}

	private void OnSwitchMicMode()
	{
		RefreshBtnState(isUIOpen: false);
		RefreshIcon();
	}

	private void OnOpenAudioPanel(string targetScreenId)
	{
		if (!(targetScreenId == "IngameMicModePanelController") && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameMicModePanelController"))
		{
			RefreshBtnState(isUIOpen: false);
			MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameMicModePanelController");
		}
	}

	private void RefreshIcon()
	{
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		int cfgId;
		if (model.currentMicState != ModelGME.AudioState.Off)
		{
			cfgId = ((model.currentMicState == ModelGME.AudioState.Team) ? 2633 : 2634);
		}
		else
		{
			cfgId = 2632;
		}
		UIUtils.SetImageAsync(cfgId, monoData.imgIcon);
	}

	private void OnClickButton()
	{
		bool flag = MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameMicModePanelController");
		RefreshBtnState(!flag);
		if (flag)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameMicModePanelController");
			return;
		}
		ModelGME.InGameOpenChangeAudioModePanel(transform as RectTransform, "IngameMicModePanelController");
		Signals.Get<GMEOnOpenAudioPanel>().Dispatch("IngameMicModePanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSpeakPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnMain.onClick.AddListener(OnClickButton);
	}

	protected override void RemoveListeners()
	{
		monoData.btnMain.onClick.RemoveAllListeners();
	}
}

using CSnap.Core;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class AudioPanelController : LobbyBasePanelController
{
	private MonoAudioPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	private const string SelfPanelScreenId = "IngameSpeakerModePanelController";

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		Signals.Get<GMEOnSwitchSpeakerMode>().AddListener(OnSwitchSpeakerMode);
		Signals.Get<GMEOnOpenAudioPanel>().AddListener(OnOpenAudioPanel);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().AddListener(RefreshIcon);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		Signals.Get<GMEOnSwitchSpeakerMode>().RemoveListener(OnSwitchSpeakerMode);
		Signals.Get<GMEOnOpenAudioPanel>().RemoveListener(OnOpenAudioPanel);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().RemoveListener(RefreshIcon);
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
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameSpeakerModePanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameSpeakerModePanelController");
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

	private void OnSwitchSpeakerMode()
	{
		RefreshIcon();
		RefreshBtnState(isUIOpen: false);
	}

	private void OnOpenAudioPanel(string targetScreenId)
	{
		if (!(targetScreenId == "IngameSpeakerModePanelController") && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameSpeakerModePanelController"))
		{
			RefreshBtnState(isUIOpen: false);
			MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameSpeakerModePanelController");
		}
	}

	private void RefreshIcon()
	{
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		int cfgId;
		if (model.currentSpeakerState != ModelGME.AudioState.Off)
		{
			cfgId = ((model.currentSpeakerState == ModelGME.AudioState.Team) ? 2636 : 2637);
		}
		else
		{
			cfgId = 2635;
		}
		UIUtils.SetImageAsync(cfgId, monoData.imgIcon);
	}

	private void OnClickButton()
	{
		bool flag = MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("IngameSpeakerModePanelController");
		RefreshBtnState(!flag);
		if (flag)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("IngameSpeakerModePanelController");
			return;
		}
		ModelGME.InGameOpenChangeAudioModePanel(transform as RectTransform, "IngameSpeakerModePanelController");
		Signals.Get<GMEOnOpenAudioPanel>().Dispatch("IngameSpeakerModePanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoAudioPanelController>();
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

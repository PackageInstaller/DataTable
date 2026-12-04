using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class OpenGuidePanelController : LobbyBasePanelController
{
	private MonoOpenGuidePanelController monoData;

	public Button _button;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		_button?.onClick.AddListener(OnClickBtnSetting);
		Signals.Get<MatchLoadingCloseSignal>().AddListener(OnLoadingClose);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		_button?.onClick.RemoveListener(OnClickBtnSetting);
		Signals.Get<MatchLoadingCloseSignal>().RemoveListener(OnLoadingClose);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	private void OnLoadingClose()
	{
		PopGuidePanel();
	}

	public void SceneMaskClose(float value, bool close)
	{
		if (close)
		{
			PopGuidePanel();
		}
	}

	private void OnGameReady(bool isReady)
	{
		if (isReady)
		{
			PopGuidePanel();
		}
	}

	private void PopGuidePanel()
	{
		Signals.Get<MatchLoadingCloseSignal>().RemoveListener(OnLoadingClose);
		int modeId = LevelUtils.GetModeId(MonoSingleton<UIViewManager>.Instance.GetWorld());
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeId);
		List<int> list = ((MonoSingleton<GuideManager>.Instance.NoviceOrVeteran == eNoviceOrVeteran.Novice) ? modeSceneConfig.GuideModeParamsNovice : modeSceneConfig.GuideModeParams);
		if (list != null && list.Count == 3)
		{
			(int, int) playerPlayCountByMode = MonoSingleton<GuideManager>.Instance.GetPlayerPlayCountByMode(modeId);
			var (num, _) = playerPlayCountByMode;
			if (playerPlayCountByMode.Item2 != (int)DSConnectionBlackBoard.BattleId && num < list.get_Item(1))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("GuidePanelController", new InfoHintGuide().Init(list.get_Item(0)));
			}
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void OnClickBtnSetting()
	{
		int modeId = LevelUtils.GetModeId(MonoSingleton<UIViewManager>.Instance.GetWorld());
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeId);
		List<int> list = ((MonoSingleton<GuideManager>.Instance.NoviceOrVeteran == eNoviceOrVeteran.Novice) ? modeSceneConfig.GuideModeParamsNovice : modeSceneConfig.GuideModeParams);
		if (list != null && list.Count > 0)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("GuidePanelController", new InfoHintGuide().Init(list.get_Item(0)));
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoOpenGuidePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

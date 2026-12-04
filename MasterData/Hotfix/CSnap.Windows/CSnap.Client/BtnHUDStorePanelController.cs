using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;

namespace CSnap.Client;

public class BtnHUDStorePanelController : LobbyBasePanelController
{
	private MonoBtnHUDStorePanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	protected override void OnInit()
	{
		base.OnInit();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService")?.AddListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, OnMatchPhaseChanged);
	}

	protected override void OnClose()
	{
		base.OnClose();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, OnMatchPhaseChanged);
	}

	public override void OnMonitoredHudStateChange()
	{
		FreshShow();
	}

	private void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		FreshShow();
	}

	private void FreshShow()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!GameConfigManager.GetCurModeConfigData(world).MatchPrepareCanShop && LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchPhasePrepare))
		{
			Hide();
		}
		else if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBtnHUDStorePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BattleKillTipsPanelController : LobbyBasePanelController
{
	private MonoBattleKillTipsPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private UILayoutGroup _layoutTips;

	private WeaponSkinKillFeedbackManager _killFeedbackManager;

	protected override void OnInit()
	{
		_layoutTips = monoData.listTips.GetComponent<UILayoutGroup>();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<InGameKillBroadCastSignal>().AddListener(OnKillBroadcastSignal);
		_killFeedbackManager = GenericPool<WeaponSkinKillFeedbackManager>.Get();
		_killFeedbackManager.OnInit();
		monoData.listTips.IdleAll();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		MonoSingleton<UIViewManager>.Instance.GetWorld();
		Signals.Get<InGameKillBroadCastSignal>().RemoveListener(OnKillBroadcastSignal);
		if (_killFeedbackManager != null)
		{
			_killFeedbackManager.OnRelease();
			GenericPool<WeaponSkinKillFeedbackManager>.Release(_killFeedbackManager);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		float deltaTime = Time.deltaTime;
		UpdateKillTraceData(deltaTime);
	}

	private void OnKillBroadcastSignal(DeathInfoReliableMsg notify)
	{
		_killFeedbackManager.PlayBattleKillTip(notify, monoData.listTips.RectTrans, _layoutTips);
	}

	private void UpdateKillTraceData(float deltaTime)
	{
		_killFeedbackManager.OnUpdate(deltaTime);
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

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleKillTipsPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

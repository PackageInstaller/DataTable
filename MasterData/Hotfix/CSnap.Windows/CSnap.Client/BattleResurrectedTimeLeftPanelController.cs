using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class BattleResurrectedTimeLeftPanelController : APanelController
{
	private MonoBattleResurrectedTimeLeftPanelController monoData;

	private BattleResurrectedTimeLeftItemView itemView;

	private bool isObservering;

	private HudState _hudState = HudState.Observing;

	protected override void OnOpen()
	{
		HudStateMask hudStateMask = MonoSingleton<UIViewManager>.Instance.GetHudStateMask();
		isObservering = hudStateMask.GetAnyHudState(HudState.Observing);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		AddUpdate();
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveUpdate();
	}

	protected override void OnShow()
	{
		base.OnShow();
		if (!isObservering)
		{
			itemView.CheckEntityDeath();
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (!isObservering)
		{
			itemView.CheckEntityDeath();
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			isObservering = true;
			Hide();
		}
		else
		{
			isObservering = false;
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResurrectedTimeLeftPanelController>();
			itemView = monoData.goItem.GetComponent<BattleResurrectedTimeLeftItemView>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

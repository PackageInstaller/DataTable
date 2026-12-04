using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class ChangeGunPanelController : InputBattleBasePanelController
{
	private MonoChangeGunPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.PlayerDead | HudState.GameResultHideUI;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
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
			monoData = GetComponent<MonoChangeGunPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}

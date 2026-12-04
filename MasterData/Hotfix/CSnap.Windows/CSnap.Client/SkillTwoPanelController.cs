using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class SkillTwoPanelController : InputBattleBasePanelController
{
	private HudState _hudState = HudState.ShowMiniMap;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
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
}

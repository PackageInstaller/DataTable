using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待奇波擂台选牌开始")]
[Name("等待奇波擂台选牌开始", 0)]
public class WaitKiBoArenaInitPickStart : WaitTriggerBase
{
	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoArenaInitPickStart, OnInitPickStart);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoArenaInitPickStart, OnInitPickStart);
	}

	private void OnInitPickStart(BaseTriggerParams obj)
	{
		Trigger();
	}
}

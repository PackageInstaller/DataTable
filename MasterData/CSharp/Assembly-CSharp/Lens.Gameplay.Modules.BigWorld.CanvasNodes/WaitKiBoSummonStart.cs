using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待奇波开始召唤")]
[Name("等待奇波开始召唤", 0)]
public class WaitKiBoSummonStart : WaitTriggerBase
{
	[Name("目标ConfigId", 0)]
	public int configId;

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnSummonStart, OnSummonEnd);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnSummonStart, OnSummonEnd);
	}

	private void OnSummonEnd(BaseTriggerParams obj)
	{
		if (obj is IntTriggerParam intTriggerParam && (intTriggerParam.IntParam == configId || configId < 0))
		{
			Trigger();
		}
	}
}

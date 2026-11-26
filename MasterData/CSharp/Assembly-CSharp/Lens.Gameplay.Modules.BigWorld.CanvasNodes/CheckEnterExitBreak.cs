using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonsterBattle/Condition")]
[Description("")]
[Name("检查是否进入退出Break", 0)]
public class CheckEnterExitBreak : ConditionTask
{
	[Name("怪物Id", 0)]
	public BBParameter<int> monsterEntityId;

	[Name("ture进入，false退出", 0)]
	public BBParameter<bool> enterExit;

	private bool result;

	protected override string info => "检查指定怪物EntityId是否进入退出Break";

	protected override string OnInit()
	{
		result = false;
		return base.OnInit();
	}

	private void OnEnterBreak(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams transmitTriggerParams)
		{
			result = transmitTriggerParams.entity?.entity?.data.configId == monsterEntityId.value;
		}
	}

	private void OnExitBreak(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams transmitTriggerParams)
		{
			result = transmitTriggerParams.entity?.entity?.data.configId == monsterEntityId.value;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (enterExit.value)
		{
			SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterWeakState, OnEnterBreak);
		}
		else
		{
			SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitWeakState, OnExitBreak);
		}
	}

	protected override void OnDisable()
	{
		if (enterExit.value)
		{
			SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterWeakState, OnEnterBreak);
		}
		else
		{
			SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitWeakState, OnExitBreak);
		}
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		bool flag = result;
		if (flag)
		{
			result = false;
		}
		return flag;
	}
}

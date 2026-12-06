using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskDescription("触发暗区怪物动画状态机的表演Trigger")]
[TaskCategory("DzGameOnly")]
public class DzMonsterTriggerPerform : DzBTActionBase
{
	public override void OnStart()
	{
		dzUnitBridge?.ExecuteAnimatorEvent("DzTriggerPerform");
	}

	public DzMonsterTriggerPerform()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xC7*/;
	}
}

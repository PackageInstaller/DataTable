using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

public abstract class DzBTConditionBase : Conditional
{
	protected DzUnitBridgeContext dzUnitBridge;

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		dzUnitBridge = GetSharedValue<SharedDzUnitBridgeContext>("DzUnitBridge").Value;
	}

	protected T GetSharedValue<T>(string key) where T : SharedVariable
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}
}

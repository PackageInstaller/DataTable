using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Entity是否处于飞行状态", 0)]
[Category("世界/通用/战斗")]
[Description("Entity是处于飞行状态")]
public class EntityStateIsCheck : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput o;

	private new EntityInput<EntityHandle> entity;

	private FlowOutput becameTrue;

	private FlowOutput becameFalse;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnInput);
		entity = AddEntityInput<EntityHandle>("目标Entity");
		becameTrue = AddFlowOutput("True");
		becameFalse = AddFlowOutput("False");
	}

	private void OnInput(Flow f)
	{
		if (!Check())
		{
			becameFalse.Call(default);
		}
		else
		{
			becameTrue.Call(default);
		}
	}

	public bool Check()
	{
		if (EntityManager.ControllingEntity.entity is MountEntity mountEntity)
		{
			return mountEntity.state.IsFlying();
		}
		return false;
	}
}

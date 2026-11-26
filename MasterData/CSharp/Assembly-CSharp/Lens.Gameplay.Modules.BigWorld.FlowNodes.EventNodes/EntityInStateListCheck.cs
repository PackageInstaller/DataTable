using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("Entity是否处于某一类状态内", 0)]
[Category("世界/通用/entity")]
[Description("Entity是否处于某一类状态内,填入的List列表内如果存在于这个状态内，那就执行True，如果不是这个状态内，那就是False")]
public class EntityInStateListCheck : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput o;

	private new EntityInput<EntityHandle> aliveEntity;

	private FlowOutput becameTrue;

	private FlowOutput becameFalse;

	private FlowOutput becameError;

	private bool _isInState;

	[Name("3C状态检查", 0)]
	public ValueInput<List<EFsmStateType>> fsmState;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnInput);
		aliveEntity = AddEntityInput<EntityHandle>("目标Entity");
		becameTrue = AddFlowOutput("True");
		becameFalse = AddFlowOutput("False");
		becameError = AddFlowOutput("Error");
		fsmState = AddValueInput<List<EFsmStateType>>("Check State List");
		AddValueOutput("value", () => _isInState);
	}

	private void OnInput(Flow f)
	{
		if (aliveEntity == null || aliveEntity.value == null)
		{
			becameError.Call(default);
		}
		else if (!Check())
		{
			_isInState = false;
			becameFalse.Call(default);
		}
		else
		{
			_isInState = true;
			becameTrue.Call(default);
		}
	}

	public bool Check()
	{
		if (aliveEntity.value.entity.state == null)
		{
			return false;
		}
		EFsmStateType currentStateType = aliveEntity.value.entity.state.GetCurrentStateType();
		return fsmState.value.Contains(currentStateType);
	}
}

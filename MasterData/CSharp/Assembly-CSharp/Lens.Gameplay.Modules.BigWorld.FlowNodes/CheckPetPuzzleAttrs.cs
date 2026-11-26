using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("宠物是否拥有解谜属性", 100)]
[Category("WorldNodes/Functions/Entity")]
[Description("宠物是否拥有解谜属性")]
public class CheckPetPuzzleAttrs : FlowNode
{
	private FlowInput _in;

	private FlowOutput becameTrue;

	private FlowOutput becameFalse;

	private ValueInput<List<int>> puzzleAttrs;

	private ValueInput<List<int>> petPuzzleAttrs;

	private bool lastState;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnInput);
		becameTrue = AddFlowOutput("True");
		becameFalse = AddFlowOutput("False");
		petPuzzleAttrs = AddValueInput<List<int>>("宠物解谜属性列表");
		puzzleAttrs = AddValueInput<List<int>>("解谜属性列表");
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
		if (petPuzzleAttrs == null)
		{
			return false;
		}
		if (puzzleAttrs == null)
		{
			return false;
		}
		foreach (int item in petPuzzleAttrs.value)
		{
			if (puzzleAttrs.value.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public void Update()
	{
	}
}

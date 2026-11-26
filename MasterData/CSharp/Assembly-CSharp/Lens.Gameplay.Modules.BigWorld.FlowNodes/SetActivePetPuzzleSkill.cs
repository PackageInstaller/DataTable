using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("激活宠物解谜技能按钮", 0)]
[Category("WorldNodes/Functions")]
[Description("激活宠物解谜技能按钮")]
public class SetActivePetPuzzleSkill : FlowNode
{
	private FlowOutput _finished;

	private FlowOutput _onInterrupt;

	private ValueInput<List<int>> puzzleAttrs;

	private ValueInput<bool> showHUD;

	private FlowOutput _finish;

	private Flow flow;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示", OnInput);
		AddFlowInput("打断", OnInterrupt);
		showHUD = AddValueInput<bool>("是否显示HUD");
		showHUD.SetDefaultAndSerializedValue(v: true);
		puzzleAttrs = AddValueInput<List<int>>("解密属性列表");
		_finished = AddFlowOutput("Completed");
		_onInterrupt = AddFlowOutput("当被打断");
	}

	private void OnInput(Flow f)
	{
		if (GetPuzzleIsComplate())
		{
			OnInterrupt(f);
			return;
		}
		ChangePetPuzzleActiveArgs changePetPuzzleActiveArgs = ClassManager.Get<ChangePetPuzzleActiveArgs>();
		changePetPuzzleActiveArgs.entityId = aliveEntity.data.entityId;
		changePetPuzzleActiveArgs.puzzleAttrs = puzzleAttrs.GetValue();
		changePetPuzzleActiveArgs.show = showHUD.GetValue() && WorldAdapter.CheckCanInteract(11);
		(aliveEntity as WorldEntity).Transmit(ETransmitType.PetPuzzleHUD, changePetPuzzleActiveArgs);
		ClassManager.Free(changePetPuzzleActiveArgs);
		_finished.Call(flow);
		PuzzleManager.SetTriggerPuzzle(aliveEntity.BindHandle);
	}

	private void OnInterrupt(Flow f)
	{
		ChangePetPuzzleActiveArgs changePetPuzzleActiveArgs = ClassManager.Get<ChangePetPuzzleActiveArgs>();
		changePetPuzzleActiveArgs.entityId = aliveEntity.data.entityId;
		changePetPuzzleActiveArgs.puzzleAttrs = puzzleAttrs.GetValue();
		changePetPuzzleActiveArgs.show = false;
		(aliveEntity as WorldItemEntity).Transmit(ETransmitType.PetPuzzleHUD, changePetPuzzleActiveArgs);
		ClassManager.Free(changePetPuzzleActiveArgs);
		PuzzleManager.ClearTriggerPuzzle(aliveEntity.BindHandle);
	}

	private bool GetPuzzleIsComplate()
	{
		return GraphHelper.GetGraphContinerComplate(entity, graphTarget);
	}
}

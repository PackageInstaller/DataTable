using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("解谜状态设置", 0)]
[Category("世界/解谜")]
[Description("解谜状态设置")]
public class PuzzleSetStateNode : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private ValueInput<EWorldObjectStateType> m_StateType;

	private ValueInput<int> m_StepIncrement;

	private ValueInput<bool> m_IsFinishPuzzle;

	private ValueInput<EntityHandle> m_AttackEntity;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_StateType = AddValueInput<EWorldObjectStateType>("设置状态").SetDefaultAndSerializedValue(EWorldObjectStateType.CommonState4);
		m_StepIncrement = AddValueInput<int>("Step自增数").SetDefaultAndSerializedValue(-1);
		m_IsFinishPuzzle = AddValueInput<bool>("是否完成").SetDefaultAndSerializedValue(v: true);
		m_AttackEntity = AddValueInput<EntityHandle>("攻击实体").SetDefaultAndSerializedValue(null);
	}

	private void OnFlowInput(Flow f)
	{
		ICommonStateBinder graphContinerObjectId = GraphHelper.GetGraphContinerObjectId(entity, graphTarget);
		if (graphContinerObjectId == null)
		{
			return;
		}
		bool flag = false;
		int value = m_StepIncrement.value;
		if (value > 0)
		{
			graphContinerObjectId.SetStep(graphContinerObjectId.StateStep + value);
			flag = true;
		}
		else if (graphContinerObjectId.StateStep != (int)m_StateType.value)
		{
			graphContinerObjectId.SetStep((int)m_StateType.value);
			flag = true;
		}
		if (!graphContinerObjectId.StateComplete && m_IsFinishPuzzle.value)
		{
			graphContinerObjectId.SetStateComplete(complete: true);
			if (entity != null && entity.GetEntity<WorldItemEntity>() != null)
			{
				WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
				AzurWorld.PuzzleMgr.DeleteSuccessData(worldItemEntity.data.worldMapId);
			}
			flag = true;
			if (m_AttackEntity.value != null && m_AttackEntity.value.entity is PetEntity petEntity)
			{
				petEntity.DecryptRouletteEnd(isSuccess: true);
			}
		}
		if (flag)
		{
			PuzzleHelper.SyncPuzzleState(graphContinerObjectId, entity.entity.data.entityId);
		}
		m_FlowOutput.Call(f);
	}
}

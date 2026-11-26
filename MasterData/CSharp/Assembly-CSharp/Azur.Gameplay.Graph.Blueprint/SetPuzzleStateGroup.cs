using System.Collections.Generic;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("—————玩法状态同步(多个)—————", 0)]
[Category("世界/玩法")]
[Description("玩法向服务器进行同步, \nComplete 指的是 设置了当前玩法完成，并发送了一个已完成已领奖的状态\n【不要设置超过60的自定义状态数据,不要设置超过玩法最大步数之后的状态】")]
[HasRefreshButton]
public class SetPuzzleStateGroup : WorldFlowNode
{
	private EntityInput<EntityHandle> m_entityInput;

	private FlowOutput m_DefaultOut;

	public List<EWorldObjectStateType> stateTypes = new List<EWorldObjectStateType>();

	protected override void RegisterPorts()
	{
		for (int i = 0; i < stateTypes.Count; i++)
		{
			int index = i;
			AddFlowInput($"State {stateTypes.get_Item(i)}", (Flow f) =>
			{
				OnFlowInput(f, index);
			});
		}
		AddFlowInput("Complete", OnFlowComplete);
		m_entityInput = AddEntityInput<EntityHandle>("目标Entity");
		m_DefaultOut = AddFlowOutput("Default Out");
	}

	private void OnFlowInput(Flow flow, int index)
	{
		int num = (int)stateTypes.get_Item(index);
		int entityId = 0;
		if (m_entityInput.value != null)
		{
			entityId = m_entityInput.value.entity.data.entityId;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			if (playableUnit.stateStep == num)
			{
				m_DefaultOut.Call(flow);
			}
			else
			{
				PlayableUnitHelper.SyncPlayableUnitState(playableUnit, num, entityId, OnStateSyncRsp);
			}
			return;
		}
		ICommonStateBinder graphContinerObjectId = GraphHelper.GetGraphContinerObjectId(entity, graphTarget);
		if (graphContinerObjectId != null)
		{
			if (graphContinerObjectId.StateStep == num)
			{
				m_DefaultOut.Call(flow);
				return;
			}
			graphContinerObjectId.SetStep(num);
			PuzzleHelper.SyncPuzzleState(graphContinerObjectId, entityId, OnStateSyncRsp);
		}
	}

	private void OnFlowComplete(Flow flow)
	{
		int step = (int)((stateTypes.Count > 0) ? stateTypes.get_Item(stateTypes.Count - 1) : EWorldObjectStateType.RewardAndOver);
		int entityId = 0;
		if (m_entityInput.value != null)
		{
			entityId = m_entityInput.value.entity.data.entityId;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			if (playableUnit.stateComplete)
			{
				m_DefaultOut.Call(flow);
			}
			else
			{
				PlayableUnitHelper.SetPlayableUnitComplete(playableUnit, entityId, OnStateSyncRsp);
			}
			return;
		}
		ICommonStateBinder graphContinerObjectId = GraphHelper.GetGraphContinerObjectId(entity, graphTarget);
		if (graphContinerObjectId != null)
		{
			if (graphContinerObjectId.StateComplete)
			{
				m_DefaultOut.Call(flow);
				return;
			}
			graphContinerObjectId.SetStep(step);
			graphContinerObjectId.SetStateComplete(complete: true);
			PuzzleHelper.SyncPuzzleState(graphContinerObjectId, entityId, OnStateSyncRsp);
		}
	}

	private void OnStateSyncRsp(int _code, object _obj)
	{
		m_DefaultOut.Call(Flow.New);
	}
}

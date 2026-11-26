using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 —————子模块状态同步—————", 0)]
[Category("世界/玩法")]
[Description("玩法向服务器进行同步, \nComplete 指的是 设置了当前玩法完成，并发送了一个选择的State状态")]
[HasRefreshButton]
public class SetPlayableObjectState : WorldFlowNode
{
	private ValueInput<int> m_ValueIndex;

	private ValueInput<int> m_valueState;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		AddFlowInput("Complete", OnFlowComplete);
		m_ValueIndex = AddValueInput<int>("Index");
		m_valueState = AddValueInput<int>("State");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_ValueIndex.value);
			if (playableObject2 != null)
			{
				playableObject2.SetStep(m_valueState.value);
				PlayableUnitHelper.SyncPlayableObjectState(playableObject2, OnStateSyncRsp);
			}
		}
	}

	private void OnFlowComplete(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_ValueIndex.value);
			if (playableObject2 != null)
			{
				playableObject2.SetComplete(complete: true);
				PlayableUnitHelper.SyncPlayableObjectState(playableObject2, OnStateSyncRsp);
			}
		}
	}

	private void OnStateSyncRsp(int _code, object _obj)
	{
		m_Out.Call(Flow.New);
	}
}

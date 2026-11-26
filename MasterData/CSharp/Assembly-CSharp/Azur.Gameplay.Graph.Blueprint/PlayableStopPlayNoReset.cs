using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 停止(不重置)", 0)]
[Category("世界/玩法")]
public class PlayableStopPlayNoReset : WorldFlowNode
{
	private FlowOutput m_Out;

	private ValueInput<bool> m_Result;

	private ValueInput<uint> m_ResultData;

	private ValueInput<int> m_EntityId;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_Result = AddValueInput<bool>("玩法成功");
		m_ResultData = AddValueInput<uint>("结算数据(如果有)");
		m_EntityId = AddValueInput<int>("EntityId");
		m_EntityId.SetDefaultAndSerializedValue(0);
	}

	protected override void OnStart()
	{
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStopEvent -= OnRealStop;
		}
	}

	private void OnInput(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStopEvent -= OnRealStop;
			playableUnit.node.OnPlayableStopEvent += OnRealStop;
			if (m_Result.value)
			{
				PlayableUnitHelper.SetPlayableUnitFinish(playableUnit, m_EntityId.value, null, m_ResultData.value);
			}
			else
			{
				AzurWorld.PlayableUnitMgr.TryStopPlayableNoReset(playableUnit);
			}
		}
	}

	private void OnRealStop(PlayableUnit unit)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.OnPlayableStopEvent -= OnRealStop;
		}
		m_Out.Call(Flow.New);
	}
}

using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 子模块结束触发器【已弃用】", 0)]
[Category("世界/玩法")]
[Description("触发子模块结束【已弃用】")]
public class PlayableObjectCompleteTrigger : WorldFlowNode
{
	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private ValueInput<int> m_DataInt;

	private ValueInput<float> m_DataFloat;

	private ValueInput<string> m_DataStr;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_DataInt = AddValueInput<int>("DataInt");
		m_DataFloat = AddValueInput<float>("DataFloat");
		m_DataStr = AddValueInput<string>("DataStr");
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
	}

	private void OnFlowInput(Flow flow)
	{
		if (graphTarget != null)
		{
			PlayableObject target = graphTarget.GetTarget<PlayableObject>();
			if (target == null)
			{
				m_Failure.Call(flow);
				return;
			}
			PlayableObjectData playableObjectData = ClassManager.Get<PlayableObjectData>();
			playableObjectData.dataInt = m_DataInt.GetValue();
			playableObjectData.dataFloat = m_DataFloat.GetValue();
			playableObjectData.dataStr = m_DataStr.GetValue();
			target.SetObjectComplete(playableObjectData);
			ClassManager.Free(playableObjectData);
			m_Success.Call(flow);
		}
	}
}

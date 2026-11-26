using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 通过tag获取PlayableObjectBase", 0)]
[Category("世界/玩法")]
[Description("通过tag获取PlayableObjectBase")]
public class PlayableGetPlayableObjectBaseByTag : WorldFlowNode
{
	[Name("Tag", 0)]
	public BBParameter<string> m_Tag;

	private List<PlayableObjectBase> m_FoundPlayableObjectBases = new List<PlayableObjectBase>();

	private FlowOutput m_Out;

	public override string name => "通用玩法 通过tag获取PlayableObjectBase [" + m_Tag.value + "]";

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		AddValueOutput("Found PlayableObjectBase", () => m_FoundPlayableObjectBases);
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_FoundPlayableObjectBases == null)
		{
			m_FoundPlayableObjectBases = new List<PlayableObjectBase>();
		}
		m_FoundPlayableObjectBases.Clear();
		if (m_Tag == null || string.IsNullOrEmpty(m_Tag.value))
		{
			m_Out.Call(flow);
			return;
		}
		if (!PlayableGraphHelper.TryGetPlayableUnit(graphTarget, out var playableUnit, out var _))
		{
			m_Out.Call(flow);
			return;
		}
		playableUnit.TryGetPlayableObjects(m_Tag.value, ref m_FoundPlayableObjectBases);
		m_Out.Call(flow);
	}

	protected override void OnStop()
	{
		m_FoundPlayableObjectBases?.Clear();
		m_FoundPlayableObjectBases = null;
	}
}

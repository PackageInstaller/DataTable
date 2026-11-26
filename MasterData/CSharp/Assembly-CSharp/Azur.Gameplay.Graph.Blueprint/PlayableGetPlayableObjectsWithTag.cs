using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 通过tag获取玩法子模块", 0)]
[Category("世界/玩法")]
[Description("通过tag获取玩法子模块,如果绑定了bbParameter则直接set")]
public class PlayableGetPlayableObjectsWithTag : WorldFlowNode
{
	private ValueInput<string> m_TagValue;

	private List<PlayableObject> m_FoundObjects;

	private List<int> m_FoundObjectIndexes;

	public BBParameter<List<PlayableObject>> bbPlayableOjbects;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_TagValue = AddValueInput<string>("Tag", "Tag");
		AddValueOutput("Found Objects", () => m_FoundObjects);
		AddValueOutput("Found Object Indexes", () => m_FoundObjectIndexes);
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_TagValue == null || string.IsNullOrEmpty(m_TagValue.value))
		{
			m_Out.Call(flow);
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			m_Out.Call(flow);
			return;
		}
		m_FoundObjects = playableUnit.FindPlayableObjects(m_TagValue.value);
		if (bbPlayableOjbects != null)
		{
			bbPlayableOjbects.value = m_FoundObjects;
		}
		if (m_FoundObjectIndexes == null)
		{
			m_FoundObjectIndexes = new List<int>();
		}
		m_FoundObjectIndexes.Clear();
		foreach (PlayableObject foundObject in m_FoundObjects)
		{
			m_FoundObjectIndexes.Add(foundObject.id);
		}
		m_Out.Call(flow);
	}
}

using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 通过多个tag获取玩法子模块", 0)]
[Category("世界/玩法")]
[Description("通过多个tag获取玩法子模块,如果绑定了bbParameter则直接add")]
public class PlayableGetPlayableObjectsWithTags : WorldFlowNode
{
	private ValueInput<List<string>> m_TagsValue;

	private List<PlayableObject> m_FoundObjects;

	private List<int> m_FoundObjectIndexes;

	public BBParameter<List<PlayableObject>> bbPlayableOjbects;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_TagsValue = AddValueInput<List<string>>("Tags", "Tags");
		AddValueOutput("Found Objects", () => m_FoundObjects);
		AddValueOutput("Found Object Indexes", () => m_FoundObjectIndexes);
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_TagsValue == null || m_TagsValue.value.Count <= 0)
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
		if (bbPlayableOjbects?.value != null)
		{
			bbPlayableOjbects.value.Clear();
		}
		if (m_FoundObjects == null)
		{
			m_FoundObjects = new List<PlayableObject>();
		}
		if (m_FoundObjectIndexes == null)
		{
			m_FoundObjectIndexes = new List<int>();
		}
		m_FoundObjects.Clear();
		m_FoundObjectIndexes.Clear();
		foreach (string item in m_TagsValue.value)
		{
			List<PlayableObject> collection = playableUnit.FindPlayableObjects(item);
			m_FoundObjects.AddRange(collection);
			if (bbPlayableOjbects?.value != null)
			{
				bbPlayableOjbects.value.AddRange(m_FoundObjects);
			}
		}
		foreach (PlayableObject foundObject in m_FoundObjects)
		{
			m_FoundObjectIndexes.Add(foundObject.id);
		}
		m_Out.Call(flow);
	}
}

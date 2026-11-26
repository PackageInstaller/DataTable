using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine.Playables;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取物件身上的TimeLine长度", 100)]
[Category("世界/通用/表现")]
[Description("返回物件的TimeLine长度")]
public class GetEntityTimeLine : WorldFlowNode
{
	private new EntityInput<EntityHandle> entity;

	private ValueInput<string> m_TimeLineObjectName;

	private PlayableDirector m_PlayableDirector;

	private List<PlayableDirector> m_PlayableDirectors = new List<PlayableDirector>();

	protected override void RegisterPorts()
	{
		entity = AddEntityInput<EntityHandle>("目标Entity");
		m_TimeLineObjectName = AddValueInput<string>("Timeline ObjectName");
		AddValueOutput("TimeLenth", GetEntityTimeLineLenth);
	}

	private double GetEntityTimeLineLenth()
	{
		if (entity.value == null || entity.value.entity.transform == null)
		{
			return 0.0;
		}
		if (!GraphHelper.GetTimeLineDirector(entity.value, m_TimeLineObjectName.value, m_PlayableDirectors, ref m_PlayableDirector))
		{
			return 0.0;
		}
		return m_PlayableDirector.duration;
	}
}

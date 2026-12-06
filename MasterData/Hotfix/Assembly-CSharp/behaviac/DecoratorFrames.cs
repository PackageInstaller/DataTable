using System.Collections.Generic;

namespace behaviac;

public class DecoratorFrames : DecoratorNode
{
	private class DecoratorFramesTask : DecoratorTask
	{
		private int m_start;

		private int m_frames;

		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
			DecoratorFramesTask decoratorFramesTask = (DecoratorFramesTask)target;
			decoratorFramesTask.m_start = m_start;
			decoratorFramesTask.m_frames = m_frames;
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
			CSerializationID attrId = new CSerializationID("start");
			node.setAttr(attrId, m_start);
			CSerializationID attrId2 = new CSerializationID("frames");
			node.setAttr(attrId2, m_frames);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override bool onenter(Agent pAgent)
		{
			base.onenter(pAgent);
			m_start = Workspace.Instance.FrameSinceStartup;
			m_frames = GetFrames(pAgent);
			return m_frames >= 0;
		}

		protected override EBTStatus decorate(EBTStatus status)
		{
			if (Workspace.Instance.FrameSinceStartup - m_start + 1 >= m_frames)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}

		private int GetFrames(Agent pAgent)
		{
			return ((DecoratorFrames)GetNode())?.GetFrames(pAgent) ?? 0;
		}
	}

	protected IInstanceMember m_frames;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Frames")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_frames = AgentMeta.ParseProperty(property_t2.value);
				}
				else
				{
					m_frames = AgentMeta.ParseMethod(property_t2.value);
				}
			}
		}
	}

	protected virtual int GetFrames(Agent pAgent)
	{
		if (m_frames != null)
		{
			return ((CInstanceMember<int>)m_frames).GetValue(pAgent);
		}
		return 0;
	}

	protected override BehaviorTask createTask()
	{
		return new DecoratorFramesTask();
	}
}

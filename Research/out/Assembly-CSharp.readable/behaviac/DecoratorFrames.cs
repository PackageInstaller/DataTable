using System.Collections.Generic;

namespace behaviac;

public class DecoratorFrames : DecoratorNode
{
	private class DecoratorFramesTask : DecoratorTask
	{
		private int _0024kE;

		private int _0024KE;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			DecoratorFramesTask decoratorFramesTask = (DecoratorFramesTask)p1;
			decoratorFramesTask._0024kE = _0024kE;
			decoratorFramesTask._0024KE = _0024KE;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("start");
			p1._0024bZc(p2, _0024kE);
			CSerializationID p3 = new CSerializationID("frames");
			p1._0024bZc(p3, _0024KE);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			base._0024TZc(p1);
			_0024kE = Workspace.Instance.FrameSinceStartup;
			_0024KE = _0024qe(p1);
			return _0024KE >= 0;
		}

		protected override EBTStatus _0024wZc(EBTStatus p1)
		{
			if (Workspace.Instance.FrameSinceStartup - _0024kE + 1 >= _0024KE)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}

		private int _0024qe(Agent p1)
		{
			return ((DecoratorFrames)_0024rD())?._0024ZZc(p1) ?? 0;
		}
	}

	protected IInstanceMember m_frames;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "Frames")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_frames = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					m_frames = AgentMeta._0024wB(property_t2.value);
				}
			}
		}
	}

	protected virtual int _0024ZZc(Agent p1)
	{
		if (m_frames != null)
		{
			return ((CInstanceMember<int>)m_frames)._0024Ozc(p1);
		}
		return 0;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new DecoratorFramesTask();
	}
}

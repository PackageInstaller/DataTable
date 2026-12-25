using System.Collections.Generic;

namespace behaviac;

public class WaitFramesState : State
{
	private class WaitFramesStateTask : StateTask
	{
		private int _0024qE;

		private int _0024QE;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			WaitFramesStateTask waitFramesStateTask = (WaitFramesStateTask)p1;
			waitFramesStateTask._0024qE = _0024qE;
			waitFramesStateTask._0024QE = _0024QE;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("start");
			p1._0024bZc(p2, _0024qE);
			CSerializationID p3 = new CSerializationID("frames");
			p1._0024bZc(p3, _0024QE);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			m_nextStateId = -1;
			_0024qE = Workspace.Instance.FrameSinceStartup;
			_0024QE = _0024We(p1);
			return _0024QE >= 0;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			WaitFramesState waitFramesState = (WaitFramesState)m_node;
			if (Workspace.Instance.FrameSinceStartup - _0024qE + 1 >= _0024QE)
			{
				waitFramesState._0024Ue(p1, out m_nextStateId);
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}

		private int _0024We(Agent p1)
		{
			return ((WaitFramesState)_0024rD())?._0024CaC(p1) ?? 0;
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

	protected virtual int _0024CaC(Agent p1)
	{
		if (m_frames != null)
		{
			return ((CInstanceMember<int>)m_frames)._0024Ozc(p1);
		}
		return 0;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new WaitFramesStateTask();
	}
}

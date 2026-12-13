using System.Collections.Generic;

namespace behaviac;

public class WaitFramesState : State
{
	private class WaitFramesStateTask : StateTask
	{
		private int _0024qE;

		private int _0024QE;

		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
			WaitFramesStateTask waitFramesStateTask = (WaitFramesStateTask)_1;
			waitFramesStateTask._0024qE = _0024qE;
			waitFramesStateTask._0024QE = _0024QE;
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
			CSerializationID cSerializationID = new CSerializationID("start");
			_1._0024gYc(cSerializationID, _0024qE);
			CSerializationID cSerializationID2 = new CSerializationID("frames");
			_1._0024gYc(cSerializationID2, _0024QE);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			m_nextStateId = -1;
			_0024qE = Workspace.Instance.FrameSinceStartup;
			_0024QE = _0024We(_1);
			return _0024QE >= 0;
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			WaitFramesState waitFramesState = (WaitFramesState)m_node;
			if (Workspace.Instance.FrameSinceStartup - _0024qE + 1 >= _0024QE)
			{
				waitFramesState._0024Ue(_1, out m_nextStateId);
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}

		private int _0024We(Agent _1)
		{
			return ((WaitFramesState)_0024rD())?._0024Hzc(_1) ?? 0;
		}
	}

	protected IInstanceMember m_frames;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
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

	protected virtual int _0024Hzc(Agent _1)
	{
		if (m_frames != null)
		{
			return ((CInstanceMember<int>)m_frames)._0024Tyc(_1);
		}
		return 0;
	}

	protected override BehaviorTask _0024MYc()
	{
		return new WaitFramesStateTask();
	}
}

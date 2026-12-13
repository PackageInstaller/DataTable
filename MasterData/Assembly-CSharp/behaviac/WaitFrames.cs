using System.Collections.Generic;

namespace behaviac;

public class WaitFrames : BehaviorNode
{
	private class WaitFramesTask : LeafTask
	{
		private int _0024gE;

		private int _0024GE;

		public override void _0024Xuc(BehaviorTask _1)
		{
			base._0024Xuc(_1);
			WaitFramesTask waitFramesTask = (WaitFramesTask)_1;
			waitFramesTask._0024gE = _0024gE;
			waitFramesTask._0024GE = _0024GE;
		}

		public override void _0024yuc(ISerializableNode _1)
		{
			base._0024yuc(_1);
			CSerializationID cSerializationID = new CSerializationID("start");
			_1._0024kuc(cSerializationID, _0024gE);
			CSerializationID cSerializationID2 = new CSerializationID("frames");
			_1._0024kuc(cSerializationID2, _0024GE);
		}

		public override void _0024Yuc(ISerializableNode _1)
		{
			base._0024Yuc(_1);
		}

		protected override bool _0024CUc(Agent _1)
		{
			_0024gE = Workspace.Instance.FrameSinceStartup;
			_0024GE = _0024Ie(_1);
			return _0024GE >= 0;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			if (Workspace.Instance.FrameSinceStartup - _0024gE + 1 >= _0024GE)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}

		private int _0024Ie(Agent _1)
		{
			return ((WaitFrames)_0024rD())?._0024hUc(_1) ?? 0;
		}
	}

	private IInstanceMember _0024FE;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Frames")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					_0024FE = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					_0024FE = AgentMeta._0024wB(property_t2.value);
				}
			}
		}
	}

	protected virtual int _0024hUc(Agent _1)
	{
		if (_0024FE != null)
		{
			return ((CInstanceMember<int>)_0024FE)._0024XTc(_1);
		}
		return 0;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new WaitFramesTask();
	}
}

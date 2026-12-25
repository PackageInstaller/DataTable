using System.Collections.Generic;

namespace behaviac;

public class WaitFrames : BehaviorNode
{
	private class WaitFramesTask : LeafTask
	{
		private int _0024gE;

		private int _0024GE;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			WaitFramesTask waitFramesTask = (WaitFramesTask)p1;
			waitFramesTask._0024gE = _0024gE;
			waitFramesTask._0024GE = _0024GE;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("start");
			p1._0024bZc(p2, _0024gE);
			CSerializationID p3 = new CSerializationID("frames");
			p1._0024bZc(p3, _0024GE);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			_0024gE = Workspace.Instance.FrameSinceStartup;
			_0024GE = _0024Ie(p1);
			return _0024GE >= 0;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			if (Workspace.Instance.FrameSinceStartup - _0024gE + 1 >= _0024GE)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}

		private int _0024Ie(Agent p1)
		{
			return ((WaitFrames)_0024rD())?._0024yZc(p1) ?? 0;
		}
	}

	private IInstanceMember _0024FE;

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
					_0024FE = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					_0024FE = AgentMeta._0024wB(property_t2.value);
				}
			}
		}
	}

	protected virtual int _0024yZc(Agent p1)
	{
		if (_0024FE != null)
		{
			return ((CInstanceMember<int>)_0024FE)._0024Ozc(p1);
		}
		return 0;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new WaitFramesTask();
	}
}

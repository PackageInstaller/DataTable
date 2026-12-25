using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using behaviac;

namespace _0024a
{
	internal class _0024e : Sequence.SequenceTask
	{
		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
		}

		public override void _0024NZc(BehaviorNode p1)
		{
			if (((Task)p1).IsHTN)
			{
				m_bIgnoreChildren = true;
			}
			base._0024NZc(p1);
		}

		protected override void _0024VZc(BehaviorTask p1)
		{
			base._0024VZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			m_activeChildIndex = -1;
			return base._0024TZc(p1);
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			EBTStatus result = p2;
			if (p2 == EBTStatus.BT_RUNNING && !((Task)_0024rD()).IsHTN)
			{
				result = m_children.get_Item(0)._0024KD(p1);
			}
			return result;
		}
	}
}
namespace _0024A
{
	internal interface _0024E : IPeakArenaDataContainerBase
	{
		void _0024vFD(PeakArenaBattleReportInfo p1);
	}
}

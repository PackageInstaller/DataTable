using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using behaviac;

namespace _0024a
{
	internal class _0024e : Sequence.SequenceTask
	{
		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
		}

		public override void _0024SYc(BehaviorNode _1)
		{
			if (((Task)_1).IsHTN)
			{
				m_bIgnoreChildren = true;
			}
			base._0024SYc(_1);
		}

		protected override void _0024Azc(BehaviorTask _1)
		{
			base._0024Azc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			m_activeChildIndex = -1;
			return base._0024YYc(_1);
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
			base._0024zYc(_1, _1);
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			EBTStatus result = _1;
			if (_1 == EBTStatus.BT_RUNNING && !((Task)_0024rD()).IsHTN)
			{
				result = m_children.get_Item(0)._0024KD(_1);
			}
			return result;
		}
	}
}
namespace _0024A
{
	internal interface _0024E : IPeakArenaDataContainerBase
	{
		void _0024tED(PeakArenaBattleReportInfo _1);
	}
}

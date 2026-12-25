namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class DependEventDecorate : EventDecorateBase
{
	public DependEventDecorate(IPointEvent p1)
		: base(p1)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		IPointEvent pointEvent = _0024foE()._0024aoE()._0024Xre(m_logicData.DependEvent);
		if (pointEvent == null)
		{
			return true;
		}
		if (!(pointEvent is EventDecorateBase eventDecorateBase))
		{
			return true;
		}
		TimesLimitEventDecorate timesLimitEventDecorate = eventDecorateBase._0024FoE<TimesLimitEventDecorate>();
		if (timesLimitEventDecorate != null && timesLimitEventDecorate._0024nxc())
		{
			p1 = 3120;
			return false;
		}
		OptionEventDecorate optionEventDecorate = eventDecorateBase._0024FoE<OptionEventDecorate>();
		if (optionEventDecorate != null && optionEventDecorate._0024jxc())
		{
			return false;
		}
		return true;
	}
}

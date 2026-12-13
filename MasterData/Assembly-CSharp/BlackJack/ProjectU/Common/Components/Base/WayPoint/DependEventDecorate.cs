namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class DependEventDecorate : EventDecorateBase
{
	public DependEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024jME(out int _1, int _1 = 0)
	{
		if (!base._0024jME(out _1, _1))
		{
			return false;
		}
		IPointEvent pointEvent = _0024NME()._0024IME()._0024Iqe(m_logicData.DependEvent);
		if (pointEvent == null)
		{
			return true;
		}
		if (!(pointEvent is EventDecorateBase eventDecorateBase))
		{
			return true;
		}
		TimesLimitEventDecorate timesLimitEventDecorate = eventDecorateBase._0024oME<TimesLimitEventDecorate>();
		if (timesLimitEventDecorate != null && timesLimitEventDecorate._0024swc())
		{
			_1 = 3120;
			return false;
		}
		OptionEventDecorate optionEventDecorate = eventDecorateBase._0024oME<OptionEventDecorate>();
		if (optionEventDecorate != null && optionEventDecorate._0024owc())
		{
			return false;
		}
		return true;
	}
}

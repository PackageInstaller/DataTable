namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class DependEventDecorate : EventDecorateBase
{
	public DependEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024SfE(out int _1, int _1 = 0)
	{
		if (!base._0024SfE(out _1, _1))
		{
			return false;
		}
		IPointEvent pointEvent = _0024xfE()._0024sfE()._0024OJe(m_logicData.DependEvent);
		if (pointEvent == null)
		{
			return true;
		}
		if (!(pointEvent is EventDecorateBase eventDecorateBase))
		{
			return true;
		}
		TimesLimitEventDecorate timesLimitEventDecorate = eventDecorateBase._0024XfE<TimesLimitEventDecorate>();
		if (timesLimitEventDecorate != null && timesLimitEventDecorate._0024wRc())
		{
			_1 = 3120;
			return false;
		}
		OptionEventDecorate optionEventDecorate = eventDecorateBase._0024XfE<OptionEventDecorate>();
		if (optionEventDecorate != null && optionEventDecorate._0024sRc())
		{
			return false;
		}
		return true;
	}
}

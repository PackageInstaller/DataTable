namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class ForborneEventDecorate : EventDecorateBase
{
	public ForborneEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024jME(out int _1, int _1 = 0)
	{
		if (!base._0024jME(out _1, _1))
		{
			return false;
		}
		IPointEvent pointEvent = _0024NME()._0024IME()._0024Iqe(m_logicData.ForborneEvent);
		if (pointEvent == null)
		{
			return true;
		}
		return !pointEvent._0024jME(out _1, _1);
	}
}

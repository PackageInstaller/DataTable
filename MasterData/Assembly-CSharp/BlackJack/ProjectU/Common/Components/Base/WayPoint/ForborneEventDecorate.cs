namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class ForborneEventDecorate : EventDecorateBase
{
	public ForborneEventDecorate(IPointEvent p1)
		: base(p1)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		IPointEvent pointEvent = _0024foE()._0024aoE()._0024Xre(m_logicData.ForborneEvent);
		if (pointEvent == null)
		{
			return true;
		}
		return !pointEvent._0024AoE(out p1, p2);
	}
}

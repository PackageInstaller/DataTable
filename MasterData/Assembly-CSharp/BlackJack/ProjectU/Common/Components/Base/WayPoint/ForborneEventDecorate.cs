namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class ForborneEventDecorate : EventDecorateBase
{
	public ForborneEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024SfE(out int _1, int _1 = 0)
	{
		if (!base._0024SfE(out _1, _1))
		{
			return false;
		}
		IPointEvent pointEvent = _0024xfE()._0024sfE()._0024OJe(m_logicData.ForborneEvent);
		if (pointEvent == null)
		{
			return true;
		}
		return !pointEvent._0024SfE(out _1, _1);
	}
}

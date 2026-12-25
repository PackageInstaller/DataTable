namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class NormalPointEvent : PointEventBase
{
	public NormalPointEvent(int p1, IEventDataContainer p2, IEventOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024boE()
	{
		if (_0024BoE(0))
		{
			return false;
		}
		int p;
		return _0024AoE(out p);
	}

	public override bool _0024BoE(byte p1 = 0)
	{
		return m_dc._0024fmE(m_config.ID, p1);
	}
}

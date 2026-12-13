namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class NormalPointEvent : PointEventBase
{
	public NormalPointEvent(int _1, IEventDataContainer _1, IEventOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024JME()
	{
		if (_0024kME(0))
		{
			return false;
		}
		int ;
		return _0024jME(out );
	}

	public override bool _0024kME(byte _1 = 0)
	{
		return m_dc._0024NKE(m_config.ID, _1);
	}
}

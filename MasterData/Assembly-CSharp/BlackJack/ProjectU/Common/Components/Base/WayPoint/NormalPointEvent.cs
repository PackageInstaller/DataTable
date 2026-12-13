namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class NormalPointEvent : PointEventBase
{
	public NormalPointEvent(int _1, IEventDataContainer _1, IEventOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024tfE()
	{
		if (_0024TfE(0))
		{
			return false;
		}
		int ;
		return _0024SfE(out );
	}

	public override bool _0024TfE(byte _1 = 0)
	{
		return m_dc._0024xdE(m_config.ID, _1);
	}
}

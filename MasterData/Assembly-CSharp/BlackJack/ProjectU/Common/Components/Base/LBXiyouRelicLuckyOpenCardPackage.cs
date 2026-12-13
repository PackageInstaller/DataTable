namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicLuckyOpenCardPackage : LBXiyouRelic, IEventListener<XiyouEvent>
{
	private int _0024a
	{
		get
		{
			return m_info._0024pnb(0);
		}
		set
		{
			m_info._0024Pnb(0, value);
		}
	}

	public LBXiyouRelicLuckyOpenCardPackage(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
		_0024a = 0;
	}

	public bool _0024Snc()
	{
		return _0024a == _0024tnc();
	}

	public void _0024jdd(XiyouEvent _1)
	{
		if (_1 is XiyouEventOpenCardPackage)
		{
			if (++_0024a > _0024tnc())
			{
				_0024a = 0;
			}
			_0024qnc();
		}
	}

	private int _0024tnc()
	{
		return _0024Qnc().P1;
	}
}

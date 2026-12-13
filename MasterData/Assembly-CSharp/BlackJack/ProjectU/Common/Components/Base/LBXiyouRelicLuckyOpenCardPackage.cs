namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicLuckyOpenCardPackage : LBXiyouRelic, IEventListener<XiyouEvent>
{
	private int _0024a
	{
		get
		{
			return m_info._0024Snb(0);
		}
		set
		{
			m_info._0024tnb(0, value);
		}
	}

	public LBXiyouRelicLuckyOpenCardPackage(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
		_0024a = 0;
	}

	public bool _0024Krc()
	{
		return _0024a == _0024lrc();
	}

	public void _0024lHd(XiyouEvent _1)
	{
		if (_1 is XiyouEventOpenCardPackage)
		{
			if (++_0024a > _0024lrc())
			{
				_0024a = 0;
			}
			_0024irc();
		}
	}

	private int _0024lrc()
	{
		return _0024Irc().P1;
	}
}

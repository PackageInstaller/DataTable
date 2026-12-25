namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicLuckyOpenCardPackage : LBXiyouRelic, IEventListener<XiyouEvent>
{
	private int _0024a
	{
		get
		{
			return m_info._0024YNb(0);
		}
		set
		{
			m_info._0024zNb(0, value);
		}
	}

	public LBXiyouRelicLuckyOpenCardPackage(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
		_0024a = 0;
	}

	public bool _0024Esc()
	{
		return _0024a == _0024fsc();
	}

	public void _0024nId(XiyouEvent p1)
	{
		if (p1 is XiyouEventOpenCardPackage)
		{
			if (++_0024a > _0024fsc())
			{
				_0024a = 0;
			}
			_0024csc();
		}
	}

	private int _0024fsc()
	{
		return _0024Csc().P1;
	}
}

using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBFreeTenSelectOperationalActivity : LBOperationalActivityBase, ILBFreeTenSelectOperationalActivity, ILBOperationalActivityBase
{
	private FreeTenSelectOperationalActivityInfo _0024YNb;

	[CompilerGenerated]
	private ConfigDataFreeTenSelectTimesInfo _0024zNb;

	public ConfigDataFreeTenSelectTimesInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024zNb;
		}
		[CompilerGenerated]
		private set
		{
			_0024zNb = value;
		}
	}

	public LBFreeTenSelectOperationalActivity(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024YNb = p1 as FreeTenSelectOperationalActivityInfo;
		int p3 = _0024Fke().OperationalActivityParms.get_Item(0).P1;
		Config = ConfigDataLoader.Instance.GetConfigDataFreeTenSelectTimesInfo(p3);
	}

	public bool _0024xJe(int p1, bool p2, DateTime p3, out int p4)
	{
		if (!Config.CardPoolId.Contains(p1))
		{
			p4 = 6952;
			return false;
		}
		if (!p3.InRange(_0024Gke(), _0024hke()))
		{
			p4 = 6950;
			return false;
		}
		if (_0024eec(p3))
		{
			p4 = 6953;
			return false;
		}
		if (p2)
		{
			if (Config.SingleSelectTimes > 0)
			{
				if (_0024YNb.SelectedTimes >= Config.SingleSelectTimes)
				{
					p4 = 6951;
					return false;
				}
				p4 = 0;
				return true;
			}
		}
		else if (Config.TenSelectTimes > 0)
		{
			if (_0024YNb.SelectedTimes >= Config.TenSelectTimes)
			{
				p4 = 6951;
				return false;
			}
			p4 = 0;
			return true;
		}
		p4 = 6951;
		return false;
	}

	private bool _0024eec(DateTime p1)
	{
		if (_0024YNb.LastSelectDateTime == DateTime.MinValue)
		{
			return false;
		}
		return UnnaturalTimeCalculator._0024bNb(p1) == UnnaturalTimeCalculator._0024bNb(_0024YNb.LastSelectDateTime);
	}

	public DateTime _0024XJe(int p1, DateTime p2)
	{
		if (!_0024xJe(p1, p2: true, p2, out var p3) && !_0024xJe(p1, p2: false, p2, out p3))
		{
			return DateTime.MinValue;
		}
		if (_0024YNb.LastSelectDateTime == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024bNb(p2.Date);
		}
		return UnnaturalTimeCalculator._0024bNb(p2);
	}
}

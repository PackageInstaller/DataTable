using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBFreeTenSelectOperationalActivity : LBOperationalActivityBase, ILBFreeTenSelectOperationalActivity, ILBOperationalActivityBase
{
	private FreeTenSelectOperationalActivityInfo _0024bNb;

	[CompilerGenerated]
	private ConfigDataFreeTenSelectTimesInfo _0024BNb;

	public ConfigDataFreeTenSelectTimesInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024BNb;
		}
		[CompilerGenerated]
		private set
		{
			_0024BNb = value;
		}
	}

	public LBFreeTenSelectOperationalActivity(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024bNb = _1 as FreeTenSelectOperationalActivityInfo;
		int p = _0024QIe().OperationalActivityParms.get_Item(0).P1;
		Config = ConfigDataLoader.Instance.GetConfigDataFreeTenSelectTimesInfo(p);
	}

	public bool _0024iIe(int _1, bool _1, DateTime _1, out int _1)
	{
		if (!Config.CardPoolId.Contains(_1))
		{
			_1 = 6952;
			return false;
		}
		if (!_1.InRange(_0024RIe(), _0024sIe()))
		{
			_1 = 6950;
			return false;
		}
		if (_0024qdc(_1))
		{
			_1 = 6953;
			return false;
		}
		if (_1)
		{
			if (Config.SingleSelectTimes > 0)
			{
				if (_0024bNb.SelectedTimes >= Config.SingleSelectTimes)
				{
					_1 = 6951;
					return false;
				}
				_1 = 0;
				return true;
			}
		}
		else if (Config.TenSelectTimes > 0)
		{
			if (_0024bNb.SelectedTimes >= Config.TenSelectTimes)
			{
				_1 = 6951;
				return false;
			}
			_1 = 0;
			return true;
		}
		_1 = 6951;
		return false;
	}

	private bool _0024qdc(DateTime _1)
	{
		if (_0024bNb.LastSelectDateTime == DateTime.MinValue)
		{
			return false;
		}
		return UnnaturalTimeCalculator._0024vMb(_1) == UnnaturalTimeCalculator._0024vMb(_0024bNb.LastSelectDateTime);
	}

	public DateTime _0024IIe(int _1, DateTime _1)
	{
		if (!_0024iIe(_1, _1: true, _1, out var _2) && !_0024iIe(_1, _1: false, _1, out _2))
		{
			return DateTime.MinValue;
		}
		if (_0024bNb.LastSelectDateTime == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024vMb(_1.Date);
		}
		return UnnaturalTimeCalculator._0024vMb(_1);
	}
}

using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBFreeTenSelectOperationalActivity : LBOperationalActivityBase, ILBFreeTenSelectOperationalActivity, ILBOperationalActivityBase
{
	private FreeTenSelectOperationalActivityInfo _0024Alb;

	[CompilerGenerated]
	private ConfigDataFreeTenSelectTimesInfo _0024blb;

	public ConfigDataFreeTenSelectTimesInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024blb;
		}
		[CompilerGenerated]
		private set
		{
			_0024blb = value;
		}
	}

	public LBFreeTenSelectOperationalActivity(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024Alb = _1 as FreeTenSelectOperationalActivityInfo;
		int p = _0024ECe().OperationalActivityParms.get_Item(0).P1;
		Config = ConfigDataLoader.Instance.GetConfigDataFreeTenSelectTimesInfo(p);
	}

	public bool _0024wce(int _1, bool _1, DateTime _1, out int _1)
	{
		if (!Config.CardPoolId.Contains(_1))
		{
			_1 = 6952;
			return false;
		}
		if (!_1.InRange(_0024FCe(), _0024gCe()))
		{
			_1 = 6950;
			return false;
		}
		if (_0024QAc(_1))
		{
			_1 = 6953;
			return false;
		}
		if (_1)
		{
			if (Config.SingleSelectTimes > 0)
			{
				if (_0024Alb.SelectedTimes >= Config.SingleSelectTimes)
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
			if (_0024Alb.SelectedTimes >= Config.TenSelectTimes)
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

	private bool _0024QAc(DateTime _1)
	{
		if (_0024Alb.LastSelectDateTime == DateTime.MinValue)
		{
			return false;
		}
		return UnnaturalTimeCalculator._0024RMb(_1) == UnnaturalTimeCalculator._0024RMb(_0024Alb.LastSelectDateTime);
	}

	public DateTime _0024Wce(int _1, DateTime _1)
	{
		if (!_0024wce(_1, _1: true, _1, out var _2) && !_0024wce(_1, _1: false, _1, out _2))
		{
			return DateTime.MinValue;
		}
		if (_0024Alb.LastSelectDateTime == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024RMb(_1.Date);
		}
		return UnnaturalTimeCalculator._0024RMb(_1);
	}
}

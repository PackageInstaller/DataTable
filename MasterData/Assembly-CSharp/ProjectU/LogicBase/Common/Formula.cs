using BlackJack.ProjectU.Common;
using FixMath.NET;

namespace ProjectU.LogicBase.Common;

public static class Formula
{
	public static readonly Fix64 Fix64_100 = new Fix64(100);

	public static readonly Fix64 Fix64_10000 = new Fix64(10000);

	public static readonly Fix64 Fix64_Divisor_100 = Fix64.One / Fix64_100;

	public static readonly Fix64 Fix64_Divisor_10000 = Fix64.One / Fix64_10000;

	public static Fix64 _0024xf(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Max(Fix64.One, Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * ((Fix64_10000 + _1) / Fix64_10000) * ((Fix64_10000 + _1) / Fix64_10000) + _1) * ((Fix64_10000 + _1) / Fix64_10000) + _1);
	}

	public static Fix64 _0024Xf(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(_1 + _1 + _1 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024yf(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1) * (Fix64_10000 + _1 + _1 + _1) / Fix64_10000 + _1 + _1 + _1 + _1 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024Yf(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024zf(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1) * (Fix64_10000 + _1 + _1 + _1) / Fix64_10000 + _1 + _1 + _1 + _1 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024Zf(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024aF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1) * (Fix64_10000 + _1 + _1 + _1) / Fix64_10000 + _1 + _1 + _1 + _1 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024AF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024bF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1) * (Fix64_10000 + _1 + _1 + _1) / Fix64_10000 + _1 + _1 + _1 + _1 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024BF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * (_1 + Fix64_10000) / Fix64_10000 + _1);
		return Fix64.Max(Fix64.Zero, fix);
	}

	public static Fix64 _0024cF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 + _1 + _1) * (_1 + Fix64_10000) / Fix64_10000 * (Fix64_10000 + _1 + _1) / Fix64_10000);
	}

	public static Fix64 _0024CF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1 + _1);
	}

	public static Fix64 _0024dF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1 + _1);
	}

	public static Fix64 _0024DF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1);
	}

	public static Fix64 _0024eF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(_1 + _1 + _1);
		return _0024ig(-Fix64_10000, null, fix);
	}

	public static Fix64 _0024EF(Fix64 _1)
	{
		Fix64 fix = Fix64.Round(_1);
		return _0024ig(-Fix64_10000, null, fix);
	}

	public static Fix64 _0024fF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1 + _1 + _1);
	}

	public static Fix64 _0024FF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1 + _1 + _1);
	}

	public static Fix64 _0024gF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024GF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1);
	}

	public static Fix64 _0024hF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(_1 + _1 + _1 + _1);
		return _0024ig(null, Fix64_10000, fix);
	}

	public static Fix64 _0024HF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024iF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024IF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((Fix64_10000 + _1 + _1 + _1 + _1) / Fix64_10000 * (_1 + _1 + _1 + _1));
	}

	public static Fix64 _0024jF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((Fix64_10000 + _1 + _1 + _1 + _1) / Fix64_10000 * (_1 + _1 + _1 + _1));
	}

	public static Fix64 _0024JF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((Fix64_10000 + _1 + _1 + _1 + _1) / Fix64_10000 * (_1 + _1 + _1 + _1));
	}

	public static Fix64 _0024kF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024KF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1);
	}

	public static Fix64 _0024lF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Max(Fix64.Zero, Fix64.Round((_1 + _1 + _1 / Fix64_100 * _1 + _1 + _1) * ((Fix64_10000 + _1 + _1 + _1 + _1 + _1) / Fix64_10000)));
	}

	public static Fix64 _0024LF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Max(Fix64.Zero, Fix64.Round((_1 + _1 + _1 / Fix64_100 * _1 + _1) * ((Fix64_10000 + _1 + _1) / Fix64_10000)));
	}

	public static Fix64 _0024mF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Max(Fix64.Zero, Fix64.Round(_1 + _1 + _1 + _1 + _1));
	}

	public static Fix64 _0024MF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024nF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1 + _1 + _1 + _1);
	}

	public static Fix64 _0024NF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024oF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(_1 + _1 + _1 + _1 + _1 + _1);
		return _0024ig(Fix64.Zero, Fix64_10000, fix);
	}

	public static Fix64 _0024OF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = Fix64.Round(_1 + _1 + _1 + _1 + _1 + _1);
		return _0024ig(Fix64.Zero, Fix64_10000, fix);
	}

	public static Fix64 _0024pF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024PF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 + _1);
	}

	public static Fix64 _0024qF(Fix64 _1, Fix64 _1)
	{
		if (!(_1 > _1))
		{
			return _1;
		}
		return _1;
	}

	public static Fix64 _0024QF(Fix64 _1, Fix64 _1)
	{
		if (!(_1 < _1))
		{
			return _1;
		}
		return _1;
	}

	public static Fix64 _0024rF(Fix64 _1, Fix64 _1)
	{
		if (!(_1 > _1))
		{
			return _1 - _1;
		}
		return _1 - _1;
	}

	public static Fix64 _0024RF(Fix64 _1, Fix64 _1)
	{
		Fix64 fix = _1 + _1;
		if (fix < Fix64.Zero)
		{
			return Fix64.Zero;
		}
		if (fix > Fix64_10000)
		{
			return Fix64_10000;
		}
		return fix;
	}

	private static Fix64 _0024sF(Fix64[] _1, Fix64[] _1)
	{
		Fix64 zero = Fix64.Zero;
		for (int i = 0; i < 8; i++)
		{
			zero += _1[i] * (_1[i] / Fix64_10000);
		}
		return zero;
	}

	public static Fix64 _0024SF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64[] _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, bool _1, Fix64 _1, Fix64 _1, Fix64 _1, bool _1, Fix64 _1, bool _1, Fix64 _1, bool _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, FormulaTrace _1 = null)
	{
		Fix64 fix = ((!(_1 == Fix64.Zero)) ? (_0024qF(Fix64.Zero, Fix64_10000 * (_1 * (_1 + Fix64_10000) / Fix64_10000 - _1 * (Fix64_10000 - _1) / Fix64_10000) / (_1 * (_1 + Fix64_10000) / Fix64_10000)) / Fix64_10000) : Fix64.One);
		Fix64 fix2 = _0024qF(Fix64.Zero, (Fix64_10000 + _1 - _1) / Fix64_10000);
		Fix64 fix3 = _0024qF(Fix64.Zero, (Fix64_10000 + _1 + _1 + _1 - _1 - _1 - _1 - _1) / Fix64_10000) * (_1 ? (_1 / Fix64_10000) : Fix64.One) * ((_1 ? (Fix64_10000 + _1) : Fix64_10000) / Fix64_10000) * (_1 ? (_1 / Fix64_10000) : Fix64.One) * (_1 ? (_1 / Fix64_10000) : Fix64.One);
		Fix64 fix4 = (_1 + _0024sF(new Fix64[8]
		{
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1 - _1
		}, _1) * fix) * fix2 * fix3 * _0024qF((Fix64_10000 - _1) / Fix64_10000, Fix64.Zero) * ((_1 + Fix64_10000) / Fix64_10000);
		if (fix4 < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Ceiling(fix4);
	}

	public static Fix64 _0024tF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64[] _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, bool _1, Fix64 _1, Fix64 _1, Fix64 _1, bool _1, Fix64 _1, bool _1, Fix64 _1, bool _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, FormulaTrace _1 = null)
	{
		Fix64 fix = ((!(_1 == Fix64.Zero)) ? (_0024qF(Fix64.Zero, Fix64_10000 * (_1 * ((_1 + Fix64_10000) / Fix64_10000) - _1 * (Fix64_10000 - _1) / Fix64_10000) / (_1 * ((_1 + Fix64_10000) / Fix64_10000))) / Fix64_10000) : Fix64.One);
		Fix64 fix2 = _0024qF(Fix64.Zero, (Fix64_10000 + _1 - _1) / Fix64_10000);
		Fix64 fix3 = _0024qF(Fix64.Zero, (Fix64_10000 + _1 + _1 + _1 - _1 - _1 - _1 - _1) / Fix64_10000) * (_1 ? (_1 / Fix64_10000) : Fix64.One) * ((_1 ? (Fix64_10000 + _1) : Fix64_10000) / Fix64_10000) * (_1 ? (_1 / Fix64_10000) : Fix64.One) * (_1 ? (_1 / Fix64_10000) : Fix64.One);
		Fix64 fix4 = (_1 + _0024sF(new Fix64[8]
		{
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1 - _1
		}, _1) * fix) * fix2 * fix3 * ((_1 + Fix64_10000) / Fix64_10000) * ((_1 + Fix64_10000) / Fix64_10000);
		if (fix4 < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Ceiling(fix4);
	}

	public static Fix64 _0024TF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64[] _1, bool _1, Fix64 _1, bool _1, Fix64 _1, bool _1, Fix64 _1, bool _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, FormulaTrace _1)
	{
		Fix64 fix = (_1 ? (_1 / Fix64_10000) : Fix64.One) * ((_1 ? (Fix64_10000 + _1) : Fix64_10000) / Fix64_10000) * (_1 ? (_1 / Fix64_10000) : Fix64.One) * (_1 ? (_1 / Fix64_10000) : Fix64.One) * _0024qF(Fix64.Zero, (Fix64_10000 - (_1 + _1 + _1)) / Fix64_10000);
		Fix64 fix2 = (_1 + _0024sF(new Fix64[8]
		{
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1 - _1
		}, _1)) * fix * ((Fix64_10000 - _1) / Fix64_10000);
		if (fix2 < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Ceiling(fix2);
	}

	public static Fix64 _0024uF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64[] _1, FormulaTrace _1)
	{
		Fix64 fix = _1 + _0024sF(new Fix64[8]
		{
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1 - _1
		}, _1);
		if (fix < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Floor(fix);
	}

	public static Fix64 _0024UF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64[] _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, FormulaTrace _1 = null)
	{
		return Fix64.Ceiling((_1 + _0024sF(new Fix64[8]
		{
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1 - _1
		}, _1)) * _0024qF(Fix64.Zero, (Fix64_10000 + _1 - _1) / Fix64_10000) * _0024qF(Fix64.Zero, (Fix64_10000 + _1 - _1) / Fix64_10000));
	}

	public static Fix64 _0024vF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64[] _1, Fix64 _1, Fix64 _1, FormulaTrace _1 = null)
	{
		return Fix64.Ceiling((_1 + _0024sF(new Fix64[8]
		{
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1,
			_1 - _1
		}, _1)) * _0024qF(Fix64.Zero, (Fix64_10000 + _1 - _1) / Fix64_10000));
	}

	public static Fix64 _0024VF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return _1 * (_1 / Fix64_10000) * (Fix64_10000 - _1) / Fix64_10000;
	}

	public static Fix64 _0024wF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return _1 * (_1 / Fix64_10000) * (Fix64_10000 - _1) / Fix64_10000;
	}

	public static Fix64 _0024WF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return _1 * _1 / Fix64_10000 * (Fix64_10000 + _1) / Fix64_10000 * (Fix64_10000 - _1) / Fix64_10000;
	}

	public static Fix64 _0024xF(Fix64 _1)
	{
		return _1;
	}

	public static Fix64 _0024XF(Fix64 _1, Fix64 _1)
	{
		return _1 + _1;
	}

	public static Fix64 _0024yF(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return _1 + _1 + _1;
	}

	public static Fix64 _0024YF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return _1 + _1 * _1 + _1 * (_1 / Fix64_10000);
	}

	public static Fix64 _0024zF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000);
	}

	public static Fix64 _0024ZF(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000);
	}

	public static Fix64 _0024ag(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000);
	}

	public static Fix64 _0024Ag(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000);
	}

	public static Fix64 _0024bg(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * _1 / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000);
	}

	public static Fix64 _0024Bg(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1) * (Fix64_10000 + _1) / Fix64_10000);
	}

	public static Fix64 _0024cg(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * (Fix64_10000 + _1) / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * _1 / Fix64_10000 + _1);
	}

	public static Fix64 _0024Cg(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * (Fix64_10000 + _1) / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000);
	}

	public static Fix64 _0024dg(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * (Fix64_10000 + _1) / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * _1 / Fix64_10000 + _1);
	}

	public static Fix64 _0024Dg(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * (Fix64_10000 + _1) / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * _1 / Fix64_10000 + _1);
	}

	public static Fix64 _0024eg(Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round((_1 + _1 / Fix64_100 * _1 + _1 * (Fix64_10000 + _1) / Fix64_10000) * (Fix64_10000 + _1) / Fix64_10000 * _1 / Fix64_10000 + _1);
	}

	public static Fix64 _0024Eg(Fix64 _1)
	{
		return Fix64.Round(_1);
	}

	public static Fix64 _0024fg(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 * _1 / Fix64_10000);
	}

	public static Fix64 _0024Fg(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 * _1 / Fix64_10000);
	}

	public static Fix64 _0024gg(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 * _1 / Fix64_10000);
	}

	public static Fix64 _0024Gg(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 * _1 / Fix64_10000);
	}

	public static Fix64 _0024hg(Fix64 _1, Fix64 _1, Fix64 _1)
	{
		return Fix64.Round(_1 + _1 * _1 / Fix64_10000);
	}

	public static Fix64 _0024Hg(Fix64 _1)
	{
		return Fix64.Round(_1);
	}

	public static Fix64 _0024ig(Fix64? _1, Fix64? _1, Fix64 _1)
	{
		if (_1.HasValue)
		{
			Fix64 value = _1;
			Fix64? fix = _1;
			if (value < fix)
			{
				return _1.Value;
			}
		}
		if (_1.HasValue)
		{
			Fix64 value = _1;
			Fix64? fix = _1;
			if (value > fix)
			{
				return _1.Value;
			}
		}
		return _1;
	}

	public static Fix64 _0024Ig(Fix64 _1, bool _1, Fix64 _1, Fix64 _1, Fix64 _1, Fix64 _1)
	{
		Fix64 fix = (_1 ? (_0024qF(Fix64_10000, _1) / Fix64_10000) : Fix64.One);
		Fix64 fix2 = _0024qF(Fix64.Zero, (Fix64_10000 - _1) / Fix64_10000);
		Fix64 fix3 = _1 * fix * ((_1 + _1 + Fix64_10000) / Fix64_10000) * fix2;
		return _0024qF(Fix64.Zero, fix3);
	}

	public static Fix64 _0024jg(Fix64 _1, Fix64 _1)
	{
		return _1 + _1;
	}

	public static Fix64 _0024Jg(Fix64 _1, Fix64 _1)
	{
		return _1 + _1;
	}

	public static Fix64 _0024kg(Fix64 _1, Fix64 _1)
	{
		return Fix64_10000 + _1 + _1;
	}

	public static Fix64 _0024Kg(Fix64 _1, Fix64 _1)
	{
		return _1 + _1;
	}
}

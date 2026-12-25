using BlackJack.ProjectU.Common;
using FixMath.NET;

namespace ProjectU.LogicBase.Common;

public static class Formula
{
	public static readonly Fix64 Fix64_100 = new Fix64(100);

	public static readonly Fix64 Fix64_10000 = new Fix64(10000);

	public static readonly Fix64 Fix64_Divisor_100 = Fix64.One / Fix64_100;

	public static readonly Fix64 Fix64_Divisor_10000 = Fix64.One / Fix64_10000;

	public static Fix64 _0024xf(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64 p11)
	{
		return Fix64.Max(Fix64.One, Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * ((Fix64_10000 + p7) / Fix64_10000) * ((Fix64_10000 + p9) / Fix64_10000) + p8) * ((Fix64_10000 + p10) / Fix64_10000) + p11);
	}

	public static Fix64 _0024Xf(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4)
	{
		Fix64 p5 = Fix64.Round(p1 + p2 + p3 + p4);
		return Fix64.Max(Fix64.Zero, p5);
	}

	public static Fix64 _0024yf(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64 p11, Fix64 p12, Fix64 p13, Fix64 p14, Fix64 p15, Fix64 p16, Fix64 p17)
	{
		Fix64 p18 = Fix64.Round(((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p12 + Fix64_10000) / Fix64_10000 + p8) * (Fix64_10000 + p13 + p14 + p15) / Fix64_10000 + p9 + p10 + p11 + p16 + p17);
		return Fix64.Max(Fix64.Zero, p18);
	}

	public static Fix64 _0024Yf(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9)
	{
		Fix64 p10 = Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p9 + Fix64_10000) / Fix64_10000 + p8);
		return Fix64.Max(Fix64.Zero, p10);
	}

	public static Fix64 _0024zf(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64 p11, Fix64 p12, Fix64 p13, Fix64 p14, Fix64 p15, Fix64 p16, Fix64 p17)
	{
		Fix64 p18 = Fix64.Round(((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p12 + Fix64_10000) / Fix64_10000 + p8) * (Fix64_10000 + p13 + p14 + p15) / Fix64_10000 + p9 + p10 + p11 + p16 + p17);
		return Fix64.Max(Fix64.Zero, p18);
	}

	public static Fix64 _0024Zf(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9)
	{
		Fix64 p10 = Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p9 + Fix64_10000) / Fix64_10000 + p8);
		return Fix64.Max(Fix64.Zero, p10);
	}

	public static Fix64 _0024aF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64 p11, Fix64 p12, Fix64 p13, Fix64 p14, Fix64 p15, Fix64 p16, Fix64 p17)
	{
		Fix64 p18 = Fix64.Round(((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p12 + Fix64_10000) / Fix64_10000 + p8) * (Fix64_10000 + p13 + p14 + p15) / Fix64_10000 + p9 + p10 + p11 + p16 + p17);
		return Fix64.Max(Fix64.Zero, p18);
	}

	public static Fix64 _0024AF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9)
	{
		Fix64 p10 = Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p9 + Fix64_10000) / Fix64_10000 + p8);
		return Fix64.Max(Fix64.Zero, p10);
	}

	public static Fix64 _0024bF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64 p11, Fix64 p12, Fix64 p13, Fix64 p14, Fix64 p15, Fix64 p16, Fix64 p17)
	{
		Fix64 p18 = Fix64.Round(((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p12 + Fix64_10000) / Fix64_10000 + p8) * (Fix64_10000 + p13 + p14 + p15) / Fix64_10000 + p9 + p10 + p11 + p16 + p17);
		return Fix64.Max(Fix64.Zero, p18);
	}

	public static Fix64 _0024BF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9)
	{
		Fix64 p10 = Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 + p5 * p6 / Fix64_10000) * (Fix64_10000 + p7) / Fix64_10000 * (p9 + Fix64_10000) / Fix64_10000 + p8);
		return Fix64.Max(Fix64.Zero, p10);
	}

	public static Fix64 _0024cF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7)
	{
		return Fix64.Round((p1 + p2 + p3 + p4) * (p5 + Fix64_10000) / Fix64_10000 * (Fix64_10000 + p6 + p7) / Fix64_10000);
	}

	public static Fix64 _0024CF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5)
	{
		return Fix64.Round(p1 + p2 + p3 + p4 + p5);
	}

	public static Fix64 _0024dF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5)
	{
		return Fix64.Round(p1 + p2 + p3 + p4 + p5);
	}

	public static Fix64 _0024DF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4)
	{
		return Fix64.Round(p1 + p2 + p3 + p4);
	}

	public static Fix64 _0024eF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		Fix64 p4 = Fix64.Round(p1 + p2 + p3);
		return _0024ig(-Fix64_10000, null, p4);
	}

	public static Fix64 _0024EF(Fix64 p1)
	{
		Fix64 p2 = Fix64.Round(p1);
		return _0024ig(-Fix64_10000, null, p2);
	}

	public static Fix64 _0024fF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round(p1 + p3 + p2 + p4 + p5 + p6);
	}

	public static Fix64 _0024FF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round(p1 + p2 + p3 + p4 + p5 + p6);
	}

	public static Fix64 _0024gF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p2 + p1 + p3);
	}

	public static Fix64 _0024GF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4)
	{
		return Fix64.Round(p1 + p2 + p3 + p4);
	}

	public static Fix64 _0024hF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4)
	{
		Fix64 p5 = Fix64.Round(p1 + p2 + p3 + p4);
		return _0024ig(null, Fix64_10000, p5);
	}

	public static Fix64 _0024HF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 + p3);
	}

	public static Fix64 _0024iF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 + p3);
	}

	public static Fix64 _0024IF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8)
	{
		return Fix64.Round((Fix64_10000 + p1 + p2 + p3 + p4) / Fix64_10000 * (p5 + p6 + p7 + p8));
	}

	public static Fix64 _0024jF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8)
	{
		return Fix64.Round((Fix64_10000 + p1 + p2 + p3 + p4) / Fix64_10000 * (p5 + p6 + p7 + p8));
	}

	public static Fix64 _0024JF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8)
	{
		return Fix64.Round((Fix64_10000 + p1 + p2 + p3 + p4) / Fix64_10000 * (p5 + p6 + p7 + p8));
	}

	public static Fix64 _0024kF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 + p3);
	}

	public static Fix64 _0024KF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4)
	{
		return Fix64.Round(p1 + p2 + p3 + p4);
	}

	public static Fix64 _0024lF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64 p11)
	{
		return Fix64.Max(Fix64.Zero, Fix64.Round((p1 + p2 + p3 / Fix64_100 * p4 + p6 + p7) * ((Fix64_10000 + p5 + p8 + p9 + p10 + p11) / Fix64_10000)));
	}

	public static Fix64 _0024LF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7)
	{
		return Fix64.Max(Fix64.Zero, Fix64.Round((p1 + p2 + p3 / Fix64_100 * p4 + p6) * ((Fix64_10000 + p5 + p7) / Fix64_10000)));
	}

	public static Fix64 _0024mF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5)
	{
		return Fix64.Max(Fix64.Zero, Fix64.Round(p1 + p4 + p5 + p2 + p3));
	}

	public static Fix64 _0024MF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 + p3);
	}

	public static Fix64 _0024nF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round(p1 + p2 + p3 + p4 + p5 + p6);
	}

	public static Fix64 _0024NF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 + p3);
	}

	public static Fix64 _0024oF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		Fix64 p7 = Fix64.Round(p1 + p2 + p3 + p4 + p5 + p6);
		return _0024ig(Fix64.Zero, Fix64_10000, p7);
	}

	public static Fix64 _0024OF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		Fix64 p7 = Fix64.Round(p1 + p2 + p5 + p3 + p4 + p6);
		return _0024ig(Fix64.Zero, Fix64_10000, p7);
	}

	public static Fix64 _0024pF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 + p3);
	}

	public static Fix64 _0024PF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 + p3);
	}

	public static Fix64 _0024qF(Fix64 p1, Fix64 p2)
	{
		if (!(p1 > p2))
		{
			return p2;
		}
		return p1;
	}

	public static Fix64 _0024QF(Fix64 p1, Fix64 p2)
	{
		if (!(p1 < p2))
		{
			return p2;
		}
		return p1;
	}

	public static Fix64 _0024rF(Fix64 p1, Fix64 p2)
	{
		if (!(p1 > p2))
		{
			return p2 - p1;
		}
		return p1 - p2;
	}

	public static Fix64 _0024RF(Fix64 p1, Fix64 p2)
	{
		Fix64 fix = p1 + p2;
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

	private static Fix64 _0024sF(Fix64[] p1, Fix64[] p2)
	{
		Fix64 zero = Fix64.Zero;
		for (int i = 0; i < 8; i++)
		{
			zero += p1[i] * (p2[i] / Fix64_10000);
		}
		return zero;
	}

	public static Fix64 _0024SF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64[] p11, Fix64 p12, Fix64 p13, Fix64 p14, Fix64 p15, Fix64 p16, Fix64 p17, Fix64 p18, bool p19, Fix64 p20, Fix64 p21, Fix64 p22, bool p23, Fix64 p24, bool p25, Fix64 p26, bool p27, Fix64 p28, Fix64 p29, Fix64 p30, Fix64 p31, Fix64 p32, Fix64 p33, FormulaTrace p34 = null)
	{
		Fix64 fix = ((!(p12 == Fix64.Zero)) ? (_0024qF(Fix64.Zero, Fix64_10000 * (p12 * (p15 + Fix64_10000) / Fix64_10000 - p13 * (Fix64_10000 - p14) / Fix64_10000) / (p12 * (p15 + Fix64_10000) / Fix64_10000)) / Fix64_10000) : Fix64.One);
		Fix64 fix2 = _0024qF(Fix64.Zero, (Fix64_10000 + p16 - p17) / Fix64_10000);
		Fix64 fix3 = _0024qF(Fix64.Zero, (Fix64_10000 + p21 + p22 + p18 - p29 - p30 - p31 - p32) / Fix64_10000) * (p23 ? (p24 / Fix64_10000) : Fix64.One) * ((p19 ? (Fix64_10000 + p20) : Fix64_10000) / Fix64_10000) * (p25 ? (p26 / Fix64_10000) : Fix64.One) * (p27 ? (p28 / Fix64_10000) : Fix64.One);
		Fix64 fix4 = (p1 + _0024sF(new Fix64[8]
		{
			p2,
			p3,
			p4,
			p5,
			p6,
			p7,
			p10,
			p6 - p7
		}, p11) * fix) * fix2 * fix3 * _0024qF((Fix64_10000 - p33) / Fix64_10000, Fix64.Zero) * ((p15 + Fix64_10000) / Fix64_10000);
		if (fix4 < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Ceiling(fix4);
	}

	public static Fix64 _0024tF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64[] p11, Fix64 p12, Fix64 p13, Fix64 p14, Fix64 p15, Fix64 p16, Fix64 p17, Fix64 p18, bool p19, Fix64 p20, Fix64 p21, Fix64 p22, bool p23, Fix64 p24, bool p25, Fix64 p26, bool p27, Fix64 p28, Fix64 p29, Fix64 p30, Fix64 p31, Fix64 p32, Fix64 p33, FormulaTrace p34 = null)
	{
		Fix64 fix = ((!(p12 == Fix64.Zero)) ? (_0024qF(Fix64.Zero, Fix64_10000 * (p12 * ((p15 + Fix64_10000) / Fix64_10000) - p13 * (Fix64_10000 - p14) / Fix64_10000) / (p12 * ((p15 + Fix64_10000) / Fix64_10000))) / Fix64_10000) : Fix64.One);
		Fix64 fix2 = _0024qF(Fix64.Zero, (Fix64_10000 + p16 - p17) / Fix64_10000);
		Fix64 fix3 = _0024qF(Fix64.Zero, (Fix64_10000 + p21 + p22 + p18 - p29 - p30 - p31 - p32) / Fix64_10000) * (p23 ? (p24 / Fix64_10000) : Fix64.One) * ((p19 ? (Fix64_10000 + p20) : Fix64_10000) / Fix64_10000) * (p25 ? (p26 / Fix64_10000) : Fix64.One) * (p27 ? (p28 / Fix64_10000) : Fix64.One);
		Fix64 fix4 = (p1 + _0024sF(new Fix64[8]
		{
			p2,
			p3,
			p4,
			p5,
			p6,
			p7,
			p10,
			p6 - p7
		}, p11) * fix) * fix2 * fix3 * ((p33 + Fix64_10000) / Fix64_10000) * ((p15 + Fix64_10000) / Fix64_10000);
		if (fix4 < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Ceiling(fix4);
	}

	public static Fix64 _0024TF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64[] p11, bool p12, Fix64 p13, bool p14, Fix64 p15, bool p16, Fix64 p17, bool p18, Fix64 p19, Fix64 p20, Fix64 p21, Fix64 p22, Fix64 p23, Fix64 p24, FormulaTrace p25)
	{
		Fix64 fix = (p14 ? (p15 / Fix64_10000) : Fix64.One) * ((p12 ? (Fix64_10000 + p13) : Fix64_10000) / Fix64_10000) * (p16 ? (p17 / Fix64_10000) : Fix64.One) * (p18 ? (p19 / Fix64_10000) : Fix64.One) * _0024qF(Fix64.Zero, (Fix64_10000 - (p22 + p23 + p24)) / Fix64_10000);
		Fix64 fix2 = (p1 + _0024sF(new Fix64[8]
		{
			p2,
			p3,
			p4,
			p5,
			p6,
			p7,
			p10,
			p6 - p7
		}, p11)) * fix * ((Fix64_10000 - p21) / Fix64_10000);
		if (fix2 < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Ceiling(fix2);
	}

	public static Fix64 _0024uF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64[] p11, FormulaTrace p12)
	{
		Fix64 fix = p1 + _0024sF(new Fix64[8]
		{
			p2,
			p3,
			p4,
			p5,
			p6,
			p7,
			p10,
			p6 - p7
		}, p11);
		if (fix < Fix64.One)
		{
			return Fix64.One;
		}
		return Fix64.Floor(fix);
	}

	public static Fix64 _0024UF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64[] p11, Fix64 p12, Fix64 p13, Fix64 p14, Fix64 p15, FormulaTrace p16 = null)
	{
		return Fix64.Ceiling((p1 + _0024sF(new Fix64[8]
		{
			p2,
			p3,
			p4,
			p5,
			p6,
			p7,
			p10,
			p6 - p7
		}, p11)) * _0024qF(Fix64.Zero, (Fix64_10000 + p14 - p15) / Fix64_10000) * _0024qF(Fix64.Zero, (Fix64_10000 + p12 - p13) / Fix64_10000));
	}

	public static Fix64 _0024vF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8, Fix64 p9, Fix64 p10, Fix64[] p11, Fix64 p12, Fix64 p13, FormulaTrace p14 = null)
	{
		return Fix64.Ceiling((p1 + _0024sF(new Fix64[8]
		{
			p2,
			p3,
			p4,
			p5,
			p6,
			p7,
			p10,
			p6 - p7
		}, p11)) * _0024qF(Fix64.Zero, (Fix64_10000 + p12 - p13) / Fix64_10000));
	}

	public static Fix64 _0024VF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return p1 * (p2 / Fix64_10000) * (Fix64_10000 - p3) / Fix64_10000;
	}

	public static Fix64 _0024wF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return p1 * (p2 / Fix64_10000) * (Fix64_10000 - p3) / Fix64_10000;
	}

	public static Fix64 _0024WF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4)
	{
		return p1 * p2 / Fix64_10000 * (Fix64_10000 + p3) / Fix64_10000 * (Fix64_10000 - p4) / Fix64_10000;
	}

	public static Fix64 _0024xF(Fix64 p1)
	{
		return p1;
	}

	public static Fix64 _0024XF(Fix64 p1, Fix64 p2)
	{
		return p1 + p2;
	}

	public static Fix64 _0024yF(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return p1 + p2 + p3;
	}

	public static Fix64 _0024YF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5)
	{
		return p1 + p2 * p3 + p4 * (p5 / Fix64_10000);
	}

	public static Fix64 _0024zF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * p5 / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000);
	}

	public static Fix64 _0024ZF(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * p5 / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000);
	}

	public static Fix64 _0024ag(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * p5 / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000);
	}

	public static Fix64 _0024Ag(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * p5 / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000);
	}

	public static Fix64 _0024bg(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * p5 / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000);
	}

	public static Fix64 _0024Bg(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3) * (Fix64_10000 + p4) / Fix64_10000);
	}

	public static Fix64 _0024cg(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * (Fix64_10000 + p5) / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000 * p6 / Fix64_10000 + p7);
	}

	public static Fix64 _0024Cg(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * (Fix64_10000 + p5) / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000);
	}

	public static Fix64 _0024dg(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * (Fix64_10000 + p5) / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000 * p7 / Fix64_10000 + p8);
	}

	public static Fix64 _0024Dg(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * (Fix64_10000 + p5) / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000 * p7 / Fix64_10000 + p8);
	}

	public static Fix64 _0024eg(Fix64 p1, Fix64 p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6, Fix64 p7, Fix64 p8)
	{
		return Fix64.Round((p1 + p2 / Fix64_100 * p3 + p4 * (Fix64_10000 + p5) / Fix64_10000) * (Fix64_10000 + p6) / Fix64_10000 * p7 / Fix64_10000 + p8);
	}

	public static Fix64 _0024Eg(Fix64 p1)
	{
		return Fix64.Round(p1);
	}

	public static Fix64 _0024fg(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 * p3 / Fix64_10000);
	}

	public static Fix64 _0024Fg(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 * p3 / Fix64_10000);
	}

	public static Fix64 _0024gg(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 * p3 / Fix64_10000);
	}

	public static Fix64 _0024Gg(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 * p3 / Fix64_10000);
	}

	public static Fix64 _0024hg(Fix64 p1, Fix64 p2, Fix64 p3)
	{
		return Fix64.Round(p1 + p2 * p3 / Fix64_10000);
	}

	public static Fix64 _0024Hg(Fix64 p1)
	{
		return Fix64.Round(p1);
	}

	public static Fix64 _0024ig(Fix64? p1, Fix64? p2, Fix64 p3)
	{
		if (p1.HasValue)
		{
			Fix64 value = p3;
			Fix64? fix = p1;
			if (value < fix)
			{
				return p1.Value;
			}
		}
		if (p2.HasValue)
		{
			Fix64 value = p3;
			Fix64? fix = p2;
			if (value > fix)
			{
				return p2.Value;
			}
		}
		return p3;
	}

	public static Fix64 _0024Ig(Fix64 p1, bool p2, Fix64 p3, Fix64 p4, Fix64 p5, Fix64 p6)
	{
		Fix64 fix = (p2 ? (_0024qF(Fix64_10000, p3) / Fix64_10000) : Fix64.One);
		Fix64 fix2 = _0024qF(Fix64.Zero, (Fix64_10000 - p6) / Fix64_10000);
		Fix64 p7 = p1 * fix * ((p4 + p5 + Fix64_10000) / Fix64_10000) * fix2;
		return _0024qF(Fix64.Zero, p7);
	}

	public static Fix64 _0024jg(Fix64 p1, Fix64 p2)
	{
		return p1 + p2;
	}

	public static Fix64 _0024Jg(Fix64 p1, Fix64 p2)
	{
		return p1 + p2;
	}

	public static Fix64 _0024kg(Fix64 p1, Fix64 p2)
	{
		return Fix64_10000 + p1 + p2;
	}

	public static Fix64 _0024Kg(Fix64 p1, Fix64 p2)
	{
		return p1 + p2;
	}
}

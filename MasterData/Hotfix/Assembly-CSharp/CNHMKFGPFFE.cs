using System.Collections.Generic;

public class CNHMKFGPFFE : CJPBKHCEOHB
{
	private uint AJOLKBDEEKI;

	private uint ODAEBMCAAIM;

	private FPMEMJGMAJF LCFOKDFLPPJ;

	protected override void MHEEICBDOEE()
	{
		AJOLKBDEEKI = 0u;
		ODAEBMCAAIM = 0u;
		LCFOKDFLPPJ = null;
	}

	public override void EJKACELDLFE()
	{
		JMHJIGNADOP jMHJIGNADOP = new JMHJIGNADOP
		{
			ONBFFBPCMEJ = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM()
		};
		jMHJIGNADOP.ONBFFBPCMEJ.BJHIGAPDGBP.Add(AJOLKBDEEKI);
		jMHJIGNADOP.ONBFFBPCMEJ.BJHIGAPDGBP.Add(ODAEBMCAAIM);
		KFADDIPKINH(jMHJIGNADOP, LCFOKDFLPPJ);
	}

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
		base.GOKOCNLLLKJ(FFGMMGJLELC);
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB == null || !fALEJFKFJAB.BGHMKINCFNF.TryGetValue(AJOLKBDEEKI, out var value))
		{
			return;
		}
		if (ODAEBMCAAIM != 0)
		{
			value?.GOIGHHDIENL?.CAPOIBMIJAF?.EOAHDAGOFCK?.AMLCEPNAIFD(ODAEBMCAAIM);
		}
		for (int i = 0; i < fALEJFKFJAB.ELOEFPBIGNP.Count; i++)
		{
			if (fALEJFKFJAB.ELOEFPBIGNP.get_Item(i) == AJOLKBDEEKI)
			{
				JCFBEKBMEJI.AFHDFIAFOOI.KKHCCCAPBOB(new List<FFIOJCLDDIG>
				{
					new FFIOJCLDDIG(IFMPPNOEGIK.Weapon, i, MEIPFEEBMBE.Ammo)
				});
				break;
			}
		}
	}

	protected override bool FEIBPPLPJJF()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void AIIBAAAOEDI()
	{
	}

	public CNHMKFGPFFE FEFCMDCNIAL(uint GLMHFKJLMDP, uint AFGIIBLMMGI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
		ODAEBMCAAIM = AFGIIBLMMGI;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		return this;
	}

	public CNHMKFGPFFE()
	{
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}

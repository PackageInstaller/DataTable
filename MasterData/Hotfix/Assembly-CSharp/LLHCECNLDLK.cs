using System;
using System.Runtime.CompilerServices;

public sealed class LLHCECNLDLK
{
	private NLILMJNEKPD FAJMKJMBNEK;

	private BAOKGOCAALM EGIKALJMJLG;

	[CompilerGenerated]
	private NLILMJNEKPD LOKGHCGLBJH__BackingField;

	[CompilerGenerated]
	private POCCCDAJGKG BHOFAJGBAAC__BackingField;

	[CompilerGenerated]
	private BAOKGOCAALM KCMNFGJKFIN__BackingField;

	public NLILMJNEKPD MKFKIGOPDGB
	{
		[CompilerGenerated]
		get
		{
			return LOKGHCGLBJH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOKGHCGLBJH__BackingField = value;
		}
	}

	public POCCCDAJGKG AOKHNOKFMIC
	{
		[CompilerGenerated]
		get
		{
			return BHOFAJGBAAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHOFAJGBAAC__BackingField = value;
		}
	}

	public BAOKGOCAALM ABJIMKGPDBK
	{
		[CompilerGenerated]
		get
		{
			return KCMNFGJKFIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCMNFGJKFIN__BackingField = value;
		}
	}

	public BAOKGOCAALM MLDPFJOOIAO => EGIKALJMJLG;

	public bool JMABBFMKMEF
	{
		get
		{
			if (ABJIMKGPDBK != null)
			{
				return ABJIMKGPDBK.MKBACBHADCP;
			}
			return false;
		}
	}

	public bool EJGAIKJDBGK()
	{
		if (MKFKIGOPDGB != NLILMJNEKPD.Edit || !ABJIMKGPDBK.MKBACBHADCP)
		{
			return false;
		}
		FAJMKJMBNEK = MKFKIGOPDGB;
		EGIKALJMJLG = ABJIMKGPDBK;
		MKFKIGOPDGB = NLILMJNEKPD.Saving;
		return true;
	}

	public bool ELCEMOJCLKK(POCCCDAJGKG DPDKCKMEOGP)
	{
		if (MKFKIGOPDGB != NLILMJNEKPD.Preview || !AOKHNOKFMIC.KBOKGHGIICP(DPDKCKMEOGP))
		{
			return false;
		}
		AOKHNOKFMIC = DPDKCKMEOGP;
		return true;
	}

	public bool LMPNHPDFABF()
	{
		if (MKFKIGOPDGB != NLILMJNEKPD.Preview)
		{
			return false;
		}
		ABJIMKGPDBK = AOKHNOKFMIC.CGFAJKMLKDE();
		MKFKIGOPDGB = NLILMJNEKPD.Edit;
		return true;
	}

	public bool GBBCLIOLOLP()
	{
		if (MKFKIGOPDGB != NLILMJNEKPD.Edit)
		{
			return false;
		}
		ABJIMKGPDBK = null;
		MKFKIGOPDGB = NLILMJNEKPD.Preview;
		return true;
	}

	public LLHCECNLDLK(POCCCDAJGKG MJCKAFAFJCH)
	{
		AOKHNOKFMIC = MJCKAFAFJCH ?? throw new ArgumentNullException("snapshot");
		MKFKIGOPDGB = NLILMJNEKPD.Preview;
	}

	public bool LHIBOAEHCMA()
	{
		if (MKFKIGOPDGB != NLILMJNEKPD.Saving)
		{
			return false;
		}
		MKFKIGOPDGB = FAJMKJMBNEK;
		EGIKALJMJLG = null;
		return true;
	}

	public bool GKCJBNCPILI(POCCCDAJGKG DPDKCKMEOGP)
	{
		if (MKFKIGOPDGB != NLILMJNEKPD.Saving || !AOKHNOKFMIC.KBOKGHGIICP(DPDKCKMEOGP))
		{
			return false;
		}
		AOKHNOKFMIC = DPDKCKMEOGP;
		ABJIMKGPDBK = ((FAJMKJMBNEK == NLILMJNEKPD.Edit) ? AOKHNOKFMIC.CGFAJKMLKDE() : null);
		EGIKALJMJLG = null;
		MKFKIGOPDGB = FAJMKJMBNEK;
		return true;
	}

	public bool GFMHIJCACFP(BAOKGOCAALM KCIPCCIDDNC)
	{
		if (MKFKIGOPDGB != NLILMJNEKPD.Preview || !KCIPCCIDDNC.MKBACBHADCP || !KCIPCCIDDNC.LGNFEBHGCHK(AOKHNOKFMIC))
		{
			return false;
		}
		FAJMKJMBNEK = MKFKIGOPDGB;
		EGIKALJMJLG = KCIPCCIDDNC;
		MKFKIGOPDGB = NLILMJNEKPD.Saving;
		return true;
	}

	public void ENGADFKMDHK()
	{
		ABJIMKGPDBK = null;
		EGIKALJMJLG = null;
		MKFKIGOPDGB = NLILMJNEKPD.Closed;
	}
}

using System.Collections.Generic;

public static class JLMMBKBOCMB
{
	private static readonly KLHLNPFLBCH[] IIMEAKKJOIH = new KLHLNPFLBCH[5]
	{
		KLHLNPFLBCH.Main,
		KLHLNPFLBCH.Side,
		KLHLNPFLBCH.FamousGun,
		KLHLNPFLBCH.Weekly,
		KLHLNPFLBCH.HunterRating
	};

	public static int BBMFBHBLPLO(PABGMDOBDPM DCNCKLOKFJM)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (float)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Not a type handle*/;
	}

	public static bool BBCLHECGAKJ(KLHLNPFLBCH PAPJDGEPNMB)
	{
		return CKMHKGEOJLO(PAPJDGEPNMB, LBKIEKEGODH.JIJMPHDCPLJ());
	}

	public static int LHLHEADHNPO(GHCJGELIJML MDANKFBCFDK, GHCJGELIJML KOKKONFAHHP)
	{
		if (MDANKFBCFDK == KOKKONFAHHP)
		{
			return 0;
		}
		if (MDANKFBCFDK == null)
		{
			return 1;
		}
		if (KOKKONFAHHP == null)
		{
			return -1;
		}
		int num = ANLECJJBPMN(MDANKFBCFDK.NLCEOGLCJCH).CompareTo(ANLECJJBPMN(KOKKONFAHHP.NLCEOGLCJCH));
		if (num != 0)
		{
			return num;
		}
		int num2 = BBMFBHBLPLO(MDANKFBCFDK.BFNMHCFDELN).CompareTo(BBMFBHBLPLO(KOKKONFAHHP.BFNMHCFDELN));
		if (num2 == 0)
		{
			return MDANKFBCFDK.NIGNAOPNOIE.CompareTo(KOKKONFAHHP.NIGNAOPNOIE);
		}
		return num2;
	}

	public static bool BGFHOEFAPMH()
	{
		return LBKIEKEGODH.JIJMPHDCPLJ() == DFBCCPBCCKC.HunterRating;
	}

	public static IEnumerable<KLHLNPFLBCH> IEBNBHEKILO()
	{
		return IIMEAKKJOIH;
	}

	public static string IAEDPHLJFEL(KLHLNPFLBCH PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			KLHLNPFLBCH.Main => HOMJKCMHFCE.OEFJKLGKDEC(2007009), 
			KLHLNPFLBCH.Side => HOMJKCMHFCE.OEFJKLGKDEC(2007010), 
			KLHLNPFLBCH.FamousGun => HOMJKCMHFCE.OEFJKLGKDEC(2019046), 
			KLHLNPFLBCH.Weekly => HOMJKCMHFCE.OEFJKLGKDEC(2019065), 
			KLHLNPFLBCH.HunterRating => HOMJKCMHFCE.OEFJKLGKDEC(2023001), 
			_ => HOMJKCMHFCE.OEFJKLGKDEC(2007009), 
		};
	}

	public static bool DLJNOJJPKNA(KLHLNPFLBCH PAPJDGEPNMB)
	{
		return ANLECJJBPMN(PAPJDGEPNMB) != int.MaxValue;
	}

	public static bool CKMHKGEOJLO(KLHLNPFLBCH PAPJDGEPNMB, DFBCCPBCCKC LPFJFOBLBHP)
	{
		return LPFJFOBLBHP switch
		{
			DFBCCPBCCKC.ShootingRange => false, 
			DFBCCPBCCKC.HunterRating => PAPJDGEPNMB == KLHLNPFLBCH.HunterRating, 
			DFBCCPBCCKC.Endgame => PAPJDGEPNMB == KLHLNPFLBCH.Endgame, 
			_ => true, 
		};
	}

	public static int ANLECJJBPMN(KLHLNPFLBCH PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			KLHLNPFLBCH.Main => 0, 
			KLHLNPFLBCH.Side => 1, 
			KLHLNPFLBCH.FamousGun => 2, 
			KLHLNPFLBCH.Weekly => 3, 
			KLHLNPFLBCH.HunterRating => 4, 
			_ => int.MaxValue, 
		};
	}
}

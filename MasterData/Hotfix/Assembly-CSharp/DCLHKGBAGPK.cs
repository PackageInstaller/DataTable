using System.Collections.Generic;

public class DCLHKGBAGPK
{
	public long PGLLCMFIALA;

	public long KDBBMNHAMFE;

	public DJNKOKAJJMF LIHPPLDIEKE;

	public DJNKOKAJJMF BJGELCAKBLD;

	public static bool JJNICLMDILM(KKLFNLOPMHB LJBGJCEBIFN)
	{
		if (LJBGJCEBIFN.NOEBBFMPKNK)
		{
			return true;
		}
		if (LJBGJCEBIFN.FKNGGGBAIJJ.Count > 1)
		{
			return true;
		}
		if (LJBGJCEBIFN.FKNGGGBAIJJ.get_Item(0).ACJMHPKJBKN(out var _))
		{
			return true;
		}
		return false;
	}

	public DCLHKGBAGPK()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private bool LLFJEAAPKFM(ONKINACNAPF GBKHEHMGGDJ, List<ONKINACNAPF> HFFCJAFLHFN, out long MDGKPNMCALN, out DJNKOKAJJMF INFCNOCOFKA)
	{
		MDGKPNMCALN = 0L;
		INFCNOCOFKA = default;
		if (GBKHEHMGGDJ.NOEBBFMPKNK)
		{
			MDGKPNMCALN = GBKHEHMGGDJ.IOCJINOCDKO.GPNEDNDNELJ;
			INFCNOCOFKA = GBKHEHMGGDJ.ACHFHANEPAA.CHAIHIMEKDB.Value.FCAIJKDEKHF;
			return true;
		}
		if (HFFCJAFLHFN.Count > 1)
		{
			ONKINACNAPF oNKINACNAPF = HFFCJAFLHFN.get_Item(1);
			MDGKPNMCALN = oNKINACNAPF.CCAGLCECIOB.GPNEDNDNELJ;
			INFCNOCOFKA = oNKINACNAPF.ACHFHANEPAA.BHOANNJHGPA;
			return true;
		}
		if (GBKHEHMGGDJ.ACJMHPKJBKN(out var CNMKPLPPBBL))
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CNMKPLPPBBL);
			MDGKPNMCALN = 0L;
			INFCNOCOFKA = dataById.BHOANNJHGPA;
			return true;
		}
		return false;
	}

	public void BFGDLCJNHGK(KKLFNLOPMHB CBJNHMPKKCN)
	{
		List<ONKINACNAPF> list = CBJNHMPKKCN.FKNGGGBAIJJ;
		ONKINACNAPF oNKINACNAPF = list.get_Item(0);
		PGLLCMFIALA = oNKINACNAPF.CCAGLCECIOB.GPNEDNDNELJ;
		LIHPPLDIEKE = oNKINACNAPF.ACHFHANEPAA.BHOANNJHGPA;
		if (LLFJEAAPKFM(oNKINACNAPF, list, out var MDGKPNMCALN, out var INFCNOCOFKA))
		{
			KDBBMNHAMFE = MDGKPNMCALN;
			BJGELCAKBLD = INFCNOCOFKA;
		}
		else
		{
			KDBBMNHAMFE = 0L;
			BJGELCAKBLD = default;
		}
	}
}

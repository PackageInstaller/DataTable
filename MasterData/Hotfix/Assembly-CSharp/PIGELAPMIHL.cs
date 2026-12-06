public class PIGELAPMIHL
{
	public ulong NFFKJPBFJEF;

	public string OCOOAOBGNGM;

	public string OFOCIOIBEPP;

	public static bool GHMPEKMPECH(POJIACKEABB MGBBGFCFODI, out PIGELAPMIHL MJHCEJLBFFA)
	{
		if (MGBBGFCFODI == null)
		{
			MJHCEJLBFFA = null;
			return false;
		}
		MJHCEJLBFFA = new PIGELAPMIHL();
		if (MGBBGFCFODI.DGECABPHGNP(POJIACKEABB.EGLBDHEOEBM.Debuff))
		{
			MJHCEJLBFFA.NFFKJPBFJEF = 2uL;
		}
		else
		{
			MJHCEJLBFFA.NFFKJPBFJEF = 1uL;
		}
		MJHCEJLBFFA.OCOOAOBGNGM = MGBBGFCFODI.BMCFLALCNDC.LOFOELMBDBM.EFBNCCHMFCE;
		MJHCEJLBFFA.OFOCIOIBEPP = MGBBGFCFODI.BMCFLALCNDC.HJANMMINPGN;
		return true;
	}

	public PIGELAPMIHL()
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

	public static bool GHMPEKMPECH(AMOLJFDNBBA GNHNOJGJINP, out PIGELAPMIHL MJHCEJLBFFA)
	{
		if (GNHNOJGJINP == null)
		{
			MJHCEJLBFFA = null;
			return false;
		}
		EAEGOBPPEJE dataById = LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(GNHNOJGJINP.BJHIGAPDGBP, ignoreEmpty: true);
		if (dataById == null)
		{
			MJHCEJLBFFA = null;
			return false;
		}
		MJHCEJLBFFA = new PIGELAPMIHL();
		MJHCEJLBFFA.NFFKJPBFJEF = dataById.NPHIFIMDPEA;
		MJHCEJLBFFA.OCOOAOBGNGM = GNHNOJGJINP.LOFOELMBDBM.EFBNCCHMFCE;
		MJHCEJLBFFA.OFOCIOIBEPP = GNHNOJGJINP.LOKLNIFDLHI;
		return true;
	}
}

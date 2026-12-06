public class KJKGEGGCPHB : LBLOGPKEDLI
{
	private uint CHPIGGGBLOG;

	public const string PKPHHOKOMNE = "DzEthnicTeleportMapTipSaveKey";

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool IHFGDHGIMHD(out string IHIJNGMLPPK)
	{
		IHIJNGMLPPK = string.Empty;
		if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF != NODFEJPDEFA.DzEthnic || CHPIGGGBLOG == 0)
		{
			return false;
		}
		BNLIPFPJANI dataById = LKPKEOCIFAI.EMDHGGNKHGL.GetDataById(CHPIGGGBLOG);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.PLGEBEDBPCK)
		{
			int iPHIGCPAMGO = GPBOAEFNIBK.EBKGCAEHMPK(dataById.HGFDJICAFFG);
			IHIJNGMLPPK = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(540072), HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO));
		}
		return dataById.PLGEBEDBPCK;
	}

	public KJKGEGGCPHB(BDMBBEEBBJP JFBOPDPJMIN)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 53;
		/*Error near IL_0004: Unknown opcode: 0xEC*/;
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(';');
		if (array.Length >= 1)
		{
			uint.TryParse(array[0], out CHPIGGGBLOG);
		}
	}
}

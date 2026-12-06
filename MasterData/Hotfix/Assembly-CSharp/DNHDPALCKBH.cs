using System.Collections.Generic;
using CommonFrameWork;

public class DNHDPALCKBH
{
	public static int CDEDAPAFMPH = 9999999;

	private uint HJHDBGNNLJO;

	private uint GIJDFHKGHDN;

	private uint EMLDFNOFMEA;

	private uint MMDFDGBPGMD;

	private uint FIFDALEFCLO;

	private uint FJAFCMHMDML;

	private int EHKAFKNKJII;

	public int AAOHBNFKMJI;

	private List<PlatformJumpLevelData> AMHLDHDOOGH;

	private List<PlatformJumpEnemyData> FHPOECNABDE;

	private List<PlatformJumpPlatformData> CLKCPAEDJGD;

	private List<PlatformJumpItemData> BHMONAFFPMO;

	private float BOOHBIOAAAG;

	private float HFOPGCABNLN;

	private float PBEMCGMPMGP;

	private float MKNMEFPJBKM;

	private float DBGOHPPACMH;

	private int PMEBPJCLHNB;

	private int AIAPENFEAAE;

	private int DDGGCHCMFII;

	public int FICLFAHNAIA => (int)FJAFCMHMDML;

	public List<PlatformJumpLevelData> NDMDIHEJLJG => AMHLDHDOOGH;

	public List<PlatformJumpEnemyData> AINOPPLJECJ => FHPOECNABDE;

	public List<PlatformJumpPlatformData> JALNGFKPLBL => CLKCPAEDJGD;

	public List<PlatformJumpItemData> FCKAPEBPDPN => BHMONAFFPMO;

	public float AKEGIHJCKAB => BOOHBIOAAAG;

	public float MPMPMAPIMII => HFOPGCABNLN;

	public float NGJLOIIJJAK => PBEMCGMPMGP;

	public float INDPIOCIFLH => MKNMEFPJBKM;

	public float HIAHGNABPJN => DBGOHPPACMH;

	public int PKMLGFDLMBC => PMEBPJCLHNB;

	public int FCBLKBFHOKC => AIAPENFEAAE;

	public int KIILDNCEMJE => DDGGCHCMFII;

	public DNHDPALCKBH()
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

	public void LPGHBBNLIFA()
	{
		uint num = Singleton<JBNKCOEAHKC>.Instance.KJCIKGFCDEP;
		if (num == 0)
		{
			num = 3001u;
		}
		DGLHHGFKGIJ dataById = LKPKEOCIFAI.IMKOKGEOHDF.GetDataById(num);
		if (dataById != null)
		{
			HJHDBGNNLJO = dataById.HJHDBGNNLJO;
			GIJDFHKGHDN = dataById.GIJDFHKGHDN;
			EMLDFNOFMEA = dataById.EMLDFNOFMEA;
			MMDFDGBPGMD = dataById.GIIJHDAGFBA;
			FIFDALEFCLO = dataById.FIFDALEFCLO;
			AAOHBNFKMJI = (int)dataById.BMGGDOGOJOC;
		}
		AMHLDHDOOGH = new List<PlatformJumpLevelData>();
		ANLGPEAPBHA dataById2 = LKPKEOCIFAI.DCFAJANNMLG.GetDataById(FIFDALEFCLO);
		if (dataById2 != null)
		{
			foreach (uint item in dataById2.BJHIGAPDGBP)
			{
				MGADJOFNCLE dataById3 = LKPKEOCIFAI.MNDJCFIMFHL.GetDataById(item);
				if (dataById3 != null && dataById3.FIFDALEFCLO == FIFDALEFCLO)
				{
					AMHLDHDOOGH.Add(new PlatformJumpLevelData(dataById3, (int)dataById3.MDMLKEHJMAF));
				}
			}
		}
		AMHLDHDOOGH.Sort();
		for (int i = 0; i < AMHLDHDOOGH.Count; i++)
		{
			EHKAFKNKJII += AMHLDHDOOGH.get_Item(i).phaseHeight;
			AMHLDHDOOGH.get_Item(i).phaseHeight = EHKAFKNKJII;
		}
		for (int j = 0; j < LKPKEOCIFAI.HMHMDCCHBFI.Count; j++)
		{
			if (LKPKEOCIFAI.HMHMDCCHBFI.GetDataByIndex(j).HJHDBGNNLJO == HJHDBGNNLJO)
			{
				LPPIMBHABNG dataByIndex = LKPKEOCIFAI.HMHMDCCHBFI.GetDataByIndex(j);
				BOOHBIOAAAG = (float)dataByIndex.GKLIAEHJENM;
				HFOPGCABNLN = (float)dataByIndex.BEJAGNIPPLE;
				PBEMCGMPMGP = (float)dataByIndex.HIOEPMFLIEE;
				MKNMEFPJBKM = (float)dataByIndex.OMBHGLCCMJH;
				DBGOHPPACMH = (float)dataByIndex.PGEEJMHDHCC;
				PMEBPJCLHNB = (int)dataByIndex.GEAEKJHBNLA;
				AIAPENFEAAE = (int)dataByIndex.PMJJNIILGMI;
				DDGGCHCMFII = (int)dataByIndex.CIEPODIAKLI;
				break;
			}
		}
		FHPOECNABDE = new List<PlatformJumpEnemyData>();
		for (int k = 0; k < LKPKEOCIFAI.DMECHMKJJJH.Count; k++)
		{
			if (LKPKEOCIFAI.DMECHMKJJJH.GetDataByIndex(k).GIIJHDAGFBA == MMDFDGBPGMD)
			{
				FHPOECNABDE.Add(new PlatformJumpEnemyData(LKPKEOCIFAI.DMECHMKJJJH.GetDataByIndex(k)));
			}
		}
		CLKCPAEDJGD = new List<PlatformJumpPlatformData>();
		for (int l = 0; l < LKPKEOCIFAI.IKLJLCMALDO.Count; l++)
		{
			if (LKPKEOCIFAI.IKLJLCMALDO.GetDataByIndex(l).GIJDFHKGHDN == GIJDFHKGHDN)
			{
				CLKCPAEDJGD.Add(new PlatformJumpPlatformData(LKPKEOCIFAI.IKLJLCMALDO.GetDataByIndex(l)));
			}
		}
		BHMONAFFPMO = new List<PlatformJumpItemData>();
		for (int m = 0; m < LKPKEOCIFAI.LCLIHIBLPDC.Count; m++)
		{
			if (LKPKEOCIFAI.LCLIHIBLPDC.GetDataByIndex(m).EMLDFNOFMEA == EMLDFNOFMEA)
			{
				BHMONAFFPMO.Add(new PlatformJumpItemData(LKPKEOCIFAI.LCLIHIBLPDC.GetDataByIndex(m)));
			}
		}
	}
}

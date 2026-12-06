using System.Collections.Generic;
using CommonFrameWork;
using LobbyMinigame.PlatformJump;

public class AOGLCHJDKLP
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

	private List<LobbyPlatformJumpLevelData> AMHLDHDOOGH;

	private List<LobbyPlatformJumpEnemyData> FHPOECNABDE;

	private List<LobbyMinigame.PlatformJump.PlatformJumpPlatformData> CLKCPAEDJGD;

	private List<LobbyPlatformJumpItemData> BHMONAFFPMO;

	private float BOOHBIOAAAG;

	private float HFOPGCABNLN;

	private float PBEMCGMPMGP;

	private float MKNMEFPJBKM;

	private float DBGOHPPACMH;

	private int PMEBPJCLHNB;

	private int AIAPENFEAAE;

	private int DDGGCHCMFII;

	public int FICLFAHNAIA => (int)FJAFCMHMDML;

	public List<LobbyPlatformJumpLevelData> NDMDIHEJLJG => AMHLDHDOOGH;

	public List<LobbyPlatformJumpEnemyData> AINOPPLJECJ => FHPOECNABDE;

	public List<LobbyMinigame.PlatformJump.PlatformJumpPlatformData> JALNGFKPLBL => CLKCPAEDJGD;

	public List<LobbyPlatformJumpItemData> FCKAPEBPDPN => BHMONAFFPMO;

	public float AKEGIHJCKAB => BOOHBIOAAAG;

	public float MPMPMAPIMII => HFOPGCABNLN;

	public float NGJLOIIJJAK => PBEMCGMPMGP;

	public float INDPIOCIFLH => MKNMEFPJBKM;

	public float HIAHGNABPJN => DBGOHPPACMH;

	public int PKMLGFDLMBC => PMEBPJCLHNB;

	public int FCBLKBFHOKC => AIAPENFEAAE;

	public int KIILDNCEMJE => DDGGCHCMFII;

	public AOGLCHJDKLP()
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
		uint num = Singleton<NBKALKLCGJC>.Instance.KJCIKGFCDEP;
		if (num == 0)
		{
			num = 3001u;
		}
		NPPEDAMPGMG dataById = LKPKEOCIFAI.LLJNGPNJFCB.GetDataById(num);
		HJHDBGNNLJO = dataById.HJHDBGNNLJO;
		GIJDFHKGHDN = dataById.GIJDFHKGHDN;
		EMLDFNOFMEA = dataById.EMLDFNOFMEA;
		MMDFDGBPGMD = dataById.GIIJHDAGFBA;
		FIFDALEFCLO = dataById.FIFDALEFCLO;
		AAOHBNFKMJI = (int)dataById.BMGGDOGOJOC;
		AMHLDHDOOGH = new List<LobbyPlatformJumpLevelData>();
		GMNIKKKELPH dataById2 = LKPKEOCIFAI.KNKGNHNEKAG.GetDataById(FIFDALEFCLO);
		if (dataById2 != null)
		{
			foreach (uint item in dataById2.BJHIGAPDGBP)
			{
				IJHJNBEFEOA dataById3 = LKPKEOCIFAI.MOJECCAABEM.GetDataById(item);
				if (dataById3 != null && dataById3.FIFDALEFCLO == FIFDALEFCLO)
				{
					AMHLDHDOOGH.Add(new LobbyPlatformJumpLevelData(dataById3, (int)dataById3.MDMLKEHJMAF));
				}
			}
		}
		AMHLDHDOOGH.Sort();
		for (int i = 0; i < AMHLDHDOOGH.Count; i++)
		{
			EHKAFKNKJII += AMHLDHDOOGH.get_Item(i).phaseHeight;
			AMHLDHDOOGH.get_Item(i).phaseHeight = EHKAFKNKJII;
		}
		for (int j = 0; j < LKPKEOCIFAI.PAMNPNKCHFJ.Count; j++)
		{
			if (LKPKEOCIFAI.PAMNPNKCHFJ.GetDataByIndex(j).HJHDBGNNLJO == HJHDBGNNLJO)
			{
				KIMAKJIBDFO dataByIndex = LKPKEOCIFAI.PAMNPNKCHFJ.GetDataByIndex(j);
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
		FHPOECNABDE = new List<LobbyPlatformJumpEnemyData>();
		for (int k = 0; k < LKPKEOCIFAI.EHDHPGDDHDF.Count; k++)
		{
			if (LKPKEOCIFAI.EHDHPGDDHDF.GetDataByIndex(k).GIIJHDAGFBA == MMDFDGBPGMD)
			{
				FHPOECNABDE.Add(new LobbyPlatformJumpEnemyData(LKPKEOCIFAI.EHDHPGDDHDF.GetDataByIndex(k)));
			}
		}
		CLKCPAEDJGD = new List<LobbyMinigame.PlatformJump.PlatformJumpPlatformData>();
		for (int l = 0; l < LKPKEOCIFAI.IPPLDOKDDOA.Count; l++)
		{
			if (LKPKEOCIFAI.IPPLDOKDDOA.GetDataByIndex(l).GIJDFHKGHDN == GIJDFHKGHDN)
			{
				CLKCPAEDJGD.Add(new LobbyMinigame.PlatformJump.PlatformJumpPlatformData(LKPKEOCIFAI.IPPLDOKDDOA.GetDataByIndex(l)));
			}
		}
		BHMONAFFPMO = new List<LobbyPlatformJumpItemData>();
		for (int m = 0; m < LKPKEOCIFAI.HLGAEGEKNPF.Count; m++)
		{
			if (LKPKEOCIFAI.HLGAEGEKNPF.GetDataByIndex(m).EMLDFNOFMEA == EMLDFNOFMEA)
			{
				BHMONAFFPMO.Add(new LobbyPlatformJumpItemData(LKPKEOCIFAI.HLGAEGEKNPF.GetDataByIndex(m)));
			}
		}
	}
}

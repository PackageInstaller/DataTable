using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using FogOfWarRenderer;
using GF2.FixedMath;
using GF2.Message;
using LogEngine;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIIJFJBGHPE : PFBMJGNNMAN
{
	public enum COLPDHOGCCB
	{
		Player,
		Camera
	}

	[CompilerGenerated]
	private bool NPPJFNFFAFO__BackingField;

	public DANJHABIJCJ AEKBDIMOAIJ = new DANJHABIJCJ();

	private HashSet<MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO> DLFHABIHLPD = new HashSet<MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO>();

	public Dictionary<NDEFOAFPFPE, int> LDPDLLHBDHN = new Dictionary<NDEFOAFPFPE, int>(4);

	public Dictionary<uint, int> PBPJLMJDHGM = new Dictionary<uint, int>(4);

	private Camera[] GADNDAPIEHJ;

	private DNJBEJGCEKM MFBKCBIJMFF = new DNJBEJGCEKM(1000070u, Time.deltaTime);

	[CompilerGenerated]
	private bool CBPKFILIEEO__BackingField;

	[CompilerGenerated]
	private bool NLEJHCIBAFO__BackingField;

	[CompilerGenerated]
	private long LMKIJCKGFGE__BackingField;

	[CompilerGenerated]
	private long HDPAAHEMLPA__BackingField;

	private Camera CHDILGJOOFN;

	private Camera DAKLEAABHML;

	[CompilerGenerated]
	private MICJOAPKCJA MCHGEGALKBO__BackingField;

	[CompilerGenerated]
	private bool JIILOGFDJOE__BackingField;

	[CompilerGenerated]
	private bool MJBICFJHODA__BackingField;

	[CompilerGenerated]
	private BDMBBEEBBJP KBNLMHIBCGI__BackingField;

	private global::DFHHEIPCLNI<MPHOFODGKPA> HCHBDMCIJFP;

	private HashSet<LIBKHDKBKHE> EGFOGJAELMD = new HashSet<LIBKHDKBKHE>
	{
		LIBKHDKBKHE.BattleRoom,
		LIBKHDKBKHE.BossRoom,
		LIBKHDKBKHE.PoisonGasRoom
	};

	[CompilerGenerated]
	private Dictionary<LIBKHDKBKHE, bool> BHFJDEAHGII__BackingField = new Dictionary<LIBKHDKBKHE, bool>();

	[CompilerGenerated]
	private Dictionary<LIBKHDKBKHE, OGIFCNEAKHI> CABNBAHCHAN__BackingField = new Dictionary<LIBKHDKBKHE, OGIFCNEAKHI>();

	private Dictionary<uint, Vector2Int[]> GEHJCOJGHGI = new Dictionary<uint, Vector2Int[]>();

	private Material IGOMIBMHPKG;

	private Material HJAKAAIIKLE;

	private Gradient CCBECDNBDFO;

	private Gradient ANCJGFIIAOK;

	private GameObject MGMNBEIIDGM;

	private RectTransform[] OIIJENLNPLF;

	private int JGJIKNJOIBN;

	private Stack<DarkAimTargetMono> DIMHJAOKPGC;

	private Dictionary<uint, DarkAimTargetMono> CIAFEOHEMML;

	private int EFNIOLIBBKP = 6;

	private Transform IIOABMACGMK;

	private GameObject HMHAAGPONJL;

	private const string AHKIKHCBNIF = "_ObstacleRoot";

	private const string KKPHFMNBBAN = "HighLands";

	private List<GameObject> LFKEKCGBDDC = new List<GameObject>();

	private List<GameObject> MNAJCPHIEGD = new List<GameObject>();

	private List<GameObject> LFFLBFODFBI = new List<GameObject>();

	[CompilerGenerated]
	private int JCOGNEJJOGC__BackingField;

	private COLPDHOGCCB HAEHLOIDEGJ;

	public bool CONEILLICCH
	{
		[CompilerGenerated]
		get
		{
			return NPPJFNFFAFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NPPJFNFFAFO__BackingField = value;
		}
	}

	public bool HEAKCNOGKAG
	{
		get
		{
			if (CONEILLICCH)
			{
				return DMAIBPDOCDD.DBHMFICPLEC.HONHLOHHEBI == PPAEFAOFABP.Normal;
			}
			return false;
		}
	}

	public fix64 GJIOAGGGBPM => AEKBDIMOAIJ.DHJPNEAFOLG;

	public fix64 AOBEHBNJFHP => fix64.MEKONCAOKFG(AEKBDIMOAIJ.AOBEHBNJFHP);

	public fix64 HOBGCEDDOFM => fix64.MEKONCAOKFG(AEKBDIMOAIJ.HOBGCEDDOFM);

	public bool PJANHPOPIKE
	{
		[CompilerGenerated]
		get
		{
			return CBPKFILIEEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CBPKFILIEEO__BackingField = value;
		}
	}

	public bool KBJEEOMGKAI
	{
		[CompilerGenerated]
		get
		{
			return NLEJHCIBAFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLEJHCIBAFO__BackingField = value;
		}
	}

	public long GEAJBOAMMFL
	{
		[CompilerGenerated]
		get
		{
			return LMKIJCKGFGE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LMKIJCKGFGE__BackingField = value;
		}
	}

	public long LDMKMHCMFFG
	{
		[CompilerGenerated]
		get
		{
			return HDPAAHEMLPA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HDPAAHEMLPA__BackingField = value;
		}
	}

	private Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public Camera IDIFDAKBCOE => NKKIJGDCLGA.NKAPEHMHMDB;

	public MICJOAPKCJA MICJOAPKCJA
	{
		[CompilerGenerated]
		get
		{
			return MCHGEGALKBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCHGEGALKBO__BackingField = value;
		}
	}

	public bool INJGIONHOLP
	{
		[CompilerGenerated]
		get
		{
			return JIILOGFDJOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JIILOGFDJOE__BackingField = value;
		}
	}

	public bool MCDPOOHIEMG
	{
		[CompilerGenerated]
		get
		{
			return MJBICFJHODA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MJBICFJHODA__BackingField = value;
		}
	}

	public BDMBBEEBBJP JAKIJKNIFLO
	{
		[CompilerGenerated]
		get
		{
			return KBNLMHIBCGI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBNLMHIBCGI__BackingField = value;
		}
	}

	public Dictionary<LIBKHDKBKHE, bool> PHDFOOBHLFM
	{
		[CompilerGenerated]
		get
		{
			return BHFJDEAHGII__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHFJDEAHGII__BackingField = value;
		}
	}

	public Dictionary<LIBKHDKBKHE, OGIFCNEAKHI> JKFIPFJALEC
	{
		[CompilerGenerated]
		get
		{
			return CABNBAHCHAN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CABNBAHCHAN__BackingField = value;
		}
	}

	public int HMBEICINMEP
	{
		[CompilerGenerated]
		get
		{
			return JCOGNEJJOGC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCOGNEJJOGC__BackingField = value;
		}
	}

	public Vector3 HGIKCDLBACE => HAEHLOIDEGJ switch
	{
		COLPDHOGCCB.Player => BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.CBCJEDEKIHO, 
		COLPDHOGCCB.Camera => DMAIBPDOCDD.LHPMBLEIAIJ.CKNFLGHLLOF(), 
		_ => Vector3.zero, 
	};

	public float JJDEKHBHJII(BDMBBEEBBJP ACCGGGPIHAM, BDMBBEEBBJP FMDHHEJLPML, bool JHHDGEAOBGG = false)
	{
		Vector3 a = ACCGGGPIHAM.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 b = FMDHHEJLPML.COAJIAIFHLN.NNIKPDKALCI;
		if (JHHDGEAOBGG)
		{
			a = new Vector3(a.x, 0f, a.z);
			b = new Vector3(b.x, 0f, b.z);
		}
		return Vector3.Distance(a, b);
	}

	public void PKFLGKCBHPG()
	{
		foreach (MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO item in DLFHABIHLPD)
		{
			MMPMEHFGKDJ(KCILNKKMMAA: false, item);
		}
	}

	public Dictionary<NDEFOAFPFPE, int> BNLONOOIAMJ()
	{
		return LDPDLLHBDHN;
	}

	public bool IGOOMMNLPBN(int BBPAHHBLJEC)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool BJOCDONIKOC()
	{
		return DLFHABIHLPD.Count > 0;
	}

	private DarkAimTargetMono FGDMLOPAJEJ()
	{
		DarkAimTargetMono darkAimTargetMono = null;
		if (DIMHJAOKPGC.Count > 0)
		{
			return DIMHJAOKPGC.Pop();
		}
		return ADEOLBBMMAF();
	}

	public TimeSpan PIEILFNKLGJ()
	{
		long num = DMAIBPDOCDD.LIIIFJKJDEC.LHBHOPPFPMG();
		long num2 = GEAJBOAMMFL;
		if (num2 < num)
		{
			return TimeSpan.Zero;
		}
		return TimeSpan.FromMilliseconds(num2 - num);
	}

	public void MGNIJOEIAEL(bool PIEJCMLCBBL)
	{
		KBJEEOMGKAI = PIEJCMLCBBL;
		Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		if (PIEJCMLCBBL)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110041u, null);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110042u, null);
		}
		LIHEBDCCIIL(PIEJCMLCBBL);
		if (HCHBDMCIJFP != null)
		{
			HCHBDMCIJFP.KBJEEOMGKAI(PIEJCMLCBBL);
		}
		if (KBJEEOMGKAI)
		{
			ushort num = OEOECJDKKGM.PNLPOAPCPPF(MICJOAPKCJA.MKOFJDNGCCE);
			ushort num2 = OEOECJDKKGM.MGPCLHCKCHA(MICJOAPKCJA.MKOFJDNGCCE);
			float x = (float)(int)num * 1.8f;
			float y = (float)(int)num2 * 1.8f;
			Rect rect = new Rect(new Vector2(x, y), new Vector2((float)MICJOAPKCJA.MDLJCPCEJCM * 1.8f, (float)MICJOAPKCJA.JNMGEKPDOCF * 1.8f));
			FOWRenderer.IMEHFOJFKKB?.LENBBONGEKA?.ForceSetVisibleRect(rect);
		}
		else
		{
			FOWRenderer.IMEHFOJFKKB?.LENBBONGEKA?.LockMapData(value: false);
		}
	}

	private void IELFCGJGKIH()
	{
		if (CIAFEOHEMML != null)
		{
			foreach (DarkAimTargetMono value in CIAFEOHEMML.Values)
			{
				value.KCMBLJEFCKF();
			}
		}
		CCBECDNBDFO = null;
		ANCJGFIIAOK = null;
		CIAFEOHEMML = null;
		DIMHJAOKPGC = null;
		if (MGMNBEIIDGM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MGMNBEIIDGM);
			MGMNBEIIDGM = null;
		}
		OIIJENLNPLF = null;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HMHAAGPONJL);
		HMHAAGPONJL = null;
	}

	public string BOCKDOMGLFO()
	{
		return DPFEKEEHNJD(LDMKMHCMFFG, DMAIBPDOCDD.LIIIFJKJDEC.LHBHOPPFPMG());
	}

	public int IKLGCNDLEOE(uint NDGGGPKPBAF = 0u)
	{
		int value = 0;
		if (NDGGGPKPBAF != 0)
		{
			PBPJLMJDHGM.TryGetValue(NDGGGPKPBAF, out value);
		}
		else
		{
			foreach (KeyValuePair<uint, int> item in PBPJLMJDHGM)
			{
				value += item.Value;
			}
		}
		return value;
	}

	public void KMBGNCLHONI(BDMBBEEBBJP JENCAPAELCK)
	{
		if (JENCAPAELCK != null && CIAFEOHEMML != null)
		{
			if (CIAFEOHEMML.TryGetValue(JENCAPAELCK.JIKEGFMPGMP, out var value))
			{
				value.KCMBLJEFCKF();
				DIMHJAOKPGC.Push(value);
				CIAFEOHEMML.Remove(JENCAPAELCK.JIKEGFMPGMP);
			}
			else
			{
				Debug.LogError("............???不存在..........");
			}
		}
	}

	public void ANFLDELCKPB()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < LFKEKCGBDDC.Count; i++)
		{
			Collider[] componentsInChildren = LFKEKCGBDDC.get_Item(i).GetComponentsInChildren<Collider>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				list.Add(componentsInChildren[j].gameObject);
			}
		}
		DMAIBPDOCDD.ECDIGPCFGFD.LPGHBBNLIFA(list.ToArray());
	}

	public override void FLEEKHBILKG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000009u, ADPGECBFCEN);
	}

	public Vector2 NLALKPGGFMI(Vector3 HIBJHKBGELE, RectTransform ENJJOABNCPO)
	{
		Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(HIBJHKBGELE);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(ENJJOABNCPO, vector, NPDMJDHNAMK, out var localPoint);
		return localPoint;
	}

	private void NEPKKBADHNH(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO CLPIBAHMDDP)
	{
		DLFHABIHLPD.Add(CLPIBAHMDDP);
	}

	private void LIHEBDCCIIL(bool ECACABAAFDJ)
	{
		foreach (GameObject item in LFKEKCGBDDC)
		{
			item?.SetActive(!ECACABAAFDJ);
		}
		foreach (GameObject item2 in LFFLBFODFBI)
		{
			item2?.SetActive(ECACABAAFDJ);
		}
		foreach (GameObject item3 in MNAJCPHIEGD)
		{
			item3?.SetActive(ECACABAAFDJ);
		}
	}

	public void PHHEOCJFNOP(DGKGADOHDMJ GLIIBAEAADG)
	{
		LIBKHDKBKHE key = GLIIBAEAADG.OFDHGCNOHGB;
		if (PHDFOOBHLFM.ContainsKey(key))
		{
			PHDFOOBHLFM.set_Item(key, false);
		}
		if (JKFIPFJALEC.TryGetValue(key, out var value))
		{
			value.EMLMMKOILKG();
		}
	}

	public void FMACPHOOEBB(MICJOAPKCJA EOIBBLGHGIA)
	{
		MICJOAPKCJA = EOIBBLGHGIA;
		MCDPOOHIEMG = false;
		INJGIONHOLP = false;
		HMBEICINMEP = EOIBBLGHGIA.IDCDOBMGOKG;
		switch (MICJOAPKCJA.HLPFBCFMBNI.DefendCase)
		{
		case SLGInfo.DefendOneofCase.DefendUser:
			MCDPOOHIEMG = DebugCenter.Instance.DarkZonePlayMode.Equals(GGKJNKLDCAO.SLG_SINGLEROUND_ROLE);
			INJGIONHOLP = true;
			break;
		case SLGInfo.DefendOneofCase.Monster:
			JAKIJKNIFLO = DMAIBPDOCDD.CNEGNMJOJDI.KDJIPLJHKBK(MICJOAPKCJA.HLPFBCFMBNI.Monster.MonsterId);
			INJGIONHOLP = NLOKAAFENBE.AHBKKJKMKOM(MICJOAPKCJA.HLPFBCFMBNI.Monster.MonsterId) == 1;
			MCDPOOHIEMG = false;
			break;
		default:
			MCDPOOHIEMG = false;
			break;
		}
	}

	public void BAAMFICBLAL(bool KLLBNEAPIKC)
	{
		if (KLLBNEAPIKC)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		}
		else
		{
			foreach (MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO item in DLFHABIHLPD)
			{
				MMPMEHFGKDJ(KCILNKKMMAA: true, item);
			}
		}
		PJANHPOPIKE = KLLBNEAPIKC;
	}

	public void LNDAJBNIDLB(PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.FAFANLDCEPD ENHEOCCLBLO)
	{
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(ENHEOCCLBLO.BJHIGAPDGBP, out var PLJIMODMACH))
		{
			PLJIMODMACH.IPKPAKLGPGH.HCLOOCDIAPE(ENHEOCCLBLO.OCBKOKIHDOB, ENHEOCCLBLO);
		}
	}

	private void COJDDFANOPK(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO CLPIBAHMDDP)
	{
		DLFHABIHLPD.Remove(CLPIBAHMDDP);
	}

	public void NLMKFNPGECD(GameObject HFNCIPOOOEG)
	{
		LFKEKCGBDDC.Add(HFNCIPOOOEG);
	}

	public void PCHPNLAJGDP(ulong FJLPDJOIEAI, bool BMLCEHJNMJD)
	{
		if (HCHBDMCIJFP != null)
		{
			HCHBDMCIJFP.ALCHAHNNKFM(FJLPDJOIEAI, BMLCEHJNMJD);
		}
	}

	private Material BFJFHIPEICK(bool CBMJLKEJOJI)
	{
		if (!CBMJLKEJOJI)
		{
			return HJAKAAIIKLE;
		}
		return IGOMIBMHPKG;
	}

	public void HCEBGCEFIFD(SLGInfo HLPFBCFMBNI, bool BMLCEHJNMJD)
	{
		if (HCHBDMCIJFP == null)
		{
			HCHBDMCIJFP = new global::DFHHEIPCLNI<MPHOFODGKPA>();
		}
		int kHBJPMGNHOC = OEOECJDKKGM.PNLPOAPCPPF(HLPFBCFMBNI.Point);
		int lGDGJGJDDOA = OEOECJDKKGM.MGPCLHCKCHA(HLPFBCFMBNI.Point);
		int x = (int)HLPFBCFMBNI.X;
		int y = (int)HLPFBCFMBNI.Y;
		HCHBDMCIJFP.NLKGGJJNMNM(kHBJPMGNHOC, lGDGJGJDDOA, x, y, HLPFBCFMBNI.AttackUser.Uid, BMLCEHJNMJD);
	}

	public uint FFEEEDMMDNO()
	{
		if (MICJOAPKCJA == null)
		{
			return 0u;
		}
		return NLOKAAFENBE.OAIBCANHFCM(MICJOAPKCJA.HLPFBCFMBNI.Monster.MonsterId);
	}

	public bool APILLHCGNJF(BDMBBEEBBJP EIPIMJNNHOG)
	{
		Vector3 position = EIPIMJNNHOG.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(position);
		if (vector.x > 0f && vector.y > 0f && vector.x < (float)Screen.width && vector.y < (float)Screen.height)
		{
			return true;
		}
		return false;
	}

	public bool CPFIKNHOLPH(Vector3 AJHMFELMFFM, Vector3 OGAJLHKNJOB, Vector3 PLBJLNMMDCI)
	{
		if (AJHMFELMFFM.x <= PLBJLNMMDCI.x && PLBJLNMMDCI.x <= OGAJLHKNJOB.x && AJHMFELMFFM.y <= PLBJLNMMDCI.y && PLBJLNMMDCI.y <= OGAJLHKNJOB.y && AJHMFELMFFM.z <= PLBJLNMMDCI.z)
		{
			return PLBJLNMMDCI.z <= OGAJLHKNJOB.z;
		}
		return false;
	}

	public void NMNEMPODFOE(fix64 LMPKNNDBFFF, int LCHEENAAGGA)
	{
		AEKBDIMOAIJ.NMNEMPODFOE(LMPKNNDBFFF, LCHEENAAGGA);
	}

	private DarkAimTargetMono ADEOLBBMMAF()
	{
		GameObject gameObject = new GameObject("AimHelper");
		gameObject.transform.parent = DarkGameRoot.Ins.OtherRoot.transform;
		gameObject.transform.localEulerAngles = Vector3.zero;
		gameObject.transform.localPosition = Vector3.zero;
		DarkAimTargetMono darkAimTargetMono = gameObject.AddComponent<DarkAimTargetMono>();
		darkAimTargetMono.LPGHBBNLIFA(UnityEngine.Object.Instantiate(HMHAAGPONJL, IIOABMACGMK).GetComponent<RectTransform>());
		return darkAimTargetMono;
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		MGNIJOEIAEL(PIEJCMLCBBL: true);
	}

	public void NPGJOLGAIPL(DGKGADOHDMJ GLIIBAEAADG)
	{
		LIBKHDKBKHE lIBKHDKBKHE = GLIIBAEAADG.OFDHGCNOHGB;
		if (EGFOGJAELMD.Contains(lIBKHDKBKHE) && (!GLIIBAEAADG.GOJEBGBGHFL() || (lIBKHDKBKHE != LIBKHDKBKHE.BattleRoom && lIBKHDKBKHE != LIBKHDKBKHE.BossRoom)) && !(PHDFOOBHLFM.TryGetValue(lIBKHDKBKHE, out var value) & value))
		{
			if (!JKFIPFJALEC.TryGetValue(lIBKHDKBKHE, out var value2))
			{
				value2 = new OGIFCNEAKHI(lIBKHDKBKHE);
				JKFIPFJALEC.Add(lIBKHDKBKHE, value2);
				PHDFOOBHLFM.Add(lIBKHDKBKHE, value: false);
			}
			value2.GIHFCMGBOGI(GLIIBAEAADG.AONBOMAEOHM, GLIIBAEAADG.NPGHDHCADLC, GLIIBAEAADG.IPECNGCHNGO, GLIIBAEAADG.FEJKEEJAKIO);
			PHDFOOBHLFM.set_Item(lIBKHDKBKHE, true);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object data) =>
			{
				DMAIBPDOCDD.CNEGNMJOJDI?.PHHEOCJFNOP(data as DGKGADOHDMJ);
			}, GLIIBAEAADG);
		}
	}

	private void EOMNGBMCPDF(DHIAMOMOGMN IHIJNGMLPPK)
	{
		LDPDLLHBDHN.Clear();
		foreach (uint key in IHIJNGMLPPK.DFECHPCBDMP.Keys)
		{
			LDPDLLHBDHN.Add(PNOCAGFGFKB.HIFFMKNCNPH(key), IHIJNGMLPPK.DFECHPCBDMP[key]);
		}
	}

	public void MMPMEHFGKDJ(bool KCILNKKMMAA, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO CLPIBAHMDDP)
	{
		ICGIBJMKKJL.JDBICMFCDPD("[DzTimeFlag]Set time flag {0} = {1}", CLPIBAHMDDP.ToString(), KCILNKKMMAA);
		AEKBDIMOAIJ.OCIDDLNBBJF(KCILNKKMMAA, CLPIBAHMDDP);
		if (KCILNKKMMAA)
		{
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.MMPMEHFGKDJ(CLPIBAHMDDP, null, null);
			NEPKKBADHNH(CLPIBAHMDDP);
		}
		else
		{
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.IDNLJPAIDBM(CLPIBAHMDDP, null, null);
			COJDDFANOPK(CLPIBAHMDDP);
		}
	}

	public void EPCECPPLHCO(COLPDHOGCCB GDOKHMHOCKH)
	{
		HAEHLOIDEGJ = GDOKHMHOCKH;
	}

	public override void NICOKPIEMHN()
	{
		CONEILLICCH = false;
		LPODCIIGHID.GGBAEPMBPOH<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, EOMNGBMCPDF, FPDPCLKGMJF.Main);
		DMAIBPDOCDD.AOMCEGAEPMB?.KGMHJINBNED();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000009u, ADPGECBFCEN);
		IELFCGJGKIH();
		HCHBDMCIJFP?.BGEOHDGJPOC();
		HCHBDMCIJFP = null;
		if (JKFIPFJALEC != null)
		{
			foreach (OGIFCNEAKHI value in JKFIPFJALEC.Values)
			{
				value.BGEOHDGJPOC();
			}
		}
		GADNDAPIEHJ = null;
	}

	public void DPKIFEBIKEK(long PBJMDCFEFIA)
	{
		LDMKMHCMFFG = PBJMDCFEFIA;
		GEAJBOAMMFL = PBJMDCFEFIA + LKPKEOCIFAI.FNDKCHDODEH.CEKHPLKONOG * 1000;
		CONEILLICCH = true;
	}

	public void AIJLHOHDFEK(BDMBBEEBBJP JENCAPAELCK, bool BIPIMHBCGPB)
	{
		if (JENCAPAELCK != null && CIAFEOHEMML != null && CIAFEOHEMML.TryGetValue(JENCAPAELCK.JIKEGFMPGMP, out var value))
		{
			value.GHALNHOGHDG(BFJFHIPEICK(BIPIMHBCGPB));
		}
	}

	private Gradient KCOBGPOFMFG(bool PBKIFHNHAEO)
	{
		if (!PBKIFHNHAEO)
		{
			return CCBECDNBDFO;
		}
		return ANCJGFIIAOK;
	}

	public BDMBBEEBBJP KDJIPLJHKBK(uint FGBALLEPPIP)
	{
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(FGBALLEPPIP, out var PLJIMODMACH))
		{
			LoggerHelper.Error($"the unique id u provided was not exit : {FGBALLEPPIP}");
		}
		return PLJIMODMACH;
	}

	public void LAHPKNFFMKO(uint NDGGGPKPBAF, int INBEPFFJIJG)
	{
		PBPJLMJDHGM.set_Item(NDGGGPKPBAF, INBEPFFJIJG);
	}

	public void LJKIFBAJAEG()
	{
		if (HEAKCNOGKAG)
		{
			MFBKCBIJMFF.HPBNKJPDKIC("Sender", (object)Time.deltaTime);
			Singleton<MessageSystemEx>.Instance.SendMessage(MFBKCBIJMFF);
		}
	}

	private bool NDINKDGNGOB(BDMBBEEBBJP JENCAPAELCK)
	{
		return BADMHDJFNBB.NJDAHKKCOKB.BHOPNAFMDJI.EFLMBIOFINB(JENCAPAELCK);
	}

	public void LIBAFIHHFDC(HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE ILLFKGOBFII)
	{
		for (int i = 0; i < ILLFKGOBFII.EMDGEONCAAP.Count; i++)
		{
			switch (ILLFKGOBFII.EMDGEONCAAP[i].CBAEONKPOGK)
			{
			case HCPJIOHJOOK.EHDJAOHOJHG.CMAMIGEMOMM.Monster:
			{
				if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(ILLFKGOBFII.EMDGEONCAAP[i].AHAEDOHAKAD, out var PLJIMODMACH2))
				{
					PLJIMODMACH2.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().HABMCHPHLKJ(ILLFKGOBFII.EMDGEONCAAP[i]);
				}
				break;
			}
			case HCPJIOHJOOK.EHDJAOHOJHG.CMAMIGEMOMM.Car:
			{
				if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(ILLFKGOBFII.EMDGEONCAAP[i].AHAEDOHAKAD, out var PLJIMODMACH))
				{
					PLJIMODMACH.JOHAFKBDFPB.GMBACJEEACH<PNFOOCPAJIJ>().HABMCHPHLKJ(ILLFKGOBFII.EMDGEONCAAP[i]);
				}
				break;
			}
			}
		}
	}

	public void EFAEHOBIIMJ(BDMBBEEBBJP JENCAPAELCK, bool AKFAFKHLFDG)
	{
		if (CIAFEOHEMML.ContainsKey(JENCAPAELCK.JIKEGFMPGMP))
		{
			Debug.LogError("............???重复添加..........");
			return;
		}
		DarkAimTargetMono darkAimTargetMono = FGDMLOPAJEJ();
		CIAFEOHEMML.Add(JENCAPAELCK.JIKEGFMPGMP, darkAimTargetMono);
		darkAimTargetMono.GHALNHOGHDG(BFJFHIPEICK(ILMPNGLALOJ.NDFPDEFOCNE(JENCAPAELCK))).LOANODCLBNA(KCOBGPOFMFG(PBKIFHNHAEO: false)).LJLPKEDMAOL(null)
			.FKFFIEMHIBP(BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL, JENCAPAELCK, AKFAFKHLFDG);
	}

	public void ANMHDMDOECK(GameObject PEGPLBMCIFG, int JFDBEBMJNEE)
	{
		GameObject gameObject = PEGPLBMCIFG.transform.Find("_ObstacleRoot").gameObject;
		if (gameObject != null)
		{
			MNAJCPHIEGD.Add(gameObject);
		}
		GameObject gameObject2 = PEGPLBMCIFG.transform.Find("HighLands").gameObject;
		if (gameObject2 != null)
		{
			LFFLBFODFBI.Add(gameObject2);
		}
	}

	public BDMBBEEBBJP BCJAAACBFMA(PGIDJFMDDPH.IBFLKBGCOKM.PGNDIBICFMI.BCKOALPEENJ.GHLCLOMLDEA NCLKIDFLLPL)
	{
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(NCLKIDFLLPL.BJHIGAPDGBP, out var PLJIMODMACH))
		{
			PLJIMODMACH.IPKPAKLGPGH.HCLOOCDIAPE(NCLKIDFLLPL.OCBKOKIHDOB, NCLKIDFLLPL);
		}
		else
		{
			Debug.LogError(string.Format($"Car ServerUniqueId:{NCLKIDFLLPL.BJHIGAPDGBP} not exit, update case:{NCLKIDFLLPL.OCBKOKIHDOB}..."));
		}
		return PLJIMODMACH;
	}

	public string GAAEHPAIFLK()
	{
		string text = "";
		foreach (MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO item in DLFHABIHLPD)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ",";
			}
			text += item;
		}
		return text;
	}

	private void MBKDNIBABGN(Transform IIOABMACGMK)
	{
		this.IIOABMACGMK = IIOABMACGMK;
		float num = 0.4f;
		CCBECDNBDFO = new Gradient();
		CCBECDNBDFO.mode = GradientMode.Blend;
		GradientAlphaKey[] alphaKeys = new GradientAlphaKey[4]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(num, 0.1f),
			new GradientAlphaKey(num, 0.9f),
			new GradientAlphaKey(0f, 1f)
		};
		GradientColorKey[] colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color(1f, 1f, 1f, num), 0f),
			new GradientColorKey(new Color(1f, 1f, 1f, num), 1f)
		};
		CCBECDNBDFO.SetKeys(colorKeys, alphaKeys);
		float num2 = 1f;
		ANCJGFIIAOK = new Gradient();
		ANCJGFIIAOK.mode = GradientMode.Blend;
		GradientAlphaKey[] alphaKeys2 = new GradientAlphaKey[4]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(num2, 0.1f),
			new GradientAlphaKey(num2, 0.9f),
			new GradientAlphaKey(0f, 1f)
		};
		GradientColorKey[] colorKeys2 = new GradientColorKey[2]
		{
			new GradientColorKey(new Color(1f, 1f, 1f, num2), 0f),
			new GradientColorKey(new Color(1f, 1f, 1f, num2), 1f)
		};
		ANCJGFIIAOK.SetKeys(colorKeys2, alphaKeys2);
		IGOMIBMHPKG = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eArrowLine);
		HJAKAAIIKLE = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eUnattackLine);
		MGMNBEIIDGM = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(string.Format("{0}/CombatSkillEstimate.prefab", "Assets/_UI/Combat"));
		int num3 = 3;
		OIIJENLNPLF = new RectTransform[num3];
		for (int i = 0; i < num3; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(MGMNBEIIDGM, IIOABMACGMK);
			gameObject.name = $"aimTargetUI({i})";
			OIIJENLNPLF[i] = gameObject.GetComponent<RectTransform>();
			OIIJENLNPLF[i].gameObject.SetActive(value: false);
			OIIJENLNPLF[i].Find("Root/Trans_ReduceNum").KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MGMNBEIIDGM.transform.SetParent(DarkGameRoot.Ins.OtherRoot.transform);
		MGMNBEIIDGM.SetActive(value: false);
		string lJOKKHADJFE = string.Format("{0}/DarkzoneCanAttackDot.prefab", "Assets/_UI/Darkzone");
		HMHAAGPONJL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, DarkGameRoot.Ins.OtherRoot.transform);
		DIMHJAOKPGC = new Stack<DarkAimTargetMono>(EFNIOLIBBKP);
		CIAFEOHEMML = new Dictionary<uint, DarkAimTargetMono>();
		for (int j = 0; j <= EFNIOLIBBKP; j++)
		{
			DIMHJAOKPGC.Push(ADEOLBBMMAF());
		}
	}

	private void ADPGECBFCEN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Transform transform = (DKMPBDOFJNA.PGLIFEADPLM as GameObject).GetComponent<LuaBindingNew>().BOPCJOMIGAC("mTran_NameRoot").transform;
		MBKDNIBABGN(transform);
	}

	public override void GHPCAEGMIMN()
	{
		LIHEBDCCIIL(ECACABAAFDJ: false);
		LPODCIIGHID.LAJFHCIHOJL<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, EOMNGBMCPDF, FPDPCLKGMJF.Main);
		LDPDLLHBDHN.Clear();
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(110032u, null);
		DMAIBPDOCDD.CNEGNMJOJDI.PCHPNLAJGDP(DMAIBPDOCDD.BPPADJBBEHI.DBHAIBEFPEP, BMLCEHJNMJD: true);
		MGNIJOEIAEL(PIEJCMLCBBL: false);
	}

	public override void PAEMALJELEO(float HEPDHHMJGFK)
	{
		if (HEAKCNOGKAG && (GADNDAPIEHJ == null || GADNDAPIEHJ.Length != Camera.allCamerasCount))
		{
			GADNDAPIEHJ = Camera.allCameras;
		}
	}

	public uint JLPDCPNLMEA()
	{
		if (MICJOAPKCJA == null)
		{
			return 0u;
		}
		return NLOKAAFENBE.GLMOGDNEHOM(MICJOAPKCJA.HLPFBCFMBNI.Monster.MonsterId);
	}

	public string DPFEKEEHNJD(long CONEILLICCH, long JCECOLIPJCB)
	{
		TimeSpan timeSpan = TimeSpan.Zero;
		if (JCECOLIPJCB > CONEILLICCH)
		{
			timeSpan = TimeSpan.FromMilliseconds(JCECOLIPJCB - CONEILLICCH);
		}
		if (timeSpan.Hours > 0)
		{
			return timeSpan.ToString("hh\\:mm\\:ss");
		}
		return timeSpan.ToString("mm\\:ss");
	}

	public fix64 FMAOECIGFBO(BDMBBEEBBJP ACCGGGPIHAM, BDMBBEEBBJP FMDHHEJLPML, bool JHHDGEAOBGG = false)
	{
		fixV3 kIGFCKJIJIA = ACCGGGPIHAM.COAJIAIFHLN.OPADFCOKLIM;
		fixV3 fixV4 = fixV3.LIPKFHHPDOF(FMDHHEJLPML.COAJIAIFHLN.OPADFCOKLIM, kIGFCKJIJIA);
		if (JHHDGEAOBGG)
		{
			fixV4 = new fixV3(fixV4.x, fix64.MEKONCAOKFG(0), fixV4.z);
		}
		return fixV4.sqrMagnitude;
	}

	public string MCFBHKJLPJF()
	{
		return DPFEKEEHNJD(DMAIBPDOCDD.LIIIFJKJDEC.LHBHOPPFPMG(), GEAJBOAMMFL);
	}

	public void AAGPEOAEHHO(uint IHCHOJFOAAJ)
	{
		if (GEHJCOJGHGI.ContainsKey(IHCHOJFOAAJ))
		{
			for (int i = 0; i < GEHJCOJGHGI.get_Item(IHCHOJFOAAJ).Length; i++)
			{
				Vector2Int vector2Int = GEHJCOJGHGI.get_Item(IHCHOJFOAAJ)[i];
				FOWRenderer.IMEHFOJFKKB.LENBBONGEKA.mapData.SetGridHeight(vector2Int.x, vector2Int.y, 0);
			}
		}
	}

	public string DPFEKEEHNJD(DateTime CONEILLICCH, DateTime JCECOLIPJCB)
	{
		TimeSpan timeSpan = TimeSpan.Zero;
		if (JCECOLIPJCB > CONEILLICCH)
		{
			timeSpan = JCECOLIPJCB - CONEILLICCH;
		}
		if (timeSpan.Hours > 0)
		{
			return timeSpan.ToString("hh\\:mm\\:ss");
		}
		return timeSpan.ToString("mm\\:ss");
	}

	public Vector2 ABAMMKCOGPC(Vector3 HIBJHKBGELE, RectTransform ENJJOABNCPO)
	{
		Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(HIBJHKBGELE);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(ENJJOABNCPO, vector, NPDMJDHNAMK, out var localPoint);
		return localPoint;
	}

	public Vector2 NLALKPGGFMI(BDMBBEEBBJP EIPIMJNNHOG, RectTransform AJCPPGBMDJO)
	{
		Vector3 position = EIPIMJNNHOG.DIMLPEDMIBI.DACBCIOGCBL();
		Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(AJCPPGBMDJO, vector, NPDMJDHNAMK, out var localPoint);
		return localPoint;
	}

	public Vector2 DOJAGKFKBFP(CanvasScaler DBELLKJKPFJ, float KPMBKPHOEJN, float LCKEJDBHBNF)
	{
		float x = DBELLKJKPFJ.referenceResolution.x / 2f * KPMBKPHOEJN;
		float y = DBELLKJKPFJ.referenceResolution.y / 2f * LCKEJDBHBNF;
		return new Vector2(x, y);
	}

	public void MCIOAAFEAFG(bool OICEKNGHBHE)
	{
		foreach (DarkAimTargetMono value in CIAFEOHEMML.Values)
		{
			value.OBOONDNMPED(OICEKNGHBHE);
		}
	}

	public bool PNKEDPKNGDA(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO CLPIBAHMDDP)
	{
		return DLFHABIHLPD.Contains(CLPIBAHMDDP);
	}

	public void GLCOGPBHEJL(BDMBBEEBBJP OKGKBFHAJIE, BDMBBEEBBJP GCJPMPHCKAN)
	{
		if (OKGKBFHAJIE != null && CIAFEOHEMML.TryGetValue(OKGKBFHAJIE.JIKEGFMPGMP, out var value))
		{
			bool cBMJLKEJOJI = ILMPNGLALOJ.NDFPDEFOCNE(OKGKBFHAJIE) && NDINKDGNGOB(OKGKBFHAJIE);
			value.GHALNHOGHDG(BFJFHIPEICK(cBMJLKEJOJI)).LOANODCLBNA(KCOBGPOFMFG(PBKIFHNHAEO: false)).LJLPKEDMAOL(null);
		}
		if (GCJPMPHCKAN != null && CIAFEOHEMML.TryGetValue(GCJPMPHCKAN.JIKEGFMPGMP, out var value2))
		{
			bool cBMJLKEJOJI2 = ILMPNGLALOJ.NDFPDEFOCNE(GCJPMPHCKAN) && NDINKDGNGOB(GCJPMPHCKAN);
			value2.GHALNHOGHDG(BFJFHIPEICK(cBMJLKEJOJI2)).LOANODCLBNA(KCOBGPOFMFG(PBKIFHNHAEO: true)).LJLPKEDMAOL(OIIJENLNPLF[JGJIKNJOIBN]);
			JGJIKNJOIBN = (JGJIKNJOIBN + 1) % OIIJENLNPLF.Length;
		}
	}
}

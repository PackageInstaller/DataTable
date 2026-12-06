using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using GF2.FixedMath;
using UnityEngine;

public class NOPECNBKLGJ : KIKJAOJAJON
{
	[CompilerGenerated]
	private sealed class CPONPODCPBF
	{
		public fix64 threatSquadShareRatio;

		internal fix64 JHBHKEKKLHD(fix64 selfThreatDelta)
		{
			return fix64.EPKDOJLJKKD(selfThreatDelta, threatSquadShareRatio);
		}

		public CPONPODCPBF()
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
	}

	private bool PLHAIPKKABK;

	private DarKovCurveConfig NFIPCOOLPOA;

	public int OEOKOIIJHPA;

	public Vector2Int JAPMLMEMPPN;

	public Vector2Int LJLMIKEPOLK;

	public Vector2Int FPKJHEGMINA;

	public int PAHDLMLPLMI;

	public int BIEHFECEGKA;

	public Vector2Int LLAFGILCLOO;

	public float CFANDBDCCOA = 1f;

	public uint ABDNECEIFNI = 10u;

	public float DIAEPDDINNP = 0.2f;

	public float ADGFKIFIIGB = 1000f;

	public float KBENBNKIBBD = 0.2f;

	public float POIKIELCIJP = 100f;

	public float IAKDKKFDHNE = 100f;

	public float FMAHNEGEAFH = 0.1f;

	public float DHBKIMFIPGK = 0.5f;

	public float OKGNNBFONLB = 0.5f;

	public int FNPPGKCDOAK;

	public Vector2Int JGJPGKAFDHH = new Vector2Int(80, 150);

	public Vector2Int CBKDHOKDKOC;

	public int OJBHBIFDFGF;

	public float IPFLKKCAEOE = 5f;

	public float ACDACNABAOH = 1f;

	public int FGMGKMKELHJ = 500;

	public int DIFNAFEAFNL = 80;

	public float HBHAHDPONGI = 0.02f;

	public float PEBDIKPOPJN = 1.5f;

	public float IKPKONPILKN = 4.9f;

	public float NGCGKBEBLIJ = 0.5f;

	public float LJHAPAFNDFN = 2f;

	public float IIGHKNLJPPJ = 600f;

	public float NAMAJLNENLF = 2f;

	public float GOPIDLJLKKK = 0.25f;

	public int HKMJKEEAFEM = 24;

	public float[] AAONECJLHKO;

	public float[] NGBEBINKNPA;

	public uint FLPAFAJOPFC;

	public float JGOINJJAIPK = 1f;

	public float EAIBMHPLOCJ = 9f;

	public int FIABGPANOFH = 16;

	private readonly Dictionary<uint, List<uint>> EOKOANBDHBF = new Dictionary<uint, List<uint>>(4);

	private readonly Dictionary<uint, uint> MBGCGNFDNEK = new Dictionary<uint, uint>(32);

	private readonly Dictionary<uint, Dictionary<uint, Dictionary<uint, uint>>> JCAPNLAGNOF = new Dictionary<uint, Dictionary<uint, Dictionary<uint, uint>>>(16);

	public static NOPECNBKLGJ IMEHFOJFKKB => DMAIBPDOCDD.PFHNHIIOKBJ.DGNOIAMIIEE<NOPECNBKLGJ>();

	public override bool CCMOBHOJGFE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public DarKovCurveConfig OHHMHMIBPNP
	{
		get
		{
			if (NFIPCOOLPOA == null)
			{
				PLHAIPKKABK = true;
				NFIPCOOLPOA = ScriptableObject.CreateInstance<DarKovCurveConfig>();
			}
			return NFIPCOOLPOA;
		}
	}

	private void DCEFEKMBJFH()
	{
		CPONPODCPBF CS_0024_003C_003E8__locals2 = new CPONPODCPBF();
		if (NFIPCOOLPOA != null && PLHAIPKKABK)
		{
			Object.Destroy(NFIPCOOLPOA);
			NFIPCOOLPOA = null;
			PLHAIPKKABK = false;
		}
		NFIPCOOLPOA = PBBDCHLHEGL.EOOJPPCBNLE<DarKovCurveConfig>(MCLCNGDAOGC());
		OEOKOIIJHPA = LKPKEOCIFAI.PBKDJDIEMAG.OEOKOIIJHPA;
		string[] array = LKPKEOCIFAI.PBKDJDIEMAG.JAPMLMEMPPN.Split(',');
		JAPMLMEMPPN = new Vector2Int(int.Parse(array[0]), int.Parse(array[1]));
		array = LKPKEOCIFAI.PBKDJDIEMAG.LJLMIKEPOLK.Split(',');
		LJLMIKEPOLK = new Vector2Int(int.Parse(array[0]), int.Parse(array[1]));
		array = LKPKEOCIFAI.PBKDJDIEMAG.FPKJHEGMINA.Split(',');
		FPKJHEGMINA = new Vector2Int(int.Parse(array[0]), int.Parse(array[1]));
		PAHDLMLPLMI = LKPKEOCIFAI.PBKDJDIEMAG.PAHDLMLPLMI;
		BIEHFECEGKA = LKPKEOCIFAI.PBKDJDIEMAG.BIEHFECEGKA;
		array = LKPKEOCIFAI.PBKDJDIEMAG.LLAFGILCLOO.Split(',');
		LLAFGILCLOO = new Vector2Int(int.Parse(array[0]), int.Parse(array[1]));
		DIAEPDDINNP = (float)LKPKEOCIFAI.PBKDJDIEMAG.DIAEPDDINNP / 1000f;
		ABDNECEIFNI = LKPKEOCIFAI.PBKDJDIEMAG.ABDNECEIFNI;
		FNPPGKCDOAK = LKPKEOCIFAI.PBKDJDIEMAG.FNPPGKCDOAK;
		array = LKPKEOCIFAI.PBKDJDIEMAG.CBKDHOKDKOC.Split(',');
		CBKDHOKDKOC = new Vector2Int(int.Parse(array[0]), int.Parse(array[1]));
		OJBHBIFDFGF = LKPKEOCIFAI.PBKDJDIEMAG.OJBHBIFDFGF;
		FGMGKMKELHJ = LKPKEOCIFAI.PBKDJDIEMAG.FGMGKMKELHJ;
		DIFNAFEAFNL = LKPKEOCIFAI.PBKDJDIEMAG.DIFNAFEAFNL;
		PEBDIKPOPJN = (float)LKPKEOCIFAI.PBKDJDIEMAG.PEBDIKPOPJN / 1000f;
		IKPKONPILKN = (float)LKPKEOCIFAI.PBKDJDIEMAG.IKPKONPILKN / 1000f;
		NGCGKBEBLIJ = (float)LKPKEOCIFAI.PBKDJDIEMAG.NGCGKBEBLIJ / 1000f;
		IIGHKNLJPPJ = (float)LKPKEOCIFAI.PBKDJDIEMAG.IIGHKNLJPPJ / 1000f;
		array = LKPKEOCIFAI.PBKDJDIEMAG.AAONECJLHKO.Split(',');
		AAONECJLHKO = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out var result))
			{
				result = 100;
			}
			AAONECJLHKO[i] = (float)result / 100f;
		}
		NAMAJLNENLF = (float)LKPKEOCIFAI.PBKDJDIEMAG.NAMAJLNENLF / 100f;
		array = LKPKEOCIFAI.PBKDJDIEMAG.NGBEBINKNPA.Split(',');
		NGBEBINKNPA = new float[array.Length];
		for (int j = 0; j < array.Length; j++)
		{
			if (!int.TryParse(array[j], out var result2))
			{
				result2 = 100;
			}
			NGBEBINKNPA[j] = (float)result2 / 100f;
		}
		CFANDBDCCOA = (float)LKPKEOCIFAI.PBKDJDIEMAG.CFANDBDCCOA / 1000f;
		JGOINJJAIPK = (float)LKPKEOCIFAI.PBKDJDIEMAG.JGOINJJAIPK / 1000f;
		FLPAFAJOPFC = LKPKEOCIFAI.PBKDJDIEMAG.FLPAFAJOPFC;
		IPFLKKCAEOE = (float)LKPKEOCIFAI.PBKDJDIEMAG.IMBMDAICCDF / 100f;
		ACDACNABAOH = (float)LKPKEOCIFAI.PBKDJDIEMAG.ACDACNABAOH / 100f;
		KBENBNKIBBD = (float)LKPKEOCIFAI.PBKDJDIEMAG.KBENBNKIBBD / 1000f;
		ADGFKIFIIGB = LKPKEOCIFAI.PBKDJDIEMAG.ADGFKIFIIGB;
		POIKIELCIJP = LKPKEOCIFAI.PBKDJDIEMAG.POIKIELCIJP;
		IAKDKKFDHNE = LKPKEOCIFAI.PBKDJDIEMAG.IAKDKKFDHNE;
		FMAHNEGEAFH = (float)LKPKEOCIFAI.PBKDJDIEMAG.FMAHNEGEAFH / 1000f;
		CS_0024_003C_003E8__locals2.threatSquadShareRatio = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(LKPKEOCIFAI.PBKDJDIEMAG.KPECCBBGBNE), fix64.MEKONCAOKFG(1000));
		BKMKGLBOKFJ.CIJAEALDFDC = (fix64 selfThreatDelta) => fix64.EPKDOJLJKKD(selfThreatDelta, CS_0024_003C_003E8__locals2.threatSquadShareRatio);
	}

	public float NNJIHMBDLLA(int MGGLMBMIOLE)
	{
		if (MGGLMBMIOLE < 0 || MGGLMBMIOLE >= NGBEBINKNPA.Length)
		{
			return 0.5f;
		}
		return NGBEBINKNPA[MGGLMBMIOLE];
	}

	public uint KHJANCFKKLB(uint PAPJDGEPNMB)
	{
		if (EOKOANBDHBF.TryGetValue(PAPJDGEPNMB, out var value) && value.Count > 0)
		{
			return value.get_Item(0);
		}
		return 0u;
	}

	public uint HCDAJKKCAML(uint MJIONMBGACH, uint ECDKBGDEBBK, uint JJDBINEHHEK)
	{
		if (JCAPNLAGNOF.TryGetValue(MJIONMBGACH, out var value) && value.TryGetValue(ECDKBGDEBBK, out var value2) && value2.TryGetValue(JJDBINEHHEK, out var value3))
		{
			NJEJKCJLGKA dataById = LKPKEOCIFAI.BBOECKPEKNI.GetDataById(value3);
			if (dataById != null)
			{
				return dataById.CNKAPIOBDKI;
			}
		}
		return 0u;
	}

	private void MFCDBDCLHGA()
	{
		LKPKEOCIFAI.DDDOJDMMGOJ.ForcePreLoadAll();
		foreach (PAJJGBBFOKH item in LKPKEOCIFAI.DDDOJDMMGOJ.GetList())
		{
			if (!EOKOANBDHBF.TryGetValue(item.PAPJDGEPNMB, out var value))
			{
				value = new List<uint>(4);
				EOKOANBDHBF.Add(item.PAPJDGEPNMB, value);
			}
			value.Add(item.IHCHOJFOAAJ);
		}
		LKPKEOCIFAI.AAOENJNEJFK.ForcePreLoadAll();
		foreach (GGKCKLIDHPP item2 in LKPKEOCIFAI.AAOENJNEJFK.GetList())
		{
			MBGCGNFDNEK.set_Item(item2.EBJPGAIJMPF, item2.IHCHOJFOAAJ);
		}
		LKPKEOCIFAI.BBOECKPEKNI.ForcePreLoadAll();
		foreach (NJEJKCJLGKA item3 in LKPKEOCIFAI.BBOECKPEKNI.GetList())
		{
			if (!JCAPNLAGNOF.TryGetValue(item3.LBBIJACAJBE, out var value2))
			{
				value2 = new Dictionary<uint, Dictionary<uint, uint>>(3);
				JCAPNLAGNOF.Add(item3.LBBIJACAJBE, value2);
			}
			if (!value2.TryGetValue(item3.ECDKBGDEBBK, out var value3))
			{
				value3 = new Dictionary<uint, uint>(6);
				value2.Add(item3.ECDKBGDEBBK, value3);
			}
			value3.set_Item(item3.IFNNONALBMP, item3.BJHIGAPDGBP);
		}
	}

	public float PBJEAHELJMG(int MGGLMBMIOLE)
	{
		if (MGGLMBMIOLE < 0)
		{
			return 1f;
		}
		if (MGGLMBMIOLE >= AAONECJLHKO.Length)
		{
			Debug.LogError($"重量等级{MGGLMBMIOLE}超出全局WeightRate数组配置，暂采用最大等级数据！");
			return AAONECJLHKO[AAONECJLHKO.Length - 1];
		}
		return AAONECJLHKO[MGGLMBMIOLE];
	}

	public override void NIJCKENBIHJ()
	{
		BKMKGLBOKFJ.CIJAEALDFDC = null;
		if (NFIPCOOLPOA != null)
		{
			if (PLHAIPKKABK)
			{
				Object.Destroy(NFIPCOOLPOA);
			}
			else
			{
				DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(NFIPCOOLPOA);
			}
			NFIPCOOLPOA = null;
			PLHAIPKKABK = false;
		}
		EOKOANBDHBF.Clear();
		MBGCGNFDNEK.Clear();
		JCAPNLAGNOF.Clear();
	}

	public List<uint> EJNNGBPJOCD(uint PAPJDGEPNMB)
	{
		if (!EOKOANBDHBF.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return null;
		}
		return value;
	}

	public static string MCLCNGDAOGC()
	{
		return FFHMEDHDOCG.GILENMABJKH("DarKovCurveConfig");
	}

	public uint HMDLKDCMFMB(uint MJIONMBGACH, uint ECDKBGDEBBK, uint JJDBINEHHEK)
	{
		if (JCAPNLAGNOF.TryGetValue(MJIONMBGACH, out var value) && value.TryGetValue(ECDKBGDEBBK, out var value2) && value2.TryGetValue(JJDBINEHHEK, out var value3))
		{
			return value3;
		}
		return 0u;
	}

	public uint IOEHNNALMAK(uint EGKGCKCLHHJ)
	{
		if (MBGCGNFDNEK.TryGetValue(EGKGCKCLHHJ, out var value))
		{
			return value;
		}
		return 0u;
	}

	public override void LPGHBBNLIFA()
	{
		DCEFEKMBJFH();
		MFCDBDCLHGA();
	}
}

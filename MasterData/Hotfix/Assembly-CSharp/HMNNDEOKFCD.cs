using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HMNNDEOKFCD : KCDEOJMLMNC
{
	public enum BHJKCPJMCGH
	{
		Local,
		ServerSync
	}

	private enum JEGNKCAIGKE
	{
		Start = 1,
		End,
		InDuration
	}

	[CompilerGenerated]
	private NOIBENINIII HCKHGAAOBON__BackingField;

	[CompilerGenerated]
	private uint PODCBBBFBJM__BackingField;

	[CompilerGenerated]
	private uint PDPMDLFAKGG__BackingField;

	[CompilerGenerated]
	private JJBPLKFAJEL HGACHNICIFD__BackingField;

	[CompilerGenerated]
	private KKIBAKJBOII DBDLFIFFPPN__BackingField;

	[CompilerGenerated]
	private uint GHPBIBKMLJA__BackingField;

	[CompilerGenerated]
	private List<BKLKBBMDOEK> HKJNAAJCHHG__BackingField;

	[CompilerGenerated]
	private JMIOBPHMOIF LOOIMHKKMKL__BackingField;

	[CompilerGenerated]
	private float AFLKGPCMMBH__BackingField;

	[CompilerGenerated]
	private int FNDDKMCFKFH__BackingField;

	[CompilerGenerated]
	private int IBPGGEDCNIM__BackingField;

	[CompilerGenerated]
	private int FDAGANGHDHD__BackingField;

	[CompilerGenerated]
	private BHJKCPJMCGH JMKELHGAGHE__BackingField;

	[CompilerGenerated]
	private bool PFGJFAMGNLL__BackingField = true;

	private NOIBENINIII DNCPDCJEAIG;

	private readonly List<KKNLEHECDDI> JGKCNLCPGCI = new List<KKNLEHECDDI>();

	private List<uint> LGMLGIHMGOH;

	private uint FECKCKGDJIF;

	private OBJPLDHNDKJ NHBKGCIIEJI;

	private OBJPLDHNDKJ PHADBIHEAOA;

	private HNDKFHMLPJD BPDDGNGPHFM;

	private PEKJCKICBOP AFMKDCDOCCH = PEKJCKICBOP.FMGDOJANIPK;

	private Dictionary<JEGNKCAIGKE, HashSet<uint>> PFECNEMDPIO = new Dictionary<JEGNKCAIGKE, HashSet<uint>>();

	private bool APGDFKPGNML;

	private static readonly HashSet<int> DLHPADDLOHD = new HashSet<int> { 1, 2, 4, 5 };

	private bool IIADCLDIMMM;

	private readonly List<DMKADGNKAHF.ENKNKKOPGLH[]> INOCFKIELJJ = new List<DMKADGNKAHF.ENKNKKOPGLH[]>();

	private DMKADGNKAHF.ENKNKKOPGLH[] PIAEDDBFBKH;

	private bool ILKBJOILFNA;

	private List<uint> FBMOCCCMENH;

	private List<uint> FBKMEMDEGGC;

	private readonly Dictionary<uint, int> IGFOFPADFLP = new Dictionary<uint, int>();

	private bool GGIPBMIKHBF;

	private bool PMOFGIJEBPC;

	private bool GLFDGCCKOBI;

	public NOIBENINIII LLEBAHNICNA => DNCPDCJEAIG;

	public NOIBENINIII FOGGPDJOKBP
	{
		[CompilerGenerated]
		get
		{
			return HCKHGAAOBON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCKHGAAOBON__BackingField = value;
		}
	}

	public List<NOIBENINIII> CPKAEMIMMKK => new List<NOIBENINIII> { DNCPDCJEAIG };

	public uint EEKPIJAHOFK
	{
		[CompilerGenerated]
		get
		{
			return PODCBBBFBJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PODCBBBFBJM__BackingField = value;
		}
	}

	public uint MCECGOJNAPA
	{
		[CompilerGenerated]
		get
		{
			return PDPMDLFAKGG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDPMDLFAKGG__BackingField = value;
		}
	}

	public JJBPLKFAJEL AKFBPHIKGDJ
	{
		[CompilerGenerated]
		get
		{
			return HGACHNICIFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGACHNICIFD__BackingField = value;
		}
	}

	public KKIBAKJBOII DIFODMKJDCG
	{
		[CompilerGenerated]
		get
		{
			return DBDLFIFFPPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBDLFIFFPPN__BackingField = value;
		}
	}

	public uint PMFHNCIIDAG
	{
		[CompilerGenerated]
		get
		{
			return GHPBIBKMLJA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHPBIBKMLJA__BackingField = value;
		}
	}

	public List<BKLKBBMDOEK> BNNBFGFAFLE
	{
		[CompilerGenerated]
		get
		{
			return HKJNAAJCHHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKJNAAJCHHG__BackingField = value;
		}
	}

	public JMIOBPHMOIF GADJKCPBAOA
	{
		[CompilerGenerated]
		get
		{
			return LOOIMHKKMKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOOIMHKKMKL__BackingField = value;
		}
	}

	public float FHGFCABIMMN
	{
		[CompilerGenerated]
		get
		{
			return AFLKGPCMMBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFLKGPCMMBH__BackingField = value;
		}
	}

	public int PLOJGEPEHHL
	{
		[CompilerGenerated]
		get
		{
			return FNDDKMCFKFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNDDKMCFKFH__BackingField = value;
		}
	}

	public int CJFFAAECAPD
	{
		[CompilerGenerated]
		get
		{
			return IBPGGEDCNIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IBPGGEDCNIM__BackingField = value;
		}
	}

	public bool EEHHHEGCGAC
	{
		get
		{
			if (AKFBPHIKGDJ != null)
			{
				if (AKFBPHIKGDJ.PHBAMAKIIIH != 1)
				{
					return AKFBPHIKGDJ.PHBAMAKIIIH == 2;
				}
				return true;
			}
			return false;
		}
	}

	public int BLJIOGBOKNK
	{
		[CompilerGenerated]
		get
		{
			return FDAGANGHDHD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDAGANGHDHD__BackingField = value;
		}
	}

	public BHJKCPJMCGH EPAKOPAEEKK
	{
		[CompilerGenerated]
		get
		{
			return JMKELHGAGHE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMKELHGAGHE__BackingField = value;
		}
	}

	public bool JHPBPHNNDNB
	{
		[CompilerGenerated]
		get
		{
			return PFGJFAMGNLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PFGJFAMGNLL__BackingField = value;
		}
	}

	public int PEKNBPKFMBB
	{
		get
		{
			if (FHGFCABIMMN == 0f || LGMLGIHMGOH == null || LGMLGIHMGOH.Count == 0)
			{
				return 0;
			}
			uint num = 0u;
			foreach (uint item in LGMLGIHMGOH)
			{
				uint num2 = ((item != 0) ? ACICDLHOIDK.CBMMNJHIOLH(FECKCKGDJIF, item) : 0u);
				if (num2 > num)
				{
					num = num2;
				}
			}
			ulong num3 = (ulong)num * (ulong)ACICDLHOIDK.IAHMBKEDGPN;
			if (num3 <= int.MaxValue)
			{
				return (int)num3;
			}
			return int.MaxValue;
		}
	}

	public float NAEJIDJEDKH
	{
		get
		{
			if (!(FHGFCABIMMN > 0f))
			{
				return 0f;
			}
			return 1f - Mathf.Clamp01((float)PEKNBPKFMBB / FHGFCABIMMN / 1000f);
		}
	}

	public bool AOPKOIEHKMA => !APGDFKPGNML;

	internal bool EIABMFHFBFI => APGDFKPGNML;

	internal bool GOJEOEPMLJK => DNCPDCJEAIG.OAMNEENEHFJ;

	public uint[] COFILDKLCIN
	{
		get
		{
			if (LGMLGIHMGOH == null)
			{
				return new uint[0];
			}
			return LGMLGIHMGOH.ToArray();
		}
	}

	public KKNLEHECDDI[] DEJCCDLPAIN => JGKCNLCPGCI.ToArray();

	public string OCOOAOBGNGM
	{
		get
		{
			if (AKFBPHIKGDJ == null || AKFBPHIKGDJ.LOFOELMBDBM == null)
			{
				return null;
			}
			return AKFBPHIKGDJ.LOFOELMBDBM.EFBNCCHMFCE;
		}
	}

	public uint NKADKGAMLLJ
	{
		get
		{
			if (AKFBPHIKGDJ == null)
			{
				return 0u;
			}
			return AKFBPHIKGDJ.AKLAEDIDDBC;
		}
	}

	public CNEANJAGBHH PGLFKGMIOIB
	{
		get
		{
			if (BPDDGNGPHFM == null)
			{
				return (CNEANJAGBHH)0;
			}
			return (CNEANJAGBHH)BPDDGNGPHFM.PAPJDGEPNMB;
		}
	}

	public bool IHCJCGLANHC => AFMKDCDOCCH.AFFJPPPMDLD;

	public string AOLBANAKBBG
	{
		get
		{
			if (AKFBPHIKGDJ == null || AKFBPHIKGDJ.AKLAEDIDDBC == 0)
			{
				return "立即(无触发器)";
			}
			if (BPDDGNGPHFM == null)
			{
				return $"触发配置缺失(id={AKFBPHIKGDJ.AKLAEDIDDBC})";
			}
			return string.Format("{0}(id={1}, param=[{2}])", (CNEANJAGBHH)BPDDGNGPHFM.PAPJDGEPNMB, BPDDGNGPHFM.IHCHOJFOAAJ, string.Join(",", BPDDGNGPHFM.OHONBAIHFMB));
		}
	}

	public string HCLKODOEKFN
	{
		get
		{
			if (AKFBPHIKGDJ == null)
			{
				return null;
			}
			return AKFBPHIKGDJ.GDOIMPJOAPF;
		}
	}

	public bool FGAJJNGJPBP => NHBKGCIIEJI != null;

	public void OGPNFBIMKID()
	{
		CJFFAAECAPD++;
	}

	private void LHBCLLJLCEH()
	{
		if (AFMKDCDOCCH.AFFJPPPMDLD)
		{
			DNCPDCJEAIG.IMDADOEHFMG?.MODICEEOPPK(AFMKDCDOCCH);
			AFMKDCDOCCH = PEKJCKICBOP.FMGDOJANIPK;
		}
	}

	public void CIHOBLAFLGL(LIPHGEHPLDJ LFMGNMBJGLL, bool HGJHFBHHLCE = true)
	{
		CJFFAAECAPD = 0;
		if (ILKBJOILFNA)
		{
			ILKBJOILFNA = false;
			if (HGJHFBHHLCE)
			{
				ALKPHMHCNPG(JEGNKCAIGKE.End);
			}
			OIANGKCBMEC dCNCKLOKFJM = ((LFMGNMBJGLL != LIPHGEHPLDJ.Expired) ? OIANGKCBMEC.Dispelled : OIANGKCBMEC.Expired);
			HBJNIAACICC(dCNCKLOKFJM);
		}
	}

	public void Start()
	{
		if (ILKBJOILFNA)
		{
			return;
		}
		ILKBJOILFNA = true;
		if (AKFBPHIKGDJ == null)
		{
			PLOJGEPEHHL = 0;
			return;
		}
		GCALLMGMCGI();
		if (!APGDFKPGNML || LGMLGIHMGOH.Count == 0)
		{
			LGMLGIHMGOH.Clear();
			LGMLGIHMGOH.Add(OMIIMENBDCN());
		}
		if (JHPBPHNNDNB)
		{
			PCEIAEEHDKB();
		}
		else
		{
			OILMAFKGCEJ(OIANGKCBMEC.Unavailable);
		}
	}

	public bool OHOMLMLBEGN()
	{
		if (NHBKGCIIEJI != null)
		{
			return NHBKGCIIEJI.NNANHFAGKBI(DNCPDCJEAIG);
		}
		return true;
	}

	public void NIJCKENBIHJ()
	{
		CJFFAAECAPD = 0;
		DBNCPILBMEF(JEGNKCAIGKE.Start);
		DBNCPILBMEF(JEGNKCAIGKE.InDuration);
	}

	public void OGOCJGMCCCI(KKGDMPALLHC GHKBODMCNCP)
	{
		APGDFKPGNML = true;
		if (GHKBODMCNCP.FAPPEIDIHBH != 0 && GHKBODMCNCP.FAPPEIDIHBH != DNCPDCJEAIG.EJNJEKKMDMC)
		{
			if (DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(GHKBODMCNCP.FAPPEIDIHBH, out var DKCCIKDMMLJ))
			{
				FOGGPDJOKBP = DKCCIKDMMLJ;
			}
			else
			{
				Debug.LogError($"无法找到ServerId为{GHKBODMCNCP.FAPPEIDIHBH}的Entity，暂以自己代替");
				FOGGPDJOKBP = DNCPDCJEAIG;
			}
		}
		PLOJGEPEHHL = GHKBODMCNCP.CBLHHMLLKCE;
		GCALLMGMCGI();
		LGMLGIHMGOH.Clear();
		if (GHKBODMCNCP.KNNLEEGHJAI == null || GHKBODMCNCP.KNNLEEGHJAI.Count <= 0)
		{
			return;
		}
		foreach (GAKNPFGHLGO item in GHKBODMCNCP.KNNLEEGHJAI)
		{
			LGMLGIHMGOH.Add(KKPBMAHBOPP(item));
		}
	}

	private void GMHBHBKDEII()
	{
		ONNBBEHONEN(-INOCFKIELJJ.Count);
	}

	private DMKADGNKAHF.ENKNKKOPGLH[] BEMHLDFOEAJ(IList<uint> OKGJGHBJFJC)
	{
		DMKADGNKAHF.ENKNKKOPGLH[] array = new DMKADGNKAHF.ENKNKKOPGLH[OKGJGHBJFJC.Count];
		for (int i = 0; i < OKGJGHBJFJC.Count; i++)
		{
			IPEDGPPILMM dataById = LKPKEOCIFAI.KAANPLAFAON.GetDataById(OKGJGHBJFJC.get_Item(i));
			if (dataById != null)
			{
				array[i] = DNCPDCJEAIG.CCGEDCMGLCK.DGOHNIHJNHN((KPNIDJECOML)dataById.OJJCJLIKPDE, dataById.ELPJJKIHGKB);
			}
		}
		return array;
	}

	internal bool NKLFAMELIFO(uint[] MJCKAFAFJCH)
	{
		if (LGMLGIHMGOH == null || MJCKAFAFJCH == null)
		{
			if (LGMLGIHMGOH == null)
			{
				return MJCKAFAFJCH == null;
			}
			return false;
		}
		if (LGMLGIHMGOH.Count != MJCKAFAFJCH.Length)
		{
			return false;
		}
		for (int i = 0; i < MJCKAFAFJCH.Length; i++)
		{
			if (LGMLGIHMGOH.get_Item(i) != MJCKAFAFJCH[i])
			{
				return false;
			}
		}
		return true;
	}

	private void HBJNIAACICC(OIANGKCBMEC DCNCKLOKFJM)
	{
		if (GGIPBMIKHBF)
		{
			GGIPBMIKHBF = false;
			GLFDGCCKOBI = false;
			DNCPDCJEAIG.NPNJFEFMCEN?.ECIIACNPODA(FBMOCCCMENH, FBKMEMDEGGC, HMPHEPOAIDO: false);
			OILMAFKGCEJ(DCNCKLOKFJM);
			DBNCPILBMEF(JEGNKCAIGKE.Start);
			DBNCPILBMEF(JEGNKCAIGKE.InDuration);
			LHBCLLJLCEH();
			JDBAKNPAPLI();
			GMHBHBKDEII();
			HCJGIPEGBNK(-1);
		}
	}

	private uint KKPBMAHBOPP(GAKNPFGHLGO MOOIAKONNFG)
	{
		if (MOOIAKONNFG == null || MOOIAKONNFG.FHGFCABIMMN < 0)
		{
			return 0u;
		}
		if (MOOIAKONNFG.MINALEJLDHM != 0)
		{
			return MOOIAKONNFG.MINALEJLDHM;
		}
		long num = ((MOOIAKONNFG.PNCDLEAKKAN != 0) ? ((long)MOOIAKONNFG.PNCDLEAKKAN * (long)ACICDLHOIDK.IAHMBKEDGPN) : MOOIAKONNFG.IDNKGDBHDHK);
		if (num <= 0 && MOOIAKONNFG.FHGFCABIMMN > 0)
		{
			num = MOOIAKONNFG.FHGFCABIMMN;
		}
		if (num <= 0)
		{
			return FECKCKGDJIF;
		}
		return FECKCKGDJIF + ACICDLHOIDK.DILHPBGPPMH(num);
	}

	public void LIABOFBOIJE()
	{
		if (CJFFAAECAPD > 0)
		{
			CJFFAAECAPD--;
		}
	}

	internal void PMBALALCBJD(uint[] MJCKAFAFJCH)
	{
		if (LGMLGIHMGOH != null && MJCKAFAFJCH != null)
		{
			LGMLGIHMGOH.Clear();
			LGMLGIHMGOH.AddRange(MJCKAFAFJCH);
		}
	}

	public bool NDAFLGOHGCP()
	{
		if (PHADBIHEAOA != null)
		{
			return PHADBIHEAOA.NNANHFAGKBI(DNCPDCJEAIG);
		}
		return false;
	}

	public string ENMHDEENNML()
	{
		string text = "";
		if (LGMLGIHMGOH == null)
		{
			text = "-1";
		}
		else
		{
			foreach (uint item in LGMLGIHMGOH)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += "\n";
				}
				text = ((item != 0) ? (text + $"{(float)(ACICDLHOIDK.CBMMNJHIOLH(FECKCKGDJIF, item) * ACICDLHOIDK.IAHMBKEDGPN) / 1000f:F2} ") : (text + "-1 "));
			}
		}
		return text.Trim();
	}

	internal bool HFKGLBEOGBM()
	{
		if (!ILKBJOILFNA || APGDFKPGNML || AKFBPHIKGDJ == null || PLOJGEPEHHL <= 0 || FHGFCABIMMN <= 0f || LGMLGIHMGOH == null || LGMLGIHMGOH.Count == 0)
		{
			return false;
		}
		GCALLMGMCGI();
		uint value = OMIIMENBDCN();
		for (int i = 0; i < LGMLGIHMGOH.Count; i++)
		{
			LGMLGIHMGOH.set_Item(i, value);
		}
		return true;
	}

	private void KBJMEPFHNJO(string IMBDBDFDNLH)
	{
		FBMOCCCMENH = null;
		FBKMEMDEGGC = null;
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Split(':');
			uint result = 1u;
			uint result2 = 0u;
			bool num;
			if (array2.Length < 2)
			{
				num = uint.TryParse(array2[0], out result2);
			}
			else
			{
				if (!uint.TryParse(array2[0], out result))
				{
					goto IL_0092;
				}
				num = uint.TryParse(array2[1], out result2);
			}
			if (num && result2 != 0 && (result == 1 || result == 2))
			{
				if (result == 1)
				{
					if (FBMOCCCMENH == null)
					{
						FBMOCCCMENH = new List<uint>(2);
					}
					FBMOCCCMENH.Add(result2);
				}
				else
				{
					if (FBKMEMDEGGC == null)
					{
						FBKMEMDEGGC = new List<uint>(1);
					}
					FBKMEMDEGGC.Add(result2);
				}
				continue;
			}
			goto IL_0092;
			IL_0092:
			Debug.LogError($"[Buff] Invalid reject_buff entry '{text}', BuffId: {MCECGOJNAPA}");
		}
	}

	private void EBDLIGBAKKH()
	{
		if (AKFBPHIKGDJ.DMIBNCIEGJK.Count > 0)
		{
			foreach (uint item in AKFBPHIKGDJ.DMIBNCIEGJK)
			{
				foreach (NOIBENINIII item2 in CPKAEMIMMKK)
				{
					HPMAMABCLCA(item2.GPOLBJDHLIF?.GGGBJKGKALC(item, BNNBFGFAFLE, this));
				}
			}
		}
		if (AKFBPHIKGDJ.CLFFMLJBDIB.Count <= 0)
		{
			return;
		}
		foreach (uint item3 in AKFBPHIKGDJ.CLFFMLJBDIB)
		{
			foreach (NOIBENINIII item4 in CPKAEMIMMKK)
			{
				HPMAMABCLCA(item4.GPOLBJDHLIF?.PIFPCONDKCJ(item3, BNNBFGFAFLE, this));
			}
		}
	}

	internal void MBBKNMKKGNO()
	{
		if (ILKBJOILFNA && GGIPBMIKHBF && !GOJEOEPMLJK && GLFDGCCKOBI)
		{
			GLFDGCCKOBI = false;
			OILMAFKGCEJ(OIANGKCBMEC.Available);
			ALKPHMHCNPG(JEGNKCAIGKE.Start);
			ALKPHMHCNPG(JEGNKCAIGKE.InDuration);
			if (AKFBPHIKGDJ.AKLAEDIDDBC == 0 && !PMOFGIJEBPC)
			{
				PMOFGIJEBPC = true;
				MKAPPIHKIMP();
			}
		}
	}

	private static int HFIMEINAEEE(DMKADGNKAHF DMLAAAJAFLL, DMKADGNKAHF.ENKNKKOPGLH[] GGECHBBHIEG, int JJHIEGJDPCP)
	{
		int num = 0;
		for (int i = 0; i < GGECHBBHIEG.Length; i++)
		{
			if (GGECHBBHIEG[i].OMLJOLDNBOE == JJHIEGJDPCP && GGECHBBHIEG[i].JCCIOMCKNOH != 0 && !DMLAAAJAFLL.HAGOHLKGDED(in GGECHBBHIEG[i]))
			{
				num += GGECHBBHIEG[i].JCCIOMCKNOH;
			}
		}
		return num;
	}

	private void GHPGGFNJCKD(float FFABEPFMOEI)
	{
		FHGFCABIMMN = ((AKFBPHIKGDJ.LMPKNNDBFFF != 0) ? ((float)AKFBPHIKGDJ.LMPKNNDBFFF / 1000f * FFABEPFMOEI) : (-1f));
	}

	private void PCEIAEEHDKB()
	{
		if (!GGIPBMIKHBF && AKFBPHIKGDJ != null)
		{
			GGIPBMIKHBF = true;
			DNCPDCJEAIG.NPNJFEFMCEN?.ECIIACNPODA(FBMOCCCMENH, FBKMEMDEGGC, HMPHEPOAIDO: true);
			EBDLIGBAKKH();
			if (AKFBPHIKGDJ.AKLAEDIDDBC != 0)
			{
				HDJFEEPDHCA();
			}
			GLFDGCCKOBI = true;
			MBBKNMKKGNO();
			HCJGIPEGBNK(1);
			ONNBBEHONEN(PLOJGEPEHHL);
		}
	}

	internal bool CMFMNPFPEMG(int FANNFMDPCFB)
	{
		if (!ILKBJOILFNA || AKFBPHIKGDJ == null || PLOJGEPEHHL <= 0 || FANNFMDPCFB <= 0 || LGMLGIHMGOH == null || LGMLGIHMGOH.Count == 0)
		{
			return false;
		}
		uint num = ACICDLHOIDK.DILHPBGPPMH(FANNFMDPCFB);
		if (num == 0)
		{
			return false;
		}
		GCALLMGMCGI();
		bool result = false;
		for (int i = 0; i < LGMLGIHMGOH.Count; i++)
		{
			uint num2 = LGMLGIHMGOH.get_Item(i);
			if (num2 == 0)
			{
				continue;
			}
			uint num3 = ACICDLHOIDK.CBMMNJHIOLH(FECKCKGDJIF, num2);
			if (num3 != 0)
			{
				uint num4 = (uint)Math.Min((ulong)num3 + (ulong)num, 2147483647uL);
				uint num5 = FECKCKGDJIF + num4;
				if (num5 == 0)
				{
					num5 = ((num4 < int.MaxValue) ? 1u : uint.MaxValue);
				}
				if (num5 != num2)
				{
					LGMLGIHMGOH.set_Item(i, num5);
					result = true;
				}
			}
		}
		return result;
	}

	private static bool FOPPCIBHGLD(uint CMIJCFHPPEM)
	{
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CMIJCFHPPEM);
		if (dataById == null || dataById.HKPFCJPBJHF != 0 || string.IsNullOrEmpty(dataById.KIIOFBGKMPB))
		{
			return false;
		}
		bool result = false;
		string[] array = dataById.KIIOFBGKMPB.Split(',');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(':');
				if (array2.Length != 2 || !uint.TryParse(array2[1], out var result2))
				{
					return false;
				}
				NPJOBKMCFKI dataById2 = LKPKEOCIFAI.KCPLIFAHOFF.GetDataById(result2);
				if (dataById2 == null || !DLHPADDLOHD.Contains((int)dataById2.PAPJDGEPNMB))
				{
					return false;
				}
				result = true;
			}
		}
		return result;
	}

	private void GCALLMGMCGI()
	{
		if (ACICDLHOIDK.EOIDOHOJADJ(out var OKCEHEAJJHK))
		{
			FECKCKGDJIF = OKCEHEAJJHK;
		}
	}

	private void OILMAFKGCEJ(OIANGKCBMEC DCNCKLOKFJM)
	{
		string text = ((AKFBPHIKGDJ.AHFPLHOBFHB != null) ? AKFBPHIKGDJ.AHFPLHOBFHB.EFBNCCHMFCE : null);
		if (!string.IsNullOrEmpty(text))
		{
			switch (DCNCKLOKFJM)
			{
			case OIANGKCBMEC.Available:
				DNCPDCJEAIG.DIMLPEDMIBI?.BGKHMNBJOPK?.IMMOKPNBNPC(text);
				break;
			case OIANGKCBMEC.Unavailable:
				DNCPDCJEAIG.DIMLPEDMIBI.BGKHMNBJOPK?.IMMOKPNBNPC(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2003031), text));
				break;
			}
		}
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		if (JHPBPHNNDNB == NMBFAHLNFFF)
		{
			return;
		}
		JHPBPHNNDNB = NMBFAHLNFFF;
		if (ILKBJOILFNA)
		{
			if (JHPBPHNNDNB)
			{
				PCEIAEEHDKB();
			}
			else
			{
				HBJNIAACICC(OIANGKCBMEC.Unavailable);
			}
		}
	}

	private void ALKPHMHCNPG(JEGNKCAIGKE PAPJDGEPNMB)
	{
		if (GOJEOEPMLJK || !PFECNEMDPIO.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			OCPKMAPNEAI dMLAAAJAFLL = OCPKMAPNEAI.CPHAJOBJLKL(item);
			dMLAAAJAFLL.IMJEPJKHLDA = OMJJHMKPEPB.Gameplay;
			dMLAAAJAFLL.EECCFHLIFOE(DNCPDCJEAIG);
			DNCPDCJEAIG.ALKPHMHCNPG?.KPOBJBNKLJP(dMLAAAJAFLL);
			if (PAPJDGEPNMB != JEGNKCAIGKE.End)
			{
				IGFOFPADFLP.TryGetValue(item, out var value2);
				IGFOFPADFLP.set_Item(item, value2 + 1);
			}
		}
	}

	private void HPMAMABCLCA(KKNLEHECDDI EEPGILDJNCD)
	{
		if (EEPGILDJNCD != null)
		{
			JGKCNLCPGCI.Add(EEPGILDJNCD);
		}
	}

	private void ONNBBEHONEN(int AKPDMDMOEBL)
	{
		if (AKPDMDMOEBL > 0)
		{
			if (!APGDFKPGNML)
			{
				for (int i = 0; i < AKPDMDMOEBL; i++)
				{
					INOCFKIELJJ.Add(BEMHLDFOEAJ(AKFBPHIKGDJ.DCIAPEFGHDL));
				}
			}
			return;
		}
		for (int j = 0; j < -AKPDMDMOEBL; j++)
		{
			if (INOCFKIELJJ.Count <= 0)
			{
				break;
			}
			int index = INOCFKIELJJ.Count - 1;
			DMKADGNKAHF.ENKNKKOPGLH[] gGECHBBHIEG = INOCFKIELJJ.get_Item(index);
			INOCFKIELJJ.RemoveAt(index);
			GEAPFIHHJJL(gGECHBBHIEG);
		}
	}

	private void DBNCPILBMEF(JEGNKCAIGKE PAPJDGEPNMB)
	{
		if (!PFECNEMDPIO.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			if (IGFOFPADFLP.TryGetValue(item, out var value2) && value2 > 0)
			{
				if (value2 > 1)
				{
					IGFOFPADFLP.set_Item(item, value2 - 1);
				}
				else
				{
					IGFOFPADFLP.Remove(item);
				}
				OCPKMAPNEAI dMLAAAJAFLL = OCPKMAPNEAI.CPHAJOBJLKL(item);
				dMLAAAJAFLL.IMJEPJKHLDA = OMJJHMKPEPB.Gameplay;
				DNCPDCJEAIG.DBNCPILBMEF?.KPOBJBNKLJP(dMLAAAJAFLL);
			}
		}
	}

	public bool AICGDHBOOMO(uint OHIEAEDCIGB)
	{
		FECKCKGDJIF = OHIEAEDCIGB;
		foreach (KKNLEHECDDI item in JGKCNLCPGCI)
		{
			if (!item.CCLNFHBHAFC)
			{
				item.AICGDHBOOMO(OHIEAEDCIGB);
			}
		}
		if (LGMLGIHMGOH != null && LGMLGIHMGOH.Count > 0)
		{
			bool flag = true;
			for (int i = 0; i < LGMLGIHMGOH.Count; i++)
			{
				if (LGMLGIHMGOH.get_Item(i) == 0 || ACICDLHOIDK.MGKENBOMABJ(OHIEAEDCIGB, LGMLGIHMGOH.get_Item(i)))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return false;
			}
		}
		return true;
	}

	private void JDBAKNPAPLI()
	{
		KKNLEHECDDI[] array = JGKCNLCPGCI.ToArray();
		JGKCNLCPGCI.Clear();
		KKNLEHECDDI[] array2 = array;
		foreach (KKNLEHECDDI kKNLEHECDDI in array2)
		{
			kKNLEHECDDI.MFNJDMDKFLP?.GPOLBJDHLIF?.HKGBCBDMKKP(kKNLEHECDDI);
		}
	}

	public bool MKAPPIHKIMP()
	{
		if (!ILKBJOILFNA || !GGIPBMIKHBF || !JHPBPHNNDNB || GOJEOEPMLJK)
		{
			return false;
		}
		if (AKFBPHIKGDJ == null)
		{
			return false;
		}
		if (NHBKGCIIEJI != null && !NHBKGCIIEJI.NNANHFAGKBI(DNCPDCJEAIG))
		{
			return false;
		}
		if (AKFBPHIKGDJ.AAJKFPIHOLH.Count > 0)
		{
			NOIBENINIII iEELGIJIDAL = ((AFMKDCDOCCH.AFFJPPPMDLD && AFMKDCDOCCH.EHCMMOLACNH is CGLACFECBLB cGLACFECBLB) ? cGLACFECBLB.DBIJHAGHLNH : null);
			bool flag = false;
			{
				foreach (uint item in AKFBPHIKGDJ.AAJKFPIHOLH)
				{
					bool flag2 = flag;
					ALEKCAELCAI gPOLBJDHLIF = DNCPDCJEAIG.GPOLBJDHLIF;
					flag = flag2 | (gPOLBJDHLIF != null && gPOLBJDHLIF.OFMAIHGMOAD(item, this, new BKLKBBMDOEK
					{
						DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff,
						PMFHNCIIDAG = MCECGOJNAPA
					}, iEELGIJIDAL) == KHMCKKAAMOF.Success);
				}
				return flag;
			}
		}
		return true;
	}

	private void KGMMCOPECNL()
	{
		MKAPPIHKIMP();
	}

	private void HCJGIPEGBNK(int KAABCJHOAGA)
	{
		if (KAABCJHOAGA > 0)
		{
			if (!APGDFKPGNML && PIAEDDBFBKH == null)
			{
				PIAEDDBFBKH = BEMHLDFOEAJ(AKFBPHIKGDJ.DLNODCKAJBM);
			}
		}
		else if (PIAEDDBFBKH != null)
		{
			DMKADGNKAHF.ENKNKKOPGLH[] pIAEDDBFBKH = PIAEDDBFBKH;
			PIAEDDBFBKH = null;
			GEAPFIHHJJL(pIAEDDBFBKH);
		}
	}

	public HMNNDEOKFCD(NOIBENINIII OCFPBMHKNFO)
	{
		DNCPDCJEAIG = OCFPBMHKNFO;
	}

	public bool JGELFPBBMKF(int CCFNJIAIHMB, float? FFABEPFMOEI = null)
	{
		if (AKFBPHIKGDJ == null)
		{
			PLOJGEPEHHL = 0;
			return false;
		}
		if (CCFNJIAIHMB == 0 || !EEHHHEGCGAC)
		{
			return false;
		}
		GCALLMGMCGI();
		bool flag = CCFNJIAIHMB > 0;
		if (flag && FFABEPFMOEI.HasValue && !APGDFKPGNML)
		{
			GHPGGFNJCKD(FFABEPFMOEI.Value);
		}
		switch (AKFBPHIKGDJ.PHBAMAKIIIH)
		{
		case 1u:
			if (flag)
			{
				if (LGMLGIHMGOH == null || LGMLGIHMGOH.Count != 1)
				{
					LGMLGIHMGOH = new List<uint>(1) { OMIIMENBDCN() };
				}
				else
				{
					LGMLGIHMGOH.set_Item(0, OMIIMENBDCN());
				}
				ALKPHMHCNPG(JEGNKCAIGKE.Start);
			}
			break;
		case 2u:
			if (flag)
			{
				for (int i = 0; i < CCFNJIAIHMB; i++)
				{
					if (LGMLGIHMGOH.Count >= BLJIOGBOKNK)
					{
						LGMLGIHMGOH.RemoveAt(0);
					}
					LGMLGIHMGOH.Add(OMIIMENBDCN());
				}
				ALKPHMHCNPG(JEGNKCAIGKE.Start);
			}
			else
			{
				int num = Mathf.Min(LGMLGIHMGOH.Count, -CCFNJIAIHMB);
				for (int j = 0; j < num; j++)
				{
					LGMLGIHMGOH.RemoveAt(0);
				}
			}
			break;
		default:
			if (flag)
			{
				return false;
			}
			break;
		}
		int num2 = Mathf.Clamp(PLOJGEPEHHL + CCFNJIAIHMB, 0, BLJIOGBOKNK);
		if (num2 != PLOJGEPEHHL && JHPBPHNNDNB)
		{
			ONNBBEHONEN(num2 - PLOJGEPEHHL);
		}
		PLOJGEPEHHL = num2;
		return true;
	}

	public void FEFCMDCNIAL(JHKKLBHNJEL EFKLPICPEEE)
	{
		EPAKOPAEEKK = BHJKCPJMCGH.Local;
		EEKPIJAHOFK = EFKLPICPEEE.EEKPIJAHOFK;
		MCECGOJNAPA = EFKLPICPEEE.MCECGOJNAPA;
		FOGGPDJOKBP = EFKLPICPEEE.LOHJAGBDEKK;
		DIFODMKJDCG = EFKLPICPEEE.DIFODMKJDCG;
		PMFHNCIIDAG = EFKLPICPEEE.PMFHNCIIDAG;
		BNNBFGFAFLE = EFKLPICPEEE.BNNBFGFAFLE?.ConvertAll((BKLKBBMDOEK record) => record.Clone());
		if (BNNBFGFAFLE == null || BNNBFGFAFLE.Count == 0)
		{
			BNNBFGFAFLE = new List<BKLKBBMDOEK>(2)
			{
				new BKLKBBMDOEK
				{
					DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity,
					PMFHNCIIDAG = (FOGGPDJOKBP?.EJNJEKKMDMC ?? 0)
				},
				new BKLKBBMDOEK
				{
					DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff,
					PMFHNCIIDAG = MCECGOJNAPA
				}
			};
		}
		if (BNNBFGFAFLE.get_Item(BNNBFGFAFLE.Count - 1).DIFODMKJDCG != BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff || BNNBFGFAFLE.get_Item(BNNBFGFAFLE.Count - 1).PMFHNCIIDAG != MCECGOJNAPA)
		{
			BNNBFGFAFLE.Add(new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff,
				PMFHNCIIDAG = MCECGOJNAPA
			});
		}
		GADJKCPBAOA = EFKLPICPEEE.GADJKCPBAOA;
		PLOJGEPEHHL = EFKLPICPEEE.PLOJGEPEHHL;
		COPPGJFDFPJ(EFKLPICPEEE.GJIOAGGGBPM);
	}

	private void HDJFEEPDHCA()
	{
		if (!AFMKDCDOCCH.AFFJPPPMDLD)
		{
			AFMKDCDOCCH = DNCPDCJEAIG.IMDADOEHFMG?.BKLNOBHICGJ(AKFBPHIKGDJ.AKLAEDIDDBC, KGMMCOPECNL, this) ?? PEKJCKICBOP.FMGDOJANIPK;
			if (AFMKDCDOCCH.EHCMMOLACNH is KEFBMNIOBDB kEFBMNIOBDB)
			{
				kEFBMNIOBDB.BLNMMEAPOBA(MCECGOJNAPA);
			}
		}
	}

	private void GEAPFIHHJJL(DMKADGNKAHF.ENKNKKOPGLH[] GGECHBBHIEG)
	{
		for (int num = GGECHBBHIEG.Length - 1; num >= 0; num--)
		{
			DNCPDCJEAIG.CCGEDCMGLCK.OHDCKOABJNH(in GGECHBBHIEG[num]);
		}
	}

	internal uint[] CDPIJCLLHKM()
	{
		return LGMLGIHMGOH?.ToArray();
	}

	private uint OMIIMENBDCN()
	{
		if (FHGFCABIMMN <= 0f)
		{
			return 0u;
		}
		return FECKCKGDJIF + ACICDLHOIDK.DILHPBGPPMH((long)(FHGFCABIMMN * 1000f));
	}

	private void COPPGJFDFPJ(float FFABEPFMOEI = 1f)
	{
		AKFBPHIKGDJ = LKPKEOCIFAI.OHHKJNKPPLD.GetDataById(MCECGOJNAPA);
		if (AKFBPHIKGDJ == null)
		{
			Debug.LogError($"找不到对应Buff，请检查配置，Id: {MCECGOJNAPA}");
			FHGFCABIMMN = 0f;
			BLJIOGBOKNK = 0;
			return;
		}
		KBJMEPFHNJO(AKFBPHIKGDJ.PGPPGDLODIG);
		GHPGGFNJCKD(FFABEPFMOEI);
		BLJIOGBOKNK = (int)AKFBPHIKGDJ.HDLEPFNFJBP;
		LGMLGIHMGOH = new List<uint>(BLJIOGBOKNK);
		if (!string.IsNullOrEmpty(AKFBPHIKGDJ.AOILIMPLLND))
		{
			string[] array = AKFBPHIKGDJ.AOILIMPLLND.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (uint.TryParse(array2[0], out var result) && uint.TryParse(array2[1], out var result2))
				{
					if (!PFECNEMDPIO.TryGetValue((JEGNKCAIGKE)result, out var value))
					{
						value = new HashSet<uint>();
						PFECNEMDPIO.Add((JEGNKCAIGKE)result, value);
					}
					value.Add(result2);
				}
			}
		}
		if (!string.IsNullOrEmpty(AKFBPHIKGDJ.GDOIMPJOAPF))
		{
			NHBKGCIIEJI = GMDAAAIJAEB.MCJIKJFDIIN(AKFBPHIKGDJ.GDOIMPJOAPF);
		}
		PHADBIHEAOA = GMDAAAIJAEB.MCJIKJFDIIN(AKFBPHIKGDJ.GLIFOBIOENP);
		if (AKFBPHIKGDJ.AKLAEDIDDBC != 0)
		{
			BPDDGNGPHFM = LKPKEOCIFAI.CKELIBKPLMD.GetDataById(AKFBPHIKGDJ.AKLAEDIDDBC);
		}
		IIADCLDIMMM = AKFBPHIKGDJ.AAJKFPIHOLH.Count > 0;
		foreach (uint item in AKFBPHIKGDJ.AAJKFPIHOLH)
		{
			if (!FOPPCIBHGLD(item))
			{
				IIADCLDIMMM = false;
				break;
			}
		}
	}

	public int OBLFGBINGMM(int JJHIEGJDPCP)
	{
		DMKADGNKAHF dMKADGNKAHF = DNCPDCJEAIG?.MFIOGNJJLCB;
		if (dMKADGNKAHF == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < INOCFKIELJJ.Count; i++)
		{
			num += HFIMEINAEEE(dMKADGNKAHF, INOCFKIELJJ.get_Item(i), JJHIEGJDPCP);
		}
		if (PIAEDDBFBKH != null)
		{
			num += HFIMEINAEEE(dMKADGNKAHF, PIAEDDBFBKH, JJHIEGJDPCP);
		}
		return num;
	}

	public void FEFCMDCNIAL(KKGDMPALLHC GHKBODMCNCP)
	{
		APGDFKPGNML = true;
		EPAKOPAEEKK = BHJKCPJMCGH.ServerSync;
		MCECGOJNAPA = GHKBODMCNCP.MCECGOJNAPA;
		if (GHKBODMCNCP.FAPPEIDIHBH != 0)
		{
			NOIBENINIII DKCCIKDMMLJ;
			if (GHKBODMCNCP.FAPPEIDIHBH == DNCPDCJEAIG.EJNJEKKMDMC)
			{
				FOGGPDJOKBP = DNCPDCJEAIG;
			}
			else if (DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(GHKBODMCNCP.FAPPEIDIHBH, out DKCCIKDMMLJ))
			{
				FOGGPDJOKBP = DKCCIKDMMLJ;
			}
			else
			{
				Debug.LogError($"无法找到ServerId为{GHKBODMCNCP.FAPPEIDIHBH}的Entity作为Buff来源者");
			}
		}
		DIFODMKJDCG = KKIBAKJBOII.Entity;
		PMFHNCIIDAG = DNCPDCJEAIG.EJNJEKKMDMC;
		BNNBFGFAFLE = new List<BKLKBBMDOEK>(2)
		{
			new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity,
				PMFHNCIIDAG = (FOGGPDJOKBP?.EJNJEKKMDMC ?? 0)
			},
			new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff,
				PMFHNCIIDAG = MCECGOJNAPA
			}
		};
		PLOJGEPEHHL = Mathf.Max(GHKBODMCNCP.CBLHHMLLKCE, 1);
		COPPGJFDFPJ();
		GCALLMGMCGI();
		LGMLGIHMGOH.Clear();
		if (GHKBODMCNCP.KNNLEEGHJAI == null || GHKBODMCNCP.KNNLEEGHJAI.Count <= 0)
		{
			return;
		}
		foreach (GAKNPFGHLGO item in GHKBODMCNCP.KNNLEEGHJAI)
		{
			LGMLGIHMGOH.Add(KKPBMAHBOPP(item));
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Darkov.Common;
using GF.DarKov.Aoi;
using Google.Protobuf.Collections;
using UnityEngine;

public class NJEKICIHNIN
{
	private readonly struct NGEGKNKOKKD(string AIAFJJENNMK, MKKAIGKJIDE AKPCOGEBAEI)
	{
		public readonly string BELCOBHJFPH = AIAFJJENNMK;

		public readonly MKKAIGKJIDE IGIDACAHJMJ = AKPCOGEBAEI;
	}

	private readonly struct JPCPLFNCBNN(float BKAHDCCPEHL, MKKAIGKJIDE AKPCOGEBAEI, bool FLEAACOBJLN)
	{
		public readonly float OLFFCCHBKAN = BKAHDCCPEHL;

		public readonly MKKAIGKJIDE IGIDACAHJMJ = AKPCOGEBAEI;

		public readonly bool GDPDPICOGLM = FLEAACOBJLN;
	}

	private const float LGODKOLMFKD = 50f;

	private const float IHCCJPJCIMF = 2f;

	private const int JPBNKDGELEE = 4;

	private const int NFAHFPCEIPN = 16;

	private const float FFBCGCEMGFM = 10f;

	private const float DPMGKBBGHKH = 15f;

	private const float PDNIICKNGNN = 10f;

	private const float BLHOCBDHAED = 150f;

	private const float IPGCOIPJGBJ = 30f;

	private const float BKJCLLMLKBA = 1f;

	private const float BGPNJMNBLHP = 30f;

	private readonly Queue<NGEGKNKOKKD> BJLAJBFMJIN = new Queue<NGEGKNKOKKD>();

	private readonly HashSet<string> JKDEIKHOIJK = new HashSet<string>();

	private readonly List<DEADNLFFIOM> AFBKJGEGEEA = new List<DEADNLFFIOM>();

	private readonly Dictionary<string, EPKCLGJDHJM> MFMDPMMLDDJ = new Dictionary<string, EPKCLGJDHJM>();

	private readonly Dictionary<string, JPCPLFNCBNN> LAFACDADCBD = new Dictionary<string, JPCPLFNCBNN>();

	private readonly HashSet<string> GJHIJICGMAF = new HashSet<string>();

	private readonly HashSet<EPKCLGJDHJM> OGNPPOHMHHD = new HashSet<EPKCLGJDHJM>();

	private readonly List<string> OMDOMDAHOEB = new List<string>();

	[CompilerGenerated]
	private DCHHBEAFFFB BIOFDMBNNBF__BackingField;

	private float KJEBANGMDGB;

	private readonly List<string> LMAMIHENGAO = new List<string>();

	private readonly List<string> JGHIFOKOCPH = new List<string>();

	[CompilerGenerated]
	private DCHHBEAFFFB NPJCPDOJCAN__BackingField;

	private float NNMGFBNGAMB;

	private readonly List<string> BPNPGJHJNPH = new List<string>();

	[CompilerGenerated]
	private DCHHBEAFFFB NEILEOBABIO__BackingField;

	private float ENHKMICMGAH;

	private readonly List<string> LCGPJDAJODM = new List<string>();

	[CompilerGenerated]
	private DCHHBEAFFFB NACGCKNIMDP__BackingField;

	private float GHOBCFEHBFN;

	private float DCLPPJACGGA;

	private float DCPNJDGILAI;

	private OALGMBHIEJB MECAACCPPNN;

	private bool AMDMLPEHMMJ;

	private float DHKPGFBNLJN;

	private float APFMALCPMGM;

	private OALGMBHIEJB DOBABLNICND;

	private float PANHLGLHIMJ;

	private float IAFNJDAOBIB;

	private OALGMBHIEJB BMHJJEKBGBA;

	private float CIEHPGBBKDA;

	private readonly JJMHDGFFEKL DEDNLKENKCC = new JJMHDGFFEKL();

	private float LFAENIHMGMN;

	private float OFJOLHAFGHP;

	private readonly List<string> NLPNCBKNAHP = new List<string>();

	private readonly List<string> GHJPKDCJIBE = new List<string>();

	private readonly Action<FPMAOCPFJND> NHCPHHJDHLF;

	private static CBCLCGLIMIH FKJPECDMFFE => DMAIBPDOCDD.JPOHKHIBACO;

	public DCHHBEAFFFB IPPPIFAAMFO
	{
		[CompilerGenerated]
		get
		{
			return BIOFDMBNNBF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BIOFDMBNNBF__BackingField = value;
		}
	}

	public DCHHBEAFFFB EGLLBGGJFCJ
	{
		[CompilerGenerated]
		get
		{
			return NPJCPDOJCAN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NPJCPDOJCAN__BackingField = value;
		}
	}

	public DCHHBEAFFFB JCDANNBCCJN
	{
		[CompilerGenerated]
		get
		{
			return NEILEOBABIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEILEOBABIO__BackingField = value;
		}
	}

	public DCHHBEAFFFB FJOMJJHIOMH
	{
		[CompilerGenerated]
		get
		{
			return NACGCKNIMDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NACGCKNIMDP__BackingField = value;
		}
	}

	internal void GLJIJAIFLOE()
	{
		if (Time.realtimeSinceStartup >= OFJOLHAFGHP)
		{
			OFJOLHAFGHP = Time.realtimeSinceStartup + 1f;
			INCKDOFLILH();
		}
		KFLJIDFBBBA();
	}

	public int NGCGPNNEHJA()
	{
		int count = GJHIJICGMAF.Count;
		GJHIJICGMAF.Clear();
		return count;
	}

	public bool BAMGLILCNMM()
	{
		if (JCDANNBCCJN != DCHHBEAFFFB.InFlight)
		{
			return true;
		}
		if (DKHPEKIMNKL(BPNPGJHJNPH, HEHLLPKFACO.IMEHFOJFKKB.EKMHDALFAJA))
		{
			JCDANNBCCJN = DCHHBEAFFFB.Done;
			IAFNJDAOBIB = Time.realtimeSinceStartup;
			BMHJJEKBGBA = ((!HJNODIFGOCN(BPNPGJHJNPH)) ? OALGMBHIEJB.Satisfied : OALGMBHIEJB.SatisfiedWithFail);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
			return true;
		}
		if (Time.realtimeSinceStartup >= ENHKMICMGAH)
		{
			JCDANNBCCJN = DCHHBEAFFFB.Done;
			IAFNJDAOBIB = Time.realtimeSinceStartup;
			BMHJJEKBGBA = OALGMBHIEJB.SoftTimeout;
			ICGIBJMKKJL.JDBICMFCDPD($"[PoolPreload] 怪物静态预载软超时({15f:F0}s)强制放行 loading");
			return true;
		}
		return false;
	}

	public bool GPJKCDNOAFI()
	{
		if (EGLLBGGJFCJ != DCHHBEAFFFB.InFlight)
		{
			return true;
		}
		if (DKHPEKIMNKL(LMAMIHENGAO, PMCFGCALGNN.IMEHFOJFKKB.EKMHDALFAJA) && DKHPEKIMNKL(JGHIFOKOCPH, BIDOKDGDHAL.IMEHFOJFKKB.EKMHDALFAJA))
		{
			EGLLBGGJFCJ = DCHHBEAFFFB.Done;
			APFMALCPMGM = Time.realtimeSinceStartup;
			DOBABLNICND = ((!HJNODIFGOCN(LMAMIHENGAO)) ? OALGMBHIEJB.Satisfied : OALGMBHIEJB.SatisfiedWithFail);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
			return true;
		}
		if (Time.realtimeSinceStartup >= NNMGFBNGAMB)
		{
			EGLLBGGJFCJ = DCHHBEAFFFB.Done;
			APFMALCPMGM = Time.realtimeSinceStartup;
			DOBABLNICND = OALGMBHIEJB.SoftTimeout;
			ICGIBJMKKJL.JDBICMFCDPD($"[PoolPreload] 子弹预载软超时({10f:F0}s)强制放行 loading");
			return true;
		}
		return false;
	}

	public void AKPEIMDHBOJ(ref BJEFLEMKPCF HFEMJJCELEG)
	{
		HFEMJJCELEG.AFCIKGHEFKC = new BKOHFBGDIGK(IPPPIFAAMFO, DCLPPJACGGA, DCPNJDGILAI, MECAACCPPNN, OMDOMDAHOEB.Count);
		HFEMJJCELEG.HGCEGHMADBN = new BKOHFBGDIGK(EGLLBGGJFCJ, DHKPGFBNLJN, APFMALCPMGM, DOBABLNICND, LMAMIHENGAO.Count);
		HFEMJJCELEG.KIJOFPLEKJP = new BKOHFBGDIGK(JCDANNBCCJN, PANHLGLHIMJ, IAFNJDAOBIB, BMHJJEKBGBA, BPNPGJHJNPH.Count);
		HFEMJJCELEG.JKHKMDEPPEN = BJLAJBFMJIN.Count;
		int num = 0;
		foreach (KeyValuePair<string, JPCPLFNCBNN> item in LAFACDADCBD)
		{
			if (item.Value.GDPDPICOGLM)
			{
				num++;
			}
		}
		HFEMJJCELEG.ACFFPPEOJHM = num;
		HFEMJJCELEG.CNECFBGICBN = LAFACDADCBD.Count - num;
		HFEMJJCELEG.JKBNGDLLLCF = GJHIJICGMAF.Count;
		HFEMJJCELEG.PHIELACJCGM = EGLLBGGJFCJ == DCHHBEAFFFB.InFlight || JCDANNBCCJN == DCHHBEAFFFB.InFlight || FJOMJJHIOMH == DCHHBEAFFFB.InFlight;
		HFEMJJCELEG.COJNNPHECAB = (HFEMJJCELEG.PHIELACJCGM ? 16 : 4);
	}

	private void INCKDOFLILH()
	{
		if (LAFACDADCBD.Count == 0)
		{
			return;
		}
		NLPNCBKNAHP.Clear();
		GHJPKDCJIBE.Clear();
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (KeyValuePair<string, JPCPLFNCBNN> item in LAFACDADCBD)
		{
			JCDMCOJAJFD jCDMCOJAJFD = FKJPECDMFFE?.DAFFNIFCKPD(item.Key);
			if (jCDMCOJAJFD != null && jCDMCOJAJFD.IMFMKLGPHBM >= item.Value.IGIDACAHJMJ.EKMHDALFAJA)
			{
				NLPNCBKNAHP.Add(item.Key);
			}
			else if (item.Value.GDPDPICOGLM && realtimeSinceStartup - item.Value.OLFFCCHBKAN > item.Value.IGIDACAHJMJ.IPPIGGMJHND)
			{
				GHJPKDCJIBE.Add(item.Key);
			}
		}
		foreach (string item2 in NLPNCBKNAHP)
		{
			LAFACDADCBD.Remove(item2);
		}
		NLPNCBKNAHP.Clear();
		foreach (string item3 in GHJPKDCJIBE)
		{
			JABAGPDCLAN(item3, "超时未落池");
		}
		GHJPKDCJIBE.Clear();
	}

	private bool DKHPEKIMNKL(List<string> DPNDBEBCAGB, int GEHEJEKGCGI)
	{
		foreach (string item in DPNDBEBCAGB)
		{
			if (!GJHIJICGMAF.Contains(item))
			{
				JCDMCOJAJFD jCDMCOJAJFD = FKJPECDMFFE?.DAFFNIFCKPD(item);
				if (jCDMCOJAJFD == null || jCDMCOJAJFD.IMFMKLGPHBM < GEHEJEKGCGI)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void JABAGPDCLAN(string LJOKKHADJFE, string MOCNOCHBIGD)
	{
		string text = "Unknown";
		if (LAFACDADCBD.TryGetValue(LJOKKHADJFE, out var value))
		{
			text = value.IGIDACAHJMJ.GetType().Name;
			LAFACDADCBD.Remove(LJOKKHADJFE);
		}
		GJHIJICGMAF.Add(LJOKKHADJFE);
		if (OMDOMDAHOEB.Remove(LJOKKHADJFE))
		{
			AMDMLPEHMMJ = true;
			ICGIBJMKKJL.HCACLDKOOCC("[PoolPreload] 玩家角色预载失败,解放 loading 门禁 path=" + LJOKKHADJFE);
		}
		ICGIBJMKKJL.HCACLDKOOCC("[PoolPreload] 预载失败进黑名单 类别=" + text + " 原因=" + MOCNOCHBIGD + " path=" + LJOKKHADJFE);
	}

	private static bool KIDOPFHDDBD(out Vector3 OEKBDIEELED)
	{
		OEKBDIEELED = Vector3.zero;
		DarkovPlayerSpawnPointConfig darkovPlayerSpawnPointConfig = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>()?.GIOBHAJFLIB();
		if (darkovPlayerSpawnPointConfig == null)
		{
			return false;
		}
		OEKBDIEELED = darkovPlayerSpawnPointConfig.position;
		return true;
	}

	public void BBMNBIOMJCE(List<string> OKCBOCACPEH)
	{
		OMDOMDAHOEB.Clear();
		DCLPPJACGGA = Time.realtimeSinceStartup;
		DCPNJDGILAI = 0f;
		MECAACCPPNN = OALGMBHIEJB.None;
		AMDMLPEHMMJ = false;
		if (OKCBOCACPEH != null)
		{
			foreach (string item in OKCBOCACPEH)
			{
				if (!string.IsNullOrEmpty(item) && !GJHIJICGMAF.Contains(item) && !OMDOMDAHOEB.Contains(item))
				{
					OMDOMDAHOEB.Add(item);
				}
			}
		}
		if (OMDOMDAHOEB.Count == 0)
		{
			IPPPIFAAMFO = DCHHBEAFFFB.Done;
			DCPNJDGILAI = Time.realtimeSinceStartup;
			MECAACCPPNN = OALGMBHIEJB.Empty;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
			return;
		}
		IPPPIFAAMFO = DCHHBEAFFFB.InFlight;
		KJEBANGMDGB = Time.realtimeSinceStartup + 30f;
		OJGGAENIIIB iMEHFOJFKKB = OJGGAENIIIB.IMEHFOJFKKB;
		_ = OMDOMDAHOEB.Count;
		for (int num = OMDOMDAHOEB.Count - 1; num >= 0; num--)
		{
			DMHBKPJGJMG(OMDOMDAHOEB.get_Item(num), iMEHFOJFKKB.EKMHDALFAJA, iMEHFOJFKKB);
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
	}

	public bool LOFFICAKCHE()
	{
		KFLJIDFBBBA();
		return IPPPIFAAMFO != DCHHBEAFFFB.InFlight;
	}

	public NJEKICIHNIN()
	{
		NHCPHHJDHLF = BDKBLOJKBGA;
	}

	private bool HJNODIFGOCN(List<string> DPNDBEBCAGB)
	{
		foreach (string item in DPNDBEBCAGB)
		{
			if (GJHIJICGMAF.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public void PIDFMONPPEA(List<string> EJAPKFKLGAL)
	{
		EJAPKFKLGAL.Clear();
		foreach (string item in GJHIJICGMAF)
		{
			EJAPKFKLGAL.Add(item);
		}
	}

	private bool FKGNNGIAIII()
	{
		if (!DEDNLKENKCC.INIHKDOFMLL())
		{
			return false;
		}
		DarKovAoiRuntimeConfig darKovAoiRuntimeConfig = DarKovAoiRuntimeConfig.JIDMBPOKILI();
		LPIDFFJBKED lPIDFFJBKED = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.BBFLBABAMJG;
		if (darKovAoiRuntimeConfig == null || lPIDFFJBKED == null)
		{
			return false;
		}
		if (DEDNLKENKCC.HDEDEAJPANJ().sqrMagnitude < 0.0001f)
		{
			return false;
		}
		if (lPIDFFJBKED is FDMLJBGFLJA fDMLJBGFLJA)
		{
			fDMLJBGFLJA.MFOGPANNPIO(PFOODOBIPBM.Monster, AFBKJGEGEEA);
		}
		else
		{
			AFBKJGEGEEA.Clear();
			AFBKJGEGEEA.AddRange(lPIDFFJBKED.BLHMOCIPJFB(PFOODOBIPBM.Monster));
		}
		if (MFMDPMMLDDJ.Count > 0)
		{
			NLPNCBKNAHP.Clear();
			foreach (KeyValuePair<string, EPKCLGJDHJM> item in MFMDPMMLDDJ)
			{
				if (!LAFACDADCBD.ContainsKey(item.Key))
				{
					JCDMCOJAJFD jCDMCOJAJFD = FKJPECDMFFE?.DAFFNIFCKPD(item.Key);
					if (jCDMCOJAJFD == null || jCDMCOJAJFD.IMFMKLGPHBM <= 0)
					{
						NLPNCBKNAHP.Add(item.Key);
					}
				}
			}
			foreach (string item2 in NLPNCBKNAHP)
			{
				MFMDPMMLDDJ.Remove(item2);
			}
			NLPNCBKNAHP.Clear();
		}
		Vector3 vector = DEDNLKENKCC.HDEDEAJPANJ();
		float num = darKovAoiRuntimeConfig.CPHHKHNIKEB + 50f;
		float num2 = num * num;
		int num3 = 0;
		OGNPPOHMHHD.Clear();
		foreach (DEADNLFFIOM item3 in AFBKJGEGEEA)
		{
			if (!(item3.MBJEKCKOAJM is JCKMLKBLMDJ { HNMAKIIFAMF: { JCKANLNOLGO: not null } hNMAKIIFAMF }))
			{
				continue;
			}
			bool flag = item3.IGIGMFBACPM && !item3.LADOMFNPHAO;
			if (flag)
			{
				OGNPPOHMHHD.Add(hNMAKIIFAMF.JCKANLNOLGO);
			}
			if (!item3.ODAEEKNENEM && flag && !((item3.MICOJKOEJPG - vector).sqrMagnitude > num2))
			{
				string text = hNMAKIIFAMF.CLGLCIFGEKK(0u);
				if (!string.IsNullOrEmpty(text) && !GJHIJICGMAF.Contains(text) && !MFMDPMMLDDJ.ContainsKey(text))
				{
					MFMDPMMLDDJ.Add(text, hNMAKIIFAMF.JCKANLNOLGO);
					NDIDENHCLMC(text, HEHLLPKFACO.IMEHFOJFKKB);
					num3++;
				}
			}
		}
		AFBKJGEGEEA.Clear();
		AMJPLGHBHLL();
		if (num3 > 0)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
		}
		return true;
	}

	private void KFLJIDFBBBA()
	{
		if (IPPPIFAAMFO != DCHHBEAFFFB.InFlight)
		{
			return;
		}
		int num = OJGGAENIIIB.IMEHFOJFKKB.EKMHDALFAJA;
		bool flag = true;
		foreach (string item in OMDOMDAHOEB)
		{
			JCDMCOJAJFD jCDMCOJAJFD = FKJPECDMFFE?.DAFFNIFCKPD(item);
			if (jCDMCOJAJFD == null || jCDMCOJAJFD.IMFMKLGPHBM < num)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			IPPPIFAAMFO = DCHHBEAFFFB.Done;
			DCPNJDGILAI = Time.realtimeSinceStartup;
			MECAACCPPNN = ((!AMDMLPEHMMJ) ? OALGMBHIEJB.Satisfied : OALGMBHIEJB.SatisfiedWithFail);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
		}
		else if (Time.realtimeSinceStartup >= KJEBANGMDGB)
		{
			IPPPIFAAMFO = DCHHBEAFFFB.Done;
			DCPNJDGILAI = Time.realtimeSinceStartup;
			MECAACCPPNN = OALGMBHIEJB.SoftTimeout;
			ICGIBJMKKJL.JDBICMFCDPD($"[PoolPreload] 玩家编队角色预载兜底超时({30f:F0}s)强制放行 loading");
		}
	}

	private void BDKBLOJKBGA(FPMAOCPFJND PLDNADKNAIA)
	{
		if (!string.IsNullOrEmpty(PLDNADKNAIA.LJOKKHADJFE))
		{
			if (PLDNADKNAIA.GMBKEIFHFIC != null || PLDNADKNAIA.NKLKCJCOOIE)
			{
				LAFACDADCBD.Remove(PLDNADKNAIA.LJOKKHADJFE);
			}
			else if (LAFACDADCBD.ContainsKey(PLDNADKNAIA.LJOKKHADJFE))
			{
				JABAGPDCLAN(PLDNADKNAIA.LJOKKHADJFE, "加载失败(疑似路径/配置错误)");
			}
		}
	}

	private void NDIDENHCLMC(string AIAFJJENNMK, MKKAIGKJIDE AKPCOGEBAEI)
	{
		if (!LAFACDADCBD.ContainsKey(AIAFJJENNMK))
		{
			LAFACDADCBD.Add(AIAFJJENNMK, new JPCPLFNCBNN(Time.realtimeSinceStartup, AKPCOGEBAEI, FLEAACOBJLN: false));
		}
		for (int i = 0; i < AKPCOGEBAEI.EKMHDALFAJA; i++)
		{
			BJLAJBFMJIN.Enqueue(new NGEGKNKOKKD(AIAFJJENNMK, AKPCOGEBAEI));
		}
	}

	private void DMHBKPJGJMG(string AIAFJJENNMK, int CLAJAFLEIKJ, MKKAIGKJIDE AKPCOGEBAEI)
	{
		CBCLCGLIMIH cBCLCGLIMIH = FKJPECDMFFE;
		if (cBCLCGLIMIH != null)
		{
			if (!LAFACDADCBD.ContainsKey(AIAFJJENNMK))
			{
				LAFACDADCBD.Add(AIAFJJENNMK, new JPCPLFNCBNN(Time.realtimeSinceStartup, AKPCOGEBAEI, FLEAACOBJLN: true));
			}
			cBCLCGLIMIH.IDJLLAONGIH(AIAFJJENNMK, CLAJAFLEIKJ, AKPCOGEBAEI, NHCPHHJDHLF);
		}
	}

	internal void GHDBAKPHINH()
	{
		if (Time.realtimeSinceStartup >= LFAENIHMGMN && FKGNNGIAIII())
		{
			LFAENIHMGMN = Time.realtimeSinceStartup + 2f;
		}
	}

	internal void DJDFIBLMIEN()
	{
		CIEHPGBBKDA = Time.realtimeSinceStartup;
		LFAENIHMGMN = 0f;
	}

	private static bool CKEGLBENEBP(string ODADCCDPCIN, out Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM = Vector3.zero;
		if (string.IsNullOrEmpty(ODADCCDPCIN))
		{
			return false;
		}
		string[] array = ODADCCDPCIN.Split(',');
		if (array.Length < 3)
		{
			return false;
		}
		if (!float.TryParse(array[0], out var result) || !float.TryParse(array[1], out var result2) || !float.TryParse(array[2], out var result3))
		{
			return false;
		}
		OPADFCOKLIM = new Vector3(result, result2, result3) / 100f;
		return true;
	}

	private static uint AINJBMHONII()
	{
		NAOGBCEJCKK nAOGBCEJCKK = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE;
		if (nAOGBCEJCKK == null)
		{
			return 0u;
		}
		if (nAOGBCEJCKK.AIFCEJLKKGL == 0)
		{
			return nAOGBCEJCKK.HJIANIHGBOK;
		}
		return nAOGBCEJCKK.AIFCEJLKKGL;
	}

	public bool PJHGJGKJGJI()
	{
		LMAMIHENGAO.Clear();
		JKDEIKHOIJK.Clear();
		DHKPGFBNLJN = Time.realtimeSinceStartup;
		APFMALCPMGM = 0f;
		DOBABLNICND = OALGMBHIEJB.None;
		PMCFGCALGNN iMEHFOJFKKB = PMCFGCALGNN.IMEHFOJFKKB;
		LKPKEOCIFAI.DKDJNIMAIJM.ForcePreLoadAll();
		foreach (AFNLIALJFKH item in LKPKEOCIFAI.DKDJNIMAIJM.GetList())
		{
			string text = item.FFFLGGMOJLA;
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(text);
				if (!string.IsNullOrEmpty(text2) && !GJHIJICGMAF.Contains(text2) && JKDEIKHOIJK.Add(text2))
				{
					LMAMIHENGAO.Add(text2);
					NDIDENHCLMC(text2, iMEHFOJFKKB);
				}
			}
		}
		RepeatedField<GLHJJIHKCFG> repeatedField = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.CPKBPLNJJAK?.NNLNCDFHMCM;
		if (repeatedField != null)
		{
			foreach (GLHJJIHKCFG item2 in repeatedField)
			{
				if (item2 == null || item2.CMNLKANEFNO == 0)
				{
					continue;
				}
				KMNNAKMEPGJ dataById = LKPKEOCIFAI.MGADKEJCHOL.GetDataById(item2.CMNLKANEFNO, ignoreEmpty: true);
				if (dataById != null && !string.IsNullOrEmpty(dataById.CNELBGOCMON))
				{
					string text3 = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(dataById.CNELBGOCMON);
					if (!string.IsNullOrEmpty(text3) && !GJHIJICGMAF.Contains(text3) && JKDEIKHOIJK.Add(text3))
					{
						LMAMIHENGAO.Add(text3);
						NDIDENHCLMC(text3, iMEHFOJFKKB);
					}
				}
			}
		}
		JGHIFOKOCPH.Clear();
		BIDOKDGDHAL iMEHFOJFKKB2 = BIDOKDGDHAL.IMEHFOJFKKB;
		LKPKEOCIFAI.APCMKDJMNMA.ForcePreLoadAll();
		foreach (NCGHANHNNMI item3 in LKPKEOCIFAI.APCMKDJMNMA.GetList())
		{
			if (item3 != null && IIEGFOHHJID(item3.PAPJDGEPNMB) && !string.IsNullOrEmpty(item3.JOKHGFMKLHL))
			{
				string text4 = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(item3.JOKHGFMKLHL);
				if (!string.IsNullOrEmpty(text4) && !GJHIJICGMAF.Contains(text4) && JKDEIKHOIJK.Add(text4))
				{
					JGHIFOKOCPH.Add(text4);
					NDIDENHCLMC(text4, iMEHFOJFKKB2);
				}
			}
		}
		JKDEIKHOIJK.Clear();
		if (LMAMIHENGAO.Count == 0 && JGHIFOKOCPH.Count == 0)
		{
			EGLLBGGJFCJ = DCHHBEAFFFB.Done;
			APFMALCPMGM = Time.realtimeSinceStartup;
			DOBABLNICND = OALGMBHIEJB.Empty;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
			return true;
		}
		EGLLBGGJFCJ = DCHHBEAFFFB.InFlight;
		NNMGFBNGAMB = Time.realtimeSinceStartup + 10f;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
		return true;
	}

	public bool JEDHBHGMLHF()
	{
		uint num = AINJBMHONII();
		if (num == 0 || !KIDOPFHDDBD(out var OEKBDIEELED))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[PoolPreload] 怪物静态预载跳过:地图或出生点不可得 mapId={num}");
			return false;
		}
		DarKovAoiRuntimeConfig darKovAoiRuntimeConfig = DarKovAoiRuntimeConfig.JIDMBPOKILI();
		float num2 = ((darKovAoiRuntimeConfig != null) ? (darKovAoiRuntimeConfig.CPHHKHNIKEB + 50f) : 150f);
		float num3 = num2 * num2;
		BPNPGJHJNPH.Clear();
		JKDEIKHOIJK.Clear();
		PANHLGLHIMJ = Time.realtimeSinceStartup;
		IAFNJDAOBIB = 0f;
		BMHJJEKBGBA = OALGMBHIEJB.None;
		HEHLLPKFACO iMEHFOJFKKB = HEHLLPKFACO.IMEHFOJFKKB;
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		if (bKMDJICAOOE == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[PoolPreload] 怪物静态预载跳过:关卡难度配置模块不可用 mapId={num}");
			return false;
		}
		foreach (ILJHDKHNLJC item in bKMDJICAOOE.DEEACBNFBMG())
		{
			if (item == null)
			{
				continue;
			}
			foreach (uint item2 in item.MGOPCNGBLJH)
			{
				if (!bKMDJICAOOE.GECBELECNKF(item2, out var DMLAAAJAFLL) || DMLAAAJAFLL == null || DMLAAAJAFLL.KHKFAGIGPKP == 0 || !CKEGLBENEBP(DMLAAAJAFLL.OPADFCOKLIM, out var OPADFCOKLIM) || (OPADFCOKLIM - OEKBDIEELED).sqrMagnitude > num3)
				{
					continue;
				}
				FHCOGMKFCOD dataById = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(DMLAAAJAFLL.KHKFAGIGPKP);
				if (dataById == null || dataById.FPGEFLMBLHH == 0)
				{
					continue;
				}
				BJDKAJNLCPA bJDKAJNLCPA = new BJDKAJNLCPA(dataById.FPGEFLMBLHH);
				if (bJDKAJNLCPA.JCKANLNOLGO == null)
				{
					continue;
				}
				string text = bJDKAJNLCPA.CLGLCIFGEKK(0u);
				if (!string.IsNullOrEmpty(text) && !GJHIJICGMAF.Contains(text) && JKDEIKHOIJK.Add(text))
				{
					if (!MFMDPMMLDDJ.ContainsKey(text))
					{
						MFMDPMMLDDJ.Add(text, bJDKAJNLCPA.JCKANLNOLGO);
					}
					BPNPGJHJNPH.Add(text);
					NDIDENHCLMC(text, iMEHFOJFKKB);
				}
			}
		}
		JKDEIKHOIJK.Clear();
		if (BPNPGJHJNPH.Count == 0)
		{
			JCDANNBCCJN = DCHHBEAFFFB.Done;
			IAFNJDAOBIB = Time.realtimeSinceStartup;
			BMHJJEKBGBA = OALGMBHIEJB.Empty;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
			return true;
		}
		JCDANNBCCJN = DCHHBEAFFFB.InFlight;
		ENHKMICMGAH = Time.realtimeSinceStartup + 15f;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
		return true;
	}

	private void AMJPLGHBHLL()
	{
		if (MFMDPMMLDDJ.Count == 0 || Time.realtimeSinceStartup - CIEHPGBBKDA < 30f)
		{
			return;
		}
		NLPNCBKNAHP.Clear();
		foreach (KeyValuePair<string, EPKCLGJDHJM> item in MFMDPMMLDDJ)
		{
			if (OGNPPOHMHHD.Contains(item.Value) || LAFACDADCBD.ContainsKey(item.Key))
			{
				continue;
			}
			JCDMCOJAJFD jCDMCOJAJFD = FKJPECDMFFE?.DAFFNIFCKPD(item.Key);
			if (jCDMCOJAJFD != null)
			{
				if (jCDMCOJAJFD.IGIDACAHJMJ != HEHLLPKFACO.IMEHFOJFKKB)
				{
					NLPNCBKNAHP.Add(item.Key);
					continue;
				}
				if (jCDMCOJAJFD.MNMOLEJFLEP > 0)
				{
					continue;
				}
				FKJPECDMFFE?.DNMIPDPJJLH(item.Key);
			}
			NLPNCBKNAHP.Add(item.Key);
		}
		foreach (string item2 in NLPNCBKNAHP)
		{
			MFMDPMMLDDJ.Remove(item2);
		}
		if (NLPNCBKNAHP.Count > 0)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
		}
		NLPNCBKNAHP.Clear();
	}

	public bool HNJOBKEDINL()
	{
		LCGPJDAJODM.Clear();
		JKDEIKHOIJK.Clear();
		ENFLCKNNJFI iMEHFOJFKKB = ENFLCKNNJFI.IMEHFOJFKKB;
		LKPKEOCIFAI.DKDJNIMAIJM.ForcePreLoadAll();
		foreach (AFNLIALJFKH item in LKPKEOCIFAI.DKDJNIMAIJM.GetList())
		{
			if (item.COFLLOFMEON != null)
			{
				foreach (uint item2 in item.COFLLOFMEON)
				{
					AAIKNIMCLEI(item2, iMEHFOJFKKB);
				}
			}
			AAIKNIMCLEI(item.ONDJDOGDKCK, iMEHFOJFKKB);
		}
		LKPKEOCIFAI.EKBGNINGJPH.ForcePreLoadAll();
		foreach (MNJHDIILLDK item3 in LKPKEOCIFAI.EKBGNINGJPH.GetList())
		{
			foreach (uint value in item3.LPMJINJEHIA.Values)
			{
				AAIKNIMCLEI(value, iMEHFOJFKKB);
			}
		}
		LKPKEOCIFAI.PKELGAAHMLA.ForcePreLoadAll();
		foreach (PKCNNECNDJB item4 in LKPKEOCIFAI.PKELGAAHMLA.GetList())
		{
			AAIKNIMCLEI(item4.LPMJINJEHIA, iMEHFOJFKKB);
		}
		RepeatedField<GLHJJIHKCFG> repeatedField = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.CPKBPLNJJAK?.NNLNCDFHMCM;
		if (repeatedField != null)
		{
			foreach (GLHJJIHKCFG item5 in repeatedField)
			{
				if (item5 == null || item5.CMNLKANEFNO == 0)
				{
					continue;
				}
				KMNNAKMEPGJ dataById = LKPKEOCIFAI.MGADKEJCHOL.GetDataById(item5.CMNLKANEFNO, ignoreEmpty: true);
				if (dataById == null)
				{
					continue;
				}
				foreach (uint item6 in dataById.FCFNFICPODI)
				{
					AAIKNIMCLEI(item6, iMEHFOJFKKB);
				}
			}
		}
		LKPKEOCIFAI.APCMKDJMNMA.ForcePreLoadAll();
		foreach (NCGHANHNNMI item7 in LKPKEOCIFAI.APCMKDJMNMA.GetList())
		{
			if (item7 != null && IIEGFOHHJID(item7.PAPJDGEPNMB) && item7.OHONBAIHFMB.Length > 2)
			{
				AAIKNIMCLEI(item7.OHONBAIHFMB[2], iMEHFOJFKKB);
			}
		}
		JKDEIKHOIJK.Clear();
		if (LCGPJDAJODM.Count == 0)
		{
			FJOMJJHIOMH = DCHHBEAFFFB.Done;
			return true;
		}
		FJOMJJHIOMH = DCHHBEAFFFB.InFlight;
		GHOBCFEHBFN = Time.realtimeSinceStartup + 10f;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
		return true;
	}

	internal void AFFAJOLIKBD()
	{
		int num = 4;
		if (EGLLBGGJFCJ == DCHHBEAFFFB.InFlight || JCDANNBCCJN == DCHHBEAFFFB.InFlight || FJOMJJHIOMH == DCHHBEAFFFB.InFlight)
		{
			num = 16;
		}
		while (num > 0 && BJLAJBFMJIN.Count > 0)
		{
			NGEGKNKOKKD nGEGKNKOKKD = BJLAJBFMJIN.Dequeue();
			if (!GJHIJICGMAF.Contains(nGEGKNKOKKD.BELCOBHJFPH))
			{
				if (LAFACDADCBD.TryGetValue(nGEGKNKOKKD.BELCOBHJFPH, out var value))
				{
					LAFACDADCBD.set_Item(nGEGKNKOKKD.BELCOBHJFPH, new JPCPLFNCBNN(Time.realtimeSinceStartup, value.IGIDACAHJMJ, FLEAACOBJLN: true));
				}
				DMHBKPJGJMG(nGEGKNKOKKD.BELCOBHJFPH, 1, nGEGKNKOKKD.IGIDACAHJMJ);
				num--;
			}
		}
	}

	private void AAIKNIMCLEI(uint NDJODELPCEN, MKKAIGKJIDE AKPCOGEBAEI)
	{
		if (NDJODELPCEN == 0)
		{
			return;
		}
		HMPDOOPFHJN dataById = LKPKEOCIFAI.AEKHBLAFGOA.GetDataById(NDJODELPCEN);
		if (dataById != null && !string.IsNullOrEmpty(dataById.DHFDLIIJLKP))
		{
			string text = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(dataById.DHFDLIIJLKP);
			if (!string.IsNullOrEmpty(text) && !GJHIJICGMAF.Contains(text) && JKDEIKHOIJK.Add(text))
			{
				LCGPJDAJODM.Add(text);
				NDIDENHCLMC(text, AKPCOGEBAEI);
			}
		}
	}

	internal void NIJCKENBIHJ()
	{
		BJLAJBFMJIN.Clear();
		JKDEIKHOIJK.Clear();
		AFBKJGEGEEA.Clear();
		MFMDPMMLDDJ.Clear();
		LAFACDADCBD.Clear();
		GJHIJICGMAF.Clear();
		OGNPPOHMHHD.Clear();
		OMDOMDAHOEB.Clear();
		LMAMIHENGAO.Clear();
		JGHIFOKOCPH.Clear();
		BPNPGJHJNPH.Clear();
		LCGPJDAJODM.Clear();
		IPPPIFAAMFO = DCHHBEAFFFB.None;
		EGLLBGGJFCJ = DCHHBEAFFFB.None;
		JCDANNBCCJN = DCHHBEAFFFB.None;
		FJOMJJHIOMH = DCHHBEAFFFB.None;
		KJEBANGMDGB = 0f;
		NNMGFBNGAMB = 0f;
		ENHKMICMGAH = 0f;
		GHOBCFEHBFN = 0f;
		DCLPPJACGGA = 0f;
		DCPNJDGILAI = 0f;
		MECAACCPPNN = OALGMBHIEJB.None;
		AMDMLPEHMMJ = false;
		DHKPGFBNLJN = 0f;
		APFMALCPMGM = 0f;
		DOBABLNICND = OALGMBHIEJB.None;
		PANHLGLHIMJ = 0f;
		IAFNJDAOBIB = 0f;
		BMHJJEKBGBA = OALGMBHIEJB.None;
		CIEHPGBBKDA = 0f;
	}

	private static bool IIEGFOHHJID(uint OKNHDABPJNP)
	{
		if (OKNHDABPJNP != 3)
		{
			return OKNHDABPJNP == 4;
		}
		return true;
	}

	public bool BLCAFLAIMIF()
	{
		if (FJOMJJHIOMH != DCHHBEAFFFB.InFlight)
		{
			return true;
		}
		if (DKHPEKIMNKL(LCGPJDAJODM, ENFLCKNNJFI.IMEHFOJFKKB.EKMHDALFAJA))
		{
			FJOMJJHIOMH = DCHHBEAFFFB.Done;
			return true;
		}
		if (Time.realtimeSinceStartup >= GHOBCFEHBFN)
		{
			FJOMJJHIOMH = DCHHBEAFFFB.Done;
			ICGIBJMKKJL.JDBICMFCDPD($"[PoolPreload] effect preload soft timeout ({10f:F0}s), release loading");
			return true;
		}
		return false;
	}
}

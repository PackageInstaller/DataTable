using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using XLua.LuaUiBind;

public static class PEKGHIGIIFC
{
	private struct PMIJAJDIJOK
	{
		public object GIHKAGKCKEL;

		public LECJFHMHIPM BGNGHDPGLFL;

		public int GMMDDKGEFAI;

		public bool GHBBPPICJHA;
	}

	private static readonly int LHNLMDGKFEL = JLJOHKJLELI.LHNLMDGKFEL;

	private static readonly List<PMIJAJDIJOK> ANBAJIHFBGL = new List<PMIJAJDIJOK>(16);

	private static readonly List<LECJFHMHIPM> NINJGOCEPBP = new List<LECJFHMHIPM>(16);

	private static readonly StringBuilder BJEOGFEPMMK = new StringBuilder(160);

	private static readonly StringBuilder BLEEFBHJOEL = new StringBuilder(512);

	private static readonly bool[] PLEHHJNIMHN = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] INCPPCNDEND = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly int[] DHCJFKBPEIN = new int[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly object[] CKIJLGPCMCP = new object[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] KCLIAEAEILL = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] ALHNBBBPIEP = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] BOOMNGOBBLO = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] PPACBKPHCOH = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly int[] FMKBKANOBNO = new int[JLJOHKJLELI.LHNLMDGKFEL];

	private static int HDLIDMJKJEP;

	private static readonly Transform[] KFBPOAPODBB = new Transform[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] LMOIIHGFCFL = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] IIPMMLOECCF = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] HEINDBGBFEL = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly int[] JKBFAMELGFA = new int[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly object[] IIJGPCCODAP = new object[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] MPLKOCMAMFJ = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static readonly bool[] BKEBABLACDB = new bool[JLJOHKJLELI.LHNLMDGKFEL];

	private static LuaBindingNew LHEBNPAEMOH;

	private static bool DEDMAHNLKGD;

	private static int CONENEEBBGN;

	private static int FEOPODELDHJ;

	public static int FBGLNKOMMCK => ANBAJIHFBGL.Count;

	public static int BBIONFHDHPC => NINJGOCEPBP.Count;

	public static bool LHKBHJPBCLE => DEDMAHNLKGD;

	public static bool AJHHLCBNLLN => LHEBNPAEMOH != null;

	internal static event Action<LECJFHMHIPM, Transform> GMDAPOPMNKB;

	private static void JLMICOGNMBA()
	{
		for (int i = 0; i < LHNLMDGKFEL; i++)
		{
			IIPMMLOECCF[i] = false;
			HEINDBGBFEL[i] = false;
			JKBFAMELGFA[i] = 0;
			IIJGPCCODAP[i] = null;
		}
		for (int j = 0; j < ANBAJIHFBGL.Count; j++)
		{
			PMIJAJDIJOK pMIJAJDIJOK = ANBAJIHFBGL.get_Item(j);
			int bGNGHDPGLFL = (int)pMIJAJDIJOK.BGNGHDPGLFL;
			if (!IIPMMLOECCF[bGNGHDPGLFL] || pMIJAJDIJOK.GMMDDKGEFAI >= JKBFAMELGFA[bGNGHDPGLFL])
			{
				IIPMMLOECCF[bGNGHDPGLFL] = true;
				HEINDBGBFEL[bGNGHDPGLFL] = pMIJAJDIJOK.GHBBPPICJHA;
				JKBFAMELGFA[bGNGHDPGLFL] = pMIJAJDIJOK.GMMDDKGEFAI;
				IIJGPCCODAP[bGNGHDPGLFL] = pMIJAJDIJOK.GIHKAGKCKEL;
			}
		}
		int num = 8;
		int num2 = 60;
		if (IIPMMLOECCF[num] && ENFBDKLIHGK(LECJFHMHIPM.QuickBarSecondary) && (!IIPMMLOECCF[num2] || JKBFAMELGFA[num] > JKBFAMELGFA[num2]))
		{
			IIPMMLOECCF[num2] = true;
			HEINDBGBFEL[num2] = HEINDBGBFEL[num];
			JKBFAMELGFA[num2] = JKBFAMELGFA[num];
			IIJGPCCODAP[num2] = IIJGPCCODAP[num];
		}
		NINJGOCEPBP.Clear();
		for (int k = 0; k < LHNLMDGKFEL; k++)
		{
			LECJFHMHIPM lECJFHMHIPM = (LECJFHMHIPM)k;
			if (!IIPMMLOECCF[k])
			{
				if (PLEHHJNIMHN[k])
				{
					PLEHHJNIMHN[k] = false;
					CKIJLGPCMCP[k] = null;
					GHLFJGHLPEL(lECJFHMHIPM);
				}
				continue;
			}
			if (!PLEHHJNIMHN[k])
			{
				NHCNPHHFMAH(lECJFHMHIPM);
			}
			PLEHHJNIMHN[k] = true;
			INCPPCNDEND[k] = HEINDBGBFEL[k];
			DHCJFKBPEIN[k] = JKBFAMELGFA[k];
			CKIJLGPCMCP[k] = IIJGPCCODAP[k];
			NINJGOCEPBP.Add(lECJFHMHIPM);
			PKMCLKOIKLK(lECJFHMHIPM, HEINDBGBFEL[k]);
		}
	}

	public static void KGMHJINBNED()
	{
		if (ANBAJIHFBGL.Count > 0)
		{
			ANBAJIHFBGL.Clear();
		}
		JLMICOGNMBA();
		LPBOPCFNHOC();
		for (int i = 0; i < LHNLMDGKFEL; i++)
		{
			BOOMNGOBBLO[i] = false;
			FMKBKANOBNO[i] = 0;
			ALHNBBBPIEP[i] = false;
		}
		HDLIDMJKJEP = 0;
		LHEBNPAEMOH = null;
	}

	private static void GHLFJGHLPEL(LECJFHMHIPM FEEFMPNHIOM)
	{
		bool flag = (ALHNBBBPIEP[(int)FEEFMPNHIOM] ? KCLIAEAEILL[(int)FEEFMPNHIOM] : JLJOHKJLELI.HPPCNIPEIPA(FEEFMPNHIOM));
		if (PKMCLKOIKLK(FEEFMPNHIOM, flag))
		{
			ALHNBBBPIEP[(int)FEEFMPNHIOM] = false;
			HPLEODBAHKJ((int)FEEFMPNHIOM);
			return;
		}
		if (!ENFBDKLIHGK(FEEFMPNHIOM))
		{
			ALHNBBBPIEP[(int)FEEFMPNHIOM] = false;
			HPLEODBAHKJ((int)FEEFMPNHIOM);
			return;
		}
		if (!BOOMNGOBBLO[(int)FEEFMPNHIOM])
		{
			BOOMNGOBBLO[(int)FEEFMPNHIOM] = true;
			FMKBKANOBNO[(int)FEEFMPNHIOM] = 0;
			HDLIDMJKJEP++;
		}
		PPACBKPHCOH[(int)FEEFMPNHIOM] = flag;
	}

	public static bool OCPCPAPOHFG(LECJFHMHIPM FEEFMPNHIOM)
	{
		if (IBHOIKHLFHM(FEEFMPNHIOM))
		{
			return PLEHHJNIMHN[(int)FEEFMPNHIOM];
		}
		return false;
	}

	private static void LPBOPCFNHOC()
	{
		for (int i = 0; i < LHNLMDGKFEL; i++)
		{
			KFBPOAPODBB[i] = null;
			LMOIIHGFCFL[i] = false;
		}
	}

	private static void MJAPCELHOLL(object AGFOOEIJDHF, int OFEAMDIDEMG, HEEMEPAHHNC CKDEHPPKOEB)
	{
		for (int i = 0; i < LHNLMDGKFEL; i++)
		{
			MPLKOCMAMFJ[i] = false;
			BKEBABLACDB[i] = false;
		}
		if (CKDEHPPKOEB.MKFKIGOPDGB != DNBJPELLDBG.None)
		{
			for (int j = 0; j < LHNLMDGKFEL; j++)
			{
				LECJFHMHIPM fEEFMPNHIOM = (LECJFHMHIPM)j;
				if (JLJOHKJLELI.PFKIIOHFNNC(fEEFMPNHIOM))
				{
					MPLKOCMAMFJ[j] = true;
					BKEBABLACDB[j] = JLJOHKJLELI.KJEGPFMAEKH(CKDEHPPKOEB.MKFKIGOPDGB, fEEFMPNHIOM);
				}
			}
		}
		HDDCJFCCEIE(CKDEHPPKOEB.BNMIMODLHDJ, KGLHBNLBMMA: false);
		HDDCJFCCEIE(CKDEHPPKOEB.FJCKNDEFDKB, KGLHBNLBMMA: true);
		for (int k = 0; k < LHNLMDGKFEL; k++)
		{
			if (MPLKOCMAMFJ[k] && ENFBDKLIHGK((LECJFHMHIPM)k))
			{
				ANBAJIHFBGL.Add(new PMIJAJDIJOK
				{
					GIHKAGKCKEL = AGFOOEIJDHF,
					BGNGHDPGLFL = (LECJFHMHIPM)k,
					GMMDDKGEFAI = OFEAMDIDEMG,
					GHBBPPICJHA = BKEBABLACDB[k]
				});
			}
		}
	}

	private static bool PKMCLKOIKLK(LECJFHMHIPM FEEFMPNHIOM, bool KGLHBNLBMMA)
	{
		Transform transform = NIAOJKHPHBN(FEEFMPNHIOM);
		if (transform == null)
		{
			return false;
		}
		if (DEDMAHNLKGD && FEEFMPNHIOM == LECJFHMHIPM.AimDirection && LBKIEKEGODH.LOCLNBBMHPD() == DEGGELNAKJC.AimRightFireBtn)
		{
			KGLHBNLBMMA = false;
		}
		GameObject gameObject = transform.gameObject;
		if (gameObject.activeSelf != KGLHBNLBMMA)
		{
			gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
			CONENEEBBGN++;
		}
		GMDAPOPMNKB?.Invoke(FEEFMPNHIOM, transform);
		return true;
	}

	public static bool FKGICPHJHON(LECJFHMHIPM FEEFMPNHIOM, out bool KGLHBNLBMMA)
	{
		KGLHBNLBMMA = false;
		Transform transform = NIAOJKHPHBN(FEEFMPNHIOM, HHHINCKEIDH: false);
		if (transform == null)
		{
			return false;
		}
		KGLHBNLBMMA = transform.gameObject.activeSelf;
		return true;
	}

	public static void NFLFEGCDGHP(List<LECJFHMHIPM> PLDNADKNAIA)
	{
		if (PLDNADKNAIA != null)
		{
			for (int i = 0; i < NINJGOCEPBP.Count; i++)
			{
				PLDNADKNAIA.Add(NINJGOCEPBP.get_Item(i));
			}
		}
	}

	private static bool IBHOIKHLFHM(LECJFHMHIPM FEEFMPNHIOM)
	{
		if (FEEFMPNHIOM >= LECJFHMHIPM.MoveStick)
		{
			return (int)FEEFMPNHIOM < LHNLMDGKFEL;
		}
		return false;
	}

	public static bool FLMFCGHJHKK(LECJFHMHIPM FEEFMPNHIOM, out object AGFOOEIJDHF, out bool KGLHBNLBMMA, out int OFEAMDIDEMG)
	{
		AGFOOEIJDHF = null;
		KGLHBNLBMMA = false;
		OFEAMDIDEMG = 0;
		if (!OCPCPAPOHFG(FEEFMPNHIOM))
		{
			return false;
		}
		AGFOOEIJDHF = CKIJLGPCMCP[(int)FEEFMPNHIOM];
		KGLHBNLBMMA = INCPPCNDEND[(int)FEEFMPNHIOM];
		OFEAMDIDEMG = DHCJFKBPEIN[(int)FEEFMPNHIOM];
		return true;
	}

	private static void LBOINKDCMBH(LECJFHMHIPM FEEFMPNHIOM, string MOCNOCHBIGD, bool GFNKLLBLKLK)
	{
		if (!LMOIIHGFCFL[(int)FEEFMPNHIOM] && GFNKLLBLKLK)
		{
			LMOIIHGFCFL[(int)FEEFMPNHIOM] = true;
			FEOPODELDHJ++;
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] hud element unavailable element=" + JLJOHKJLELI.ENFJAGDPNLN(FEEFMPNHIOM) + " reason=" + MOCNOCHBIGD + "(已跳过该元素,不影响引导)");
		}
	}

	public static void OKLKJLAPMGP()
	{
		if (HDLIDMJKJEP > 0)
		{
			EJFJGBOKIPH();
		}
		if (NINJGOCEPBP.Count != 0)
		{
			for (int i = 0; i < NINJGOCEPBP.Count; i++)
			{
				LECJFHMHIPM lECJFHMHIPM = NINJGOCEPBP.get_Item(i);
				PKMCLKOIKLK(lECJFHMHIPM, INCPPCNDEND[(int)lECJFHMHIPM]);
			}
		}
	}

	public static void IFJHGCHNGMF(object AGFOOEIJDHF, int OFEAMDIDEMG, HEEMEPAHHNC CKDEHPPKOEB)
	{
		if (AGFOOEIJDHF != null)
		{
			MJIOMOPCMNA(AGFOOEIJDHF);
			if (CKDEHPPKOEB != null && !CKDEHPPKOEB.ACICCCDGLIF)
			{
				MJAPCELHOLL(AGFOOEIJDHF, OFEAMDIDEMG, CKDEHPPKOEB);
			}
			JLMICOGNMBA();
		}
	}

	public static void KNENHEMPCIB(object AGFOOEIJDHF, LECJFHMHIPM FEEFMPNHIOM, bool KGLHBNLBMMA, int OFEAMDIDEMG)
	{
		if (AGFOOEIJDHF == null || !IBHOIKHLFHM(FEEFMPNHIOM))
		{
			return;
		}
		for (int i = 0; i < ANBAJIHFBGL.Count; i++)
		{
			PMIJAJDIJOK value = ANBAJIHFBGL.get_Item(i);
			if (value.GIHKAGKCKEL == AGFOOEIJDHF && value.BGNGHDPGLFL == FEEFMPNHIOM)
			{
				if (value.GHBBPPICJHA != KGLHBNLBMMA || value.GMMDDKGEFAI != OFEAMDIDEMG)
				{
					value.GHBBPPICJHA = KGLHBNLBMMA;
					value.GMMDDKGEFAI = OFEAMDIDEMG;
					ANBAJIHFBGL.set_Item(i, value);
					JLMICOGNMBA();
				}
				return;
			}
		}
		ANBAJIHFBGL.Add(new PMIJAJDIJOK
		{
			GIHKAGKCKEL = AGFOOEIJDHF,
			BGNGHDPGLFL = FEEFMPNHIOM,
			GMMDDKGEFAI = OFEAMDIDEMG,
			GHBBPPICJHA = KGLHBNLBMMA
		});
		JLMICOGNMBA();
	}

	private static void EJFJGBOKIPH()
	{
		for (int i = 0; i < LHNLMDGKFEL; i++)
		{
			if (!BOOMNGOBBLO[i])
			{
				continue;
			}
			if (PLEHHJNIMHN[i])
			{
				HPLEODBAHKJ(i);
				continue;
			}
			if (PKMCLKOIKLK((LECJFHMHIPM)i, PPACBKPHCOH[i]))
			{
				ALHNBBBPIEP[i] = false;
				HPLEODBAHKJ(i);
				continue;
			}
			FMKBKANOBNO[i]++;
			if (FMKBKANOBNO[i] >= 600)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] hud restore give up element=" + JLJOHKJLELI.ENFJAGDPNLN((LECJFHMHIPM)i) + string.Format(" want={0} retry={1}", PPACBKPHCOH[i] ? "显示" : "隐藏", FMKBKANOBNO[i]) + "(归还连续写不进节点,已放弃重试,该元素显隐等业务下次刷新恢复)");
				ALHNBBBPIEP[i] = false;
				HPLEODBAHKJ(i);
			}
		}
	}

	private static Transform NIAOJKHPHBN(LECJFHMHIPM FEEFMPNHIOM, bool HHHINCKEIDH = true)
	{
		if (!IBHOIKHLFHM(FEEFMPNHIOM) || !MHOLHGFDCHJ())
		{
			return null;
		}
		Transform transform = KFBPOAPODBB[(int)FEEFMPNHIOM];
		if (transform != null)
		{
			return transform;
		}
		if (!JLJOHKJLELI.KDDFPGDNMOA(FEEFMPNHIOM, DEDMAHNLKGD, out var JJHIEGJDPCP))
		{
			LBOINKDCMBH(FEEFMPNHIOM, "该端没有这个元素", HHHINCKEIDH);
			return null;
		}
		if (JLJOHKJLELI.DKGPLDDLPLE(JJHIEGJDPCP, out var LJOKKHADJFE))
		{
			Transform transform2 = (string.IsNullOrEmpty(LJOKKHADJFE) ? null : LHEBNPAEMOH.transform.Find(LJOKKHADJFE));
			if (transform2 == null)
			{
				LBOINKDCMBH(FEEFMPNHIOM, "主面板根下没有这个路径 path=" + LJOKKHADJFE, HHHINCKEIDH);
				return null;
			}
			KFBPOAPODBB[(int)FEEFMPNHIOM] = transform2;
			return transform2;
		}
		Component component = null;
		try
		{
			component = LHEBNPAEMOH.BOPCJOMIGAC(JJHIEGJDPCP);
		}
		catch (Exception ex)
		{
			LBOINKDCMBH(FEEFMPNHIOM, "取绑定节点抛异常 key=" + JJHIEGJDPCP + " err=" + ex.Message, HHHINCKEIDH);
			return null;
		}
		if (component == null)
		{
			LBOINKDCMBH(FEEFMPNHIOM, "主面板没有这个绑定名 key=" + JJHIEGJDPCP, HHHINCKEIDH);
			return null;
		}
		KFBPOAPODBB[(int)FEEFMPNHIOM] = component.transform;
		return KFBPOAPODBB[(int)FEEFMPNHIOM];
	}

	private static void HDDCJFCCEIE(LECJFHMHIPM[] BNCPNBFJPAG, bool KGLHBNLBMMA)
	{
		if (BNCPNBFJPAG == null)
		{
			return;
		}
		foreach (LECJFHMHIPM lECJFHMHIPM in BNCPNBFJPAG)
		{
			if (IBHOIKHLFHM(lECJFHMHIPM))
			{
				int num = (int)lECJFHMHIPM;
				MPLKOCMAMFJ[num] = true;
				BKEBABLACDB[num] = KGLHBNLBMMA;
				if (lECJFHMHIPM == LECJFHMHIPM.QuickBar)
				{
					int num2 = 60;
					MPLKOCMAMFJ[num2] = true;
					BKEBABLACDB[num2] = KGLHBNLBMMA;
				}
			}
		}
	}

	public static string KBDOGMLBANG()
	{
		BJEOGFEPMMK.Clear();
		BJEOGFEPMMK.Append("hudLock=").Append(NINJGOCEPBP.Count);
		BJEOGFEPMMK.Append(" hudReq=").Append(ANBAJIHFBGL.Count);
		BJEOGFEPMMK.Append(" pend=").Append(HDLIDMJKJEP);
		BJEOGFEPMMK.Append(" apply=").Append(CONENEEBBGN);
		BJEOGFEPMMK.Append(" miss=").Append(FEOPODELDHJ);
		BJEOGFEPMMK.Append(" layout=").Append(DEDMAHNLKGD ? "移动端" : "PC");
		BJEOGFEPMMK.Append(" binding=").Append((LHEBNPAEMOH != null) ? "有" : "无");
		return BJEOGFEPMMK.ToString();
	}

	private static bool MHOLHGFDCHJ()
	{
		if (LHEBNPAEMOH != null)
		{
			return true;
		}
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		if (dHGFHPBEKHN == null)
		{
			return false;
		}
		bool dEDMAHNLKGD = true;
		PMGFNCDEIDC pMGFNCDEIDC = dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainMobilePanel);
		if (pMGFNCDEIDC == null)
		{
			dEDMAHNLKGD = false;
			pMGFNCDEIDC = dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainPCPanel);
		}
		if (pMGFNCDEIDC == null || pMGFNCDEIDC.MFAEDABLJDB == null)
		{
			return false;
		}
		LuaBindingNew component = pMGFNCDEIDC.MFAEDABLJDB.GetComponent<LuaBindingNew>();
		if (component == null)
		{
			return false;
		}
		LHEBNPAEMOH = component;
		DEDMAHNLKGD = dEDMAHNLKGD;
		LPBOPCFNHOC();
		return true;
	}

	public static bool NNBDGEFNIIM(LECJFHMHIPM FEEFMPNHIOM, out Transform NMHIDLMLBHE)
	{
		NMHIDLMLBHE = NIAOJKHPHBN(FEEFMPNHIOM, HHHINCKEIDH: false);
		return NMHIDLMLBHE != null;
	}

	public static void MPAKJOFPDHC(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null && MJIOMOPCMNA(AGFOOEIJDHF))
		{
			JLMICOGNMBA();
		}
	}

	private static bool ENFBDKLIHGK(LECJFHMHIPM FEEFMPNHIOM)
	{
		if (!IBHOIKHLFHM(FEEFMPNHIOM))
		{
			return false;
		}
		if (!MHOLHGFDCHJ())
		{
			return true;
		}
		string JJHIEGJDPCP;
		return JLJOHKJLELI.KDDFPGDNMOA(FEEFMPNHIOM, DEDMAHNLKGD, out JJHIEGJDPCP);
	}

	public static string MMFNGGLLEAJ(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF == null)
		{
			return "-";
		}
		return AGFOOEIJDHF.GetType().Name;
	}

	private static void HPLEODBAHKJ(int JFDBEBMJNEE)
	{
		FMKBKANOBNO[JFDBEBMJNEE] = 0;
		if (BOOMNGOBBLO[JFDBEBMJNEE])
		{
			BOOMNGOBBLO[JFDBEBMJNEE] = false;
			HDLIDMJKJEP--;
		}
	}

	private static void NHCNPHHFMAH(LECJFHMHIPM FEEFMPNHIOM)
	{
		if (BOOMNGOBBLO[(int)FEEFMPNHIOM])
		{
			KCLIAEAEILL[(int)FEEFMPNHIOM] = PPACBKPHCOH[(int)FEEFMPNHIOM];
			ALHNBBBPIEP[(int)FEEFMPNHIOM] = true;
			HPLEODBAHKJ((int)FEEFMPNHIOM);
			return;
		}
		Transform transform = NIAOJKHPHBN(FEEFMPNHIOM);
		if (transform == null)
		{
			ALHNBBBPIEP[(int)FEEFMPNHIOM] = false;
			return;
		}
		KCLIAEAEILL[(int)FEEFMPNHIOM] = transform.gameObject.activeSelf;
		ALHNBBBPIEP[(int)FEEFMPNHIOM] = true;
	}

	public static string MJPAGJANANG()
	{
		BLEEFBHJOEL.Clear();
		if (NINJGOCEPBP.Count == 0)
		{
			BLEEFBHJOEL.Append("当前没有任何 HUD 元素被锁定");
			return BLEEFBHJOEL.ToString();
		}
		for (int i = 0; i < NINJGOCEPBP.Count; i++)
		{
			LECJFHMHIPM lECJFHMHIPM = NINJGOCEPBP.get_Item(i);
			int num = (int)lECJFHMHIPM;
			BLEEFBHJOEL.Append(JLJOHKJLELI.ENFJAGDPNLN(lECJFHMHIPM));
			BLEEFBHJOEL.Append(" 期望=").Append(INCPPCNDEND[num] ? "显示" : "隐藏");
			BLEEFBHJOEL.Append(" 优先级=").Append(DHCJFKBPEIN[num]);
			BLEEFBHJOEL.Append(" 锁定者=").Append(MMFNGGLLEAJ(CKIJLGPCMCP[num]));
			BLEEFBHJOEL.Append(" 实际=");
			if (FKGICPHJHON(lECJFHMHIPM, out var KGLHBNLBMMA))
			{
				BLEEFBHJOEL.Append(KGLHBNLBMMA ? "显示" : "隐藏");
			}
			else
			{
				BLEEFBHJOEL.Append("节点未解析到");
			}
			BLEEFBHJOEL.Append('\n');
		}
		return BLEEFBHJOEL.ToString();
	}

	private static bool MJIOMOPCMNA(object AGFOOEIJDHF)
	{
		bool result = false;
		for (int num = ANBAJIHFBGL.Count - 1; num >= 0; num--)
		{
			if (ANBAJIHFBGL.get_Item(num).GIHKAGKCKEL == AGFOOEIJDHF)
			{
				ANBAJIHFBGL.RemoveAt(num);
				result = true;
			}
		}
		return result;
	}

	public static void GCOIBHGFMOC(object AGFOOEIJDHF, LECJFHMHIPM FEEFMPNHIOM)
	{
		if (AGFOOEIJDHF == null)
		{
			return;
		}
		bool flag = false;
		for (int num = ANBAJIHFBGL.Count - 1; num >= 0; num--)
		{
			PMIJAJDIJOK pMIJAJDIJOK = ANBAJIHFBGL.get_Item(num);
			if (pMIJAJDIJOK.GIHKAGKCKEL == AGFOOEIJDHF && pMIJAJDIJOK.BGNGHDPGLFL == FEEFMPNHIOM)
			{
				ANBAJIHFBGL.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			JLMICOGNMBA();
		}
	}
}

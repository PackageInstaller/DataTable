using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BAJELJENAFD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, EDIICGIBCKP.JNOIBDOLKEE
{
	public class NFBAHMANNAL
	{
		public bool IKCPOKCFICO;

		public DBINMACLOFB NHKPCEKHMKG;

		public bool MGGFOJKKCFJ;

		public bool HCDPGDNHGBI;

		public int MJEBBIOBGOA;

		public int JAPKCANFNPJ;

		public bool FCANKBALFGG;

		public static NFBAHMANNAL KBBDEGBHAEG()
		{
			NFBAHMANNAL nFBAHMANNAL = new NFBAHMANNAL();
			bool flag = LBKIEKEGODH.BCOCFAGENPN();
			nFBAHMANNAL.IKCPOKCFICO = true;
			nFBAHMANNAL.NHKPCEKHMKG = DBINMACLOFB.Dialog;
			nFBAHMANNAL.MGGFOJKKCFJ = true;
			nFBAHMANNAL.MJEBBIOBGOA = (flag ? 2022018 : 2022017);
			nFBAHMANNAL.JAPKCANFNPJ = 2022024;
			HLFHJEOKGDE hLFHJEOKGDE = LBKIEKEGODH.NFKBNPBFPFJ();
			nFBAHMANNAL.HCDPGDNHGBI = hLFHJEOKGDE.HJCCEOFKJAH == 1;
			nFBAHMANNAL.FCANKBALFGG = !flag;
			return nFBAHMANNAL;
		}

		public NFBAHMANNAL()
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

		public static NFBAHMANNAL ONHPNGCPDEE()
		{
			return new NFBAHMANNAL
			{
				NHKPCEKHMKG = DBINMACLOFB.Panel
			};
		}
	}

	[CompilerGenerated]
	private sealed class MDGEDNLFLIL
	{
		public bool finished;

		public EDABJLJPCOI type;

		internal void LKCMNNAHLOH(int code)
		{
			finished = true;
			if (type == EDABJLJPCOI.ExitTypePersistence)
			{
				try
				{
					Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
				}
				catch
				{
				}
			}
		}

		internal void CMEBNHPDPHI()
		{
			if (finished)
			{
				return;
			}
			finished = true;
			try
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
			}
			catch
			{
			}
		}

		public MDGEDNLFLIL()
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

	private readonly List<HINDNHDHDLN> NEGECKMIBHA = new List<HINDNHDHDLN>();

	private readonly List<KGOPHGMJJNP> MIOPHJJJMFC = new List<KGOPHGMJJNP>();

	private HINDNHDHDLN JOLPPJOMHFN;

	private readonly Dictionary<uint, HHHCLFCNNLL> AOINALIFJDP = new Dictionary<uint, HHHCLFCNNLL>();

	private NFBAHMANNAL NIDHDKAAMHH;

	private bool KJLKLCEKEGO;

	private EHMMCIFBAAP MHBLOAKIADI;

	private int OAOLCDGJOLP = -1;

	private bool EAOLGPMBCCE;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild BMGONBHNLLG;

	private Button NLHEFBAELJH;

	private ScrollListChild FAALMOIFKAC;

	private Text DCLHIBHKHKB;

	private GFButton HILCJOFGADC;

	private RectTransform IHKDOMJABND;

	private RectTransform JJCGIKMOGBP;

	private Button MNBFMOHHPOI;

	private Button OOAOANIOMHB;

	private Button JKNBMJHLANG;

	private Button GLPJIOOPPGJ;

	private Button CGICNBHLDEH;

	private RectTransform OKLDBLBAHGG;

	private Text AEAEMNGPIFA;

	public new RectTransform MJNHLHOIFMD
	{
		get
		{
			if (!(MLLNNPOCEDM != null))
			{
				return null;
			}
			return MLLNNPOCEDM.GetComponent<RectTransform>();
		}
	}

	[CompilerGenerated]
	private void NOKADKNPHJE(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void FIBEOFMNFGG(uint PEPBEAFNFPJ, IList<uint> DINJHJCCOKC)
	{
		if (PEPBEAFNFPJ == 0)
		{
			return;
		}
		if (DINJHJCCOKC != null)
		{
			for (int i = 0; i < DINJHJCCOKC.Count; i++)
			{
				uint num = DINJHJCCOKC.get_Item(i);
				if (num != 0 && Singleton<MHJIIPMGNOD>.Instance.DHPCFFFNGJD(PEPBEAFNFPJ, num, out var FMCENGIPMGM, out var DNJPLCHAPBJ))
				{
					List<uint> list = new List<uint>(DINJHJCCOKC.Count);
					for (int j = 0; j < DINJHJCCOKC.Count; j++)
					{
						list.Add(DINJHJCCOKC.get_Item(j));
					}
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESSettingTipDialog, new IEOCDNKBDHL.OIKFMGLKPCC
					{
						FGGEHLFEKKP = list,
						OLOPNPOJAIP = PEPBEAFNFPJ,
						PHDINBJJNIN = FMCENGIPMGM,
						GKHHODFMCJL = DNJPLCHAPBJ,
						CECOKIIMFNH = BBFECCKKKGB
					});
					return;
				}
			}
		}
		Singleton<MHJIIPMGNOD>.Instance.BNFAMALJOFN(PEPBEAFNFPJ, DINJHJCCOKC);
		AKAOBEJPBCB(PEPBEAFNFPJ);
		BBFECCKKKGB();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BMGONBHNLLG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Left");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HILCJOFGADC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reset");
		IHKDOMJABND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CustomTip");
		IHKDOMJABND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CustomTip");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
		MNBFMOHHPOI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnQuit");
		OOAOANIOMHB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAbandon");
		JKNBMJHLANG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGM");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		CGICNBHLDEH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Unstuck");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
	}

	protected override void CBNHIAGIGNK()
	{
		CGBMGEDJEOK.HOJGFFBKCPA(9000002);
		EMGOFILJLKA();
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IHKDOMJABND.KJKHOEOBEPE(JLDANEKNAAH: false);
		JJCGIKMOGBP.KJKHOEOBEPE(NIDHDKAAMHH.IKCPOKCFICO);
		bool jLDANEKNAAH = false;
		JKNBMJHLANG.KJKHOEOBEPE(jLDANEKNAAH);
		JKNBMJHLANG.GetComponentInParent<UIContainer>()?.MHLFEFBFICI("GM");
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LHDLFIGMCNJ();
		};
		MHCKECCEIAH.DCCGIKDBLPO(HILCJOFGADC).onClick = NABFBPHDIDG;
		MHCKECCEIAH.DCCGIKDBLPO(MNBFMOHHPOI).onClick = EDBGJMCJKIB;
		MHCKECCEIAH.DCCGIKDBLPO(OOAOANIOMHB).onClick = JJIHHAFDIBB;
		MHCKECCEIAH.DCCGIKDBLPO(GLPJIOOPPGJ).onClick = LEGOFKCNAFG;
		MHCKECCEIAH.DCCGIKDBLPO(CGICNBHLDEH).onClick = OGPIJEPKHJI;
		MHCKECCEIAH.DCCGIKDBLPO(JKNBMJHLANG).onClick = APKAIELFNEB;
		if (NIDHDKAAMHH.IKCPOKCFICO)
		{
			UITemplate component = GLPJIOOPPGJ.GetComponent<UITemplate>();
			if (component != null && component.Texts != null && component.Texts.Length != 0)
			{
				component.Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(NIDHDKAAMHH.MJEBBIOBGOA);
			}
			OOAOANIOMHB?.transform.parent.KJKHOEOBEPE(NIDHDKAAMHH.HCDPGDNHGBI);
			component = CGICNBHLDEH.GetComponent<UITemplate>();
			if (component != null && component.Texts != null && component.Texts.Length != 0)
			{
				component.Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(NIDHDKAAMHH.JAPKCANFNPJ);
			}
			OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		GKEJEIDLGKA();
	}

	private void OGPIJEPKHJI(GameObject PJIBLJBPEAO)
	{
		if (NIDHDKAAMHH.IKCPOKCFICO && JCDAJJCAOOP())
		{
			MessageBox.IDEHOODMEJI("ESUnstuckConfirm", HOMJKCMHFCE.OEFJKLGKDEC(2022025), () =>
			{
				COFIBIEDOAJ(null);
			}, null, GAMGJNIMBJF: true);
		}
	}

	private void OICBBCENBPF(HINDNHDHDLN IEILGMKCPBD)
	{
		if (IEILGMKCPBD == null || !NJNPLOBIHNO(IEILGMKCPBD.LKOFFGEAJNJ) || JOLPPJOMHFN == IEILGMKCPBD)
		{
			return;
		}
		EMGOFILJLKA();
		JOLPPJOMHFN?.NKKEJDKGIKJ(BBIDFCCAKMM: false);
		JOLPPJOMHFN = IEILGMKCPBD;
		JOLPPJOMHFN.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		if (AOINALIFJDP.TryGetValue(IEILGMKCPBD.LKOFFGEAJNJ, out var value))
		{
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = ((value.GNJJIDLEOAK != null) ? value.GNJJIDLEOAK.EFBNCCHMFCE : string.Empty);
			}
			DBBPPHOCLEC(value);
		}
		GFEBPMNLAII();
	}

	public void NNGOFICJPIM(bool NMBFAHLNFFF)
	{
	}

	private void JEINHBPMCII()
	{
		for (int i = 0; i < MIOPHJJJMFC.Count; i++)
		{
			MIOPHJJJMFC.get_Item(i)?.MHEEICBDOEE();
		}
		MIOPHJJJMFC.Clear();
	}

	protected override void JGJOPCJFIDH()
	{
		if (KJLKLCEKEGO)
		{
			EMGOFILJLKA();
		}
		else
		{
			LHDLFIGMCNJ();
		}
	}

	private void JJIHHAFDIBB(GameObject PJIBLJBPEAO)
	{
		if (NIDHDKAAMHH.IKCPOKCFICO && NIDHDKAAMHH.HCDPGDNHGBI)
		{
			uint num = LKPKEOCIFAI.PBKDJDIEMAG.KJCDNNCDHEP;
			if (DMAIBPDOCDD.NLLDHFAACJG.OAPNDMNOMJL() < num * 1000)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(2003026));
			}
			else
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(2022019), HOMJKCMHFCE.OEFJKLGKDEC(2022020), null, NLLOAHONBAB, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
			}
		}
	}

	[CompilerGenerated]
	private void EJHLIKALICH(GameObject PJIBLJBPEAO)
	{
		LHDLFIGMCNJ();
	}

	private void DBLKKOPKPJH(uint DLLNHEHNJLO)
	{
		HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(DLLNHEHNJLO, ignoreEmpty: true);
		if (dataById?.FNOENKPNKHI == null || dataById.FNOENKPNKHI.Count == 0)
		{
			return;
		}
		Dictionary<uint, List<LFDFIFBFDOJ>> dictionary = new Dictionary<uint, List<LFDFIFBFDOJ>>();
		for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
		{
			LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.KGLHBNLBMMA && KGOPHGMJJNP.GCLKILDCPMG(dataById2) && KGOPHGMJJNP.MDHJNKMLFOJ(dataById2))
			{
				uint key = dataById2.LELJHKCGHAA;
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new List<LFDFIFBFDOJ>();
					dictionary.set_Item(key, value);
				}
				value.Add(dataById2);
			}
		}
		List<uint> list = new List<uint>(dictionary.Keys);
		list.Sort((uint a, uint b) =>
		{
			if (a == b)
			{
				return 0;
			}
			if (a == 6)
			{
				return -1;
			}
			return (b == 6) ? 1 : a.CompareTo(b);
		});
		for (int num = 0; num < list.Count; num++)
		{
			uint num2 = list.get_Item(num);
			List<LFDFIFBFDOJ> list2 = dictionary.get_Item(num2);
			list2.Sort((LFDFIFBFDOJ a, LFDFIFBFDOJ b) => (int)((a.CJNEODFGAGP == b.CJNEODFGAGP) ? (a.LCBPLJMNEAE - b.LCBPLJMNEAE) : (a.CJNEODFGAGP - b.CJNEODFGAGP)));
			KGOPHGMJJNP kGOPHGMJJNP = new KGOPHGMJJNP(FAALMOIFKAC.GHHMGPGKEBD(), this);
			kGOPHGMJJNP.CFGAJLOCLFD(DLLNHEHNJLO, num2, list2);
			MIOPHJJJMFC.Add(kGOPHGMJJNP);
		}
	}

	private void GKEJEIDLGKA()
	{
		if (BMGONBHNLLG == null)
		{
			return;
		}
		NEGECKMIBHA.Clear();
		AOINALIFJDP.Clear();
		LKPKEOCIFAI.DGJKNHAJDHL.ForcePreLoadAll();
		List<HHHCLFCNNLL> list = LKPKEOCIFAI.DGJKNHAJDHL.GetList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			HHHCLFCNNLL hHHCLFCNNLL = list.get_Item(i);
			if (hHHCLFCNNLL != null && (hHHCLFCNNLL.IDFIBFNELBG == 0 || Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(hHHCLFCNNLL.IDFIBFNELBG)) && EJNACOCIPLJ(hHHCLFCNNLL.LKOFFGEAJNJ))
			{
				AOINALIFJDP.set_Item(hHHCLFCNNLL.LKOFFGEAJNJ, hHHCLFCNNLL);
				HINDNHDHDLN hINDNHDHDLN = new HINDNHDHDLN(BMGONBHNLLG.GHHMGPGKEBD());
				hINDNHDHDLN.PKBKGFGNFBL(hHHCLFCNNLL, OICBBCENBPF);
				NEGECKMIBHA.Add(hINDNHDHDLN);
			}
		}
		HINDNHDHDLN hINDNHDHDLN2 = null;
		for (int j = 0; j < NEGECKMIBHA.Count; j++)
		{
			if (NEGECKMIBHA.get_Item(j).LKOFFGEAJNJ == 1)
			{
				hINDNHDHDLN2 = NEGECKMIBHA.get_Item(j);
				break;
			}
		}
		if (hINDNHDHDLN2 == null && NEGECKMIBHA.Count > 0)
		{
			hINDNHDHDLN2 = NEGECKMIBHA.get_Item(0);
		}
		if (hINDNHDHDLN2 != null)
		{
			OICBBCENBPF(hINDNHDHDLN2);
		}
	}

	public void AKAOBEJPBCB(uint PEPBEAFNFPJ)
	{
		Singleton<MHJIIPMGNOD>.Instance.GIIMOGIEEOA(PEPBEAFNFPJ);
		FKFIEAIDDAA();
		GFEBPMNLAII();
	}

	private void APKAIELFNEB(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovCommandGMDialog, null, 0u, HFAKLOGEFPC);
	}

	private static bool NJNPLOBIHNO(uint DLLNHEHNJLO)
	{
		if (DLLNHEHNJLO != 1 && DLLNHEHNJLO != 2 && DLLNHEHNJLO != 3 && DLLNHEHNJLO != 4)
		{
			return DLLNHEHNJLO == 5;
		}
		return true;
	}

	private void BPCGGPCKKNB(EDABJLJPCOI PAPJDGEPNMB)
	{
		MDGEDNLFLIL CS_0024_003C_003E8__locals7 = new MDGEDNLFLIL();
		CS_0024_003C_003E8__locals7.type = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals7.finished = false;
		Action action = () =>
		{
			if (CS_0024_003C_003E8__locals7.finished)
			{
				return;
			}
			CS_0024_003C_003E8__locals7.finished = true;
			try
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
			}
			catch
			{
			}
		};
		try
		{
			DMAIBPDOCDD.MHLBKMBMMJI?.JJAAEHGJFOB(CS_0024_003C_003E8__locals7.type, (int code) =>
			{
				CS_0024_003C_003E8__locals7.finished = true;
				if (CS_0024_003C_003E8__locals7.type == EDABJLJPCOI.ExitTypePersistence)
				{
					try
					{
						Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
					}
					catch
					{
					}
				}
			});
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[BattleSettingPanel] ExitDarKovGame exception: {arg}");
			action();
			return;
		}
		OBBAHOMKLNP();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		DJMKPABGINE();
		if (NIDHDKAAMHH.IKCPOKCFICO)
		{
			LLNOHEKKCHK();
		}
	}

	private bool JCDAJJCAOOP()
	{
		IEFEMBDAAII iEFEMBDAAII = DMAIBPDOCDD.LCCKJLDEKND;
		if (iEFEMBDAAII == null || !iEFEMBDAAII.MEHMJEPCHEE)
		{
			NBIGHOPNEMG nBIGHOPNEMG = DMAIBPDOCDD.NCNAIGCOEIB;
			if (nBIGHOPNEMG == null || nBIGHOPNEMG.GFNAAIIAOCK?.AGKLHECLKBL?.FEFHBDAHJNK?.FOBPJKHOMBP != true)
			{
				return true;
			}
		}
		PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(2009056));
		return false;
	}

	protected override void FALCDMCOLAO()
	{
		GBPILDMIPJD();
		EMGOFILJLKA();
		Singleton<MHJIIPMGNOD>.Instance.LBLKOGKECJK();
		JEINHBPMCII();
		base.FALCDMCOLAO();
	}

	private void BBFECCKKKGB()
	{
		for (int i = 0; i < MIOPHJJJMFC.Count; i++)
		{
			MIOPHJJJMFC.get_Item(i)?.LOMMNICHKFO();
		}
		JIKBHPBEPNI();
		GFEBPMNLAII();
	}

	private static bool EJNACOCIPLJ(uint DLLNHEHNJLO)
	{
		if (!NJNPLOBIHNO(DLLNHEHNJLO))
		{
			return false;
		}
		if (!JPLPLMLMGEP(DLLNHEHNJLO))
		{
			return true;
		}
		HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(DLLNHEHNJLO, ignoreEmpty: true);
		if (dataById?.FNOENKPNKHI == null || dataById.FNOENKPNKHI.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
		{
			LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.KGLHBNLBMMA && KGOPHGMJJNP.GCLKILDCPMG(dataById2) && KGOPHGMJJNP.MDHJNKMLFOJ(dataById2))
			{
				return true;
			}
		}
		return false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GBPILDMIPJD()
	{
		if (EAOLGPMBCCE)
		{
			EAOLGPMBCCE = false;
			ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Setting);
			IFDFPIGHBAG.LBNEBCGOFEG<AFPBLJCMKPN>()?.FEFCMDCNIAL(MBOLCFGEGGH.DarkovTimeFreezeOpenPanel).KACFPBGMEPG();
		}
	}

	private void JIKBHPBEPNI()
	{
		for (int i = 0; i < NEGECKMIBHA.Count; i++)
		{
			NEGECKMIBHA.get_Item(i)?.DHBLDLJPKHK();
		}
	}

	[CompilerGenerated]
	private void NDPMFDICMBO(object BPHHALPPCME)
	{
		Singleton<MHJIIPMGNOD>.Instance.CLBHPKAMGDC(JOLPPJOMHFN.LKOFFGEAJNJ);
		for (int i = 0; i < MIOPHJJJMFC.Count; i++)
		{
			MIOPHJJJMFC.get_Item(i)?.LOMMNICHKFO();
		}
		JIKBHPBEPNI();
		GFEBPMNLAII();
	}

	private void DJMKPABGINE()
	{
		if (!KJLKLCEKEGO || Time.frameCount <= OAOLCDGJOLP + 1 || Input.GetKeyDown(KeyCode.Escape) || !MPNALBLJOCC.JKFAJCGJKKH(out var PIJDKKJKNKE) || PIJDKKJKNKE == null)
		{
			return;
		}
		if (!PIJDKKJKNKE.JLAHAPMMLPB)
		{
			if (PIJDKKJKNKE.IPHIGCPAMGO != 0)
			{
				PDOCNHDPILG.LMNJKPJOPIG((int)PIJDKKJKNKE.IPHIGCPAMGO);
			}
			return;
		}
		uint item = PIJDKKJKNKE.EGOIPEKFEBE;
		EHMMCIFBAAP mHBLOAKIADI = MHBLOAKIADI;
		uint num = (uint)(mHBLOAKIADI?.MDOEPDEILIN.IHCHOJFOAAJ ?? 0);
		EMGOFILJLKA();
		if (mHBLOAKIADI != null && num != 0)
		{
			FIBEOFMNFGG(num, new List<uint> { item });
		}
	}

	public void EMGOFILJLKA()
	{
		if (MHBLOAKIADI != null)
		{
			MHBLOAKIADI.LACKLDHBKFL(IEBGLLGEABH: false);
		}
		KJLKLCEKEGO = false;
		MPNALBLJOCC.PPFHOKGMFEE(PHAKLJLMPGA: false);
		MHBLOAKIADI = null;
		OAOLCDGJOLP = -1;
		IHKDOMJABND.KJKHOEOBEPE(JLDANEKNAAH: false);
		JJCGIKMOGBP.KJKHOEOBEPE(NIDHDKAAMHH.IKCPOKCFICO);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void LEGOFKCNAFG(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void PMMLMEADCAK()
	{
		COFIBIEDOAJ(null);
	}

	private void FKFIEAIDDAA()
	{
		for (int i = 0; i < MIOPHJJJMFC.Count; i++)
		{
			MIOPHJJJMFC.get_Item(i)?.NHCCINAKNGM();
		}
	}

	public void MKHFLEHDGCL(EHMMCIFBAAP IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null)
		{
			if (MHBLOAKIADI != null && MHBLOAKIADI != IEELGIJIDAL)
			{
				MHBLOAKIADI.LACKLDHBKFL(IEBGLLGEABH: false);
			}
			KJLKLCEKEGO = true;
			MPNALBLJOCC.PPFHOKGMFEE(PHAKLJLMPGA: true);
			MHBLOAKIADI = IEELGIJIDAL;
			OAOLCDGJOLP = Time.frameCount;
			IHKDOMJABND.KJKHOEOBEPE(JLDANEKNAAH: true);
			JJCGIKMOGBP.KJKHOEOBEPE(JLDANEKNAAH: false);
			IEELGIJIDAL.LACKLDHBKFL(IEBGLLGEABH: true);
		}
	}

	private void PNKKDHEBPEE(object BLBAOLKJKLI)
	{
		BPCGGPCKKNB(EDABJLJPCOI.ExitTypeNormal);
	}

	public void ODKEKAFBDLN(uint DLLNHEHNJLO, DEGGELNAKJC GDOKHMHOCKH)
	{
		Singleton<MHJIIPMGNOD>.Instance.ODKEKAFBDLN(DLLNHEHNJLO, GDOKHMHOCKH);
		BBFECCKKKGB();
	}

	private static bool JPLPLMLMGEP(uint DLLNHEHNJLO)
	{
		if (DLLNHEHNJLO != 1)
		{
			return DLLNHEHNJLO == 5;
		}
		return true;
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		if (MLLNNPOCEDM == null)
		{
			GBPILDMIPJD();
		}
	}

	private void LLNOHEKKCHK()
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(DMAIBPDOCDD.NLLDHFAACJG?.OAPNDMNOMJL() ?? 0);
		if (timeSpan.Hours > 0)
		{
			AEAEMNGPIFA.IADCEMBKBHK(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2002064), timeSpan.ToString("hh\\:mm\\:ss")));
		}
		else
		{
			AEAEMNGPIFA.IADCEMBKBHK(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2002064), timeSpan.ToString("mm\\:ss")));
		}
	}

	private void COFIBIEDOAJ(object BLBAOLKJKLI)
	{
		if (JCDAJJCAOOP())
		{
			IFDFPIGHBAG.LBNEBCGOFEG<LPHMABELMJD>().FEFCMDCNIAL().KACFPBGMEPG();
			OBBAHOMKLNP();
		}
	}

	private void DBBPPHOCLEC(HHHCLFCNNLL KNPPFIOIELF)
	{
		JEINHBPMCII();
		if (KNPPFIOIELF != null && !(FAALMOIFKAC == null))
		{
			if (JPLPLMLMGEP(KNPPFIOIELF.LKOFFGEAJNJ))
			{
				DBLKKOPKPJH(KNPPFIOIELF.LKOFFGEAJNJ);
				return;
			}
			KGOPHGMJJNP kGOPHGMJJNP = new KGOPHGMJJNP(FAALMOIFKAC.GHHMGPGKEBD(), this);
			kGOPHGMJJNP.PKHOAFBMKJM(KNPPFIOIELF);
			MIOPHJJJMFC.Add(kGOPHGMJJNP);
		}
	}

	private void ODAMPHNKMFJ()
	{
		if (NIDHDKAAMHH.IKCPOKCFICO && !EAOLGPMBCCE)
		{
			EAOLGPMBCCE = true;
			ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Setting);
			IFDFPIGHBAG.LBNEBCGOFEG<ELLHPIILHHL>()?.FEFCMDCNIAL(MBOLCFGEGGH.DarkovTimeFreezeOpenPanel).KACFPBGMEPG();
		}
	}

	private void LHDLFIGMCNJ()
	{
		if (!HINDNHDHDLN.KOBAOGIGHHM())
		{
			OBBAHOMKLNP();
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(2022016), null, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
	}

	private void NLLOAHONBAB(object BLBAOLKJKLI)
	{
		BPCGGPCKKNB(EDABJLJPCOI.ExitTypePersistence);
	}

	private void EDBGJMCJKIB(GameObject PJIBLJBPEAO)
	{
		if (NIDHDKAAMHH.IKCPOKCFICO)
		{
			if (NIDHDKAAMHH.FCANKBALFGG)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(2022019), HOMJKCMHFCE.OEFJKLGKDEC(2022021), null, PNKKDHEBPEE, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
			}
			else
			{
				PNKKDHEBPEE(null);
			}
		}
	}

	public void GFEBPMNLAII()
	{
		if (!(HILCJOFGADC == null))
		{
			bool flag = JOLPPJOMHFN != null && JPLPLMLMGEP(JOLPPJOMHFN.LKOFFGEAJNJ);
			HILCJOFGADC.KJKHOEOBEPE(flag);
			if (flag)
			{
				HILCJOFGADC.interactable = Singleton<MHJIIPMGNOD>.Instance.GPIKMKLCHKE(JOLPPJOMHFN.LKOFFGEAJNJ);
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGBMGEDJEOK.HOJGFFBKCPA(9000001);
	}

	private void NABFBPHDIDG(GameObject PJIBLJBPEAO)
	{
		if (JOLPPJOMHFN == null || !JPLPLMLMGEP(JOLPPJOMHFN.LKOFFGEAJNJ) || !Singleton<MHJIIPMGNOD>.Instance.GPIKMKLCHKE(JOLPPJOMHFN.LKOFFGEAJNJ))
		{
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2022008), null, (object BPHHALPPCME) =>
		{
			Singleton<MHJIIPMGNOD>.Instance.CLBHPKAMGDC(JOLPPJOMHFN.LKOFFGEAJNJ);
			for (int i = 0; i < MIOPHJJJMFC.Count; i++)
			{
				MIOPHJJJMFC.get_Item(i)?.LOMMNICHKFO();
			}
			JIKBHPBEPNI();
			GFEBPMNLAII();
		}, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
	}

	public BAJELJENAFD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NIDHDKAAMHH = BLBAOLKJKLI.CEGOMBCLFEM as NFBAHMANNAL;
		if (NIDHDKAAMHH == null)
		{
			NIDHDKAAMHH = NFBAHMANNAL.ONHPNGCPDEE();
		}
		NLCEOGLCJCH = NIDHDKAAMHH.NHKPCEKHMKG;
		EIJFLKEIEOB = false;
		ODAMPHNKMFJ();
	}
}

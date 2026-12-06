using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECKPDENBBGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint JFGJBOGNEBB;

	private List<ANKPCLEFLPB> MMACABJNDCI = new List<ANKPCLEFLPB>();

	private uint PLBJNLHFMAH;

	private Dictionary<uint, global::ONKMKGKDLOA<ECKPDENBBGO>> HLOCKIBHKCK = new Dictionary<uint, global::ONKMKGKDLOA<ECKPDENBBGO>>();

	private List<uint> KLKKNINOOIC = new List<uint>();

	private List<AKOADMOFGIE> CFINLCIMMAA = new List<AKOADMOFGIE>();

	private Action<uint> BHFJKLKCLLC;

	private uint APJIFOGFFGL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild DFODLJMGCHH;

	private ScrollListChild KKIDPLLEILC;

	private ScrollListChild HCLOJMLOKEN;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild BIJEGFPKCGO;

	private ScrollListChild PMNCIEIPNME;

	private ScrollRect HBMGLMINDLG;

	private RectTransform LCOGFANLHII;

	private RectTransform ECGJABJPCLJ;

	private RectTransform NAINHKAIKJN;

	private HIDInputBindPage JFDFIKIMFIO;

	private RectTransform FGFAFIIIBMP;

	private RectTransform FHBPJIDMKJO;

	private RectTransform NMLCOAGKGFE;

	private RectTransform ELIHCKDGMOF;

	public uint JGHGDIKNMMP => JFGJBOGNEBB;

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
		EBPOFLJGDIC.BOMPAAMLPKN();
		HBMGLMINDLG.onValueChanged.RemoveListener(KGCHCCOHAHO);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB, NMLCOAGKGFE, LBNPBOGOLIG);
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, ELIHCKDGMOF, DPGLAEPNHIB);
		EBPOFLJGDIC.HEGNACLEPMC(JFDFIKIMFIO, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, FGFAFIIIBMP, CMEIEPICAAC);
		EBPOFLJGDIC.HEGNACLEPMC(JFDFIKIMFIO, NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, FHBPJIDMKJO, PPGEDFJOEPB);
		HBMGLMINDLG.onValueChanged.AddListener(KGCHCCOHAHO);
		MLMKNPCIAIB(3002u, CENEPPOHFNK);
	}

	public void FAGCHIEFAGH(Action<uint> JJKNCOLEFOO)
	{
		BHFJKLKCLLC = JJKNCOLEFOO;
	}

	public ECKPDENBBGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint[])
		{
			uint[] array = BLBAOLKJKLI.CEGOMBCLFEM as uint[];
			JFGJBOGNEBB = array[0];
		}
		else
		{
			JFGJBOGNEBB = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		DFODLJMGCHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftTab");
		KKIDPLLEILC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Repository_0");
		HCLOJMLOKEN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Decompose_2");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		PMNCIEIPNME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopTab");
		HBMGLMINDLG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_LeftTab");
		LCOGFANLHII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Compose");
		ECGJABJPCLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabTopRedPoint");
		NAINHKAIKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabBottomRedPoint");
		JFDFIKIMFIO = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mInput_LeftTabBindPage");
		FGFAFIIIBMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContainer_LeftTabUpPs");
		FHBPJIDMKJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContainer_LeftTabDownPs");
		NMLCOAGKGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContainer_TopTabMinusPs");
		ELIHCKDGMOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mContainer_TopTabAddPs");
	}

	private void JEFEOBBJILM()
	{
		RectTransform viewport = HBMGLMINDLG.viewport;
		float height = viewport.rect.height;
		float y = viewport.pivot.y;
		float num = (1f - y) * height;
		float num2 = (0f - y) * height;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < KLKKNINOOIC.Count; i++)
		{
			AKOADMOFGIE aKOADMOFGIE = CFINLCIMMAA.get_Item(i);
			aKOADMOFGIE.OCJHPGDFPFE(aKOADMOFGIE.HNDJFLMBJMI == APJIFOGFFGL);
			bool flag3 = PLHOMEFNBNH(aKOADMOFGIE.HNDJFLMBJMI);
			aKOADMOFGIE.LIECKMJFODD(flag3);
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(HBMGLMINDLG.viewport, aKOADMOFGIE.IIOABMACGMK);
			if (bounds.center.y > num)
			{
				flag |= flag3;
			}
			else if (bounds.center.y < num2)
			{
				flag2 |= flag3;
			}
		}
		ECGJABJPCLJ.KJKHOEOBEPE(flag);
		NAINHKAIKJN.KJKHOEOBEPE(flag2);
	}

	private void HBJMHOHCLGO(uint OAPBDPNMAFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 47;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void NCDAMKMGAJN()
	{
		for (int i = 0; i < MMACABJNDCI.Count; i++)
		{
			ANKPCLEFLPB aNKPCLEFLPB = MMACABJNDCI.get_Item(i);
			aNKPCLEFLPB.NKKEJDKGIKJ(aNKPCLEFLPB.JGHOMMNALCB == PLBJNLHFMAH);
		}
	}

	private void DFCLAJHAKPH()
	{
		long count = LKPKEOCIFAI.DKGLBPPPLLO.Count;
		for (int i = 0; i < count; i++)
		{
			IMGPMIBBOPL dataByIndex = LKPKEOCIFAI.DKGLBPPPLLO.GetDataByIndex(i);
			ANKPCLEFLPB aNKPCLEFLPB = new ANKPCLEFLPB(PMNCIEIPNME.JBJILGPFMHJ());
			aNKPCLEFLPB.PKBKGFGNFBL(dataByIndex.GOLAOIABNFD.EFBNCCHMFCE, HBJMHOHCLGO, (int)dataByIndex.IHCHOJFOAAJ);
			aNKPCLEFLPB.LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			aNKPCLEFLPB.AGHHMENBCAK(IDJOLHPECMD: true);
			MMACABJNDCI.Add(aNKPCLEFLPB);
		}
	}

	private void KGCHCCOHAHO(Vector2 JCNCMIHNCOF)
	{
		JEFEOBBJILM();
	}

	public void FBPFEKEECCC()
	{
		HBMGLMINDLG.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void ABFGIJBNAME(uint BNNMHPAMBPG)
	{
		if (KLKKNINOOIC.Count <= 1)
		{
			return;
		}
		for (int i = 0; i < KLKKNINOOIC.Count; i++)
		{
			if (KLKKNINOOIC.get_Item(i) == BNNMHPAMBPG)
			{
				HBMGLMINDLG.verticalNormalizedPosition = 1f - (float)i / ((float)KLKKNINOOIC.Count - 1f);
				break;
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		global::ONKMKGKDLOA<ECKPDENBBGO> oNKMKGKDLOA = NAFEKOCCLMC(PLBJNLHFMAH);
		if (oNKMKGKDLOA == null)
		{
			HFHPFDIANFL(1u);
		}
		else
		{
			oNKMKGKDLOA?.OOBMAFNFHCM();
		}
	}

	private void CENEPPOHFNK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (PLBJNLHFMAH == 1 && (MGGCPEDCKBF.CJOJHEIJOHG)IHIJNGMLPPK.NGKDJOAJPGD == MGGCPEDCKBF.CJOJHEIJOHG.Handmade)
		{
			JEFEOBBJILM();
		}
	}

	private void CMEIEPICAAC()
	{
		int num = 0;
		for (int i = 0; i < KLKKNINOOIC.Count; i++)
		{
			if (KLKKNINOOIC.get_Item(i) == APJIFOGFFGL)
			{
				num = i;
				break;
			}
		}
		num--;
		if (num < 0)
		{
			num = KLKKNINOOIC.Count - 1;
		}
		AAEBONIGLBC(KLKKNINOOIC.get_Item(num));
	}

	public void BIEGPIMMNPM(uint HNDJFLMBJMI)
	{
		JFGJBOGNEBB = HNDJFLMBJMI;
	}

	public void AAEBONIGLBC(uint BNNMHPAMBPG)
	{
		KJGJNJCAAPF dataById = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(BNNMHPAMBPG);
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(dataById.AKJFLNJEBCF))
		{
			APJIFOGFFGL = BNNMHPAMBPG;
			BHFJKLKCLLC?.Invoke(APJIFOGFFGL);
			JEFEOBBJILM();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		NAFEKOCCLMC(PLBJNLHFMAH)?.HEKGDJBHLCE();
	}

	private void HFHPFDIANFL(uint OAPBDPNMAFI)
	{
		NAFEKOCCLMC(PLBJNLHFMAH)?.BNMIMODLHDJ();
		PLBJNLHFMAH = OAPBDPNMAFI;
		global::ONKMKGKDLOA<ECKPDENBBGO> oNKMKGKDLOA = NAFEKOCCLMC(PLBJNLHFMAH);
		if (oNKMKGKDLOA != null)
		{
			oNKMKGKDLOA.PKBKGFGNFBL(this);
			oNKMKGKDLOA.FJCKNDEFDKB();
		}
		NCDAMKMGAJN();
	}

	public Button HBLHNNFHPGA()
	{
		return MKFMPMFFOLA;
	}

	public void KCHDALJJOCG()
	{
		HBMGLMINDLG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private global::ONKMKGKDLOA<ECKPDENBBGO> NAFEKOCCLMC(uint LGJDPMNOFEP)
	{
		if (!HLOCKIBHKCK.TryGetValue(LGJDPMNOFEP, out var value))
		{
			value = ONCJECPDHBM((MGGCPEDCKBF.HMDAGDOLPAP)LGJDPMNOFEP);
			HLOCKIBHKCK.Add(LGJDPMNOFEP, value);
		}
		return value;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HFHPFDIANFL(1u);
	}

	private void OICBBCENBPF(uint BNNMHPAMBPG)
	{
		if (BNNMHPAMBPG == APJIFOGFFGL || BNNMHPAMBPG == 0)
		{
			return;
		}
		KJGJNJCAAPF dataById = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(BNNMHPAMBPG);
		if (dataById != null)
		{
			int pAPJDGEPNMB = 0;
			if (dataById != null && dataById.AKJFLNJEBCF > 0)
			{
				pAPJDGEPNMB = dataById.AKJFLNJEBCF;
			}
			if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(pAPJDGEPNMB))
			{
				AAEBONIGLBC(BNNMHPAMBPG);
			}
		}
	}

	private void HBJMHOHCLGO(int OAPBDPNMAFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 47;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		NAFEKOCCLMC(PLBJNLHFMAH)?.CADMIGPKNIM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		DFCLAJHAKPH();
	}

	public Button BKPCCPOCJGE()
	{
		return NLHEFBAELJH;
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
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

	public bool PLHOMEFNBNH(uint DLLNHEHNJLO)
	{
		if (PLBJNLHFMAH == 1)
		{
			switch (DLLNHEHNJLO)
			{
			case 4u:
				return Singleton<EEDEOLNDCFF>.Instance.EMPEKMKALPI() != 0;
			case 9u:
				return Singleton<EEDEOLNDCFF>.Instance.CNLLMEHHMLG() != 0;
			case 6u:
				return Singleton<PCJKIFLOMPO>.Instance.FIHBBJAHPIM();
			case 11u:
				return Singleton<OCOKBDONLOK>.Instance.ANDGHMIDOBB();
			case 12u:
				if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.RemouldingPattern))
				{
					return Singleton<LIKELBFEHGG>.Instance.LCBEODAECNI();
				}
				return false;
			case 10u:
				if (!Singleton<BNCAOIBMLMO>.Instance.JKMPGGLFHNO())
				{
					return Singleton<JAFOLEPKFME>.Instance.DPNDAIGAHIC();
				}
				return true;
			}
		}
		return false;
	}

	private void LBNPBOGOLIG()
	{
		int num = 0;
		for (int i = 0; i < MMACABJNDCI.Count; i++)
		{
			if (MMACABJNDCI.get_Item(i).JGHOMMNALCB == PLBJNLHFMAH)
			{
				num = i;
				break;
			}
		}
		num--;
		if (num < 0)
		{
			num = MMACABJNDCI.Count - 1;
		}
		HFHPFDIANFL((uint)MMACABJNDCI.get_Item(num).JGHOMMNALCB);
	}

	public void BBLFHHNPDBI(List<uint> JPFCMHEDDEJ)
	{
		KLKKNINOOIC.Clear();
		KLKKNINOOIC.AddRange(JPFCMHEDDEJ);
		for (int i = 0; i < KLKKNINOOIC.Count; i++)
		{
			AKOADMOFGIE aKOADMOFGIE;
			if (i < CFINLCIMMAA.Count)
			{
				aKOADMOFGIE = CFINLCIMMAA.get_Item(i);
			}
			else
			{
				aKOADMOFGIE = new AKOADMOFGIE(DFODLJMGCHH.JBJILGPFMHJ());
				aKOADMOFGIE.MPJLIKCKPBC(OICBBCENBPF);
				CFINLCIMMAA.Add(aKOADMOFGIE);
			}
			aKOADMOFGIE.AGHHMENBCAK(IDJOLHPECMD: true);
			KJGJNJCAAPF dataById = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(KLKKNINOOIC.get_Item(i));
			aKOADMOFGIE.EHHDIGMOFAA(dataById.IHCHOJFOAAJ, dataById.HJANMMINPGN);
			aKOADMOFGIE.GJAAJCJAKJJ(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)dataById.AKJFLNJEBCF));
		}
		for (int j = KLKKNINOOIC.Count; j < CFINLCIMMAA.Count; j++)
		{
			CFINLCIMMAA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		NAFEKOCCLMC(PLBJNLHFMAH)?.BNMIMODLHDJ();
		foreach (KeyValuePair<uint, global::ONKMKGKDLOA<ECKPDENBBGO>> item in HLOCKIBHKCK)
		{
			item.Value?.GCOIBHGFMOC();
		}
		base.FALCDMCOLAO();
	}

	public Button MBCBGHCIIBE()
	{
		return HKOJPDINBFE;
	}

	private void PPGEDFJOEPB()
	{
		int num = 0;
		for (int i = 0; i < KLKKNINOOIC.Count; i++)
		{
			if (KLKKNINOOIC.get_Item(i) == APJIFOGFFGL)
			{
				num = i;
				break;
			}
		}
		num++;
		if (num >= KLKKNINOOIC.Count)
		{
			num = 0;
		}
		AAEBONIGLBC(KLKKNINOOIC.get_Item(num));
	}

	private global::ONKMKGKDLOA<ECKPDENBBGO> ONCJECPDHBM(MGGCPEDCKBF.HMDAGDOLPAP ACCIFCEEGJK)
	{
		return ACCIFCEEGJK switch
		{
			MGGCPEDCKBF.HMDAGDOLPAP.RepositorySheet => (global::ONKMKGKDLOA<ECKPDENBBGO>)new JAAFFNDOCMN(KKIDPLLEILC.AGKMMNILDEP(), this), 
			MGGCPEDCKBF.HMDAGDOLPAP.DecomposeSheet => new BCOCIBFPANI(HCLOJMLOKEN.AGKMMNILDEP(), this), 
			MGGCPEDCKBF.HMDAGDOLPAP.ComposeSheet => new ANGKDLMGFID(LCOGFANLHII, this), 
			_ => null, 
		};
	}

	private void DPGLAEPNHIB()
	{
		int num = 0;
		for (int i = 0; i < MMACABJNDCI.Count; i++)
		{
			if (MMACABJNDCI.get_Item(i).JGHOMMNALCB == PLBJNLHFMAH)
			{
				num = i;
				break;
			}
		}
		num++;
		if (num >= MMACABJNDCI.Count)
		{
			num = 0;
		}
		HFHPFDIANFL((uint)MMACABJNDCI.get_Item(num).JGHOMMNALCB);
	}
}

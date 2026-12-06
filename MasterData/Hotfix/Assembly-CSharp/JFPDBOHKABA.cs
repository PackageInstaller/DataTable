using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JFPDBOHKABA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static readonly int HPFJHMHEOMB = Animator.StringToHash("Bool");

	private IIDJOMEMKEK ECBECJHOOAE;

	private NJEACMNLNFB PEEOEJGDAPA;

	private List<KeyValuePair<uint, int>> GCBNOFCPCPE = new List<KeyValuePair<uint, int>>();

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private GFButton AGELHEBFLLD;

	private Button OKDOONGIPIK;

	private Button NHCOOCOGBFD;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform BELDFIMLLEP;

	private RectTransform HFGHFMJGDEH;

	private RectTransform LGJMEOENOOG;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	private RectTransform HMMDELHNJCO;

	private Text BOIOKDFOKGE;

	private void BHOHHGOHPHB(IIDJOMEMKEK NBHHMILKFJB)
	{
		ECBECJHOOAE?.OCJHPGDFPFE(JGOFOKFGDKI: false);
		ECBECJHOOAE = NBHHMILKFJB;
		ECBECJHOOAE.OCJHPGDFPFE(JGOFOKFGDKI: true);
		PEEOEJGDAPA = ECBECJHOOAE.GHAOPBBLLGE;
		PJIDFHEOKGF();
	}

	[CompilerGenerated]
	private void DJBKNBAADBA(GameObject PJIBLJBPEAO)
	{
		ENPOLGBMNBN();
	}

	private void PJIDFHEOKGF()
	{
		PGJDCMEEDAG pGJDCMEEDAG = Singleton<BBKGKPONGKH>.Instance.MNBEMGHHPOP(PEEOEJGDAPA.IHCHOJFOAAJ);
		if (pGJDCMEEDAG == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"mylog: 错误的PlanDuty {PEEOEJGDAPA.IHCHOJFOAAJ}");
			return;
		}
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.LHADNHFKEGP(PEEOEJGDAPA.HJANMMINPGN + "_W"));
		HMMDELHNJCO.KJKHOEOBEPE(JLDANEKNAAH: false);
		OBOEPKHJEBJ.KJKHOEOBEPE(pGJDCMEEDAG.AHOGBLJAPCD.Count == 0);
		BELDFIMLLEP.KJKHOEOBEPE(pGJDCMEEDAG.AHOGBLJAPCD.Count > 0);
		if (pGJDCMEEDAG.AHOGBLJAPCD.Count > 0)
		{
			ANKADPDDFKB(pGJDCMEEDAG.AHOGBLJAPCD, pGJDCMEEDAG);
		}
	}

	private void GOBIPBODOKD()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryUnlockRemouldChipDialog);
	}

	[CompilerGenerated]
	private void JOKLCOMPHIN(GameObject PJIBLJBPEAO)
	{
		GOBIPBODOKD();
	}

	private void KMCGPMDOIJP()
	{
		KNLOEPNJDIK.SetBool(HPFJHMHEOMB, Singleton<BBKGKPONGKH>.Instance.CPFDFBDLDFF);
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		IIDJOMEMKEK iMBDBDFDNLH = new IIDJOMEMKEK(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void CLLILOKNBHL(GameObject PJIBLJBPEAO)
	{
		AKBLKPKEFBM();
	}

	private void EKIFFOHJCLB()
	{
		CMKMNMPAKDE.NBMOCKPCHGI();
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PJIDFHEOKGF();
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void LNLIFIBFAJM(GameObject PJIBLJBPEAO)
	{
		KPOGOABHMPI();
	}

	[CompilerGenerated]
	private void LODMEGCPDAF(GameObject PJIBLJBPEAO)
	{
		MMCAMNHHCKN();
	}

	private void ENPOLGBMNBN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryRemouldChipNameDialog, PEEOEJGDAPA.IHCHOJFOAAJ);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CMKMNMPAKDE.NBMOCKPCHGI();
	}

	private void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MMCAMNHHCKN();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AGELHEBFLLD.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ENPOLGBMNBN();
		};
		ButtonEventTriggerListener.GMBACJEEACH(OKDOONGIPIK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			GOBIPBODOKD();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NHCOOCOGBFD.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			AKBLKPKEFBM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ONDNFIIFLAJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			KPOGOABHMPI();
		};
	}

	private void MMCAMNHHCKN()
	{
		Singleton<BBKGKPONGKH>.Instance.GMFADMJNMHF(!Singleton<BBKGKPONGKH>.Instance.CPFDFBDLDFF, (int ONIFPOFFDEJ) =>
		{
			KMCGPMDOIJP();
		});
	}

	public JFPDBOHKABA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void KPOGOABHMPI()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void ANKADPDDFKB(Dictionary<int, ONAFGOPJOGC> PKHJIOGMCDB, PGJDCMEEDAG CAEIBDGGNJG)
	{
		for (int i = 0; i < HFGHFMJGDEH.childCount; i++)
		{
			HFGHFMJGDEH.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		List<GOHMNOBJDDE> list = new List<GOHMNOBJDDE>();
		foreach (KeyValuePair<int, ONAFGOPJOGC> item in PKHJIOGMCDB)
		{
			_ = item;
			Transform iIFNEBFEMAN = null;
			if (HFGHFMJGDEH.childCount > num)
			{
				iIFNEBFEMAN = HFGHFMJGDEH.GetChild(num);
			}
			GOHMNOBJDDE gOHMNOBJDDE = new GOHMNOBJDDE(HFGHFMJGDEH, LGJMEOENOOG, iIFNEBFEMAN);
			gOHMNOBJDDE.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
			list.Add(gOHMNOBJDDE);
		}
		num = 0;
		foreach (KeyValuePair<int, ONAFGOPJOGC> item2 in PKHJIOGMCDB)
		{
			int key = item2.Key;
			GOHMNOBJDDE gOHMNOBJDDE2 = list.get_Item(num);
			gOHMNOBJDDE2.JAFBHAPKPPP(key, item2.Value, CAEIBDGGNJG);
			gOHMNOBJDDE2.IIOABMACGMK.SetSiblingIndex(key);
			num++;
		}
	}

	[CompilerGenerated]
	private void DMJBPEJKOFJ(int ONIFPOFFDEJ)
	{
		KMCGPMDOIJP();
	}

	private void BBAHFHJFANH()
	{
		List<NJEACMNLNFB> list = LKPKEOCIFAI.POFLOCECNIK.GetList();
		if (ECBECJHOOAE == null)
		{
			PEEOEJGDAPA = list.get_Item(0);
		}
		GCBNOFCPCPE.Clear();
		foreach (NJEACMNLNFB item in list)
		{
			GCBNOFCPCPE.Add(new KeyValuePair<uint, int>(item.IHCHOJFOAAJ, Singleton<LIKELBFEHGG>.Instance.AIHIGEEHBFK(item.IHCHOJFOAAJ, 5u)));
		}
		CMKMNMPAKDE.NDHGHLJMJKB = list.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void AKBLKPKEFBM()
	{
		List<OFPBGCCGJFO.KFLEOIFKINC> list = CIHFMPFLHAD(PEEOEJGDAPA.IHCHOJFOAAJ);
		if (list == null || list.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(398120);
			return;
		}
		OFPBGCCGJFO.OPNLACNHAJL lCHDHKPOFMB = new OFPBGCCGJFO.OPNLACNHAJL
		{
			LPONIGMCBGN = PEEOEJGDAPA.IHCHOJFOAAJ,
			JKKCKPOLNHD = list
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryRemouldChipSearchDialog, lCHDHKPOFMB);
	}

	private void PKBKGFGNFBL()
	{
		if (HFGHFMJGDEH.childCount < 2)
		{
			Object.Instantiate(LGJMEOENOOG, HFGHFMJGDEH, worldPositionStays: false);
		}
		KMCGPMDOIJP();
		BOIOKDFOKGE.text = HOMJKCMHFCE.OEFJKLGKDEC(398107);
		BBAHFHJFANH();
	}

	private void ONDNFIIFLAJ()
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AGELHEBFLLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root_1");
		OKDOONGIPIK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLock");
		NHCOOCOGBFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnType");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		BELDFIMLLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_List");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		LGJMEOENOOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MissionTargetList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HMMDELHNJCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnRedPoint");
		BOIOKDFOKGE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockOpenDes");
	}

	[CompilerGenerated]
	internal static List<OFPBGCCGJFO.KFLEOIFKINC> CIHFMPFLHAD(uint NLICOIEBJDC)
	{
		Singleton<BBKGKPONGKH>.Instance.INIAOEFCMBO.TryGetValue(NLICOIEBJDC, out var value);
		List<OFPBGCCGJFO.KFLEOIFKINC> list = new List<OFPBGCCGJFO.KFLEOIFKINC>();
		if (value == null)
		{
			return null;
		}
		foreach (FKLGDKPLALF item in value)
		{
			if (Singleton<BBKGKPONGKH>.Instance.OHEKODKKPNF(NLICOIEBJDC, item))
			{
				list.Add(new OFPBGCCGJFO.KFLEOIFKINC
				{
					FKLGDKPLALF = item,
					LGPEGMEDNPO = true
				});
			}
		}
		return list;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		KeyValuePair<uint, int> keyValuePair = GCBNOFCPCPE.get_Item(JFDBEBMJNEE);
		IIDJOMEMKEK iIDJOMEMKEK = OIAPNLFMIFI.DMLAAAJAFLL as IIDJOMEMKEK;
		iIDJOMEMKEK?.ENBFKGJJBFM(keyValuePair.Key, keyValuePair.Value, BHOHHGOHPHB);
		bool flag = PEEOEJGDAPA.IHCHOJFOAAJ == iIDJOMEMKEK?.GHAOPBBLLGE.BJHIGAPDGBP;
		iIDJOMEMKEK?.OCJHPGDFPFE(flag);
		if (flag)
		{
			ECBECJHOOAE = iIDJOMEMKEK;
			BHOHHGOHPHB(ECBECJHOOAE);
		}
	}

	[CompilerGenerated]
	private void BDDAFJLFDGF(GameObject PJIBLJBPEAO)
	{
		ONDNFIIFLAJ();
	}
}

using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MCNGGOMMDLO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static readonly int HPFJHMHEOMB = Animator.StringToHash("Bool");

	private List<KeyValuePair<MNBCNOONEKO, List<PACDLCIAFCK>>> OLOHEKJKPAI;

	private LPIPHEACCNA ECBECJHOOAE;

	private MNBCNOONEKO DDPBHNLJGBD;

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

	private void BBAHFHJFANH()
	{
		Dictionary<MNBCNOONEKO, List<PACDLCIAFCK>> dictionary = Singleton<PCJKIFLOMPO>.Instance.DIOLDAKAANB;
		OLOHEKJKPAI = dictionary.OrderBy((KeyValuePair<MNBCNOONEKO, List<PACDLCIAFCK>> o) => o.Key.IHCHOJFOAAJ).ToList();
		if (ECBECJHOOAE == null)
		{
			DDPBHNLJGBD = OLOHEKJKPAI.get_Item(0).Key;
		}
		CMKMNMPAKDE.NDHGHLJMJKB = dictionary.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void LKBDBBBDEIP(int ONIFPOFFDEJ)
	{
		KMCGPMDOIJP();
	}

	private void MMCAMNHHCKN()
	{
		Singleton<PCJKIFLOMPO>.Instance.MOCJHGLNHNC(!Singleton<PCJKIFLOMPO>.Instance.CPFDFBDLDFF, (int ONIFPOFFDEJ) =>
		{
			KMCGPMDOIJP();
		});
	}

	private void EKIFFOHJCLB()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CMKMNMPAKDE.NBMOCKPCHGI();
	}

	[CompilerGenerated]
	private void FDGENEAGAEA(GameObject PJIBLJBPEAO)
	{
		ENPOLGBMNBN();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PJIDFHEOKGF();
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void ENPOLGBMNBN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryWeaponPartsNameDialog, DDPBHNLJGBD);
	}

	private void KMCGPMDOIJP()
	{
		KNLOEPNJDIK.SetBool(HPFJHMHEOMB, Singleton<PCJKIFLOMPO>.Instance.CPFDFBDLDFF);
	}

	private void PKBKGFGNFBL()
	{
		if (HFGHFMJGDEH.childCount < 2)
		{
			Object.Instantiate(LGJMEOENOOG, HFGHFMJGDEH, worldPositionStays: false);
		}
		KMCGPMDOIJP();
		BBAHFHJFANH();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	internal static List<GGEAMKCJDEH.ENKMGGCIJLP> DIOOEKCDMAO(MNBCNOONEKO BPOEJJDOANE)
	{
		Singleton<PCJKIFLOMPO>.Instance.DGJPMJPBNHC.TryGetValue(BPOEJJDOANE, out var value);
		List<GGEAMKCJDEH.ENKMGGCIJLP> list = new List<GGEAMKCJDEH.ENKMGGCIJLP>();
		if (value == null)
		{
			return null;
		}
		foreach (PACDLCIAFCK item in value)
		{
			if (Singleton<PCJKIFLOMPO>.Instance.FBPCFNNAPPB(BPOEJJDOANE.IHCHOJFOAAJ, item))
			{
				list.Add(new GGEAMKCJDEH.ENKMGGCIJLP
				{
					PACDLCIAFCK = item,
					LGPEGMEDNPO = true
				});
			}
		}
		return list;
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

	[CompilerGenerated]
	private void PBJLPLGGEDE(GameObject PJIBLJBPEAO)
	{
		AKBLKPKEFBM();
	}

	private void DGDKHGJHMDD(LPIPHEACCNA NBHHMILKFJB)
	{
		ECBECJHOOAE?.OCJHPGDFPFE(JGOFOKFGDKI: false);
		ECBECJHOOAE = NBHHMILKFJB;
		ECBECJHOOAE.OCJHPGDFPFE(JGOFOKFGDKI: true);
		DDPBHNLJGBD = ECBECJHOOAE.PLDKNIKPHPP;
		PJIDFHEOKGF();
	}

	private void KPOGOABHMPI()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void ANKADPDDFKB(Dictionary<uint, FDNIAPHOKEI> GKKPFHFKJLP, HEDJCNKCCCK MPMNFCICPNM)
	{
		for (int i = 0; i < HFGHFMJGDEH.childCount; i++)
		{
			HFGHFMJGDEH.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		List<MPEFIEDPMJP> list = new List<MPEFIEDPMJP>();
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item in GKKPFHFKJLP)
		{
			_ = item.Key;
			Transform iIFNEBFEMAN = null;
			if (HFGHFMJGDEH.childCount > num)
			{
				iIFNEBFEMAN = HFGHFMJGDEH.GetChild(num);
			}
			MPEFIEDPMJP mPEFIEDPMJP = new MPEFIEDPMJP(HFGHFMJGDEH, LGJMEOENOOG, iIFNEBFEMAN);
			mPEFIEDPMJP.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
			list.Add(mPEFIEDPMJP);
		}
		num = 0;
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item2 in GKKPFHFKJLP)
		{
			uint key = item2.Key;
			MPEFIEDPMJP mPEFIEDPMJP2 = list.get_Item(num);
			mPEFIEDPMJP2.JAFBHAPKPPP(key, item2.Value, MPMNFCICPNM);
			mPEFIEDPMJP2.IIOABMACGMK.SetSiblingIndex((int)(key - 1));
			num++;
		}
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

	private void PJIDFHEOKGF()
	{
		HEDJCNKCCCK hEDJCNKCCCK = Singleton<PCJKIFLOMPO>.Instance.OFPHIPLCGGE(DDPBHNLJGBD.IHCHOJFOAAJ);
		if (hEDJCNKCCCK == null)
		{
			LoggerHelper.Error($"mylog: 错误的组合技能id {DDPBHNLJGBD.IHCHOJFOAAJ}");
			return;
		}
		if (DDPBHNLJGBD == null || DDPBHNLJGBD.IHCHOJFOAAJ == 0)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FBMOGCADFJD(Singleton<PCJKIFLOMPO>.Instance.BAMPINFEDAC.HOLIGFLIEDK, LEMLBJJJKHP: false);
		}
		else
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.FBMOGCADFJD(DDPBHNLJGBD.HOLIGFLIEDK, LEMLBJJJKHP: false);
		}
		HMMDELHNJCO.KJKHOEOBEPE(hEDJCNKCCCK.NJDMPAIDLJC());
		OBOEPKHJEBJ.KJKHOEOBEPE(hEDJCNKCCCK.MDAELCOOLID.Count == 0);
		BELDFIMLLEP.KJKHOEOBEPE(hEDJCNKCCCK.MDAELCOOLID.Count > 0);
		if (hEDJCNKCCCK.MDAELCOOLID.Count > 0)
		{
			ANKADPDDFKB(hEDJCNKCCCK.MDAELCOOLID, hEDJCNKCCCK);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
	}

	public MCNGGOMMDLO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		LPIPHEACCNA iMBDBDFDNLH = new LPIPHEACCNA(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void AKBLKPKEFBM()
	{
		List<GGEAMKCJDEH.ENKMGGCIJLP> list = DIOOEKCDMAO(DDPBHNLJGBD);
		if (list == null || list.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(251020);
			return;
		}
		GGEAMKCJDEH.CPNNANKOHMC lCHDHKPOFMB = new GGEAMKCJDEH.CPNNANKOHMC
		{
			PLDKNIKPHPP = DDPBHNLJGBD,
			NDAAOOCJOJI = list
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryWeaponPartsSearchDialog, lCHDHKPOFMB);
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

	[CompilerGenerated]
	private void AIELBDPBFMH(GameObject PJIBLJBPEAO)
	{
		ONDNFIIFLAJ();
	}

	private void GOBIPBODOKD()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryUnlockWeaponPartsDialog);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		KeyValuePair<MNBCNOONEKO, List<PACDLCIAFCK>> keyValuePair = OLOHEKJKPAI.get_Item(JFDBEBMJNEE);
		LPIPHEACCNA lPIPHEACCNA = OIAPNLFMIFI.DMLAAAJAFLL as LPIPHEACCNA;
		lPIPHEACCNA.IFJOJDKCDHK(keyValuePair.Key, keyValuePair.Value.Count, DGDKHGJHMDD);
		bool flag = DDPBHNLJGBD.IHCHOJFOAAJ == lPIPHEACCNA.GKPBAFLMJDI;
		lPIPHEACCNA.OCJHPGDFPFE(flag);
		if (flag)
		{
			ECBECJHOOAE = lPIPHEACCNA;
			DGDKHGJHMDD(ECBECJHOOAE);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private void AAKKPOFKNBI(GameObject PJIBLJBPEAO)
	{
		MMCAMNHHCKN();
	}

	[CompilerGenerated]
	private void GGLGHJBEOIG(GameObject PJIBLJBPEAO)
	{
		GOBIPBODOKD();
	}

	[CompilerGenerated]
	private void HCHIIKAGKBK(GameObject PJIBLJBPEAO)
	{
		KPOGOABHMPI();
	}
}

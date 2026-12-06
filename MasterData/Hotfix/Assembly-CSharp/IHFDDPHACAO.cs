using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHFDDPHACAO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static readonly int HPFJHMHEOMB = Animator.StringToHash("Bool");

	private int DNJCPNBMFAM;

	private List<HIFPIANIAJK> OPDGBAONPKL = new List<HIFPIANIAJK>();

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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void KMCGPMDOIJP()
	{
		KNLOEPNJDIK.SetBool(HPFJHMHEOMB, Singleton<CDKEAIBCBLG>.Instance.LOEKGMCGPPL);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}

	private void ENPOLGBMNBN()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
		if (DNJCPNBMFAM >= 0 && DNJCPNBMFAM < repeatedField.Count)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositorySupportChipNameDialog, new FKCDHEEBGLC.GLEJGNOPPDA
			{
				KAJCKBJBJPD = CDKEAIBCBLG.NIBOMIPKJAJ.CoreChip,
				FAMHNPEIEFP = repeatedField[DNJCPNBMFAM]
			});
		}
	}

	[CompilerGenerated]
	private void HCHIIKAGKBK(GameObject PJIBLJBPEAO)
	{
		KPOGOABHMPI();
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

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI.DMLAAAJAFLL is HIFPIANIAJK hIFPIANIAJK))
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < repeatedField.Count)
		{
			uint num = repeatedField[JFDBEBMJNEE];
			HJEALBJGIIN dataById = LKPKEOCIFAI.IHHCANLBKJC.GetDataById(num);
			if (dataById != null)
			{
				string cBJFCPEKEPN = dataById.MJCCJIAMGLI.EFBNCCHMFCE;
				uint iNBEPFFJIJG = Singleton<CDKEAIBCBLG>.Instance.FBPKLABOCNE(num);
				hIFPIANIAJK.PKBKGFGNFBL(JFDBEBMJNEE, CKFJPGJHCNL, cBJFCPEKEPN, iNBEPFFJIJG, null);
				hIFPIANIAJK.OCJHPGDFPFE(DNJCPNBMFAM == JFDBEBMJNEE);
				CKFJPGJHCNL(DNJCPNBMFAM);
			}
		}
	}

	private void CKFJPGJHCNL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < OPDGBAONPKL.Count)
		{
			OPDGBAONPKL.get_Item(DNJCPNBMFAM)?.OCJHPGDFPFE(JGOFOKFGDKI: false);
			DNJCPNBMFAM = JFDBEBMJNEE;
			OPDGBAONPKL.get_Item(DNJCPNBMFAM)?.OCJHPGDFPFE(JGOFOKFGDKI: true);
			PJIDFHEOKGF();
		}
	}

	private void AKBLKPKEFBM()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
		if (DNJCPNBMFAM >= 0 && DNJCPNBMFAM < repeatedField.Count)
		{
			uint num = repeatedField[DNJCPNBMFAM];
			if (Singleton<CDKEAIBCBLG>.Instance.ILBDJIMGILC(num).Count == 0)
			{
				PDOCNHDPILG.LMNJKPJOPIG(823017);
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositorySupportChipSearchDialog, new MEAMHHKGMDA.HKFHHLPDKMK
			{
				KAJCKBJBJPD = CDKEAIBCBLG.NIBOMIPKJAJ.CoreChip,
				FAMHNPEIEFP = num
			});
		}
	}

	private void ANKADPDDFKB(RepeatedField<KBCDOBMMMBL> ANABOJKCFAD)
	{
		if (ANABOJKCFAD == null || ANABOJKCFAD.Count == 0)
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
		if (DNJCPNBMFAM < 0 || DNJCPNBMFAM >= repeatedField.Count)
		{
			return;
		}
		for (int i = 0; i < HFGHFMJGDEH.childCount; i++)
		{
			HFGHFMJGDEH.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < ANABOJKCFAD.Count; j++)
		{
			if (ANABOJKCFAD[j] != null && !ANABOJKCFAD[j].ACICCCDGLIF())
			{
				Transform iIFNEBFEMAN = null;
				if (HFGHFMJGDEH.childCount > j)
				{
					iIFNEBFEMAN = HFGHFMJGDEH.GetChild(j);
				}
				MAKOFJCDDEB mAKOFJCDDEB = new MAKOFJCDDEB(HFGHFMJGDEH, LGJMEOENOOG, iIFNEBFEMAN);
				mAKOFJCDDEB.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
				mAKOFJCDDEB.JAFBHAPKPPP(2, (int)repeatedField[DNJCPNBMFAM], j, ANABOJKCFAD[j]);
			}
		}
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

	private void PJIDFHEOKGF()
	{
		NDDINPKCHDA nDDINPKCHDA = null;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
		if (DNJCPNBMFAM < 0 || DNJCPNBMFAM >= repeatedField.Count)
		{
			return;
		}
		uint cMIJCFHPPEM = repeatedField[DNJCPNBMFAM];
		nDDINPKCHDA = Singleton<CDKEAIBCBLG>.Instance.HOCMPAJNJCJ(cMIJCFHPPEM);
		if (nDDINPKCHDA == null || nDDINPKCHDA.EPFNNEOGOBN == null)
		{
			LoggerHelper.Error($"UIRepositorySupportCoreChipLockingPanel RefreshPlan plan {DNJCPNBMFAM} is null");
			return;
		}
		GCLAMIDCKEG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		Transform parent = GCLAMIDCKEG.transform.parent;
		if ((object)parent != null)
		{
			parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		HMMDELHNJCO.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool flag = true;
		foreach (KBCDOBMMMBL item in nDDINPKCHDA.EPFNNEOGOBN)
		{
			if (!item.ACICCCDGLIF())
			{
				flag = false;
				break;
			}
		}
		OBOEPKHJEBJ.KJKHOEOBEPE(flag);
		BELDFIMLLEP.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			ANKADPDDFKB(nDDINPKCHDA.EPFNNEOGOBN);
		}
	}

	public IHFDDPHACAO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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
		Text text = NHCOOCOGBFD.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
		if (text != null)
		{
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(823061);
		}
	}

	[CompilerGenerated]
	private void FDGENEAGAEA(GameObject PJIBLJBPEAO)
	{
		ENPOLGBMNBN();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CMKMNMPAKDE.NBMOCKPCHGI();
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		HIFPIANIAJK item = (HIFPIANIAJK)(FJBGLHBOJJI.DMLAAAJAFLL = new HIFPIANIAJK(FJBGLHBOJJI.HEBBAPGFALO));
		OPDGBAONPKL.Add(item);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
		BOIOKDFOKGE.text = HOMJKCMHFCE.OEFJKLGKDEC(823058);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PJIDFHEOKGF();
		CMKMNMPAKDE.OOBMAFNFHCM();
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

	private void MMCAMNHHCKN()
	{
		Singleton<CDKEAIBCBLG>.Instance.CAKAKPCLEPK(!Singleton<CDKEAIBCBLG>.Instance.LOEKGMCGPPL, (int ONIFPOFFDEJ) =>
		{
			KMCGPMDOIJP();
		});
	}

	private void KPOGOABHMPI()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void EKIFFOHJCLB()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	[CompilerGenerated]
	private void AAKKPOFKNBI(GameObject PJIBLJBPEAO)
	{
		MMCAMNHHCKN();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BBAHFHJFANH()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD;
		CMKMNMPAKDE.NDHGHLJMJKB = repeatedField.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void GOBIPBODOKD()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryUnlockSupportChipDialog, 2);
	}

	[CompilerGenerated]
	private void LKBDBBBDEIP(int ONIFPOFFDEJ)
	{
		KMCGPMDOIJP();
	}

	[CompilerGenerated]
	private void AIELBDPBFMH(GameObject PJIBLJBPEAO)
	{
		ONDNFIIFLAJ();
	}

	[CompilerGenerated]
	private void GGLGHJBEOIG(GameObject PJIBLJBPEAO)
	{
		GOBIPBODOKD();
	}
}

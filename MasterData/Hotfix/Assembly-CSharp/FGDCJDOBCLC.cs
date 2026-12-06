using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FGDCJDOBCLC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LHGAOFDCKGK JDKJPIEKJHC;

	private EBHLHBOJJBF AOANNMGLGNF;

	private EBHLHBOJJBF KCLFJGFHDKM;

	private EBHLHBOJJBF PIMJBGNGAGH;

	private KNOJGNPJDFA HPBIDNIIBCB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text ACGLEOGCEBB;

	private Text EPCMBLPKIEN;

	private Text LDIMAGLOLCN;

	private Text JDKIEHGMKJN;

	private Text GMKMFJMJLDD;

	private Button GDAFPBPJKPG;

	private GFButton MFOACPGPPMN;

	private GFButton PALEGJCLHGL;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EGNCMLBAIMI;

	private SuperGridScrollerController AJDIGIIJICL;

	private RectTransform ABDALNLHEPI;

	private RectTransform JEDCPFPIGPG;

	private RectTransform EJGGFKJKHPB;

	private RectTransform KEKFBHDBEBD;

	private RectTransform MOCPLMPFDPH;

	private RectTransform BELDFIMLLEP;

	private RectTransform MDFIJJNGHLI;

	private RectTransform MCLHOMGAGEK;

	private Button MKKIEBOAPAL;

	private Animator KNLOEPNJDIK;

	private JHCFGJPMEPJ NAFLMFADCII => KCLFJGFHDKM.OHDGDCALNGB;

	private float ECKBJILMEIL => Singleton<LMAIIFAKIDH>.Instance.OAGELMLCAEP;

	private uint NHJJHNICMAI => Singleton<LMAIIFAKIDH>.Instance.GANBPFDDHCE;

	private bool BCDJGOMPJNM => Singleton<LMAIIFAKIDH>.Instance.IDGJGFOCDPD(KCLFJGFHDKM.JJDBINEHHEK);

	private bool KMBMBKONNBB
	{
		get
		{
			uint num = JDKJPIEKJHC.KONOAELJELG;
			return KCLFJGFHDKM.JJDBINEHHEK == num;
		}
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKKIEBOAPAL.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeCollectPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(PALEGJCLHGL.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafePutPanel);
		};
	}

	public FGDCJDOBCLC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void IHJGMLGLKBI()
	{
		uint num = Singleton<LMAIIFAKIDH>.Instance.DOFBDHPABJD;
		int length = LKPKEOCIFAI.IIMCPJBOLCI.GetDataById(num).OCIDOHDCKOC.Length;
		Transform transform = EGNCMLBAIMI.transform;
		uint num2 = Singleton<LMAIIFAKIDH>.Instance.MHHFMANHECB;
		for (int i = 0; i < length; i++)
		{
			int num3 = i + 2;
			Transform transform2 = null;
			transform2 = ((num3 >= transform.childCount) ? EGNCMLBAIMI.GHHMGPGKEBD() : transform.GetChild(num3));
			KNOJGNPJDFA kNOJGNPJDFA = new KNOJGNPJDFA(transform2);
			kNOJGNPJDFA.CBIKBHAMGII(i + 1, i + 1 <= num2, LGPDNKBIGDL);
			if (i + 1 == num2)
			{
				LGPDNKBIGDL((int)Singleton<LMAIIFAKIDH>.Instance.MHHFMANHECB, kNOJGNPJDFA);
			}
		}
	}

	private void IMGHLAAAHKD()
	{
		GAPBBEOBNKF.text = KCLFJGFHDKM.JJDBINEHHEK.ToString("D2");
		EJGGFKJKHPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		KEKFBHDBEBD.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (KCLFJGFHDKM.JJDBINEHHEK < JDKJPIEKJHC.KONOAELJELG)
		{
			KEKFBHDBEBD.KJKHOEOBEPE(JLDANEKNAAH: true);
			MOCPLMPFDPH.localScale = new Vector2(1f, 1f);
		}
		else if (KMBMBKONNBB)
		{
			EJGGFKJKHPB.KJKHOEOBEPE(BCDJGOMPJNM);
			KEKFBHDBEBD.KJKHOEOBEPE(!BCDJGOMPJNM);
			MOCPLMPFDPH.localScale = new Vector2(ECKBJILMEIL, 1f);
		}
		else
		{
			MOCPLMPFDPH.localScale = new Vector2(0f, 1f);
			if (BCDJGOMPJNM)
			{
				KEKFBHDBEBD.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (!BCDJGOMPJNM)
		{
			if (KMBMBKONNBB)
			{
				ACGLEOGCEBB.text = HOMJKCMHFCE.OEFJKLGKDEC(275072, JDKJPIEKJHC.GANBPFDDHCE, PIMJBGNGAGH.CFPDINLKEEA);
			}
			else if (KCLFJGFHDKM.JJDBINEHHEK > JDKJPIEKJHC.KONOAELJELG)
			{
				ACGLEOGCEBB.text = HOMJKCMHFCE.OEFJKLGKDEC(275072, 0, PIMJBGNGAGH.CFPDINLKEEA);
			}
			else
			{
				ACGLEOGCEBB.text = HOMJKCMHFCE.OEFJKLGKDEC(275072, PIMJBGNGAGH.CFPDINLKEEA, PIMJBGNGAGH.CFPDINLKEEA);
			}
		}
		bool flag = KCLFJGFHDKM.JJDBINEHHEK == 1;
		ABDALNLHEPI.KJKHOEOBEPE(flag);
		JEDCPFPIGPG.KJKHOEOBEPE(!flag);
		AJDIGIIJICL.NDHGHLJMJKB = NAFLMFADCII.OMLJOLDNBOE.Length;
		AJDIGIIJICL.OOBMAFNFHCM();
		NJBBLEBCDCN();
	}

	private void LGPDNKBIGDL(int JJDBINEHHEK, KNOJGNPJDFA FJNMNLBOBGP)
	{
		if (HPBIDNIIBCB != null)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
		}
		HPBIDNIIBCB?.GHFBIPNAGJM(HAGLNLAFGNA: true);
		HPBIDNIIBCB = FJNMNLBOBGP;
		HPBIDNIIBCB?.GHFBIPNAGJM(HAGLNLAFGNA: false);
		IMGHLAAAHKD();
	}

	private void OOJNCMNNPMG()
	{
		JDKJPIEKJHC = Singleton<LMAIIFAKIDH>.Instance.NLNCFHPKFIK;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HPBIDNIIBCB?.GHFBIPNAGJM(HAGLNLAFGNA: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		JDKIEHGMKJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute_1");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto");
		PALEGJCLHGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto_1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EGNCMLBAIMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLvList");
		AJDIGIIJICL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpRewardList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		JEDCPFPIGPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Right");
		EJGGFKJKHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Max");
		KEKFBHDBEBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bar");
		MOCPLMPFDPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BarX");
		BELDFIMLLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_List");
		MDFIJJNGHLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute1");
		MCLHOMGAGEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute2");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OOJNCMNNPMG();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		MJHJCPICCOD obj = BPNAMLNEDMJ.DMLAAAJAFLL as MJHJCPICCOD;
		uint num = NAFLMFADCII.OMLJOLDNBOE[JFDBEBMJNEE];
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		obj.AGBIEHDPONB(dataById, (int)NAFLMFADCII.DNKINNAGKKE[JFDBEBMJNEE], 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		obj.FJMNGEOGJKF((KMBMBKONNBB && BCDJGOMPJNM) || KCLFJGFHDKM.JJDBINEHHEK <= JDKJPIEKJHC.KONOAELJELG);
	}

	private void NJBBLEBCDCN()
	{
		uint num = AOANNMGLGNF?.PPBJEJDMBGE ?? 0;
		uint num2 = KCLFJGFHDKM.PPBJEJDMBGE - num;
		uint num3 = AOANNMGLGNF?.GLFDHAJJJHK ?? 0;
		uint num4 = KCLFJGFHDKM.GLFDHAJJJHK - num3;
		uint num5 = JDKJPIEKJHC.KONOAELJELG;
		bool jLDANEKNAAH = KCLFJGFHDKM.JJDBINEHHEK > num5 && !BCDJGOMPJNM;
		MDFIJJNGHLI.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (num2 != 0)
		{
			MDFIJJNGHLI.KJKHOEOBEPE(JLDANEKNAAH: true);
			EPCMBLPKIEN.text = HOMJKCMHFCE.OEFJKLGKDEC(275014, num2);
			LDIMAGLOLCN.KJKHOEOBEPE(jLDANEKNAAH);
			MFOACPGPPMN.KJKHOEOBEPE(KCLFJGFHDKM.JJDBINEHHEK <= num5);
		}
		MCLHOMGAGEK.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (num4 != 0)
		{
			MCLHOMGAGEK.KJKHOEOBEPE(JLDANEKNAAH: true);
			JDKIEHGMKJN.text = HOMJKCMHFCE.OEFJKLGKDEC(275015, num4);
			GMKMFJMJLDD.KJKHOEOBEPE(jLDANEKNAAH);
			PALEGJCLHGL.KJKHOEOBEPE(KCLFJGFHDKM.JJDBINEHHEK <= num5);
		}
		BELDFIMLLEP.KJKHOEOBEPE(num2 != 0 || num4 != 0);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OOJNCMNNPMG();
		PCPANOLKFGF();
		GKBFEECGCKB();
		IHJGMLGLKBI();
	}

	private void GKBFEECGCKB()
	{
		AJDIGIIJICL.FNDPOPNPFMI = KFPHNKPNIPP;
		AJDIGIIJICL.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OOJNCMNNPMG();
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
}

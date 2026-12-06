using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGIJNGNDNDE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool BMIFJAEAKFC = true;

	private bool OOININNBDPG;

	private PKLBCKGIENB PIHNHAGCCOM;

	private MapField<uint, uint> JGKACNCEHDM;

	private List<uint> HLCCCMOEONF;

	private List<NJEDNGHNLKB> POJDBOEAEIH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController IDGJDFDGBJI;

	private SuperGridScrollerController JNDCAOGLCOC;

	private Button EKMFAELFJAC;

	private Animator KNLOEPNJDIK;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private RectTransform PDAEJKIHDAB;

	private RectTransform KCLIFOKAAHF;

	private RectTransform NGEEAMKIPNI;

	public KGIJNGNDNDE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		PIHNHAGCCOM = BLBAOLKJKLI.CEGOMBCLFEM as PKLBCKGIENB;
	}

	private unsafe void DNGDDLOCFDM(LoopGridViewItem BPNAMLNEDMJ)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(bool*)(nint)/*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000f: Stack underflow*/% /*Error near IL_000f: Stack underflow*/;
		/*Error near IL_000f: Not a type handle*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IDGJDFDGBJI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpListResource");
		JNDCAOGLCOC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpListRepo");
		EKMFAELFJAC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnExplore");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PDAEJKIHDAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLoading");
		KCLIFOKAAHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmptyRes");
		NGEEAMKIPNI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmptyRepo");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PIHNHAGCCOM.JJKNCOLEFOO?.Invoke();
	}

	private void DAGAGENLKPL()
	{
		if (!EPLPNEFMMOP())
		{
			OBBAHOMKLNP();
			return;
		}
		KNLOEPNJDIK.SetBool("FadeIn01", value: true);
		JGKACNCEHDM = PIHNHAGCCOM.DMLAAAJAFLL.OBFOOLEJCAG;
		HLCCCMOEONF = new List<uint>();
		foreach (KeyValuePair<uint, uint> item in JGKACNCEHDM)
		{
			HLCCCMOEONF.Add(item.Key);
		}
		POJDBOEAEIH = new List<NJEDNGHNLKB>();
		foreach (JIBNNNKHFIB item2 in Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD)
		{
			if (item2.BBIPLPPPFFN != null && item2.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				POJDBOEAEIH.Add(item2.BBIPLPPPFFN);
			}
		}
		IDGJDFDGBJI.FNDPOPNPFMI = DNGDDLOCFDM;
		JNDCAOGLCOC.FNDPOPNPFMI = DPPCGFMPAGC;
		IDGJDFDGBJI.PLPAJEHLGFB = EHDFOCILKGL;
		JNDCAOGLCOC.PLPAJEHLGFB = NOBLEBGBFAA;
		IDGJDFDGBJI.NDHGHLJMJKB = JGKACNCEHDM.Count;
		JNDCAOGLCOC.NDHGHLJMJKB = POJDBOEAEIH.Count;
		IDGJDFDGBJI.FFBODONHIOJ();
		JNDCAOGLCOC.FFBODONHIOJ();
		KCLIFOKAAHF.KJKHOEOBEPE(JGKACNCEHDM.Count <= 0);
		NGEEAMKIPNI.KJKHOEOBEPE(POJDBOEAEIH.Count <= 0);
	}

	[CompilerGenerated]
	private void OEOILPCELMA(GameObject PJIBLJBPEAO)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!BMIFJAEAKFC && !OOININNBDPG)
			{
				OOININNBDPG = true;
				DAGAGENLKPL();
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKMFAELFJAC).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
	}

	private void NOBLEBGBFAA(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		(MHKAFCPGLBK.DMLAAAJAFLL as CBCGPNPIKAL).PKBKGFGNFBL(POJDBOEAEIH.get_Item(AJHOHMNKFJH));
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private unsafe void DPPCGFMPAGC(LoopGridViewItem BPNAMLNEDMJ)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(bool*)(nint)/*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000f: Stack underflow*/% /*Error near IL_000f: Stack underflow*/;
		/*Error near IL_000f: Not a type handle*/;
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject PJIBLJBPEAO)
	{
		if (!BMIFJAEAKFC && !OOININNBDPG)
		{
			OOININNBDPG = true;
			DAGAGENLKPL();
		}
	}

	private bool EPLPNEFMMOP()
	{
		if (PIHNHAGCCOM.DMLAAAJAFLL.OBFOOLEJCAG.Count > 0)
		{
			return true;
		}
		foreach (JIBNNNKHFIB item in Singleton<MHJIIPMGNOD>.Instance.HPEGFJANGJD)
		{
			if (item.BBIPLPPPFFN != null && item.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				return true;
			}
		}
		return false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3.5f, (object BPHHALPPCME) =>
		{
			BMIFJAEAKFC = false;
		});
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF.LOFOELMBDBM);
		if (Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML != 0)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF.ACFFDNHHDGH);
			DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<MHJIIPMGNOD>.Instance.NEEMGEAACGF.GINCOJIAGKC);
			string text = dateTime.ToString("yyyy.MM.dd/HH:mm");
			string text2 = dateTime2.ToString("yyyy.MM.dd/HH:mm");
			AEAEMNGPIFA.text = text + " - " + text2;
		}
		Singleton<MHJIIPMGNOD>.Instance.IECJAGFCBJG(PDAEJKIHDAB);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void OMFAMKBBKHB(object BPHHALPPCME)
	{
		BMIFJAEAKFC = false;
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

	private void EHDFOCILKGL(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		(MHKAFCPGLBK.DMLAAAJAFLL as CBCGPNPIKAL).PKBKGFGNFBL(HLCCCMOEONF.get_Item(AJHOHMNKFJH), JGKACNCEHDM[HLCCCMOEONF.get_Item(AJHOHMNKFJH)]);
	}
}

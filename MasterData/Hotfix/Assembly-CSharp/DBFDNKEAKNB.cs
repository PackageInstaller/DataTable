using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBFDNKEAKNB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static Dictionary<uint, NJKCICCKLPP> HAABMENHLHM = new Dictionary<uint, NJKCICCKLPP>
	{
		{
			6u,
			NJKCICCKLPP.CostUp
		},
		{
			7u,
			NJKCICCKLPP.AttrchipSlotUnlock
		},
		{
			8u,
			NJKCICCKLPP.BuffchipSlotUnlock
		}
	};

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Component CPDBFIGELCB;

	private Button GDAFPBPJKPG;

	private Text GAPBBEOBNKF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private ScrollRect ODDKEKFADEO;

	private Text ACGNCFKMIPG;

	private Button MDOKDHOMPNJ;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
		PPLLHILLAJP();
	}

	public DBFDNKEAKNB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CPDBFIGELCB = EBPOFLJGDIC.GMBACJEEACH<Component>("mBind_Other");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CMKMNMPAKDE.NBMOCKPCHGI();
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PPLLHILLAJP()
	{
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(820019) + Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		ACGNCFKMIPG.text = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK.ToString();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject o) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject o) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		CMKMNMPAKDE.NDHGHLJMJKB = 9;
		CMKMNMPAKDE.OOBMAFNFHCM();
		ODDKEKFADEO.verticalNormalizedPosition = 1f;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void LONFKADMIAH(int LMOJOLOLOCJ, LoopGridViewItem MHKAFCPGLBK)
	{
		COKMPIIJHCA cOKMPIIJHCA = (COKMPIIJHCA)MHKAFCPGLBK.DMLAAAJAFLL;
		NJKCICCKLPP value;
		if (LMOJOLOLOCJ >= 0 && LMOJOLOLOCJ < 6)
		{
			string format = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.NJCHBGDFBIA.GetDataById(1L).CKDEHPPKOEB);
			LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(LMOJOLOLOCJ + 1);
			uint nDOBIAFECEO = CHBCOICEBKF.IDKCKGPMFJI(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK, (uint)(LMOJOLOLOCJ + 1));
			cOKMPIIJHCA.PKBKGFGNFBL(string.Format(format, dataById.LOFOELMBDBM.EFBNCCHMFCE), (int)nDOBIAFECEO, -1, APCFNMEIDEM.OPEIOOGNNDD(dataById.HJANMMINPGN));
		}
		else if (HAABMENHLHM.TryGetValue((uint)LMOJOLOLOCJ, out value))
		{
			CGEKOJDHNDB dataById2 = LKPKEOCIFAI.NJCHBGDFBIA.GetDataById((long)value);
			uint nDOBIAFECEO2 = 0u;
			string eFAOABPGIJN = string.Empty;
			switch (value)
			{
			case NJKCICCKLPP.CostUp:
				eFAOABPGIJN = JPKBLHJDOAI.MEKONCAOKFG(dataById2.CKDEHPPKOEB);
				nDOBIAFECEO2 = CHBCOICEBKF.LFKFHLPDIHK(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
				break;
			case NJKCICCKLPP.AttrchipSlotUnlock:
				eFAOABPGIJN = JPKBLHJDOAI.MEKONCAOKFG(dataById2.CKDEHPPKOEB);
				nDOBIAFECEO2 = CHBCOICEBKF.JBCNKNKJOKK(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
				break;
			case NJKCICCKLPP.BuffchipSlotUnlock:
				eFAOABPGIJN = JPKBLHJDOAI.MEKONCAOKFG(dataById2.CKDEHPPKOEB);
				nDOBIAFECEO2 = CHBCOICEBKF.LMJAEIHNLPL(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
				break;
			}
			cOKMPIIJHCA.PKBKGFGNFBL(eFAOABPGIJN, (int)nDOBIAFECEO2, -1, null);
		}
	}
}

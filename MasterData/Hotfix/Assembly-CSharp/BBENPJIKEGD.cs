using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBENPJIKEGD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AODEPEFIOFE
	{
		public List<GDFEHAAFFIP> EEKPJNEHJMF;

		public uint KGJJGCJAIEM;

		public AODEPEFIOFE(List<GDFEHAAFFIP> JPFCMHEDDEJ, uint EKPOIBLAHKO)
		{
			EEKPJNEHJMF = JPFCMHEDDEJ;
			KGJJGCJAIEM = EKPOIBLAHKO;
		}
	}

	private AODEPEFIOFE JKDLNFGCMHA;

	private int MMABMKNFHBL;

	private ABIDHCBEJGJ BCNPNOHMNID;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KIPENOHGOCE;

	private SuperGridScrollerController CMKMNMPAKDE;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void LBCCEJJHPBL()
	{
		BCNPNOHMNID.IOAHPGBIFOF();
		BCNPNOHMNID.MFBLIECDPCG(JKDLNFGCMHA.EEKPJNEHJMF.get_Item(MMABMKNFHBL), MJNHLHOIFMD);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CKNPKLPOFNM(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		OKHBGLGLGBG obj = BPNAMLNEDMJ.DMLAAAJAFLL as OKHBGLGLGBG;
		obj.PKBKGFGNFBL(JKDLNFGCMHA.EEKPJNEHJMF.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, PKEPIGKMPJP);
		obj.NKKEJDKGIKJ(JFDBEBMJNEE == MMABMKNFHBL);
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

	public BBENPJIKEGD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		JKDLNFGCMHA = BLBAOLKJKLI.CEGOMBCLFEM as AODEPEFIOFE;
	}

	private void NNHIIEKMBGE(GameObject ILBHDFODPJI)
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
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KIPENOHGOCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpInfo");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private void MNHECCFPKCP(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		for (int i = 0; i < JKDLNFGCMHA.EEKPJNEHJMF.Count; i++)
		{
			if (JKDLNFGCMHA.EEKPJNEHJMF.get_Item(i).BJHIGAPDGBP == JKDLNFGCMHA.KGJJGCJAIEM)
			{
				MMABMKNFHBL = i;
				break;
			}
		}
		CMKMNMPAKDE.FNDPOPNPFMI = MNHECCFPKCP;
		CMKMNMPAKDE.PLPAJEHLGFB = CKNPKLPOFNM;
		BCNPNOHMNID = new ABIDHCBEJGJ(KIPENOHGOCE.JBJILGPFMHJ(), null);
		BCNPNOHMNID.LDBCHEACDAC(MLLNNPOCEDM.transform);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CMKMNMPAKDE.FHFAPLPACHG(JKDLNFGCMHA.EEKPJNEHJMF.Count);
		CMKMNMPAKDE.OOBMAFNFHCM();
		LBCCEJJHPBL();
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
	}

	private void PKEPIGKMPJP(OKHBGLGLGBG OIAPNLFMIFI)
	{
		Singleton<FOPPEEBGHKL>.Instance.JFHCOEFDHOO(JKDLNFGCMHA.EEKPJNEHJMF.get_Item(MMABMKNFHBL).BJHIGAPDGBP);
		LoopGridViewItem loopGridViewItem = CMKMNMPAKDE.LKJODPPBHEN(MMABMKNFHBL);
		if (loopGridViewItem != null)
		{
			(loopGridViewItem.DMLAAAJAFLL as OKHBGLGLGBG).NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		MMABMKNFHBL = OIAPNLFMIFI.JGHOMMNALCB;
		OIAPNLFMIFI.NKKEJDKGIKJ(GFDABLKFBKG: true);
		LBCCEJJHPBL();
	}
}

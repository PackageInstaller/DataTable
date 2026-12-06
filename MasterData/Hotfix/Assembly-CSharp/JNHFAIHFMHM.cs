using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JNHFAIHFMHM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperChatScrollerController CMKMNMPAKDE;

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildPalyerInfoUpdatesDialog);
	}

	public JNHFAIHFMHM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		CNCMJJGDIDN();
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat IDEKEJKJHCI)
	{
		(IDEKEJKJHCI.DMLAAAJAFLL as DEMBDJOLCCG).PKBKGFGNFBL(Singleton<BGOLELMCJCK>.Instance.LGGMDECONAD.get_Item(JFDBEBMJNEE));
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private void GMEFNBIMCGK(LoopListViewItem2ForChat IDEKEJKJHCI)
	{
		DEMBDJOLCCG iMBDBDFDNLH = new DEMBDJOLCCG(IDEKEJKJHCI.transform);
		IDEKEJKJHCI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void KJDGGGOAEMM(object BPNAMLNEDMJ)
	{
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void CNCMJJGDIDN()
	{
		CMKMNMPAKDE.NDHGHLJMJKB = Singleton<BGOLELMCJCK>.Instance.LGGMDECONAD.Count;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object BPNAMLNEDMJ) =>
		{
			CMKMNMPAKDE.OOBMAFNFHCM();
		});
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
		CMKMNMPAKDE.FNDPOPNPFMI = GMEFNBIMCGK;
		CMKMNMPAKDE.PLPAJEHLGFB = LONFKADMIAH;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLGJOPMJKNO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<EIJDILBKAGF> PLJJHCMIPKD = new List<EIJDILBKAGF>
	{
		EIJDILBKAGF.InvestigationTypeCollect,
		EIJDILBKAGF.InvestigationTypeExploration,
		EIJDILBKAGF.InvestigationTypeMapping
	};

	private ELFHGMIKNKC IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperChatScrollerController CMKMNMPAKDE;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
	}

	private void GKLOCCJHCMN(LoopListViewItem2ForChat BPNAMLNEDMJ)
	{
		DPFEDANJFEN iMBDBDFDNLH = new DPFEDANJFEN(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			CMKMNMPAKDE.NDHGHLJMJKB = PLJJHCMIPKD.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
			IGGJIGCDGHA = null;
		});
	}

	[CompilerGenerated]
	private void KPMNGMMPAGO(object BPHHALPPCME)
	{
		CMKMNMPAKDE.NDHGHLJMJKB = PLJJHCMIPKD.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		IGGJIGCDGHA = null;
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
		CMKMNMPAKDE.FNDPOPNPFMI = GKLOCCJHCMN;
		CMKMNMPAKDE.PLPAJEHLGFB = LONFKADMIAH;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public FLGJOPMJKNO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat CBLOLONENIB)
	{
		(CBLOLONENIB.DMLAAAJAFLL as DPFEDANJFEN).PKBKGFGNFBL(PLJJHCMIPKD.get_Item(JFDBEBMJNEE));
	}
}

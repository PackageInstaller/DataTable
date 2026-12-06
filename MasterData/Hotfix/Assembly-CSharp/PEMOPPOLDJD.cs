using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEMOPPOLDJD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OPLCHPKADNI
	{
		public uint IFAGJBMDIEC;

		public OPLCHPKADNI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private uint KAGIJDFEJLF;

	private RepeatedField<NBCLEJGIAPP> MODBLPNBFGM = new RepeatedField<NBCLEJGIAPP>();

	private List<NICOPDCKAGF> MOLLBAIAKEA = new List<NICOPDCKAGF>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private SuperChatScrollerController CMKMNMPAKDE;

	private RectTransform NFKIDPLLFGA;

	private Animator KNLOEPNJDIK;

	private RectTransform FIAHGGGAMGO;

	private void HOEONJGOGON()
	{
		MODBLPNBFGM.Clear();
		foreach (NBCLEJGIAPP item in Singleton<DJPFBGFCPHG>.Instance.MJFDPNPHDCJ)
		{
			if (item.CFAGEAGKLIM.IFAGJBMDIEC == KAGIJDFEJLF)
			{
				MODBLPNBFGM.Add(item);
			}
		}
		int count = MODBLPNBFGM.Count;
		bool flag = count == 0;
		NFKIDPLLFGA.KJKHOEOBEPE(flag);
		FIAHGGGAMGO.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			CMKMNMPAKDE.NDHGHLJMJKB = count;
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ENCCEMFBGEI();
	}

	private void AOABOPCINGH(LoopListViewItem2ForChat FJBGLHBOJJI)
	{
		NICOPDCKAGF item = (NICOPDCKAGF)(FJBGLHBOJJI.DMLAAAJAFLL = new NICOPDCKAGF(FJBGLHBOJJI.HEBBAPGFALO));
		MOLLBAIAKEA.Add(item);
	}

	private void EJOKADHKEKG(int JFDBEBMJNEE, LoopListViewItem2ForChat FJBGLHBOJJI)
	{
		if (JFDBEBMJNEE < MODBLPNBFGM.Count && FJBGLHBOJJI.DMLAAAJAFLL is NICOPDCKAGF nICOPDCKAGF)
		{
			nICOPDCKAGF.PKBKGFGNFBL(MODBLPNBFGM[JFDBEBMJNEE]);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FIAHGGGAMGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpListGuild");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
	}

	private void ENCCEMFBGEI()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = AOABOPCINGH;
		CMKMNMPAKDE.PLPAJEHLGFB = EJOKADHKEKG;
		HOEONJGOGON();
	}

	public PEMOPPOLDJD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		KAGIJDFEJLF = (BLBAOLKJKLI.CEGOMBCLFEM as OPLCHPKADNI)?.IFAGJBMDIEC ?? 0;
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(GameObject BPHHALPPCME)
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

	protected override void FALCDMCOLAO()
	{
		foreach (NICOPDCKAGF item in MOLLBAIAKEA)
		{
			item.GCOIBHGFMOC();
		}
		MOLLBAIAKEA.Clear();
		base.FALCDMCOLAO();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FMLMAJHMLHJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OCNBIONDGBD
	{
		public uint BFINOCJCHDM;

		public IBDIIODGAHP CDINNLJGAOJ;

		public Action JFDLCLPGJPJ;

		public OCNBIONDGBD()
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

	private OCNBIONDGBD IIKJBBAODON;

	private List<BHNEMACLPID> DFFHAMAHFDP = new List<BHNEMACLPID>();

	private BHNEMACLPID OFABLGPAKEE;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text EGGFMCMCMOK;

	private ScrollListChild PLBHBMKCKME;

	private Text IDELPIJMEEI;

	private void OKPMLHLMKFO(BHNEMACLPID OIAPNLFMIFI)
	{
		OFABLGPAKEE?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		OFABLGPAKEE = OIAPNLFMIFI;
		OFABLGPAKEE?.NKKEJDKGIKJ(GFDABLKFBKG: true);
		GBFLOIMHPDL();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		BLNADMDHGNK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BLNADMDHGNK()
	{
		List<uint> list = IIKJBBAODON.CDINNLJGAOJ.PDEEOEDOEGA.Keys.ToList();
		list.Sort();
		foreach (BHNEMACLPID item in DFFHAMAHFDP)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			BHNEMACLPID bHNEMACLPID;
			if (i < DFFHAMAHFDP.Count)
			{
				bHNEMACLPID = DFFHAMAHFDP.get_Item(i);
			}
			else
			{
				bHNEMACLPID = new BHNEMACLPID(PLBHBMKCKME.GHHMGPGKEBD());
				DFFHAMAHFDP.Add(bHNEMACLPID);
			}
			bHNEMACLPID.PKBKGFGNFBL(list.get_Item(i), IIKJBBAODON.CDINNLJGAOJ.PDEEOEDOEGA[list.get_Item(i)], OKPMLHLMKFO);
			bHNEMACLPID.AGHHMENBCAK(IDJOLHPECMD: true);
			if (list.get_Item(i) == IIKJBBAODON.BFINOCJCHDM)
			{
				OKPMLHLMKFO(bHNEMACLPID);
			}
		}
		if (IIKJBBAODON.BFINOCJCHDM == 0)
		{
			OKPMLHLMKFO(DFFHAMAHFDP.get_Item(0));
		}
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

	public FMLMAJHMLHJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IIKJBBAODON = BLBAOLKJKLI.CEGOMBCLFEM as OCNBIONDGBD;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		PLBHBMKCKME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPropsList");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
	}

	private void HJOMJBKODMC()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(ELNDJNFKFON);
		MDOKDHOMPNJ.HNHNMLLJGOI(ELNDJNFKFON);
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IIKJBBAODON.JFDLCLPGJPJ?.Invoke();
	}

	private void GBFLOIMHPDL()
	{
		NPJFJLILBKG dataById = LKPKEOCIFAI.NJPEBEKAJMJ.GetDataById(OFABLGPAKEE.PFPGHFGGDHO);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.LJLKKMFHMAO(dataById.IDCPLKBJNPM);
			DCLHIBHKHKB.text = dataById.HCLKEEBNBEB.EFBNCCHMFCE;
			EGGFMCMCMOK.text = dataById.COHKAAKBGKI.EFBNCCHMFCE;
			IDELPIJMEEI.text = dataById.NGEEGEAGHFD.EFBNCCHMFCE;
		}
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
}

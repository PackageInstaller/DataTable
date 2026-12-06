using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILNNNFPNALP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FCNMJKKKEGJ
	{
		public uint CABMHIFLLGP;

		public Action JJKNCOLEFOO;

		public FCNMJKKKEGJ()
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

	private uint CABMHIFLLGP;

	private Action JJKNCOLEFOO;

	private uint OCFEEOEPOME;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text DCLHIBHKHKB;

	private Text BOAPBPOJHII;

	private RectTransform NKKNMAMMOCE;

	private RectTransform DGJPEKPHOCD;

	private Text OABIOBLBIKB;

	private Text HICPBFOKPEK;

	private Image JLAOPHIJGLJ;

	private RectTransform OKDDFIBONLK;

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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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
		JJKNCOLEFOO?.Invoke();
		base.FALCDMCOLAO();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - OCFEEOEPOME >= 3)
		{
			GDAFPBPJKPG.interactable = true;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BOAPBPOJHII = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weapon");
		NKKNMAMMOCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpActiveType");
		DGJPEKPHOCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPassiveType");
		OABIOBLBIKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ActiveType");
		HICPBFOKPEK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PassiveType");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		GDAFPBPJKPG.interactable = false;
		OCFEEOEPOME = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.DJALINLLLHN.EFBNCCHMFCE;
			BOAPBPOJHII.text = dataById.ONDDLKOHAGJ.EFBNCCHMFCE;
			OKDDFIBONLK.KJKHOEOBEPE(JLDANEKNAAH: true);
			NKKNMAMMOCE.KJKHOEOBEPE(dataById.MHKODMDMAPH == 1);
			DGJPEKPHOCD.KJKHOEOBEPE(dataById.MHKODMDMAPH != 1);
			GBKBIPFDMCD dataById2 = LKPKEOCIFAI.FJCLMBEBJCD.GetDataById(dataById.MHKODMDMAPH);
			if (dataById2 != null)
			{
				OABIOBLBIKB.text = dataById2.OMIBMHHMEMM.EFBNCCHMFCE;
				HICPBFOKPEK.text = dataById2.OMIBMHHMEMM.EFBNCCHMFCE;
			}
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Avatar/Support_Whole_GuildWar_" + dataById.CLPIBAHMDDP);
		}
	}

	public ILNNNFPNALP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is FCNMJKKKEGJ fCNMJKKKEGJ)
		{
			CABMHIFLLGP = fCNMJKKKEGJ.CABMHIFLLGP;
			JJKNCOLEFOO = fCNMJKKKEGJ.JJKNCOLEFOO;
		}
	}
}

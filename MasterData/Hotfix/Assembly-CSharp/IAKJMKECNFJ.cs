using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IAKJMKECNFJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MGCADDCCEEP
	{
		public uint CBLHHMLLKCE;

		public DIBHIKMOANN BIDCOAPNEHE;

		public bool MFFBKACMPJA;

		public Action<bool> FLENMJFHPKK;

		public MGCADDCCEEP()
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

	private MGCADDCCEEP PMPAIBDPJIO;

	private static readonly int FIKGBBEJGEI = Animator.StringToHash("State");

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		PMPAIBDPJIO?.FLENMJFHPKK?.Invoke(obj: true);
	}

	private void HILIPOJKLKE()
	{
		PMPAIBDPJIO = (MGCADDCCEEP)MMCIMBBDCPD.CEGOMBCLFEM;
		GCLAMIDCKEG.DMDCAAIMKDO(APCFNMEIDEM.FMDKIMCMDMB(string.Format(MMINMKOMMIA.LLNEIHGAKDG, PMPAIBDPJIO.BIDCOAPNEHE.OCLJNEHJJDN)));
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(55) + PMPAIBDPJIO.CBLHHMLLKCE;
		DCLHIBHKHKB.text = PMPAIBDPJIO.BIDCOAPNEHE.MOLMKCBPIAH;
		string text = "";
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(PMPAIBDPJIO.BIDCOAPNEHE.PNOFHCOEBPP.First());
		if (dataById != null)
		{
			text = dataById.JNKJGPLPKNN.EFBNCCHMFCE;
		}
		JLANDIPLNBF.text = text;
		GDAFPBPJKPG.ABKMCKCGHPF(() =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object BPHHALPPCME) =>
		{
			KNLOEPNJDIK.SetBool(FIKGBBEJGEI, PMPAIBDPJIO.MFFBKACMPJA);
		});
	}

	public IAKJMKECNFJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	[CompilerGenerated]
	private void CHHEOKDDOPA()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HILIPOJKLKE();
	}

	[CompilerGenerated]
	private void ECKEFBMJNFC(object BPHHALPPCME)
	{
		KNLOEPNJDIK.SetBool(FIKGBBEJGEI, PMPAIBDPJIO.MFFBKACMPJA);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}
}

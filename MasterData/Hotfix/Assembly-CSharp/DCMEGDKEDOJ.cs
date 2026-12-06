using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCMEGDKEDOJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HFFBJOKBOGA
	{
		public CKIOEKAGNNF CKIOEKAGNNF;

		public HFFBJOKBOGA()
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

	private HFFBJOKBOGA PMPAIBDPJIO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JLANDIPLNBF;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private RectTransform KICLGNJCMOB;

	private Text LCBGIMMHNLP;

	private Image GCLAMIDCKEG;

	public DCMEGDKEDOJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KICLGNJCMOB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSide");
		LCBGIMMHNLP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InfoSide");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		try
		{
			PMPAIBDPJIO = (HFFBJOKBOGA)MMCIMBBDCPD.CEGOMBCLFEM;
			CABFAEFNFJI();
			GDAFPBPJKPG.ABKMCKCGHPF(OBBAHOMKLNP);
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(PMPAIBDPJIO.CKIOEKAGNNF.DHEJJEENMJE));
			BDPBNDNFJPO bDPBNDNFJPO = Singleton<ELCLECKEIGP>.Instance.EAHHNGOFJMB(PMPAIBDPJIO.CKIOEKAGNNF.DHEJJEENMJE);
			DCLHIBHKHKB.text = bDPBNDNFJPO.MOLMKCBPIAH;
			JLANDIPLNBF.text = BDPBNDNFJPO.PNFPMEIBKDM(PMPAIBDPJIO.CKIOEKAGNNF.DHEJJEENMJE, PMPAIBDPJIO.CKIOEKAGNNF.CBLHHMLLKCE);
			KICLGNJCMOB.KJKHOEOBEPE(PMPAIBDPJIO.CKIOEKAGNNF.AFGFCCFFEFI != 0);
			if (PMPAIBDPJIO.CKIOEKAGNNF.AFGFCCFFEFI != 0)
			{
				LCBGIMMHNLP.text = LKPKEOCIFAI.PHPCAAFLICK.GetDataById(PMPAIBDPJIO.CKIOEKAGNNF.AFGFCCFFEFI).LFGKLDPELDJ.EFBNCCHMFCE;
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}
}

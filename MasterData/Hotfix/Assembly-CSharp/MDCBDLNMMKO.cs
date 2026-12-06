using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MDCBDLNMMKO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GDAFODPOOAE
	{
		public Action<bool> LBKOENGMING;

		public GDAFODPOOAE(Action<bool> IHFBLFLEBDI)
		{
			LBKOENGMING = IHFBLFLEBDI;
		}
	}

	private Action<bool> LBKOENGMING;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFFFGGEJNNG;

	private GFButton FJFNDNNBHFO;

	private Button MDOKDHOMPNJ;

	private Image LBHEJMDLBEI;

	private Image PHJKNCJFIFM;

	private Text DCLHIBHKHKB;

	private Text PKFKHBDEMNG;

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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < ((long[])/*Error near IL_0004: Stack underflow*/)[3])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error near IL_0007: Unknown opcode: 0xF9*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FMIABKDIIEJ(bool FBHMEMOCLCH)
	{
		OBBAHOMKLNP();
		LBKOENGMING?.Invoke(FBHMEMOCLCH);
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

	private void EJFKAHCMGHE(GameObject PJIBLJBPEAO)
	{
		FMIABKDIIEJ(FBHMEMOCLCH: false);
	}

	private void MEDLPEBFGLP(GameObject PJIBLJBPEAO)
	{
		FMIABKDIIEJ(FBHMEMOCLCH: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FFFFGGEJNNG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSupport");
		FJFNDNNBHFO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSupport_1");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		PHJKNCJFIFM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr_1");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
	}

	public MDCBDLNMMKO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is GDAFODPOOAE gDAFODPOOAE)
		{
			LBKOENGMING = gDAFODPOOAE.LBKOENGMING;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(FFFFGGEJNNG).onClick = MEDLPEBFGLP;
		ButtonEventTriggerListener.GMBACJEEACH(FJFNDNNBHFO).onClick = EJFKAHCMGHE;
		IPGHLHANMKG iPGHLHANMKG = Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK().OLAPMDEDFHL;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(iPGHLHANMKG.KENHNJAEDFL);
		if (dataById != null)
		{
			LBHEJMDLBEI.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP + "UP");
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(iPGHLHANMKG.MMKJDGLHHMH);
		if (dataById2 != null)
		{
			PHJKNCJFIFM.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP + "UP");
		}
		PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(iPGHLHANMKG.PEFIKOHHFCA);
		if (dataById3 != null)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById3.LOFOELMBDBM);
		}
		PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(iPGHLHANMKG.LHHDFCELKMB);
		if (dataById4 != null)
		{
			PKFKHBDEMNG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById4.LOFOELMBDBM);
		}
	}
}

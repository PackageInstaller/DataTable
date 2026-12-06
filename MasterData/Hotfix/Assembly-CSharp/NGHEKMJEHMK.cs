using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NGHEKMJEHMK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GONHCELBDDE
	{
		public Action<bool> DBNKHCMNHAM;

		public GONHCELBDDE(Action<bool> ACIAEMABGCB)
		{
			DBNKHCMNHAM = ACIAEMABGCB;
		}
	}

	private Action<bool> DBNKHCMNHAM;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFFFGGEJNNG;

	private GFButton FJFNDNNBHFO;

	private Button MDOKDHOMPNJ;

	private Image LBHEJMDLBEI;

	private Image PHJKNCJFIFM;

	private Text DCLHIBHKHKB;

	private Text PKFKHBDEMNG;

	private unsafe DFMLKOMDEMF FKIHIKCOBCO
	{
		get
		{
			if (*(byte*)3 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Invalid branch target*/;
		}
	}

	private void MEDLPEBFGLP(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		DBNKHCMNHAM?.Invoke(obj: true);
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

	public NGHEKMJEHMK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is GONHCELBDDE gONHCELBDDE)
		{
			DBNKHCMNHAM = gONHCELBDDE.DBNKHCMNHAM;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EJFKAHCMGHE(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		DBNKHCMNHAM?.Invoke(obj: false);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(FFFFGGEJNNG).onClick = MEDLPEBFGLP;
		ButtonEventTriggerListener.GMBACJEEACH(FJFNDNNBHFO).onClick = EJFKAHCMGHE;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FKIHIKCOBCO.BFEPKIKLONG.NFNNCOGKONI);
		if (dataById != null)
		{
			LBHEJMDLBEI.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP + "UP");
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FKIHIKCOBCO.ABKNCGMEBHI.NFNNCOGKONI);
		if (dataById2 != null)
		{
			PHJKNCJFIFM.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP + "UP");
		}
		PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(FKIHIKCOBCO.GLMHFKJLMDP);
		if (dataById3 != null)
		{
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById3.LOFOELMBDBM);
		}
		PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(FKIHIKCOBCO.FMDBNFEIMJH);
		if (dataById4 != null)
		{
			PKFKHBDEMNG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById4.LOFOELMBDBM);
		}
	}

	private unsafe void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_0008: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < ((long[])/*Error near IL_0004: Stack underflow*/)[3])
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_000a: Stack underflow*/ != (nint)(*(IntPtr*)3))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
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
}

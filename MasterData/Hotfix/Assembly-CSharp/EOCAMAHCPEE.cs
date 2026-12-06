using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EOCAMAHCPEE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MapField<uint, AJOLHIHCOCD> GKLNMAIMPGE = new MapField<uint, AJOLHIHCOCD>();

	private Dictionary<uint, PLKGKMHLOJA> HLMOPIMOOMG = new Dictionary<uint, PLKGKMHLOJA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private RectTransform INDJIGPILHB;

	private ScrollListChild BEPLGKNGJAL;

	private Text KBOMLNAKKAE;

	private void GAHAGBHDPOD()
	{
		List<EKPINDPCIKI> list = LKPKEOCIFAI.KFHDFCEKFEA.GetList();
		for (uint num = 1u; num <= list.Count; num++)
		{
			EKPINDPCIKI dataById = LKPKEOCIFAI.KFHDFCEKFEA.GetDataById(num);
			if (GKLNMAIMPGE.ContainsKey(num))
			{
				AJOLHIHCOCD dODLGENGAAL = GKLNMAIMPGE[num];
				PLKGKMHLOJA pLKGKMHLOJA = new PLKGKMHLOJA(BEPLGKNGJAL.GHHMGPGKEBD());
				pLKGKMHLOJA.PKBKGFGNFBL(dataById, dODLGENGAAL);
				HLMOPIMOOMG.set_Item(num, pLKGKMHLOJA);
			}
		}
	}

	public EOCAMAHCPEE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			GKLNMAIMPGE = MMCIMBBDCPD.CEGOMBCLFEM as MapField<uint, AJOLHIHCOCD>;
		}
		else
		{
			LoggerHelper.Error("UISimCombatTutorialRewardDialog UIParam.UserData is null");
		}
		KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(112022);
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		DFKHKPJCBEP.onClick.AddListener(PMFPKGHKKNI);
		GAHAGBHDPOD();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		BEPLGKNGJAL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_Reward");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
		DFKHKPJCBEP.onClick.RemoveListener(PMFPKGHKKNI);
		foreach (KeyValuePair<uint, PLKGKMHLOJA> item in HLMOPIMOOMG)
		{
			item.Value.MHEEICBDOEE();
		}
		HLMOPIMOOMG.Clear();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}
}

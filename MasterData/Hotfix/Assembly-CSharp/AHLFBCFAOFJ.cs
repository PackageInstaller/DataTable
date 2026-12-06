using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHLFBCFAOFJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LEDOJKHKKKD IEHJGDFOIFB;

	private List<MFGDPCEMNDN> CPDIJEHEOJM = new List<MFGDPCEMNDN>();

	public Dictionary<uint, DJPFBGFCPHG.GLFENGBPAEA> DEPMAAHEDEO = new Dictionary<uint, DJPFBGFCPHG.GLFENGBPAEA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private ScrollListChild EAOECEMDLGJ;

	private RectTransform AKNBOHFNINB;

	private RectTransform CJBHHOAEBDM;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (IEHJGDFOIFB == null)
		{
			LoggerHelper.Error("没有正确参数ShowGuildWarBatConfirmDialogData");
			return;
		}
		CJBHHOAEBDM.KJKHOEOBEPE(IEHJGDFOIFB.CBKLJBGAJMM);
		for (int i = 0; i < IEHJGDFOIFB.FJJCGMPCCFB.Count; i++)
		{
			if (i >= CPDIJEHEOJM.Count)
			{
				MFGDPCEMNDN item = new MFGDPCEMNDN(EAOECEMDLGJ.GHHMGPGKEBD());
				CPDIJEHEOJM.Add(item);
			}
			CPDIJEHEOJM.get_Item(i).PKBKGFGNFBL(IEHJGDFOIFB.FJJCGMPCCFB.get_Item(i));
			CPDIJEHEOJM.get_Item(i).PMIBPHFKOAG(LHAKAMMMCHM: false);
			int num = IEHJGDFOIFB.FJJCGMPCCFB.get_Item(i).IHEAEIAIEAK;
			DJPFBGFCPHG.GLFENGBPAEA gLFENGBPAEA = Singleton<DJPFBGFCPHG>.Instance.MHKCBBMCFLA(DJPFBGFCPHG.EILEBCMJJEJ.CombatEfficiency, (uint)IEHJGDFOIFB.FJJCGMPCCFB.get_Item(i).ABJMLBBDLJF);
			num = Mathf.CeilToInt((float)num + (float)num * gLFENGBPAEA.DPGBJOENADJ + gLFENGBPAEA.KOHENAGFNJB);
			if (DEPMAAHEDEO.TryGetValue(IEHJGDFOIFB.FJJCGMPCCFB.get_Item(i).KHPNDKKKENF.FEEFMPNHIOM, out var _))
			{
				CPDIJEHEOJM.get_Item(i).GNPFJIPOHNB(num, CCCLAPKGJFN.FLPJGEBEKOJ);
			}
			else
			{
				CPDIJEHEOJM.get_Item(i).GNPFJIPOHNB(num, CCCLAPKGJFN.AHGNJMADLGL);
			}
		}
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

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		IEHJGDFOIFB?.NGACELKEAFH?.Invoke();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public AHLFBCFAOFJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as LEDOJKHKKKD;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = MDOKJFMOHDI;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = NHLOMINDDPJ;
		DEPMAAHEDEO = Singleton<DJPFBGFCPHG>.Instance.AJBJKDJKELC(IEHJGDFOIFB.OBABGIKACIM);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		EAOECEMDLGJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_AvatorRoot");
		AKNBOHFNINB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBind_TipOne");
		CJBHHOAEBDM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBind_TipTwo");
	}

	private void MDOKJFMOHDI(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		IEHJGDFOIFB?.PCMOLHHNKKA?.Invoke();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}

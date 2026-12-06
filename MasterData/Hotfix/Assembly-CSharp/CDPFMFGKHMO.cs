using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CDPFMFGKHMO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<PAHINOPLKBK> IJOJEPKCNEK = new List<PAHINOPLKBK>();

	private float AKCLENMNPLF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private GFButton FFMKONOGMHJ;

	private GFButton AGELHEBFLLD;

	private Button MDOKDHOMPNJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private ScrollListChild DMNCHCJABBO;

	private Slider OONEBGHJFBO;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DNBBEIKFFEO();
	}

	private void FBCNCNOFPLP(float INBEPFFJIJG)
	{
		ALECGJNLLNK.text = $"{INBEPFFJIJG * 100f:0}%";
		OONEBGHJFBO.SetValueWithoutNotify(INBEPFFJIJG);
		AKCLENMNPLF = INBEPFFJIJG;
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = BELMFFBCGBO;
		MHCKECCEIAH.DCCGIKDBLPO(AGELHEBFLLD).onClick = DHKANLEIBBF;
		OONEBGHJFBO.onValueChanged.AddListener(JOENAEKNBKE);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		Singleton<JEJFJPOIEMN>.Instance.BBOFOKJLDJD = AKCLENMNPLF;
		Singleton<JEJFJPOIEMN>.Instance.NNAEFHOJEJJ = IJOJEPKCNEK.get_Item(0).MMABMKNFHBL;
		Singleton<JEJFJPOIEMN>.Instance.AFPHFKPJJGH = IJOJEPKCNEK.get_Item(1).MMABMKNFHBL;
		Singleton<JEJFJPOIEMN>.Instance.JGHOKAJKIJA = IJOJEPKCNEK.get_Item(2).MMABMKNFHBL;
		Singleton<JEJFJPOIEMN>.Instance.CLONOENCNFM = IJOJEPKCNEK.get_Item(3).MMABMKNFHBL;
		OBBAHOMKLNP();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public CDPFMFGKHMO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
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

	private void JOENAEKNBKE(float INBEPFFJIJG)
	{
		ALECGJNLLNK.text = $"{INBEPFFJIJG * 100f:0}%";
		AKCLENMNPLF = INBEPFFJIJG;
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IJOJEPKCNEK.Clear();
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: true);
		FBCNCNOFPLP(Singleton<JEJFJPOIEMN>.Instance.BBOFOKJLDJD);
		PAHINOPLKBK pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.BHKKHKMGLIB();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
		pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.IDGKLNMBIFO();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
		pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.FAIBFHKOGIN();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
		pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.BLIMOPENKNN();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AGELHEBFLLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root_1");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		DMNCHCJABBO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSettingLayout");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
	}
}

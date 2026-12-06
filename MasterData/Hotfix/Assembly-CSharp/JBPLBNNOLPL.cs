using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBPLBNNOLPL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private CCLIEPEBJPB GCJKPDLBMCJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MOEDAPCIJMG;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild CAGOOGALKNF;

	private TextFit KMCMLLJKBMN;

	private Image NKJJAEKHBPJ;

	private TextFit LEFLHILHEOH;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform MIIBGMNJONP;

	private RectTransform FECFPMJPIHE;

	private RectTransform NIBOFIGNNCJ;

	private RectTransform LEKMNOBFMBJ;

	private RectTransform KMAEKHHIGJL;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	public JBPLBNNOLPL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		GCJKPDLBMCJ = BLBAOLKJKLI.CEGOMBCLFEM as CCLIEPEBJPB;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HGPHAOJIIHC();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GDAFPBPJKPG.ABKMCKCGHPF(null);
		MDOKDHOMPNJ.ABKMCKCGHPF(null);
	}

	private void GFCDEPPKDAD()
	{
		List<HOOKCBGHHLC> list = GCJKPDLBMCJ.CEPNDKMJNJP;
		RectTransform lEKMNOBFMBJ = LEKMNOBFMBJ;
		if (list == null || list.Count == 0)
		{
			OBOEPKHJEBJ.gameObject.SetActive(value: true);
			lEKMNOBFMBJ.gameObject.SetActive(value: false);
			return;
		}
		OBOEPKHJEBJ.gameObject.SetActive(value: false);
		lEKMNOBFMBJ.gameObject.SetActive(value: true);
		RectTransform kMAEKHHIGJL = KMAEKHHIGJL;
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = ((lEKMNOBFMBJ.childCount >= i + 1) ? lEKMNOBFMBJ.GetChild(i).gameObject : Object.Instantiate(kMAEKHHIGJL.gameObject, lEKMNOBFMBJ));
			LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
			string text = GCJKPDLBMCJ.AGIJELEGHFM(list.get_Item(i).IHCHOJFOAAJ);
			((Text)component.JOKJKBCBJAG("mText_Specific")).text = text;
			component.JOKJKBCBJAG("mTrans_ImgLine").gameObject.SetActive(i != list.Count - 1);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		KMCMLLJKBMN = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Sub");
		NKJJAEKHBPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SuitIcon");
		LEFLHILHEOH = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_GroupDescribe");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		MIIBGMNJONP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GroupSkill");
		FECFPMJPIHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GroupSkill1");
		NIBOFIGNNCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Proficiency");
		LEKMNOBFMBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Specific");
		KMAEKHHIGJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Specific1");
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.ABKMCKCGHPF(() =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			});
			MDOKDHOMPNJ.ABKMCKCGHPF(() =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			});
		});
	}

	[CompilerGenerated]
	private void PHFBFJFOGLJ(object BPHHALPPCME)
	{
		GDAFPBPJKPG.ABKMCKCGHPF(() =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		});
		MDOKDHOMPNJ.ABKMCKCGHPF(() =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		});
	}

	private void HGPHAOJIIHC()
	{
		GFCDEPPKDAD();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}

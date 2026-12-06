using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MJFODHOIJII : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<NPOKHAEDIPN> EAIAHHCGJAH = new List<NPOKHAEDIPN>();

	private NCOPEICPBAD OAENJDKEGPM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ABPGKJPAEMK;

	private Button OMFMGBIJFIM;

	private RectTransform LGODJGEJCPH;

	private RectTransform PCPNFBOLHHC;

	private void NOEFAHNLIEH(NPOKHAEDIPN DMLAAAJAFLL)
	{
		string text = DMLAAAJAFLL.MCIGDBDIPKC;
		text.Replace("$INPUT", ABPGKJPAEMK.text);
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<JGGDICDAECD>(new JGGDICDAECD
		{
			BJCJGFONDCH = text
		}, OGBKIJHEBNO));
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OAENJDKEGPM.KPAJAJCBFBN.BKLNOBHICGJ(NOEFAHNLIEH);
		EAIAHHCGJAH.Clear();
		foreach (NPOKHAEDIPN item in LKPKEOCIFAI.PKJJHBDBMML.GetList())
		{
			if (item.PAPJDGEPNMB.Equals("暗区局内"))
			{
				EAIAHHCGJAH.Add(item);
			}
		}
		OAENJDKEGPM.JLOEDEAMDPA(EAIAHHCGJAH);
		OMFMGBIJFIM.onClick.AddListener(FABOJDPIMLK);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MCJLHDBHGBL();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ABPGKJPAEMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InputArgs");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose");
		LGODJGEJCPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_ContentNode");
		PCPNFBOLHHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGridView");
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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
		OMFMGBIJFIM.onClick.RemoveListener(FABOJDPIMLK);
		OAENJDKEGPM.KPAJAJCBFBN.MODICEEOPPK(NOEFAHNLIEH);
		OAENJDKEGPM?.MHEEICBDOEE();
	}

	public MJFODHOIJII(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void FABOJDPIMLK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDzCommandGMDIalog, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void OGBKIJHEBNO(int IKNIIJBFJOC)
	{
		if (IKNIIJBFJOC != -1000001)
		{
			Debug.LogError("<color=red>GM命令失败!!!</color>");
			PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
		}
	}

	private void MCJLHDBHGBL()
	{
		OAENJDKEGPM = NCOPEICPBAD.MCJLHDBHGBL(PCPNFBOLHHC);
	}
}

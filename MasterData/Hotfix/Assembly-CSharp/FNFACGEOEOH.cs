using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNFACGEOEOH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LNBJJEKLKHM JPCDKDEOKMG;

	private Action JJKNCOLEFOO;

	private string DILHEMLJNIA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button EBKJPOHGDOK;

	private Button GDAFPBPJKPG;

	private Text EGGFMCMCMOK;

	private Image GCLAMIDCKEG;

	private Image NAEGPANPOOB;

	private Text EHJJHDDOCPM;

	private Button HLBCLDBCECP;

	private Button GHDMDAPFCCB;

	[CompilerGenerated]
	private void EPMEENOPMAO(int MDLJCPCEJCM)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrBehaviourBuyDialog);
		JJKNCOLEFOO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EGGFMCMCMOK.text = string.Format(DILHEMLJNIA, JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE);
		string iJIFPNKFDHP = $"Item_Icon_DormAct_{JPCDKDEOKMG.LBCPPBDNACI}";
		GCLAMIDCKEG.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", iJIFPNKFDHP);
		uint dOIGOCDGIPI = 0u;
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in JPCDKDEOKMG.GOHLAPNFOGC)
		{
			dOIGOCDGIPI = item.Key;
			num = item.Value;
		}
		NAEGPANPOOB.sprite = APCFNMEIDEM.JDOODAFMHIC(dOIGOCDGIPI);
		EHJJHDDOCPM.text = num.ToString();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrBehaviourBuyDialog);
	}

	public void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK.gameObject).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP.gameObject).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB.gameObject).onClick = BAKJLBOOAIM;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	public void LLMBEAALCLN()
	{
		DILHEMLJNIA = HOMJKCMHFCE.OEFJKLGKDEC(280024);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public FNFACGEOEOH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			object[] array = BLBAOLKJKLI.CEGOMBCLFEM as object[];
			if (array.Length != 0)
			{
				JPCDKDEOKMG = array[0] as LNBJJEKLKHM;
			}
			if (array.Length > 1)
			{
				JJKNCOLEFOO = array[1] as Action;
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NAEGPANPOOB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CostItem");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
	}

	public void BAKJLBOOAIM(GameObject PJIBLJBPEAO)
	{
		bool flag = true;
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in JPCDKDEOKMG.GOHLAPNFOGC)
		{
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Key, 0L) < item.Value)
			{
				flag = false;
				num = item.Key;
				break;
			}
		}
		if (!flag)
		{
			string arg = HOMJKCMHFCE.OMFPOKKFHHO(num).LOFOELMBDBM.EFBNCCHMFCE;
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), arg));
			return;
		}
		Singleton<CBKFICBBIIB>.Instance.GFLEEOFFDPP(JPCDKDEOKMG.IHCHOJFOAAJ, (int MDLJCPCEJCM) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrBehaviourBuyDialog);
			JJKNCOLEFOO();
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		NGHOELNANMG = true;
		CABFAEFNFJI();
		DILHEMLJNIA = HOMJKCMHFCE.OEFJKLGKDEC(280024);
		LLMBEAALCLN();
		EAIELJDFLDI();
	}
}

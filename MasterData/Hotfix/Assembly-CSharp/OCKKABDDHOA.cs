using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCKKABDDHOA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LMMPEMFIIEI;

	private List<PBOAHFAGLBP> IFPCGAJDBMA = new List<PBOAHFAGLBP>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private SuperGridScrollerController JBOBDDPIHMG;

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is OGNNPOBMHHL oGNNPOBMHHL)
		{
			if (JFDBEBMJNEE < IFPCGAJDBMA.Count)
			{
				uint num = IFPCGAJDBMA.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ;
				oGNNPOBMHHL.ABAGOKIGIEJ(num);
				oGNNPOBMHHL.LPPAJJGAGKC(LMMPEMFIIEI >= num);
				oGNNPOBMHHL.MAALDGHFNNG(LMMPEMFIIEI == num);
			}
			else
			{
				oGNNPOBMHHL.ABAGOKIGIEJ(0u);
			}
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		JBOBDDPIHMG.FNDPOPNPFMI = GMEFNBIMCGK;
		JBOBDDPIHMG.PLPAJEHLGFB = LONFKADMIAH;
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		OGNNPOBMHHL iMBDBDFDNLH = new OGNNPOBMHHL(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public OCKKABDDHOA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		LMMPEMFIIEI = Singleton<NHMFHBPOCJF>.Instance.IGIFFFCLGGO();
		KFFABGLBALF.KCFCBGLABKM(IFPCGAJDBMA);
		JBOBDDPIHMG.FHFAPLPACHG(IFPCGAJDBMA.Count + 1);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JBOBDDPIHMG.OOBMAFNFHCM();
		JBOBDDPIHMG.CHMBEHKCGJE((int)(LMMPEMFIIEI - 1));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Content");
	}
}

using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODELPNBHJDD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private OIJFLKHENML OEDJAIAEONJ;

	private List<NPKBCGIDHLG> AFAGOLEJMBD = new List<NPKBCGIDHLG>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform COJDKIHCFBG;

	private Button GDAFPBPJKPG;

	private Text BALPIFAECBK;

	private ScrollListChild DGODEMFGHPB;

	private Button EKLHLCICAGO;

	private RectTransform CNHOBBEPBNK;

	private void CPEDBGDJBEP()
	{
		OEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(LKPKEOCIFAI.EKOLJCJLCJM.LAMMOCFFPBL);
		BALPIFAECBK.text = OEDJAIAEONJ.HPIFBBHAPHL.EFBNCCHMFCE;
		if (OEDJAIAEONJ.OANPEGLCBNJ == "" && OEDJAIAEONJ.NALNEPHBGGI.Count == 0)
		{
			DGODEMFGHPB.gameObject.SetActive(value: false);
			CNHOBBEPBNK.gameObject.SetActive(value: false);
			return;
		}
		string[] array = OEDJAIAEONJ.OANPEGLCBNJ.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			EBGLLDNOAOO dataById = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(int.Parse(array[i]));
			DLCGAOGPOJO bLBAOLKJKLI = new DLCGAOGPOJO(dataById.FGEANDDHBBM.EFBNCCHMFCE, dataById.PAPJDGEPNMB, dataById, OEDJAIAEONJ, null);
			NPKBCGIDHLG nPKBCGIDHLG;
			if (AFAGOLEJMBD.Count > i)
			{
				nPKBCGIDHLG = AFAGOLEJMBD.get_Item(i);
			}
			else
			{
				nPKBCGIDHLG = new NPKBCGIDHLG(DGODEMFGHPB.GHHMGPGKEBD());
				AFAGOLEJMBD.Add(nPKBCGIDHLG);
			}
			nPKBCGIDHLG.PKBKGFGNFBL(bLBAOLKJKLI, IOACOOONPAD: true);
		}
		DGODEMFGHPB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		CNHOBBEPBNK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftGetDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(COJDKIHCFBG).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftGetDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftGetDialog);
		};
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CPEDBGDJBEP();
		FJNHIPFPBME();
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
		for (int i = 0; i < AFAGOLEJMBD.Count; i++)
		{
			AFAGOLEJMBD.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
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

	public ODELPNBHJDD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		COJDKIHCFBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Close");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		DGODEMFGHPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AccessList");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		CNHOBBEPBNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextAccess");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}

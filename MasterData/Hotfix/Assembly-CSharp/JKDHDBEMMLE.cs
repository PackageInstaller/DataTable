using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKDHDBEMMLE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JIHPGFGGHOD
	{
		public List<uint> NPALODKAPKK;

		public Action EIFKMDOCDCP;

		public JIHPGFGGHOD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Action EIFKMDOCDCP;

	private List<uint> NPALODKAPKK;

	private List<DHDLEGKIBDK> FJCKKPPFOEF;

	private bool HOMDFPDIBDK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private GFButton DBHBFJCBPNJ;

	private Button AHPKDCHMMLK;

	private Button MDOKDHOMPNJ;

	private ScrollListChild JFJMKJGAKNE;

	private GFButton MLOPJAHHHPE;

	private RectTransform JHCMENHDDIE;

	private ScrollRect JBOBDDPIHMG;

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DKOBKGGBFPB;
		MHCKECCEIAH.DCCGIKDBLPO(MLOPJAHHHPE).onClick = DBELNFGCOHN;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (NPALODKAPKK == null)
		{
			LoggerHelper.Error("没有传入必要参数，无法打开界面。");
			OBBAHOMKLNP();
			return;
		}
		NPALODKAPKK.Sort((uint l, uint r) =>
		{
			PBLCBBPBEGJ dataById = LKPKEOCIFAI.PAIIPMKGOMA.GetDataById(l);
			PBLCBBPBEGJ dataById2 = LKPKEOCIFAI.PAIIPMKGOMA.GetDataById(r);
			BMJELOKPNOM dataById3 = LKPKEOCIFAI.KECNGBKAIJA.GetDataById(dataById.DHGNJLHHIJN);
			BMJELOKPNOM dataById4 = LKPKEOCIFAI.KECNGBKAIJA.GetDataById(dataById2.DHGNJLHHIJN);
			return dataById3.LLHOLOLDGHL.CompareTo(dataById4.LLHOLOLDGHL);
		});
		FJCKKPPFOEF = new List<DHDLEGKIBDK>(NPALODKAPKK.Count);
		for (int num = 0; num < NPALODKAPKK.Count; num++)
		{
			DHDLEGKIBDK dHDLEGKIBDK = new DHDLEGKIBDK(JFJMKJGAKNE.JBJILGPFMHJ());
			dHDLEGKIBDK.LDBLBFCDJCL(NPALODKAPKK.get_Item(num));
			dHDLEGKIBDK.NHGNFCMPJNF(IOICAEFBKPO);
			FJCKKPPFOEF.Add(dHDLEGKIBDK);
		}
		HOMDFPDIBDK = false;
		JHCMENHDDIE.KJKHOEOBEPE(HOMDFPDIBDK);
	}

	private void IOICAEFBKPO(PBLCBBPBEGJ DMLAAAJAFLL)
	{
		OBBAHOMKLNP();
		HKKFOKILNDE.KKGLEBGLMLO(DMLAAAJAFLL);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JBOBDDPIHMG.verticalNormalizedPosition = 1f;
		MLOPJAHHHPE.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (NPALODKAPKK.Count > 0 && LKPKEOCIFAI.PAIIPMKGOMA.GetDataById(NPALODKAPKK.get_Item(0)).DHGNJLHHIJN == 6)
		{
			MLOPJAHHHPE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MLOPJAHHHPE).onClick = null;
	}

	private void DKOBKGGBFPB(GameObject ILBHDFODPJI)
	{
		OBBAHOMKLNP();
		EIFKMDOCDCP?.Invoke();
	}

	public JKDHDBEMMLE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JIHPGFGGHOD jIHPGFGGHOD)
		{
			NPALODKAPKK = jIHPGFGGHOD.NPALODKAPKK;
			EIFKMDOCDCP = jIHPGFGGHOD.EIFKMDOCDCP;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dressed");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JFJMKJGAKNE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Recommend");
		MLOPJAHHHPE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TodayHint");
		JHCMENHDDIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TodayCheck");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Content");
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

	private void DBELNFGCOHN(GameObject ILBHDFODPJI)
	{
		HOMDFPDIBDK = !HOMDFPDIBDK;
		JHCMENHDDIE.KJKHOEOBEPE(HOMDFPDIBDK);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			FJCKKPPFOEF.get_Item(i).MHEEICBDOEE();
		}
		FJCKKPPFOEF.Clear();
		JFJMKJGAKNE.PNIJEOPHBEE();
		if (HOMDFPDIBDK && NPALODKAPKK.Count > 0)
		{
			PBLCBBPBEGJ dataById = LKPKEOCIFAI.PAIIPMKGOMA.GetDataById(NPALODKAPKK.get_Item(0));
			if (dataById != null)
			{
				if (dataById.DHGNJLHHIJN == 6)
				{
					HKKFOKILNDE.LHKHOGBANLM(dataById.BBHADLCJJBB);
				}
				else
				{
					HKKFOKILNDE.FPABOIDGCBN(dataById.BBHADLCJJBB);
				}
			}
		}
		base.FALCDMCOLAO();
	}
}

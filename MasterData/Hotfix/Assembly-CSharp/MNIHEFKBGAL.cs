using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MNIHEFKBGAL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint GMLINCINJON;

	private List<COKMPIIJHCA> OAGKFACJKAO = new List<COKMPIIJHCA>();

	private List<COKMPIIJHCA> FNBGHIHJENI = new List<COKMPIIJHCA>();

	private Dictionary<int, uint> GGGJCJNNHEB = new Dictionary<int, uint>();

	private Dictionary<int, uint> OMKBMEKLMNC = new Dictionary<int, uint>();

	private Dictionary<int, uint> BKMGFNLHOAG = new Dictionary<int, uint>();

	private Dictionary<int, uint> DDLPIAFEGKP = new Dictionary<int, uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild CHAHPHGOCKE;

	private ScrollListChild AJEADKJKHMM;

	private Text DBFHOHHAFIG;

	private Text LOAACKJFAJN;

	private RectTransform BDBGJJKOLJN;

	private RectTransform IJJAJOGMJII;

	private RectTransform HKDPLOPFJJO;

	private RectTransform IJDCMFMDKLE;

	private RectTransform CBDBNBFPBHE;

	private RectTransform CEJKFIFCLAC;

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

	private void BDBIIBFLLBC()
	{
		uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		foreach (NJKCICCKLPP item in new List<NJKCICCKLPP>
		{
			NJKCICCKLPP.CostUp,
			NJKCICCKLPP.AttrchipSlotUnlock,
			NJKCICCKLPP.BuffchipSlotUnlock
		})
		{
			CGEKOJDHNDB dataById = LKPKEOCIFAI.NJCHBGDFBIA.GetDataById((long)item);
			int num = (int)OMKBMEKLMNC.get_Item((int)item);
			int num2 = (int)DDLPIAFEGKP.get_Item((int)item);
			if (num != num2)
			{
				COKMPIIJHCA cOKMPIIJHCA = new COKMPIIJHCA(CHAHPHGOCKE.GHHMGPGKEBD());
				cOKMPIIJHCA.PKBKGFGNFBL(JPKBLHJDOAI.MEKONCAOKFG(dataById.CKDEHPPKOEB), num, num2, null);
				OAGKFACJKAO.Add(cOKMPIIJHCA);
			}
		}
		foreach (string item2 in CHBCOICEBKF.JNOPEKBBKIG(GMLINCINJON + 1, hKCFDGJBEHK))
		{
			COKMPIIJHCA cOKMPIIJHCA = new COKMPIIJHCA(CHAHPHGOCKE.GHHMGPGKEBD());
			cOKMPIIJHCA.PKBKGFGNFBL(item2, -1, -1, null);
			OAGKFACJKAO.Add(cOKMPIIJHCA);
		}
		CEJKFIFCLAC.EJIOKCJNFOL(OAGKFACJKAO.Count != 0);
		HKDPLOPFJJO.EJIOKCJNFOL(OAGKFACJKAO.Count == 0);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IIMCJEEOEJI()
	{
		foreach (COKMPIIJHCA item in OAGKFACJKAO)
		{
			item?.MHEEICBDOEE();
		}
		OAGKFACJKAO.Clear();
		foreach (COKMPIIJHCA item2 in FNBGHIHJENI)
		{
			item2?.MHEEICBDOEE();
		}
		FNBGHIHJENI.Clear();
	}

	private void DLJACOEJBOA()
	{
		OMKBMEKLMNC.Clear();
		GGGJCJNNHEB.Clear();
		DDLPIAFEGKP.Clear();
		BKMGFNLHOAG.Clear();
		for (int i = 0; i < 6; i++)
		{
			uint value = CHBCOICEBKF.IDKCKGPMFJI(GMLINCINJON, (uint)(i + 1));
			GGGJCJNNHEB.set_Item(i + 1, value);
		}
		OMKBMEKLMNC.set_Item(2, CHBCOICEBKF.LFKFHLPDIHK(GMLINCINJON));
		OMKBMEKLMNC.set_Item(4, CHBCOICEBKF.JBCNKNKJOKK(GMLINCINJON));
		OMKBMEKLMNC.set_Item(5, CHBCOICEBKF.LMJAEIHNLPL(GMLINCINJON));
		uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		for (int j = 0; j < 6; j++)
		{
			uint value2 = CHBCOICEBKF.IDKCKGPMFJI(hKCFDGJBEHK, (uint)(j + 1));
			BKMGFNLHOAG.set_Item(j + 1, value2);
		}
		DDLPIAFEGKP.set_Item(2, CHBCOICEBKF.LFKFHLPDIHK(hKCFDGJBEHK));
		DDLPIAFEGKP.set_Item(4, CHBCOICEBKF.JBCNKNKJOKK(hKCFDGJBEHK));
		DDLPIAFEGKP.set_Item(5, CHBCOICEBKF.LMJAEIHNLPL(hKCFDGJBEHK));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		CHAHPHGOCKE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpUnlockAttributeList");
		AJEADKJKHMM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBasicAttributeList");
		DBFHOHHAFIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv1");
		LOAACKJFAJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv2");
		BDBGJJKOLJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnlockAttributes");
		IJJAJOGMJII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBasicAttributes");
		HKDPLOPFJJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnlockEmpty");
		IJDCMFMDKLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBasicEmpty");
		CBDBNBFPBHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBasicAttributeList");
		CEJKFIFCLAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnlockAttributeList");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IIMCJEEOEJI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DBFHOHHAFIG.text = HOMJKCMHFCE.OEFJKLGKDEC(820019) + GMLINCINJON;
		uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		LOAACKJFAJN.text = HOMJKCMHFCE.OEFJKLGKDEC(820019) + hKCFDGJBEHK;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrSupportLvUpSuccessfulDialog);
		};
		DLJACOEJBOA();
		IIMCJEEOEJI();
		BDBIIBFLLBC();
		FOLFIBMIFNM();
	}

	public MNIHEFKBGAL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		GMLINCINJON = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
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

	private void FOLFIBMIFNM()
	{
		for (int i = 0; i < 6; i++)
		{
			string format = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.NJCHBGDFBIA.GetDataById(1L).CKDEHPPKOEB);
			LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(i + 1);
			int num = (int)GGGJCJNNHEB.get_Item(i + 1);
			int num2 = (int)BKMGFNLHOAG.get_Item(i + 1);
			if (num != num2)
			{
				COKMPIIJHCA cOKMPIIJHCA = new COKMPIIJHCA(AJEADKJKHMM.GHHMGPGKEBD());
				cOKMPIIJHCA.PKBKGFGNFBL(string.Format(format, dataById.LOFOELMBDBM.EFBNCCHMFCE), num, num2, APCFNMEIDEM.OPEIOOGNNDD(dataById.HJANMMINPGN));
				FNBGHIHJENI.Add(cOKMPIIJHCA);
			}
		}
		CBDBNBFPBHE.EJIOKCJNFOL(FNBGHIHJENI.Count != 0);
		IJDCMFMDKLE.EJIOKCJNFOL(FNBGHIHJENI.Count == 0);
	}
}

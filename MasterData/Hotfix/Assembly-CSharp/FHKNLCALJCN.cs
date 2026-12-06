using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FHKNLCALJCN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum CIBDPHHAGOF
	{
		GoodsList,
		PurchaseHistory
	}

	private global::GCIBBJCGLOA<CIBDPHHAGOF> IIHOKAHIMOC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DNMBKINLEGE;

	private ScrollListChild BDNNODILBOP;

	private RectTransform JJGICLFADDA;

	private RectTransform PJNMMCKPLIO;

	private global::ONKMKGKDLOA<object> PAJLEMDGHCA(CIBDPHHAGOF BAHMLNBGDEE)
	{
		return BAHMLNBGDEE switch
		{
			CIBDPHHAGOF.GoodsList => (global::ONKMKGKDLOA<object>)new LCPMPAJHBFG(JJGICLFADDA), 
			CIBDPHHAGOF.PurchaseHistory => new DJJJHOLPJFE(PJNMMCKPLIO), 
			_ => null, 
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DNMBKINLEGE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close_All");
		BDNNODILBOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_LeftTab");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		PJNMMCKPLIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRecord");
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DNMBKINLEGE).onClick = null;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	public FHKNLCALJCN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private global::ILIPKMFINDP<CIBDPHHAGOF> CPKHKOELDJD(CIBDPHHAGOF GGFKMNJJDLE)
	{
		return new JHKPIDPMLGL(BDNNODILBOP.JBJILGPFMHJ() as RectTransform);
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

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DNMBKINLEGE).onClick = JDCDBANLCCB;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		IIHOKAHIMOC = new global::GCIBBJCGLOA<CIBDPHHAGOF>();
		IIHOKAHIMOC.LPGHBBNLIFA(CPKHKOELDJD, PAJLEMDGHCA, null, null);
		IIHOKAHIMOC.MLOGMAKDOEA(CIBDPHHAGOF.GoodsList);
	}
}

using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGGMHPJCFFP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private HDEAIECBBLC LHKOGALDAHM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Text AOKPOIPIECP;

	private Animator OJKFPJOMLLA;

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIUniteChallengeDialog);
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
	}

	public KGGMHPJCFFP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		LHKOGALDAHM = BLBAOLKJKLI.CEGOMBCLFEM as HDEAIECBBLC;
	}

	private void GNPBBHMMAKN()
	{
		IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(LHKOGALDAHM.MOCANMMNIJF);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.MKFKIGOPDGB);
		AOKPOIPIECP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410018), dataById2.LOFOELMBDBM.EFBNCCHMFCE);
		for (int i = 0; i < LHKOGALDAHM.JKKINPFEHHB.Count; i++)
		{
			IILCJCLDEJN dataById3 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(LHKOGALDAHM.JKKINPFEHHB.get_Item(i));
			HNOIJIAPLAD dataById4 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById3.MKFKIGOPDGB);
			new OHNMNGIAOLG(FAALMOIFKAC.GHHMGPGKEBD()).PKBKGFGNFBL(dataById4);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
		GNPBBHMMAKN();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		NKLBABKMABP.MOCANMMNIJF = 0u;
		NKLBABKMABP.JKKINPFEHHB.Clear();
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
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		ENGADFKMDHK();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AOKPOIPIECP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextInfo");
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
	}
}

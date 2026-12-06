using CommonFrameWork;
using GF2.Message;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PCCMLONPOEH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private KAHCKJGBNHN IEHJGDFOIFB;

	private uint FKCONNJNMAI;

	private AAINJJBBNDM IAODALOHIHI;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text HEDDHGAFEMD;

	private Text FCKNECHJAAH;

	private Text DKMMKFILFGB;

	private Text JLANDIPLNBF;

	public PCCMLONPOEH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as KAHCKJGBNHN;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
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

	private void GNPBBHMMAKN()
	{
		ACHMCPDFFNM.text = HOMJKCMHFCE.OEFJKLGKDEC(611, IAODALOHIHI.LOODGNLKIJB);
		HEDDHGAFEMD.text = IAODALOHIHI.LOFOELMBDBM.EFBNCCHMFCE;
		FCKNECHJAAH.text = IAODALOHIHI.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = IAODALOHIHI.LOFOELMBDBM.EFBNCCHMFCE;
		DKMMKFILFGB.text = HOMJKCMHFCE.OEFJKLGKDEC(614, IAODALOHIHI.LOODGNLKIJB);
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(4.5f, (object obj) =>
		{
			Singleton<ANLAMDLLMCM>.Instance.EABJPFAKDGC = false;
			Singleton<ANLAMDLLMCM>.Instance.MPGNKLKLAMD = -1;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UINewChapterShowDialog);
			if (Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(596))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIStoryChapterPanel);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1428u, null);
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FKCONNJNMAI = IEHJGDFOIFB.MPGNKLKLAMD;
		IAODALOHIHI = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(FKCONNJNMAI);
		GNPBBHMMAKN();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		HEDDHGAFEMD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InfoB");
		FCKNECHJAAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InfoR");
		DKMMKFILFGB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Line");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
	}
}

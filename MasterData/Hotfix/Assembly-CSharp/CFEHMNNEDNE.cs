using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CFEHMNNEDNE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LDKAHEBLBMJ EAOGDGHJFIM;

	private CIJNDIKNIDF ALFHFLGLHHO;

	private NEIGNPDFBAH FKONCKIAHAF;

	private NFONBCAGICC IOHNGHAOPPC;

	private PBMKKOOMCDD IEHJGDFOIFB;

	private Transform HFCIOHHENJP;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private Button MLHHOEOKKIM;

	private Button POPIGCFGINB;

	private Button JEBEHPOHMKH;

	private RectTransform PIMHMDGPFDK;

	private RectTransform GMEFIEBBFBP;

	private RectTransform IFPCJPPGCKG;

	public CFEHMNNEDNE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as PBMKKOOMCDD;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		MLHHOEOKKIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Survey");
		POPIGCFGINB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RankInner");
		JEBEHPOHMKH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RankOutside");
		PIMHMDGPFDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SurveyPoint");
		GMEFIEBBFBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerInfoList");
		IFPCJPPGCKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GuildrInfoList");
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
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

	private void OKHDJKCMONN(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			CBLHNAADKHA.PMIEOFEPIJN();
			return;
		}
		EAOGDGHJFIM = LDKAHEBLBMJ.RankGuild;
		IPPHGLHMOEI();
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

	private void JLJCALAECFH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(MLHHOEOKKIM).onClick = DAKCGDNHBLA;
		MHCKECCEIAH.DCCGIKDBLPO(POPIGCFGINB).onClick = CLGGKMALLDA;
		MHCKECCEIAH.DCCGIKDBLPO(JEBEHPOHMKH).onClick = OKHDJKCMONN;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		POPIGCFGINB.GetComponent<Animator>().SetBool("Lock", Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0);
		JEBEHPOHMKH.GetComponent<Animator>().SetBool("Lock", Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0);
		switch (IEHJGDFOIFB.CJNHNOMOOOA)
		{
		case LDKAHEBLBMJ.RankInner:
			CLGGKMALLDA(null);
			break;
		case LDKAHEBLBMJ.RankGuild:
			OKHDJKCMONN(null);
			break;
		}
		BKLNOBHICGJ();
	}

	private void FKHLBFBIBCD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIGuildWarSurveyPanel);
		}
		OBBAHOMKLNP();
	}

	private void DAKCGDNHBLA(GameObject PJIBLJBPEAO)
	{
		IPPHGLHMOEI();
	}

	private void IPPHGLHMOEI()
	{
		PIMHMDGPFDK.KJKHOEOBEPE(JLDANEKNAAH: false);
		GMEFIEBBFBP.KJKHOEOBEPE(EAOGDGHJFIM == LDKAHEBLBMJ.RankInner);
		IFPCJPPGCKG.KJKHOEOBEPE(EAOGDGHJFIM == LDKAHEBLBMJ.RankGuild);
		MLHHOEOKKIM.interactable = true;
		POPIGCFGINB.interactable = true;
		JEBEHPOHMKH.interactable = true;
		switch (EAOGDGHJFIM)
		{
		case LDKAHEBLBMJ.RankInner:
			if (FKONCKIAHAF == null)
			{
				FKONCKIAHAF = new NEIGNPDFBAH(GMEFIEBBFBP);
			}
			FKONCKIAHAF.IPPHGLHMOEI();
			POPIGCFGINB.interactable = false;
			break;
		case LDKAHEBLBMJ.RankGuild:
			if (IOHNGHAOPPC == null)
			{
				IOHNGHAOPPC = new NFONBCAGICC(IFPCJPPGCKG);
			}
			IOHNGHAOPPC.IPPHGLHMOEI();
			JEBEHPOHMKH.interactable = false;
			break;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<DJPFBGFCPHG>.Instance.GCMCHBAAIPK = 0u;
		Singleton<DJPFBGFCPHG>.Instance.ICLCLMHMEBD.Clear();
		MODICEEOPPK();
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(200015u, FKHLBFBIBCD);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CLGGKMALLDA(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			CBLHNAADKHA.PMIEOFEPIJN();
			return;
		}
		EAOGDGHJFIM = LDKAHEBLBMJ.RankInner;
		IPPHGLHMOEI();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.AddListener(200015u, FKHLBFBIBCD);
	}
}

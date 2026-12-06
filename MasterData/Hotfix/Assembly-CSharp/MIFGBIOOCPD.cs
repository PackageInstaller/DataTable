using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIFGBIOOCPD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text IADLJMFMNIA;

	private Text FOMBDHEJGCP;

	private Text CHMIGOECMOD;

	private Text EOCJCEKAJMM;

	private RectTransform MMJDLBKLMAM;

	private Text NNPJPNINPGD;

	private RectTransform BLJIPFNLGEI;

	private RectTransform CKPKCJPGCOK;

	private RectTransform OFCBCPLJACP;

	private Text OEJONKADMGO;

	private Text PINMLOPJOEK;

	private RectTransform EMIBACPOLIB;

	private Text LAIGELNLMIO;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BKLNOBHICGJ()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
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

	private void BLNADMDHGNK()
	{
		GDAFPBPJKPG.interactable = false;
		IIPNIKLEMEM dataById = LKPKEOCIFAI.JLMCEBIPGDF.GetDataById(Singleton<HNODGCDADKL>.Instance.PAPNJOHELJJ);
		switch (Singleton<HNODGCDADKL>.Instance.NCOMDIFMKLO)
		{
		case NHEKIOAKAIL.Start:
			NNPJPNINPGD.text = HOMJKCMHFCE.OEFJKLGKDEC(410108);
			OEJONKADMGO.text = HOMJKCMHFCE.OEFJKLGKDEC(410111);
			PINMLOPJOEK.text = HOMJKCMHFCE.OEFJKLGKDEC(410110);
			break;
		case NHEKIOAKAIL.Resume:
			NNPJPNINPGD.text = HOMJKCMHFCE.OEFJKLGKDEC(410190);
			OEJONKADMGO.text = HOMJKCMHFCE.OEFJKLGKDEC(410258);
			PINMLOPJOEK.text = HOMJKCMHFCE.OEFJKLGKDEC(410259);
			break;
		}
		string text = "";
		if (Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[0] == -1)
		{
			text = "∞";
			BLJIPFNLGEI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			int num = Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[0] + Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[2];
			BLJIPFNLGEI.KJKHOEOBEPE(num > 0);
			text = num.ToString();
		}
		CHMIGOECMOD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410178), text);
		CKPKCJPGCOK.KJKHOEOBEPE(Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[1] > 0);
		EOCJCEKAJMM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410179), Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[1]);
		FOMBDHEJGCP.text = Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA.ToString();
		OFCBCPLJACP.KJKHOEOBEPE(JLDANEKNAAH: false);
		EMIBACPOLIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (dataById.PAPJDGEPNMB == 2)
		{
			EMIBACPOLIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			LAIGELNLMIO.text = HOMJKCMHFCE.OEFJKLGKDEC(410175);
			return;
		}
		HCPMEFFIMNA dataById2 = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(dataById.INEFIDJFIOM);
		if (dataById2 != null)
		{
			OFCBCPLJACP.KJKHOEOBEPE(dataById2.PAPJDGEPNMB == 1);
			EMIBACPOLIB.KJKHOEOBEPE(dataById2.PAPJDGEPNMB == 2);
			IADLJMFMNIA.text = dataById2.CKDEHPPKOEB.EFBNCCHMFCE;
			LAIGELNLMIO.text = dataById2.CKDEHPPKOEB.EFBNCCHMFCE;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.ShowActivityTourMainPanel, null, null);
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IADLJMFMNIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buff");
		FOMBDHEJGCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreNum");
		CHMIGOECMOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalDice");
		EOCJCEKAJMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ControlDice");
		MMJDLBKLMAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScore");
		NNPJPNINPGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Start");
		BLJIPFNLGEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormalDice");
		CKPKCJPGCOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpControlDice");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		OEJONKADMGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreTitle");
		PINMLOPJOEK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DiceTitle");
		EMIBACPOLIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDebuff");
		LAIGELNLMIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DeBuff");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		BKLNOBHICGJ();
		BLNADMDHGNK();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.interactable = true;
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void OMPIFFLLIOJ(object BPHHALPPCME)
	{
		GDAFPBPJKPG.interactable = true;
	}

	[CompilerGenerated]
	private void JKJBPCKDIHN(GameObject PJIBLJBPEAO)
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

	public MIFGBIOOCPD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void EHGDEJNJBGA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: starg 157 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}

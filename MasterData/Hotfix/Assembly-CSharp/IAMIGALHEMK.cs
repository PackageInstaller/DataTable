using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IAMIGALHEMK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct ECIDGEFJMJI
	{
		public string FGEANDDHBBM;

		public string FCMKJABEDAA;

		public string DAGKDNMBOKK;

		public Action JJKNCOLEFOO;
	}

	private ECIDGEFJMJI EHJJNKNHGLE;

	private bool GLLJEAPDGLK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Text EGGFMCMCMOK;

	private GFButton PGPGDMDFONA;

	private RectTransform KOHOCCKLHCJ;

	private RectTransform CDCHLLMNFCA;

	private Text DCLHIBHKHKB;

	private Text KBOMLNAKKAE;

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
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		PGPGDMDFONA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hint");
		KOHOCCKLHCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHint");
		CDCHLLMNFCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void BOCLBNGBCDM(GameObject PJIBLJBPEAO)
	{
		GLLJEAPDGLK = !GLLJEAPDGLK;
		CDCHLLMNFCA.KJKHOEOBEPE(GLLJEAPDGLK);
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		if (GLLJEAPDGLK)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{EHJJNKNHGLE.DAGKDNMBOKK}", dateTime.Day);
		}
		EHJJNKNHGLE.JJKNCOLEFOO?.Invoke();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public IAMIGALHEMK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EHJJNKNHGLE = (ECIDGEFJMJI)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	[CompilerGenerated]
	private void ADIHDHGJFCD(GameObject PJIBLJBPEAO)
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
		AHPKDCHMMLK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			if (GLLJEAPDGLK)
			{
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
				GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{EHJJNKNHGLE.DAGKDNMBOKK}", dateTime.Day);
			}
			EHJJNKNHGLE.JJKNCOLEFOO?.Invoke();
		});
		EFNGIBDCLCK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		KOHOCCKLHCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		CDCHLLMNFCA.KJKHOEOBEPE(GLLJEAPDGLK);
		PGPGDMDFONA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			GLLJEAPDGLK = !GLLJEAPDGLK;
			CDCHLLMNFCA.KJKHOEOBEPE(GLLJEAPDGLK);
		});
		KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(208);
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(103079);
		EGGFMCMCMOK.text = EHJJNKNHGLE.FCMKJABEDAA;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void OEOILPCELMA(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}

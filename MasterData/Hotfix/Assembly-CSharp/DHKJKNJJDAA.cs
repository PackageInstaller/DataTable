using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DHKJKNJJDAA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private Text BJNFMPMMGFN;

	private Text HOCBFALEKIO;

	private GFButton EGGKIIMNKMC;

	private GFButton FOMLGNMAFPJ;

	private GFButton NPLHBCPBHEM;

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameModel == IIFPPDIEINH.Normal)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(530045), HOMJKCMHFCE.OEFJKLGKDEC(530047), null, (object ACCGGGPIHAM) =>
			{
				//IL_0004: Invalid comparison between Unknown and Obj
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((object)/*Error near IL_0009: Stack underflow*/ == ((object[])/*Error near IL_0004: Stack underflow*/)[7])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000e: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
			}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(530045), HOMJKCMHFCE.OEFJKLGKDEC(530048), null, (object ACCGGGPIHAM) =>
			{
				OBBAHOMKLNP();
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.FOEBANLEGGM();
			}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
	}

	public DHKJKNJJDAA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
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

	[CompilerGenerated]
	private void DIOLLJKDLLK(object ACCGGGPIHAM)
	{
		MotorcycleGameManager.HBGHGKJEBNF(checked((int JENJHNLHGFO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FBFDCCKDONP(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(530045), HOMJKCMHFCE.OEFJKLGKDEC(530046), null, (object ACCGGGPIHAM) =>
		{
			MotorcycleGameManager.HBGHGKJEBNF(checked((int JENJHNLHGFO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC9*/;
			}));
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		EGGKIIMNKMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exit");
		FOMLGNMAFPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Restart");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Continue");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(EGGKIIMNKMC).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(FOMLGNMAFPJ).onClick = FBFDCCKDONP;
		ButtonEventTriggerListener.GMBACJEEACH(NPLHBCPBHEM).onClick = CAEBIIHMHNN;
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.HEAHGBMBIPL();
		HOCBFALEKIO.text = JPKBLHJDOAI.MEKONCAOKFG(MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.missionData.BAKELAAMCOE);
	}

	[CompilerGenerated]
	private void LKJCJDJFLMK(object ACCGGGPIHAM)
	{
		OBBAHOMKLNP();
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.FOEBANLEGGM();
	}

	public void IAHHPJOPKEJ()
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMotorcycleGameCountdownPanel);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CAEBIIHMHNN(GameObject PJIBLJBPEAO)
	{
		IAHHPJOPKEJ();
	}

	protected override void ALOHINJCNFG()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void OLGCGGHCGLO(int JENJHNLHGFO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}
	}

	[CompilerGenerated]
	private void FLLCONMLAIG(object ACCGGGPIHAM)
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0009: Stack underflow*/ == ((object[])/*Error near IL_0004: Stack underflow*/)[7])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000e: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
	}
}

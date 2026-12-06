using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal class NMNKPDEDGCA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FALLKEDBDLL
	{
		[CompilerGenerated]
		private Action OJPOGIOCGCB__BackingField;

		[CompilerGenerated]
		private KDMAFMKCBFH DJJBOMGCMMH__BackingField;

		public Action KMCHOBEKBMD
		{
			[CompilerGenerated]
			get
			{
				return OJPOGIOCGCB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OJPOGIOCGCB__BackingField = value;
			}
		}

		public KDMAFMKCBFH LHDBHFGNLEJ
		{
			[CompilerGenerated]
			get
			{
				return DJJBOMGCMMH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DJJBOMGCMMH__BackingField = value;
			}
		}

		public FALLKEDBDLL(KDMAFMKCBFH NCKJEFLCKJB, Action BKFNEKKHELN)
		{
			LHDBHFGNLEJ = NCKJEFLCKJB;
			KMCHOBEKBMD = BKFNEKKHELN;
		}
	}

	public enum KDMAFMKCBFH
	{
		BottomTipsSkip,
		AniSkip
	}

	private Button HAPHBIGIMBG;

	private GFButton INADDIKEGLM;

	private Text IFGBBALIPOJ;

	private Image AFHJMEJDGOA;

	private RectTransform GPIEPMLFKAI;

	private GFButton LCDNKKKLHAA;

	private GFButton FGGHLNEHCHH;

	private RectTransform FPKBBHPOEKB;

	private RectTransform OPAKNOAFOML;

	private Action DALNIJFAHFB;

	private KDMAFMKCBFH NCKJEFLCKJB;

	private void OIFEGPIDNPE(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke();
		DALNIJFAHFB = null;
		OBBAHOMKLNP();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		FALLKEDBDLL fALLKEDBDLL = (FALLKEDBDLL)MMCIMBBDCPD.CEGOMBCLFEM;
		DALNIJFAHFB = fALLKEDBDLL.KMCHOBEKBMD;
		NCKJEFLCKJB = fALLKEDBDLL.LHDBHFGNLEJ;
		switch (fALLKEDBDLL.LHDBHFGNLEJ)
		{
		case KDMAFMKCBFH.BottomTipsSkip:
			HAPHBIGIMBG.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			GPIEPMLFKAI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			INADDIKEGLM.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			LCDNKKKLHAA.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			FGGHLNEHCHH.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			break;
		case KDMAFMKCBFH.AniSkip:
			HAPHBIGIMBG.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			GPIEPMLFKAI.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			INADDIKEGLM.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			LCDNKKKLHAA.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			FGGHLNEHCHH.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HAPHBIGIMBG = componentInChildren.GMBACJEEACH<Button>("mBtn_BgSkip");
		INADDIKEGLM = componentInChildren.GMBACJEEACH<GFButton>("mBtn_IconSkip");
		IFGBBALIPOJ = componentInChildren.GMBACJEEACH<Text>("mText_Skip");
		AFHJMEJDGOA = componentInChildren.GMBACJEEACH<Image>("mImage_Skip");
		GPIEPMLFKAI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_NextTips");
		LCDNKKKLHAA = componentInChildren.GMBACJEEACH<GFButton>("mBtn_NormalSkip");
		FGGHLNEHCHH = componentInChildren.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		FPKBBHPOEKB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		OPAKNOAFOML = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Drag");
		MHCKECCEIAH.DCCGIKDBLPO(HAPHBIGIMBG).onClick = LILADELAAKP;
		MHCKECCEIAH.DCCGIKDBLPO(INADDIKEGLM).onClick = OIFEGPIDNPE;
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public NMNKPDEDGCA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		LNLDGGEBFHI = KOOODOBOGBA.OFPKOLFGBEM.Default;
	}

	protected override void FALCDMCOLAO()
	{
		DALNIJFAHFB = null;
		base.FALCDMCOLAO();
	}

	protected override void JGJOPCJFIDH()
	{
	}

	private void LILADELAAKP(GameObject PJIBLJBPEAO)
	{
		switch (NCKJEFLCKJB)
		{
		case KDMAFMKCBFH.BottomTipsSkip:
			DALNIJFAHFB?.Invoke();
			DALNIJFAHFB = null;
			OBBAHOMKLNP();
			break;
		case KDMAFMKCBFH.AniSkip:
			INADDIKEGLM.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}

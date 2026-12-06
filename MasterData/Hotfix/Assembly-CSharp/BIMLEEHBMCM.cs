using System;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BIMLEEHBMCM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DNHKCKICKPO
	{
		public string FCMKJABEDAA;

		public Action INABHBNKCJL;

		public Action MJGBAMNKGOK;

		public DNHKCKICKPO(string IGCMLFPNIFG, Action DDEHCHKEAEA, Action AKPKHCDIHFP)
		{
			FCMKJABEDAA = IGCMLFPNIFG;
			INABHBNKCJL = DDEHCHKEAEA;
			MJGBAMNKGOK = AKPKHCDIHFP;
		}
	}

	private string FCMKJABEDAA;

	private Action INABHBNKCJL;

	private Action MJGBAMNKGOK;

	private bool DNDCMGGIKJM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private RectTransform NPPMBHAFBPG;

	private RectTransform OFCBCPLJACP;

	private AVG3DUguiTextFadeTMP CJCGMCKFIGC;

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (CJCGMCKFIGC.BFNMHCFDELN != JGDCDGIONKE.Completed)
		{
			CJCGMCKFIGC.HBBBCLOIDPP();
			NPPMBHAFBPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (DNDCMGGIKJM)
		{
			OBBAHOMKLNP();
		}
	}

	[CompilerGenerated]
	private void KPMNGMMPAGO(object ACCGGGPIHAM)
	{
		DNDCMGGIKJM = true;
		INABHBNKCJL?.Invoke();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
		{
			DNDCMGGIKJM = true;
			INABHBNKCJL?.Invoke();
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NPPMBHAFBPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDes");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		CJCGMCKFIGC = EBPOFLJGDIC.GMBACJEEACH<AVG3DUguiTextFadeTMP>("mAVG3DUguiTextFadeTMP_Content");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		CJCGMCKFIGC.ACFNDJNNABB(FCMKJABEDAA);
		NPPMBHAFBPG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (CJCGMCKFIGC.BFNMHCFDELN == JGDCDGIONKE.Completed)
		{
			NPPMBHAFBPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public BIMLEEHBMCM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is DNHKCKICKPO dNHKCKICKPO)
		{
			FCMKJABEDAA = dNHKCKICKPO.FCMKJABEDAA;
			INABHBNKCJL = dNHKCKICKPO.INABHBNKCJL;
			MJGBAMNKGOK = dNHKCKICKPO.MJGBAMNKGOK;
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MJGBAMNKGOK?.Invoke();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}

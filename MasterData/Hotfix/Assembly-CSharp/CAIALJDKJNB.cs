using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CAIALJDKJNB : EHKDLBMHLFP
{
	private CHFEIMJKBNL KBDCHIALALM;

	private List<EGKKHBBGFPM> BLPPMOENDDC = new List<EGKKHBBGFPM>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DCIBENLFOJL;

	private ScrollListChild HFGHFMJGDEH;

	private Button MDOKDHOMPNJ;

	private void FCLHDLIDHAN()
	{
		for (int i = 0; i < BLPPMOENDDC.Count; i++)
		{
			BLPPMOENDDC.get_Item(i).MHEEICBDOEE();
		}
		BLPPMOENDDC.Clear();
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, BCDNBNBGMJL);
	}

	[CompilerGenerated]
	private void FPHFKIDFALE()
	{
		FCLHDLIDHAN();
		BNACCIHFDLJ();
	}

	private void BCDNBNBGMJL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			FCLHDLIDHAN();
			BNACCIHFDLJ();
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Content");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BGHDKLHLGAE();
		BNACCIHFDLJ();
		PEFEECLIDJG();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override long DMOHGDOLALP()
	{
		return KBDCHIALALM.ONICPOLHFEP;
	}

	private void BGHDKLHLGAE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = GPHNFJHIPEF;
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

	public CAIALJDKJNB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			KBDCHIALALM = (CHFEIMJKBNL)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FCLHDLIDHAN();
		FHFFPEKHGMJ();
	}

	private void FHFFPEKHGMJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, BCDNBNBGMJL);
	}

	private void BNACCIHFDLJ()
	{
		uint hADLJHNHFNC = KBDCHIALALM.HADLJHNHFNC;
		List<uint> list = CPCHHGOFGPK.KNCONLNNDEP(LKPKEOCIFAI.PNACGJOGENA.GetDataById(hADLJHNHFNC).NCJEBBJBGDG.ToList(), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityDispatch);
		for (int i = 0; i < list.Count; i++)
		{
			uint num = list.get_Item(i);
			CLKFNOIMBPC dataById = LKPKEOCIFAI.EFLFDDBEDMD.GetDataById(num);
			if (dataById != null)
			{
				EGKKHBBGFPM eGKKHBBGFPM = new EGKKHBBGFPM(HFGHFMJGDEH.GHHMGPGKEBD());
				eGKKHBBGFPM.PKBKGFGNFBL(dataById);
				BLPPMOENDDC.Add(eGKKHBBGFPM);
			}
		}
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDispatchRewardDialog);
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
}

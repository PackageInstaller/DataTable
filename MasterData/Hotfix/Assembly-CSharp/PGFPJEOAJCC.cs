using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGFPJEOAJCC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GPKKIAIGCFE
	{
		public Action DNCCFPAPMGL;

		public GPKKIAIGCFE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Action JBLALIBIJCD;

	private RepeatedField<uint> FCMDMHLJJAP = new RepeatedField<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button EFNGIBDCLCK;

	private Button EKLHLCICAGO;

	private Button MDOKDHOMPNJ;

	private Button DFKHKPJCBEP;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController AJDIGIIJICL;

	[CompilerGenerated]
	private void DNFEOHADKKK(GameObject BPHHALPPCME)
	{
		BMGEJHJBADL();
	}

	[CompilerGenerated]
	private void JDFNGPGCPBM(GameObject BPHHALPPCME)
	{
		OBBAHOMKLNP();
		JBLALIBIJCD?.Invoke();
	}

	private void ONEOMLKHLKK()
	{
		FCMDMHLJJAP = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC()?.BJCLDOAMCNB;
		AJDIGIIJICL.NDHGHLJMJKB = FCMDMHLJJAP?.Count ?? 0;
		AJDIGIIJICL.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NOGMBEJEMPA();
		LMFACIHOFKL();
	}

	private void BMGEJHJBADL()
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(19000) && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(50000) == 1 && Singleton<BGOLELMCJCK>.Instance.JOOBFFIAAOM())
		{
			Singleton<BGOLELMCJCK>.Instance.ELEDMLNOOIE();
		}
	}

	[CompilerGenerated]
	private void NHHGKPLMMAC(GameObject BPHHALPPCME)
	{
		OBBAHOMKLNP();
		JBLALIBIJCD?.Invoke();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (FCMDMHLJJAP != null && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < FCMDMHLJJAP.Count && OIAPNLFMIFI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			mJHJCPICCOD.OEFDOBHINHI(FCMDMHLJJAP[JFDBEBMJNEE], 0, 0L);
		}
	}

	private void NOGMBEJEMPA()
	{
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
		{
			OBBAHOMKLNP();
			JBLALIBIJCD?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
		{
			OBBAHOMKLNP();
			JBLALIBIJCD?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = (GameObject BPHHALPPCME) =>
		{
			OBBAHOMKLNP();
			JBLALIBIJCD?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO).onClick = (GameObject BPHHALPPCME) =>
		{
			BMGEJHJBADL();
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AJDIGIIJICL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpRewardList");
	}

	public PGFPJEOAJCC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JBLALIBIJCD = (BLBAOLKJKLI.CEGOMBCLFEM as GPKKIAIGCFE)?.DNCCFPAPMGL;
	}

	[CompilerGenerated]
	private void IHNCOBGAKIE(GameObject BPHHALPPCME)
	{
		OBBAHOMKLNP();
		JBLALIBIJCD?.Invoke();
	}

	private void LMFACIHOFKL()
	{
		AJDIGIIJICL.FNDPOPNPFMI = FNDPOPNPFMI;
		AJDIGIIJICL.PLPAJEHLGFB = PLPAJEHLGFB;
		ONEOMLKHLKK();
	}
}

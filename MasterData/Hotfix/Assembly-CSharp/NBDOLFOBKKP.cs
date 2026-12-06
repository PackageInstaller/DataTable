using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBDOLFOBKKP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KNOKMELACEA
	{
		public uint GLMHFKJLMDP;

		public Action<uint> FLLFACFFEFA;

		public bool GEJNCOCBAIO;

		public bool FGAIOFJIJOA;

		public KNOKMELACEA()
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

	private uint FPFOLIDNJCA;

	private Action<uint> OANJBACECJJ;

	private bool JAIICBEMNOL;

	private bool NKIGDJLOPNJ;

	private readonly List<uint> GAKOCDPIKED = new List<uint>();

	private readonly List<uint> KDKMAHEGKNJ = new List<uint>();

	private ComScreenItemV2 JKIOEAEGBAP;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController CMKMNMPAKDE;

	private ScrollListChild EIOLKJPFNDD;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JKIOEAEGBAP?.MHEEICBDOEE();
		JKIOEAEGBAP = null;
		OANJBACECJJ = null;
	}

	private void AJCOOMFPMBK(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MLBKNFKLPMO mLBKNFKLPMO && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < KDKMAHEGKNJ.Count)
		{
			uint num = KDKMAHEGKNJ.get_Item(JFDBEBMJNEE);
			bool bOHIJNPKCBA = JAIICBEMNOL || NKIGDJLOPNJ;
			mLBKNFKLPMO.CAGMEAKDDDH(num, num == FPFOLIDNJCA, EHBFICGNFFB, bOHIJNPKCBA, NKIGDJLOPNJ, JAIICBEMNOL);
		}
	}

	private void GEDGBGODAJO()
	{
		KDKMAHEGKNJ.Clear();
		List<uint> list = ((JKIOEAEGBAP != null) ? (JKIOEAEGBAP.FNOOFEDENDP() as List<uint>) : null);
		if (list != null)
		{
			KDKMAHEGKNJ.AddRange(list);
		}
		else
		{
			KDKMAHEGKNJ.AddRange(GAKOCDPIKED);
		}
		if (!(CMKMNMPAKDE == null))
		{
			CMKMNMPAKDE.NDHGHLJMJKB = KDKMAHEGKNJ.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private void NPONELLBBMF(GameObject BPHHALPPCME)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (GDAFPBPJKPG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
			};
		}
		IEHMBOJDDEJ();
		GHIJHNBBEBK();
		GGDIOGELLHC();
	}

	private void EHBFICGNFFB(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP != 0 && GLMHFKJLMDP != FPFOLIDNJCA)
		{
			FPFOLIDNJCA = GLMHFKJLMDP;
			CMKMNMPAKDE?.OOBMAFNFHCM();
			OANJBACECJJ?.Invoke(GLMHFKJLMDP);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void OIPAOIIMKII(LoopGridViewItem FJBGLHBOJJI)
	{
		FJBGLHBOJJI.DMLAAAJAFLL = new MLBKNFKLPMO(FJBGLHBOJJI.HEBBAPGFALO);
	}

	private void GGDIOGELLHC()
	{
		if (NKIGDJLOPNJ)
		{
			MHJIIPMGNOD.NPPHPHFGKCL(GAKOCDPIKED);
		}
		else if (JAIICBEMNOL)
		{
			MHJIIPMGNOD.CIPIGCNMMOO(GAKOCDPIKED);
		}
		else
		{
			MHJIIPMGNOD.KOIDBCIOKCD(GAKOCDPIKED);
		}
		if (JKIOEAEGBAP != null)
		{
			JKIOEAEGBAP.ELJBEGGFCNM(GAKOCDPIKED);
		}
		GEDGBGODAJO();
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

	public NBDOLFOBKKP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KNOKMELACEA kNOKMELACEA)
		{
			FPFOLIDNJCA = kNOKMELACEA.GLMHFKJLMDP;
			OANJBACECJJ = kNOKMELACEA.FLLFACFFEFA;
			JAIICBEMNOL = kNOKMELACEA.GEJNCOCBAIO;
			NKIGDJLOPNJ = kNOKMELACEA.FGAIOFJIJOA;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GHIJHNBBEBK()
	{
		if (!(JKIOEAEGBAP != null) && !(EIOLKJPFNDD == null))
		{
			if (JAIICBEMNOL || NKIGDJLOPNJ)
			{
				JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.LOPCNGDNAHC(EIOLKJPFNDD.gameObject, GAKOCDPIKED, PCCDJODHHBP, MLLNNPOCEDM);
			}
			else
			{
				JKIOEAEGBAP = Singleton<NNHAJKKJGGJ>.Instance.JANLJCMLHAL(EIOLKJPFNDD.gameObject, GAKOCDPIKED, PCCDJODHHBP, MLLNNPOCEDM);
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IEHMBOJDDEJ()
	{
		if (!(CMKMNMPAKDE == null))
		{
			CMKMNMPAKDE.FNDPOPNPFMI = OIPAOIIMKII;
			CMKMNMPAKDE.PLPAJEHLGFB = AJCOOMFPMBK;
		}
	}

	private void PCCDJODHHBP()
	{
		GEDGBGODAJO();
	}
}

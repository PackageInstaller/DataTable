using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIJLJOLFOMF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DOFNKGAFBCF
	{
		public uint KJCIKGFCDEP;

		public bool BNECDDHBANN;

		public DOFNKGAFBCF(uint NAJIIMOICOE, bool EFDIEAOEGJM)
		{
			KJCIKGFCDEP = NAJIIMOICOE;
			BNECDDHBANN = EFDIEAOEGJM;
		}
	}

	private List<KGJMLFKNLBC> CPKAEMIMMKK = new List<KGJMLFKNLBC>();

	private DOFNKGAFBCF EHHNFOICBGI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EKLHLCICAGO;

	private ScrollListChild KAJIADBBMCL;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public MIJLJOLFOMF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is DOFNKGAFBCF dOFNKGAFBCF)
		{
			EHHNFOICBGI = dOFNKGAFBCF;
			foreach (uint item in LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(dOFNKGAFBCF.KJCIKGFCDEP).AEBGIGLHENM)
			{
				KGJMLFKNLBC dataById = LKPKEOCIFAI.NHEPBCBBAKP.GetDataById(item);
				CPKAEMIMMKK.Add(dataById);
			}
			CPKAEMIMMKK.Sort((KGJMLFKNLBC a, KGJMLFKNLBC b) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0005: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (3730321462u != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0013: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0013: Invalid branch target*/;
			});
		}
		else
		{
			Debug.LogError("传入关卡id错误！");
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = PMFPKGHKKNI;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		KAJIADBBMCL.PNIJEOPHBEE();
		foreach (KGJMLFKNLBC item in CPKAEMIMMKK)
		{
			DOHIHFJFJII dOHIHFJFJII = new DOHIHFJFJII(KAJIADBBMCL.JBJILGPFMHJ());
			dOHIHFJFJII.KJLHFCDEGEL(item, EHHNFOICBGI.KJCIKGFCDEP);
			if (!EHHNFOICBGI.BNECDDHBANN)
			{
				dOHIHFJFJII.JDODBAOFDOD(EFDIEAOEGJM: false);
			}
		}
	}
}

using CommonFrameWork;
using GF2.Message;

public class ELKGCCMHPPH : DNPPMBDEKAD
{
	protected override void PNOLCFCCOBC(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		if ((ILCDDLDDHCM as ALAEJLBAKAF).OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC())
		{
			Singleton<MessageSystemEx>.Instance.AddGlobalListener(210001u, IJPODGDABOP);
			JDMEEOAMAEI.GIHKAGKCKEL.FAHDBEACMNB();
			Singleton<MessageSystemEx>.Instance.SendMessage(DMPBPDCHMJC.ConnectSuc, null, null);
		}
	}

	public ELKGCCMHPPH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 146 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FNOOHJDLLME(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		}
		if ((int)/*Error near IL_0048: Stack underflow*/ != 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0049: Stack underflow*/- /*Error near IL_0049: Stack underflow*/;
		/*Error near IL_0049: Not a type handle*/;
	}

	protected override void OLNIFKIPHBG(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(DMPBPDCHMJC.LoginSuccess, IJPODGDABOP);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(DMPBPDCHMJC.LoginSuccess, IJPODGDABOP);
	}

	private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(DMPBPDCHMJC.LoginSuccess, IJPODGDABOP);
		JDMEEOAMAEI.GIHKAGKCKEL.PFJDKMCMFFE();
		OBOONDNMPED<FKJKFIBMODH>(JDMEEOAMAEI);
	}
}

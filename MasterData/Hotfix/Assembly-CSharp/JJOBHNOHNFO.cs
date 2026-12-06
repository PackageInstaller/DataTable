using CommonFrameWork;
using GF2.Message;

public class JJOBHNOHNFO : global::LKIEDBJHDOG<KKCKODPIGNM>
{
	protected global::HNKLHDJFJJL<KKCKODPIGNM> JDMEEOAMAEI;

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		JDMEEOAMAEI = FFFGAJGEOLP;
	}

	public JJOBHNOHNFO()
	{
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if ((double)/*Error near IL_0006: Stack underflow*/ > (double)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110049u, MMPCNCCIHJF);
	}

	protected virtual void MMPCNCCIHJF(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110049u, MMPCNCCIHJF);
	}
}

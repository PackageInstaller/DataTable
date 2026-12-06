using CommonFrameWork;
using GF2.Message;

public abstract class KBEABDFFONN : KBJFLCJLIIA
{
	protected bool JKIMFLEFELH;

	protected DJNKOKAJJMF FCAIJKDEKHF;

	private DNJBEJGCEKM FKDICALDCBC;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		EKEACOBDNCJ(PIHGHGCMMEA, out JKIMFLEFELH, out FCAIJKDEKHF);
		IFHCMLINJFP(OBNOPBOOFPD.Button, OBNOPBOOFPD.ReleaseSkill, OBNOPBOOFPD.ConfirmAndCancel, OBNOPBOOFPD.Camera);
		OGAHJJLDFAI.AGBEEOOHBFE(PIHGHGCMMEA.FCEENHGHECC, PIHGHGCMMEA.CCAGLCECIOB);
		OGAHJJLDFAI.FILMOOKAFFC(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.GPNEDNDNELJ, 0L);
		POPCJDFNNHP();
	}

	public static void EKEACOBDNCJ(KKLFNLOPMHB LJBGJCEBIFN, out bool FJAGDODEPDM, out DJNKOKAJJMF OFGKMCAMJFI)
	{
		FJAGDODEPDM = LJBGJCEBIFN.NOEBBFMPKNK && LJBGJCEBIFN.KKBJGAFJACP;
		OFGKMCAMJFI = LJBGJCEBIFN.CKOPNEMDMHG();
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		OGAHJJLDFAI.LDDOIIMINKN();
		if (PPDCFMMNJGJ == null || (!(PPDCFMMNJGJ is BKGPBKFHIBE) && !(PPDCFMMNJGJ is IDKCPCIGGPF) && !(PPDCFMMNJGJ is KBEABDFFONN)))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101179u, null);
		}
		CAIIBMFCNHO();
	}

	protected KBEABDFFONN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((byte)/*Error near IL_0003: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override bool NKNNCJMEECE()
	{
		HKGPJAKNMDP hKGPJAKNMDP = PIHGHGCMMEA.MPBKGMFCOOE;
		if (hKGPJAKNMDP == null)
		{
			return false;
		}
		return KBJFLCJLIIA.PJGLJMDKMNP(hKGPJAKNMDP.OHJJNCNJCCN.BJHIGAPDGBP);
	}
}

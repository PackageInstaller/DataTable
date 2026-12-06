using UnityEngine;

internal sealed class FKKJGDJFMGP : BOKOLBABACJ
{
	private const float CLKBJABKCON = 10f;

	private readonly NOIBENINIII DOELOLPEPAN;

	private readonly int FCJGAJJLPCL;

	private Vector3 LOOPJHIDKJN = Vector3.forward;

	private float NOAJBLMDPGO;

	private COAILNHLMOA CDMJIOCPNGE;

	private Vector3 MNMAOFHLGCD;

	private bool LAIPOFLLHFM;

	public bool KINOJJOCFGE => NOAJBLMDPGO > 0f;

	private COAILNHLMOA EPFMPHCHEAF()
	{
		if (!LGMDKHFJDCH.GKIJJKCAKBM(DOELOLPEPAN))
		{
			return null;
		}
		COAILNHLMOA aAPDEIGHAPB = DOELOLPEPAN.AAPDEIGHAPB;
		if (aAPDEIGHAPB == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] precise turn comp missing castId={FCJGAJJLPCL}" + "(退回低优先级面向请求,可能被准星压制)");
		}
		return aAPDEIGHAPB;
	}

	private void GHBMOGLGNPK()
	{
		bool flag = CDMJIOCPNGE != null;
		NOAJBLMDPGO = 0f;
		LAIPOFLLHFM = false;
		CDMJIOCPNGE = null;
		if (flag)
		{
			LGMDKHFJDCH.ENNNBLEBJKC(DOELOLPEPAN, "[Cutscene]");
			DOELOLPEPAN.OONPPDDLLNL?.CHBDNMMIKHP();
		}
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DOELOLPEPAN.OONPPDDLLNL == null)
		{
			return;
		}
		if (CDMJIOCPNGE == null)
		{
			if (!(NOAJBLMDPGO <= 0f))
			{
				NOAJBLMDPGO -= PHLIBECGKMO;
				DOELOLPEPAN.OONPPDDLLNL.LAJJFAHLDBI(LOOPJHIDKJN, BEDJEKGHIAN.MoveHeading);
			}
			return;
		}
		NOAJBLMDPGO -= PHLIBECGKMO;
		DOELOLPEPAN.OONPPDDLLNL.MPJNAMEADEC();
		if (!LAIPOFLLHFM)
		{
			CDMJIOCPNGE.CMEHAGHHBEE(MNMAOFHLGCD);
			LAIPOFLLHFM = CDMJIOCPNGE.PMKEJAGAGAG;
			if (!LAIPOFLLHFM && NOAJBLMDPGO <= 0f)
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] face segment not accepted castId={FCJGAJJLPCL}" + $" stalled={CDMJIOCPNGE.OJICPHLICCN}(时限内没能起段,多半不在站立态)");
				GHBMOGLGNPK();
			}
		}
		else if (!CDMJIOCPNGE.PMKEJAGAGAG)
		{
			GHBMOGLGNPK();
		}
	}

	public bool Start(Vector3 MHDKOBCLCNH, float MKLGCENPBKL)
	{
		if (DOELOLPEPAN.OONPPDDLLNL.LHCFKNEOEBI)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] face ignored castId={FCJGAJJLPCL}, entity has lock target");
		}
		LOOPJHIDKJN = MHDKOBCLCNH;
		NOAJBLMDPGO = ((MKLGCENPBKL > 0f) ? MKLGCENPBKL : 0.2f);
		LAIPOFLLHFM = false;
		CDMJIOCPNGE = EPFMPHCHEAF();
		if (CDMJIOCPNGE != null)
		{
			MNMAOFHLGCD = DOELOLPEPAN.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).NNIKPDKALCI + MHDKOBCLCNH * 10f;
			CDMJIOCPNGE.NBDKKFDCFAP();
			return true;
		}
		DOELOLPEPAN.OONPPDDLLNL.LAJJFAHLDBI(LOOPJHIDKJN, BEDJEKGHIAN.MoveHeading);
		return true;
	}

	public void OOAKAOGIKNM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	public FKKJGDJFMGP(NOIBENINIII DKCCIKDMMLJ, int PPOBNPLCMNF)
	{
		DOELOLPEPAN = DKCCIKDMMLJ;
		FCJGAJJLPCL = PPOBNPLCMNF;
	}

	public void OFCHJEBIIKP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}
}

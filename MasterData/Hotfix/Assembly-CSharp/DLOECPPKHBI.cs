using System;

public sealed class DLOECPPKHBI : AFEKPIAMADN
{
	private readonly GMFPCIJEOHH DFNIDPIHCDI;

	private Action CPICDFMBJFJ;

	private uint CKEJBIEHDME;

	private bool LCECPIAMKOL;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void DANNJKEKLGK()
	{
		if (LCECPIAMKOL)
		{
			LCECPIAMKOL = false;
			INDCODIBHHM.CPBCCELOMJJ?.MODICEEOPPK(DFNIDPIHCDI);
		}
		CPICDFMBJFJ = null;
		CKEJBIEHDME = 0u;
		PBNHHKPHGCM = false;
	}

	private void MGKGKLHBNBM()
	{
		if (!PBNHHKPHGCM)
		{
			PBNHHKPHGCM = true;
			CPICDFMBJFJ?.Invoke();
		}
	}

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		if (!(FJOHFBDLKDH is NKDAFKBLDFO { NKADKGAMLLJ: not 0u } nKDAFKBLDFO) || KEGENMJFJPG == null)
		{
			return false;
		}
		INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
		if (iNDCODIBHHM == null)
		{
			return false;
		}
		CPICDFMBJFJ = KEGENMJFJPG;
		CKEJBIEHDME = nKDAFKBLDFO.NKADKGAMLLJ;
		PBNHHKPHGCM = false;
		LCECPIAMKOL = iNDCODIBHHM.BKLNOBHICGJ(DFNIDPIHCDI);
		if (!LCECPIAMKOL)
		{
			CPICDFMBJFJ = null;
			CKEJBIEHDME = 0u;
			return false;
		}
		if (!iNDCODIBHHM.IFJABGMAMOB(CKEJBIEHDME))
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} volume trigger not in level data id={1}", "[DarKovGuide]", CKEJBIEHDME) + "(本局数据里没有这个触发器,该步只能等超时收场,请核对触发器编号与关卡难度)");
		}
		if (iNDCODIBHHM.HCAOBPFNMBD(CKEJBIEHDME, AKCIELFCDEF: true))
		{
			MGKGKLHBNBM();
		}
		return true;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
	}

	private void GADGPIKLDGC(in CFAJBBPKGDM KIEJJIILIIG)
	{
		if (PBNHHKPHGCM || KIEJJIILIIG.APDEAGJFCDI != HLLKLCIIBHM.Enter || KIEJJIILIIG.NKADKGAMLLJ != CKEJBIEHDME)
		{
			return;
		}
		try
		{
			MGKGKLHBNBM();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} volume trigger cond fire failed id={1} err={2}", "[DarKovGuide]", CKEJBIEHDME, arg));
		}
	}

	public DLOECPPKHBI()
	{
		DFNIDPIHCDI = GADGPIKLDGC;
	}
}

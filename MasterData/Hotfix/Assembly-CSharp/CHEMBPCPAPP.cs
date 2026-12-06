public class CHEMBPCPAPP
{
	private CNOMCNBIMLM CMOMJIMIAKG;

	private float CDOHKIAFEGL;

	private float EHDAFGOPKDP;

	private PNKPLPEDDHN FPNGBOOAMBJ;

	private bool MPKBDMAKDDD;

	public CHEMBPCPAPP()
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

	public void Update(float PHLIBECGKMO)
	{
		if (MPKBDMAKDDD && !(CMOMJIMIAKG.JGFNHHDNODL <= 0f))
		{
			BDGOBAFKCCH(PHLIBECGKMO);
			if (CMOMJIMIAKG.OJCCLPHJJGB == CDHAMPMCLMA.TimeTick && CDOHKIAFEGL < 0f)
			{
				GBHAOOAIMGA(CMOMJIMIAKG);
				CDOHKIAFEGL = CMOMJIMIAKG.JGFNHHDNODL;
			}
			if (EHDAFGOPKDP < 0f && !CMOMJIMIAKG.IFLDBOGBBOH)
			{
				CIHOBLAFLGL();
			}
		}
	}

	public void DHANMJGGAFN()
	{
		CIHOBLAFLGL();
	}

	public bool LPGHBBNLIFA(uint NDJODELPCEN, PNKPLPEDDHN FEEFMPNHIOM)
	{
		CMOMJIMIAKG = MBMHEBMFAKI(NDJODELPCEN);
		FPNGBOOAMBJ = FEEFMPNHIOM;
		JGNKFEFKGBE();
		return true;
	}

	private void JGNKFEFKGBE()
	{
		EHDAFGOPKDP = 0f;
		CDOHKIAFEGL = 0f;
	}

	public bool Start()
	{
		EHDAFGOPKDP = CMOMJIMIAKG.MALDOJMNMGC;
		MPKBDMAKDDD = true;
		if (CMOMJIMIAKG.HCPFHJMLLAD)
		{
			GBHAOOAIMGA(CMOMJIMIAKG);
		}
		return true;
	}

	private void BDGOBAFKCCH(float PHLIBECGKMO)
	{
		EHDAFGOPKDP -= PHLIBECGKMO;
		CDOHKIAFEGL -= PHLIBECGKMO;
	}

	private void GBHAOOAIMGA(CNOMCNBIMLM EEGFNGBFDDE)
	{
		_ = FPNGBOOAMBJ.LNFNEMEPAHK;
		switch (FPNGBOOAMBJ.JMPIFFCAGBG)
		{
		case GKDPHOGMCGO.StoneDamage:
		case GKDPHOGMCGO.BossDamage:
		case GKDPHOGMCGO.NormalEnemyDamage:
		case GKDPHOGMCGO.EliteEnemyDamage:
			return;
		}
		_ = 20;
	}

	public void CIHOBLAFLGL()
	{
		JGNKFEFKGBE();
		MPKBDMAKDDD = false;
	}

	private CNOMCNBIMLM MBMHEBMFAKI(uint NDJODELPCEN)
	{
		return new CNOMCNBIMLM
		{
			IFLDBOGBBOH = true
		};
	}
}

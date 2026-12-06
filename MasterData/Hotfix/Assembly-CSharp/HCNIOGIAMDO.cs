using System;

public sealed class HCNIOGIAMDO : AFEKPIAMADN
{
	private Action CPICDFMBJFJ;

	private float DCBLFDOEMPP;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK => true;

	public void DANNJKEKLGK()
	{
		CPICDFMBJFJ = null;
		PBNHHKPHGCM = false;
		DCBLFDOEMPP = 0f;
	}

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		if (KEGENMJFJPG == null)
		{
			return false;
		}
		CPICDFMBJFJ = KEGENMJFJPG;
		PBNHHKPHGCM = false;
		DCBLFDOEMPP = (FJOHFBDLKDH as PFKMGMCEJDE)?.KMFCLAKKFKB ?? 0f;
		return true;
	}

	public HCNIOGIAMDO()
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

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (!PBNHHKPHGCM && CPICDFMBJFJ != null)
		{
			DCBLFDOEMPP -= MDIJHOFAPFM;
			if (!(DCBLFDOEMPP > 0f))
			{
				PBNHHKPHGCM = true;
				CPICDFMBJFJ();
			}
		}
	}
}

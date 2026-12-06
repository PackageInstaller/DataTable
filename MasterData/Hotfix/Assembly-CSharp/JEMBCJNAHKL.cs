using GF2.FixedMath;

internal sealed class JEMBCJNAHKL
{
	private bool OMKGMCMDKHP;

	private uint IBCNGGDIPOE;

	private fixV3 CBJFKCCEMBP;

	private long MPACKHKBHHO;

	public void GGMBBFPLMHH()
	{
		OMKGMCMDKHP = false;
		MPACKHKBHHO = 0L;
	}

	public JEMBCJNAHKL()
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

	public bool BICCMEBFAFG(ENDHLKKDEPG JDNMKPCKAOB, EECGILIAIAN FBDAJJHBKAD, fixV3 IEELGIJIDAL, out bool DOLFEIIDMNJ)
	{
		DOLFEIIDMNJ = false;
		if (!FBDAJJHBKAD.NFDOOEAOOFL(IEELGIJIDAL))
		{
			GGMBBFPLMHH();
			return false;
		}
		long num = JDNMKPCKAOB.KFFDPKCLPJH?.CNFHLMJFGAJ() ?? 0;
		JCJMHEMIFHC jCJMHEMIFHC = FBDAJJHBKAD.NNFNCNGPHEF();
		if (OMKGMCMDKHP && jCJMHEMIFHC.JHOFKPPGHHH == IBCNGGDIPOE && (jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Failed || jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Cancelled))
		{
			OMKGMCMDKHP = false;
			MPACKHKBHHO = num + (JDNMKPCKAOB.KFFDPKCLPJH?.OGFJJJNPFAM() ?? 0);
		}
		if (num < MPACKHKBHHO)
		{
			return true;
		}
		if (OMKGMCMDKHP && jCJMHEMIFHC.JHOFKPPGHHH == IBCNGGDIPOE && fixV3.DPCKPIFHMEG(IEELGIJIDAL, CBJFKCCEMBP) && (jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Running || jCJMHEMIFHC.BFNMHCFDELN == BPLEJPNMLDF.Suspended))
		{
			DOLFEIIDMNJ = true;
			return true;
		}
		DOLFEIIDMNJ = FBDAJJHBKAD.LIALFFGMDJG(IEELGIJIDAL);
		if (DOLFEIIDMNJ)
		{
			OMKGMCMDKHP = true;
			CBJFKCCEMBP = IEELGIJIDAL;
			IBCNGGDIPOE = FBDAJJHBKAD.NNFNCNGPHEF().JHOFKPPGHHH;
		}
		else
		{
			OMKGMCMDKHP = false;
			MPACKHKBHHO = num + (JDNMKPCKAOB.KFFDPKCLPJH?.OGFJJJNPFAM() ?? 0);
		}
		return true;
	}
}

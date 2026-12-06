using GF2.FixedMath;
using UnityEngine;

public abstract class KHGDGOBIDBF : ALGKEBNCLDD
{
	protected KHGDGOBIDBF()
	{
		//IL_0007: Expected I4, but got I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((uint)checked((ulong)/*Error near IL_0003: Stack underflow*/))
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	protected void PJCPPCJMKCM(Vector3 AFEANGCIHIP)
	{
		if (GIHKAGKCKEL == null)
		{
			return;
		}
		GIHKAGKCKEL.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(AFEANGCIHIP.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
		JKALMNLNOGN dCNCKLOKFJM = JKALMNLNOGN.MoveStateWalk;
		IKGIAKKDHIC iKGIAKKDHIC = GIHKAGKCKEL.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC != null)
		{
			if (iKGIAKKDHIC.HMJGALHBBFB("IsRoll"))
			{
				dCNCKLOKFJM = JKALMNLNOGN.MoveStateRoll;
			}
			else if (iKGIAKKDHIC.HMJGALHBBFB("IsRun"))
			{
				dCNCKLOKFJM = JKALMNLNOGN.MoveStateRun;
			}
		}
		IFDFPIGHBAG.AOENIADPBDK(GIHKAGKCKEL.EJNJEKKMDMC, GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI, GIHKAGKCKEL.COAJIAIFHLN.GKNDENADGJN, dCNCKLOKFJM);
		GIHKAGKCKEL.DIMLPEDMIBI.KCIBLBOIOAI?.MFOBBBPJCLH();
	}
}

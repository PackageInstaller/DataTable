using System;
using UnityEngine;

public class CMHBKLOIELE : EJPIMCCPBIG
{
	protected override bool KBGKGKBDINO => true;

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool IAEAODFINFO(EBKGDBLBDCA JDNMKPCKAOB, OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		MPNHJMNFAHM mPNHJMNFAHM = OHLLHOPBMBI.GDCJCCBNPEO;
		if (mPNHJMNFAHM == null)
		{
			return false;
		}
		switch (mPNHJMNFAHM.MAAHNFPPCKM)
		{
		case MPNHJMNFAHM.BBIAGMADCNB.MAFOAABCPDG.Teleport:
		case MPNHJMNFAHM.BBIAGMADCNB.MAFOAABCPDG.Unstuck:
		{
			Vector3 nDJJHOAGHHO = NBFEICPABGC.GHLNHNCEAKO(mPNHJMNFAHM.BMPKMJAHGJB);
			PHAMBNPEHFF.DGONAJCENOE();
			LKLNFIHAGDG.OONADBGAAEP(nDJJHOAGHHO);
			break;
		}
		case MPNHJMNFAHM.BBIAGMADCNB.MAFOAABCPDG.TeleportElevator:
		case MPNHJMNFAHM.BBIAGMADCNB.MAFOAABCPDG.TeleportHook:
			ICGIBJMKKJL.JDBICMFCDPD($"[ElevatorProbe] player_pos reason={mPNHJMNFAHM.MAAHNFPPCKM} pos={NBFEICPABGC.GHLNHNCEAKO(mPNHJMNFAHM.BMPKMJAHGJB)} dropped by client");
			break;
		default:
		{
			Vector3 vector = NBFEICPABGC.GHLNHNCEAKO(mPNHJMNFAHM.BMPKMJAHGJB);
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK?.AGKLHECLKBL;
			if (mPNHJMNFAHM.MAAHNFPPCKM != MPNHJMNFAHM.BBIAGMADCNB.MAFOAABCPDG.Pullback || (!PHAMBNPEHFF.LCDJDFJODNE(nOIBENINIII, vector, JDNMKPCKAOB.LAKGGGOJHBC) && (nOIBENINIII == null || nOIBENINIII.FEFHBDAHJNK?.HLPEHODEAKL != true)))
			{
				DMAIBPDOCDD.NCNAIGCOEIB.HGOIOJFNDAM(vector);
			}
			break;
		}
		case MPNHJMNFAHM.BBIAGMADCNB.MAFOAABCPDG.UpDownElevator:
			break;
		}
		return true;
	}

	public CMHBKLOIELE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}

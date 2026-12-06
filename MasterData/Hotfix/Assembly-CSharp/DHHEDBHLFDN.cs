using System.Collections.Generic;
using UnityEngine;

public class DHHEDBHLFDN : CCHFMCOLAPB
{
	public DHHEDBHLFDN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	public override void DGFCIHCNDKP(NOIBENINIII IEELGIJIDAL)
	{
		if (IEELGIJIDAL.NPNJFEFMCEN == null || BLFOEJILJML == null || BLFOEJILJML.OHONBAIHFMB.Count < 3)
		{
			return;
		}
		uint jDIOPLGDMBD = (uint)INPCDELNIBI(0);
		int num = INPCDELNIBI(1);
		int num2 = 0;
		switch (num)
		{
		default:
			return;
		case 1:
		{
			GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
			if (gMHPHGGHCAL == null || DMAIBPDOCDD.GAFFGBIKDFN == null || IEELGIJIDAL.COAJIAIFHLN == null || IEELGIJIDAL.GMFACDDDBBA == null || INPCDELNIBI(2) < 0)
			{
				return;
			}
			FPHGDKJCODL fPHGDKJCODL = new FPHGDKJCODL(IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI, Vector3.zero, (float)INPCDELNIBI(2) * 0.01f);
			BPEKNADFHBE bPEKNADFHBE = new BPEKNADFHBE(IEELGIJIDAL.GMFACDDDBBA.PMNKNAAFMAO, OKLEGBDCMAB: true)
			{
				APPDBAJLLFG = GKLICMGGPHN.Hostile
			};
			List<NOIBENINIII> PLDNADKNAIA = new List<NOIBENINIII>();
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.UnitCharacter, ref PLDNADKNAIA, fPHGDKJCODL, bPEKNADFHBE);
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref PLDNADKNAIA, fPHGDKJCODL, bPEKNADFHBE);
			foreach (NOIBENINIII item in PLDNADKNAIA)
			{
				if (item != null && item != IEELGIJIDAL && !item.PCEENLDJAOB && !item.OOKDOHDEFMC)
				{
					num2++;
				}
			}
			break;
		}
		case 2:
		{
			int num3 = INPCDELNIBI(2);
			if (num3 != 1 && num3 != 2)
			{
				return;
			}
			num2 = IEELGIJIDAL.NPNJFEFMCEN.DONMHMNHKMO((uint)num3);
			break;
		}
		}
		IEELGIJIDAL.NPNJFEFMCEN.HGAEIPJKLKM(jDIOPLGDMBD, num2);
	}
}

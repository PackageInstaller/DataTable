using System.Collections.Generic;
using InputSystem;
using UnityEngine.UI;

public class LLIOGMBCJBB : HICEPFFNLBI
{
	private GFKey[] FCJOBPPFALO;

	private NOLAKFMHDBG[] OFFIIEPHGHO;

	public LLIOGMBCJBB()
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

	public void OONPKLNIDAK()
	{
		NOLAKFMHDBG[] oFFIIEPHGHO = OFFIIEPHGHO;
		foreach (NOLAKFMHDBG mGECHKNIMJO in oFFIIEPHGHO)
		{
			DMAIBPDOCDD.GFKELAFAJHE.HEEJBBBGNNC(mGECHKNIMJO);
		}
	}

	public void GDCNKNLNPAN(AKEDJNAPMFM MPAEEPBKAFK)
	{
		FCJOBPPFALO = MPAEEPBKAFK.MEEDMDMIPFM.GetComponentsInChildren<GFKey>(includeInactive: true);
		if (FCJOBPPFALO != null && FCJOBPPFALO.Length != 0)
		{
			OFFIIEPHGHO = new NOLAKFMHDBG[FCJOBPPFALO.Length];
			for (int i = 0; i < FCJOBPPFALO.Length; i++)
			{
				GFKey gFKey = FCJOBPPFALO[i];
				GFButton component = gFKey.GetComponent<GFButton>();
				NOLAKFMHDBG nOLAKFMHDBG = new NOLAKFMHDBG(gFKey.key, gFKey.triggerType, component);
				OFFIIEPHGHO[i] = nOLAKFMHDBG;
				DMAIBPDOCDD.GFKELAFAJHE.LFNNAENJADC(nOLAKFMHDBG);
			}
		}
	}

	public void JHPBPHNNDNB(bool NMBFAHLNFFF, HashSet<int> BCDLGENOHEG = null)
	{
		NOLAKFMHDBG[] oFFIIEPHGHO = OFFIIEPHGHO;
		for (int i = 0; i < oFFIIEPHGHO.Length; i++)
		{
			oFFIIEPHGHO[i].JEKKLONAJKK = NMBFAHLNFFF;
		}
	}
}

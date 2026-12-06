using System;

public class PCLFPOFBNBK : EJPIMCCPBIG
{
	public PCLFPOFBNBK()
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
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		JODOAFIJDNH jODOAFIJDNH = OHLLHOPBMBI.HMBPEJCKNME;
		if (pEMFKELGDOC == null || jODOAFIJDNH == null)
		{
			AEPOKFJNPED.IICDOJCGMGG("aoi-system-or-data-null", 0u, 0u, 0u, 0u);
			return false;
		}
		int num = 0;
		int num2 = 0;
		if (jODOAFIJDNH.NENHHLCOHPF.Count > 0)
		{
			for (int i = 0; i < jODOAFIJDNH.NENHHLCOHPF.Count; i++)
			{
				JODOAFIJDNH.NCNPNDHFIFO.JHDGAIGLBCA jHDGAIGLBCA = jODOAFIJDNH.NENHHLCOHPF[i];
				if (jHDGAIGLBCA == null)
				{
					num2++;
				}
				else if (pEMFKELGDOC.HJCKBFPMAIA(jHDGAIGLBCA).DECAHODEMEC != 0)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		AEPOKFJNPED.EGDEEBABGIP(jODOAFIJDNH, num, num2);
		return true;
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}

using System.Collections.Generic;

public static class HIEOOCFENIC
{
	public static object CPHAJOBJLKL(ALDBIFAFCBA GMIPMGAEFIL)
	{
		if (GMIPMGAEFIL == null)
		{
			return null;
		}
		object obj = CPHAJOBJLKL(GMIPMGAEFIL.BJHCINKIEBB, GMIPMGAEFIL.BJHIGAPDGBP);
		if (obj is MNCGBMBKFPH mNCGBMBKFPH)
		{
			mNCGBMBKFPH.OFLOFCKFJDM(GMIPMGAEFIL);
		}
		else if (obj is HEPGNBJCPGC hEPGNBJCPGC)
		{
			hEPGNBJCPGC.OFLOFCKFJDM(GMIPMGAEFIL);
		}
		else if (obj is PHJELCIFNDC pHJELCIFNDC)
		{
			pHJELCIFNDC.OFLOFCKFJDM(GMIPMGAEFIL);
		}
		else if (obj is FJMDJCBCFCA fJMDJCBCFCA)
		{
			fJMDJCBCFCA.OFLOFCKFJDM(GMIPMGAEFIL);
		}
		return obj;
	}

	public static object CPHAJOBJLKL(OOKAFHJKHIG NLNIODAMACF, uint IHCHOJFOAAJ)
	{
		return NLNIODAMACF switch
		{
			OOKAFHJKHIG.Regular => (object)new MNCGBMBKFPH(IHCHOJFOAAJ), 
			OOKAFHJKHIG.Outfit => new HEPGNBJCPGC(IHCHOJFOAAJ), 
			OOKAFHJKHIG.LobbyGameplay => new PHJELCIFNDC(IHCHOJFOAAJ), 
			OOKAFHJKHIG.LobbyAppearance => new FJMDJCBCFCA(IHCHOJFOAAJ), 
			_ => null, 
		};
	}

	public static List<object> BEGPLNGBNIE(IList<ALDBIFAFCBA> EGDBNFCGDDA)
	{
		List<object> list = new List<object>();
		if (EGDBNFCGDDA == null)
		{
			return list;
		}
		foreach (ALDBIFAFCBA EGDBNFCGDDum in EGDBNFCGDDA)
		{
			object obj = CPHAJOBJLKL(EGDBNFCGDDum);
			if (obj != null)
			{
				list.Add(obj);
			}
		}
		return list;
	}
}

using System.Collections.Generic;

public sealed class ONDKGBNKJLO
{
	private MFKHBIPFIKJ IBLMCCDKNNN;

	private bool OCHLCMLIKNL;

	public bool ENOAAPCJDNH => OCHLCMLIKNL;

	public MFKHBIPFIKJ FNDBMKBNELO => IBLMCCDKNNN;

	public bool MLOGMAKDOEA(MFKHBIPFIKJ JJHIEGJDPCP, IList<OFJDAIFPGKK> CALELGLPLBN)
	{
		if (CALELGLPLBN == null)
		{
			return false;
		}
		for (int i = 0; i < CALELGLPLBN.Count; i++)
		{
			if (CALELGLPLBN.get_Item(i).OMLJOLDNBOE.Equals(JJHIEGJDPCP))
			{
				IBLMCCDKNNN = JJHIEGJDPCP;
				OCHLCMLIKNL = true;
				return true;
			}
		}
		return false;
	}

	public int CDNHHGCEBPD(IList<OFJDAIFPGKK> CALELGLPLBN)
	{
		if (!OCHLCMLIKNL || CALELGLPLBN == null)
		{
			return -1;
		}
		for (int i = 0; i < CALELGLPLBN.Count; i++)
		{
			if (CALELGLPLBN.get_Item(i).OMLJOLDNBOE.Equals(IBLMCCDKNNN))
			{
				return i;
			}
		}
		return -1;
	}

	public ONDKGBNKJLO()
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

	public void JEHMKBCOFCE(IList<OFJDAIFPGKK> CALELGLPLBN)
	{
		if (CALELGLPLBN == null || CALELGLPLBN.Count == 0)
		{
			OCHLCMLIKNL = false;
			IBLMCCDKNNN = default;
			return;
		}
		if (OCHLCMLIKNL)
		{
			for (int i = 0; i < CALELGLPLBN.Count; i++)
			{
				if (CALELGLPLBN.get_Item(i).OMLJOLDNBOE.Equals(IBLMCCDKNNN))
				{
					return;
				}
			}
		}
		IBLMCCDKNNN = CALELGLPLBN.get_Item(0).OMLJOLDNBOE;
		OCHLCMLIKNL = true;
	}
}

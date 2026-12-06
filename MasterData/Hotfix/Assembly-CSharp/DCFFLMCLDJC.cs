using System.Collections.Generic;

internal static class DCFFLMCLDJC
{
	private struct DFEOEBOGHKI
	{
		public bool EBJAOEJNLKB;

		public bool KELAGKMBLLE;

		public float LHHNLIMKJJO;
	}

	private static readonly Dictionary<uint, DFEOEBOGHKI> PFHMLBKNBGC = new Dictionary<uint, DFEOEBOGHKI>();

	public static bool PIGCDDBPIIE(uint FJLPDJOIEAI, out bool NFNPHJMKDHO, out bool PNPKGJGDIMB)
	{
		NFNPHJMKDHO = false;
		PNPKGJGDIMB = false;
		if (!PFHMLBKNBGC.TryGetValue(FJLPDJOIEAI, out var value))
		{
			return false;
		}
		if (OMHIICNDGBA.FJGEBJEBPJG - value.LHHNLIMKJJO > 10f)
		{
			PFHMLBKNBGC.Remove(FJLPDJOIEAI);
			return false;
		}
		NFNPHJMKDHO = value.EBJAOEJNLKB;
		PNPKGJGDIMB = value.KELAGKMBLLE;
		return true;
	}

	public static void GAKLGGPEFNO(uint FJLPDJOIEAI, bool NFNPHJMKDHO, bool PNPKGJGDIMB)
	{
		PFHMLBKNBGC.set_Item(FJLPDJOIEAI, new DFEOEBOGHKI
		{
			EBJAOEJNLKB = NFNPHJMKDHO,
			KELAGKMBLLE = PNPKGJGDIMB,
			LHHNLIMKJJO = OMHIICNDGBA.FJGEBJEBPJG
		});
	}
}

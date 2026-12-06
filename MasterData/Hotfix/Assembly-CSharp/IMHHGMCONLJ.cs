using System;
using System.Collections.Generic;

public class IMHHGMCONLJ : IBOIEAAPEMO
{
	private readonly Dictionary<string, string> KAKDJHEOMII = new Dictionary<string, string>(StringComparer.Ordinal);

	public void FEFCMDCNIAL(string HCABKPDFIFA, string MCKHOKCGENJ)
	{
		if (!string.IsNullOrEmpty(HCABKPDFIFA))
		{
			KAKDJHEOMII.set_Item(HCABKPDFIFA, MCKHOKCGENJ);
		}
	}

	public int GMBACJEEACH(string HCABKPDFIFA, out string MCKHOKCGENJ)
	{
		MCKHOKCGENJ = null;
		if (string.IsNullOrEmpty(HCABKPDFIFA))
		{
			return -1;
		}
		if (!KAKDJHEOMII.TryGetValue(HCABKPDFIFA, out MCKHOKCGENJ))
		{
			return -1;
		}
		return 0;
	}
}

using System.Collections.Generic;

public static class BEELPPBHJAN
{
	private static Dictionary<uint, OEAKONFIJEA> ONBLOJKIJNG = new Dictionary<uint, OEAKONFIJEA>();

	public static OEAKONFIJEA HCNACLAIJAB(uint NDGCPMPCFKO, string BBMDGOECGMH)
	{
		if (!ONBLOJKIJNG.TryGetValue(NDGCPMPCFKO, out var value))
		{
			value = new OEAKONFIJEA();
			value.JOELGOHJOJF(NDGCPMPCFKO, BBMDGOECGMH);
			ONBLOJKIJNG.Add(NDGCPMPCFKO, value);
		}
		return value;
	}

	public static void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<uint, OEAKONFIJEA> item in ONBLOJKIJNG)
		{
			item.Value.NIJCKENBIHJ();
		}
		ONBLOJKIJNG.Clear();
	}

	public static OEAKONFIJEA HCNACLAIJAB(MICJOAPKCJA GNKAODFEONK)
	{
		OEAKONFIJEA oEAKONFIJEA = new OEAKONFIJEA();
		oEAKONFIJEA.DAOBBNKODPM(GNKAODFEONK);
		return oEAKONFIJEA;
	}
}

using System.Collections.Generic;

public class OIHDMAPBOKF
{
	public readonly bool LOILLEENKPO;

	public readonly List<uint> HBEIGOCJICD;

	public readonly bool BEFFLFELOMJ;

	public OIHDMAPBOKF(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length == 2;
		if (!LOILLEENKPO)
		{
			return;
		}
		HBEIGOCJICD = new List<uint>();
		string[] array = NDICKOOIFJM[0].Split(FOLNGIKNDAM.CKOIMEADDLI);
		foreach (string s in array)
		{
			LOILLEENKPO |= uint.TryParse(s, out var result);
			if (LOILLEENKPO)
			{
				HBEIGOCJICD.Add(result);
			}
		}
		LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out var result2);
		if (LOILLEENKPO)
		{
			BEFFLFELOMJ = result2 == 1;
		}
	}
}

using System;
using System.Collections.Generic;

public class KKMDDFGHOOM
{
	public readonly bool LOILLEENKPO;

	public readonly ulong GJIKBDMDBJE;

	public readonly uint[] JPPLBGJJGFP;

	public readonly int KFFFOLPGEBE;

	public readonly int PLOJGEPEHHL;

	public KKMDDFGHOOM(string[] NDICKOOIFJM)
	{
		JPPLBGJJGFP = Array.Empty<uint>();
		LOILLEENKPO = NDICKOOIFJM.Length >= 4;
		if (!LOILLEENKPO)
		{
			return;
		}
		LOILLEENKPO |= ulong.TryParse(NDICKOOIFJM[0], out GJIKBDMDBJE);
		if (!string.IsNullOrEmpty(NDICKOOIFJM[1]))
		{
			string[] array = NDICKOOIFJM[1].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			List<uint> list = new List<uint>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				if (uint.TryParse(array[i], out var result) && result != 0)
				{
					list.Add(result);
				}
			}
			JPPLBGJJGFP = list.ToArray();
		}
		LOILLEENKPO |= int.TryParse(NDICKOOIFJM[2], out KFFFOLPGEBE);
		LOILLEENKPO |= int.TryParse(NDICKOOIFJM[3], out PLOJGEPEHHL);
	}
}

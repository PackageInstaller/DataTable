using System;
using System.Collections.Generic;
using System.Linq;

public sealed class PDGLLIJPKPE<TEnum> where TEnum : Enum
{
	private readonly HashSet<TEnum> NJKAJEKIGBA = new HashSet<TEnum>();

	public int PLOJGEPEHHL => NJKAJEKIGBA.Count;

	public void NIJCKENBIHJ()
	{
		NJKAJEKIGBA.Clear();
	}

	public bool DDFFPKBKAHM(TEnum OLPJCDCCCHI)
	{
		return NJKAJEKIGBA.Remove(OLPJCDCCCHI);
	}

	public bool LIHJJMOOKNP(IEnumerable<TEnum> BIHOOBHOMMJ)
	{
		return BIHOOBHOMMJ.All(NJKAJEKIGBA.Contains);
	}

	public void LLDGDONDDKF(IEnumerable<TEnum> BIHOOBHOMMJ)
	{
		foreach (TEnum item in BIHOOBHOMMJ)
		{
			NJKAJEKIGBA.Remove(item);
		}
	}

	public bool HHMAJHLPDKB(TEnum OLPJCDCCCHI)
	{
		return NJKAJEKIGBA.Add(OLPJCDCCCHI);
	}

	public bool NDHJEKJOCFM(IEnumerable<TEnum> BIHOOBHOMMJ)
	{
		return BIHOOBHOMMJ.Any(NJKAJEKIGBA.Contains);
	}

	public void GBHGGKAAIPN(IEnumerable<TEnum> BIHOOBHOMMJ)
	{
		foreach (TEnum item in BIHOOBHOMMJ)
		{
			NJKAJEKIGBA.Add(item);
		}
	}

	public bool IJPBNGKKNBN(TEnum OLPJCDCCCHI)
	{
		return NJKAJEKIGBA.Contains(OLPJCDCCCHI);
	}
}

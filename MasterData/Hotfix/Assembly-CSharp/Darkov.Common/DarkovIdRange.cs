using System;

namespace Darkov.Common;

[Serializable]
public class DarkovIdRange
{
	public uint suffixMin = 1u;

	public uint suffixMax = 9999u;

	public uint KCGEGMEPLEN(uint FGCDHKJGEDK)
	{
		return FGCDHKJGEDK % 10000;
	}

	public bool AOCJENALMAO(uint NGKJKFEJOLI)
	{
		if (NGKJKFEJOLI >= suffixMin)
		{
			return NGKJKFEJOLI <= suffixMax;
		}
		return false;
	}

	public bool GNAENAJFAHP(uint FGCDHKJGEDK)
	{
		uint nGKJKFEJOLI = KCGEGMEPLEN(FGCDHKJGEDK);
		return AOCJENALMAO(nGKJKFEJOLI);
	}

	public bool AFFJPPPMDLD()
	{
		if (suffixMin == 0)
		{
			return false;
		}
		if (suffixMax == 0)
		{
			return false;
		}
		if (suffixMin > suffixMax)
		{
			return false;
		}
		if (suffixMax > 9999)
		{
			return false;
		}
		return true;
	}

	public uint EKDDBBEOPGH(uint NAJIIMOICOE, uint NGKJKFEJOLI)
	{
		return NAJIIMOICOE * 10000 + NGKJKFEJOLI;
	}
}

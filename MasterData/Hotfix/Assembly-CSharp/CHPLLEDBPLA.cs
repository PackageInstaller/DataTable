using System.Collections.Generic;

public sealed class CHPLLEDBPLA : NPNMHECBEOO
{
	private readonly HashSet<uint> KONGIPNIFJK = new HashSet<uint>();

	public void GMAAODLDPNI(uint PBKALMJHNED)
	{
		KONGIPNIFJK.Remove(PBKALMJHNED);
	}

	public bool IDHNKHMOEHN(uint PBKALMJHNED)
	{
		if (PBKALMJHNED != 0)
		{
			return KONGIPNIFJK.Add(PBKALMJHNED);
		}
		return false;
	}

	public bool FNLGCMJABCJ(uint PBKALMJHNED)
	{
		if (PBKALMJHNED != 0)
		{
			return KONGIPNIFJK.Contains(PBKALMJHNED);
		}
		return false;
	}

	public void GGMBBFPLMHH()
	{
		KONGIPNIFJK.Clear();
	}

	public void LJFFBIOEJBA(List<uint> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK != null)
		{
			JNPKKNPHAOK.Clear();
			JNPKKNPHAOK.AddRange(KONGIPNIFJK);
			JNPKKNPHAOK.Sort();
		}
	}
}

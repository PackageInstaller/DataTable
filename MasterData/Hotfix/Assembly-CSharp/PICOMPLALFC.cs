using System.Collections.Generic;

public sealed class PICOMPLALFC : PNLDJGDFHDC
{
	private readonly HashSet<uint> JCKJBFDIBPI = new HashSet<uint>();

	public bool KIOGBHNNFGI(uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ != 0)
		{
			return JCKJBFDIBPI.Contains(PAPNJOHELJJ);
		}
		return false;
	}

	public void LFKFHDEHDAP(uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ != 0)
		{
			JCKJBFDIBPI.Add(PAPNJOHELJJ);
		}
	}

	public void KGMHJINBNED()
	{
		JCKJBFDIBPI.Clear();
	}
}

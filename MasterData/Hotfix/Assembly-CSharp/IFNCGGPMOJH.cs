using System.Collections.Generic;

public class IFNCGGPMOJH
{
	private Dictionary<MINCEENPJJJ, string> MMACDCPCKPG = new Dictionary<MINCEENPJJJ, string>();

	public int PLOJGEPEHHL => MMACDCPCKPG?.Count ?? 0;

	public static IFNCGGPMOJH HFEKOMGOEBP(string LNLIEDPIDJF)
	{
		return new IFNCGGPMOJH(LNLIEDPIDJF);
	}

	public bool ACICCCDGLIF()
	{
		if (MMACDCPCKPG != null)
		{
			return MMACDCPCKPG.Count <= 0;
		}
		return true;
	}

	public bool FCBOCDAMJEC(MINCEENPJJJ PAPJDGEPNMB)
	{
		if (MMACDCPCKPG != null)
		{
			return MMACDCPCKPG.ContainsKey(PAPJDGEPNMB);
		}
		return false;
	}

	private IFNCGGPMOJH(string LNLIEDPIDJF)
	{
		FEFCMDCNIAL(MINCEENPJJJ.Command, LNLIEDPIDJF);
	}

	public IFNCGGPMOJH FEFCMDCNIAL(MINCEENPJJJ JJHIEGJDPCP, string IMBDBDFDNLH)
	{
		if (MMACDCPCKPG.ContainsKey(JJHIEGJDPCP))
		{
			MMACDCPCKPG.set_Item(JJHIEGJDPCP, IMBDBDFDNLH);
		}
		else
		{
			MMACDCPCKPG.Add(JJHIEGJDPCP, IMBDBDFDNLH);
		}
		return this;
	}

	public string GMBACJEEACH(MINCEENPJJJ JJHIEGJDPCP)
	{
		if (MMACDCPCKPG.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public bool ODIPPLKJBBO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}

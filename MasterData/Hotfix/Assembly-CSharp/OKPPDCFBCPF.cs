using System.Collections.Generic;
using System.Linq;

public class OKPPDCFBCPF
{
	private List<int> GDOIMPJOAPF;

	private List<bool> PFDDPKCEMFD;

	public uint ODOOGKNMLHD;

	public List<int> PNEHGJGMHPK => GDOIMPJOAPF;

	public bool JIIADLNHLOA(List<uint> LCMBOHOCHGI)
	{
		if (LCMBOHOCHGI != null && LCMBOHOCHGI.Contains(ODOOGKNMLHD))
		{
			return false;
		}
		if (Enumerable.Count(PFDDPKCEMFD, (bool c) => c) == PFDDPKCEMFD.Count)
		{
			return true;
		}
		return false;
	}

	public OKPPDCFBCPF(int DOLANPPIFCO, int HOGIGHDHMDN, int MPAFPPNOPKD, uint PJMBHGEABBN)
	{
		GDOIMPJOAPF = new List<int> { DOLANPPIFCO, HOGIGHDHMDN, MPAFPPNOPKD };
		PFDDPKCEMFD = new List<bool> { false, false, false };
		ODOOGKNMLHD = PJMBHGEABBN;
	}

	public void DNDMIMPPCHN(int JFDBEBMJNEE, uint CACILCBLKNP)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE <= 2)
		{
			int num = GDOIMPJOAPF.get_Item(JFDBEBMJNEE);
			if (num == 0 && CACILCBLKNP != 0)
			{
				PFDDPKCEMFD.set_Item(JFDBEBMJNEE, false);
			}
			else if (num == -1 && CACILCBLKNP != 0)
			{
				PFDDPKCEMFD.set_Item(JFDBEBMJNEE, true);
			}
			else if (num == CACILCBLKNP)
			{
				PFDDPKCEMFD.set_Item(JFDBEBMJNEE, true);
			}
			else
			{
				PFDDPKCEMFD.set_Item(JFDBEBMJNEE, false);
			}
		}
	}

	public bool JNACOHCKEBH()
	{
		if (Enumerable.Count(PFDDPKCEMFD, (bool c) => c) == PFDDPKCEMFD.Count)
		{
			return true;
		}
		return false;
	}

	public void GKICMAOENOG()
	{
		PFDDPKCEMFD = new List<bool> { false, false, false };
	}
}

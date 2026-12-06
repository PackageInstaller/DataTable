using System.Collections.Generic;

public class KNMCDFIADBI
{
	private static KNMCDFIADBI HIBKCGELMJI;

	private readonly HashSet<GPKCGBMBCFN> DJBJELJOHDH = new HashSet<GPKCGBMBCFN>();

	private static Queue<GPKCGBMBCFN> BOGGEHAOKBH = new Queue<GPKCGBMBCFN>();

	public static KNMCDFIADBI IMEHFOJFKKB => HIBKCGELMJI;

	public void LPGHBBNLIFA()
	{
		HIBKCGELMJI = this;
	}

	public void NIJCKENBIHJ()
	{
		DJBJELJOHDH.Clear();
	}

	public void GNCHLMIOCBK(GPKCGBMBCFN CALAGKJPPDG)
	{
		DJBJELJOHDH.Remove(CALAGKJPPDG);
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		foreach (GPKCGBMBCFN item in DJBJELJOHDH)
		{
			BOGGEHAOKBH.Enqueue(item);
		}
		while (BOGGEHAOKBH.Count > 0)
		{
			BOGGEHAOKBH.Dequeue().OKLKJLAPMGP(PHLIBECGKMO);
		}
		BOGGEHAOKBH.Clear();
	}

	public void HBADCEFODGB(GPKCGBMBCFN CALAGKJPPDG)
	{
		if (!DJBJELJOHDH.Contains(CALAGKJPPDG))
		{
			DJBJELJOHDH.Add(CALAGKJPPDG);
		}
	}
}

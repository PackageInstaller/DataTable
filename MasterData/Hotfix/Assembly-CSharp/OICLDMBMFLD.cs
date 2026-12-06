using System;
using System.Collections.Generic;

public sealed class OICLDMBMFLD : CPHCENPHIEF
{
	private readonly List<LLFAHCMBBCK> PCIFFJPHABN = new List<LLFAHCMBBCK>();

	private OICLDMBMFLD DDANKFBBLJI;

	internal void GJNGACJEIEA(OICLDMBMFLD LBGEMJCBKJJ)
	{
		DDANKFBBLJI = LBGEMJCBKJJ;
	}

	public LLFAHCMBBCK ABAGPCLKKKO()
	{
		if (PCIFFJPHABN.Count <= 0)
		{
			return null;
		}
		return PCIFFJPHABN.get_Item(PCIFFJPHABN.Count - 1);
	}

	public void DKFGGMGIDHM(LLFAHCMBBCK CALAGKJPPDG)
	{
		if (CALAGKJPPDG == null)
		{
			throw new ArgumentNullException("task");
		}
		if (!PDLEHJPIEID(CALAGKJPPDG) && (DDANKFBBLJI == null || !DDANKFBBLJI.PDLEHJPIEID(CALAGKJPPDG)))
		{
			PCIFFJPHABN.Add(CALAGKJPPDG);
		}
	}

	public int HPMELOFBKHG()
	{
		return PCIFFJPHABN.Count;
	}

	public LLFAHCMBBCK OEAKDHDOBMI()
	{
		if (PCIFFJPHABN.Count == 0)
		{
			return null;
		}
		int index = PCIFFJPHABN.Count - 1;
		LLFAHCMBBCK result = PCIFFJPHABN.get_Item(index);
		PCIFFJPHABN.RemoveAt(index);
		return result;
	}

	private bool PDLEHJPIEID(LLFAHCMBBCK CALAGKJPPDG)
	{
		for (int i = 0; i < PCIFFJPHABN.Count; i++)
		{
			if (PCIFFJPHABN.get_Item(i) == CALAGKJPPDG)
			{
				return true;
			}
		}
		return false;
	}

	public void GGMBBFPLMHH()
	{
		PCIFFJPHABN.Clear();
	}
}

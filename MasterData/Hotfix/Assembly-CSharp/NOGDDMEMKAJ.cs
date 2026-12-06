using System;
using System.Collections.Generic;

public sealed class NOGDDMEMKAJ : CHEAHDJOHAJ
{
	private struct GOEJFAJKNMM
	{
		public NOIBENINIII AGADLMCMBAM;

		public Action<NOIBENINIII> EJFHPFKJNIF;
	}

	private readonly Dictionary<uint, GOEJFAJKNMM> BPFIAEGFEME = new Dictionary<uint, GOEJFAJKNMM>();

	public void JIMHCJHBOKB(uint BELEJMIPJMO)
	{
		if (BELEJMIPJMO != 0)
		{
			BPFIAEGFEME.Remove(BELEJMIPJMO);
		}
	}

	public void NIJCKENBIHJ()
	{
		BPFIAEGFEME.Clear();
	}

	public bool JAPJOJJLCLN(uint BELEJMIPJMO)
	{
		NOIBENINIII IAFKOFHBCBI;
		return EJFKOLNJNDA(BELEJMIPJMO, out IAFKOFHBCBI);
	}

	public bool HDANHJCMGNF(uint BELEJMIPJMO)
	{
		if (!BPFIAEGFEME.TryGetValue(BELEJMIPJMO, out var value) || value.AGADLMCMBAM == null)
		{
			return false;
		}
		value.EJFHPFKJNIF?.Invoke(value.AGADLMCMBAM);
		BPFIAEGFEME.Remove(BELEJMIPJMO);
		return true;
	}

	public void ANIGDBPNDFE(uint BELEJMIPJMO, NOIBENINIII IAFKOFHBCBI, Action<NOIBENINIII> HCCFHBCHIKG = null)
	{
		if (BELEJMIPJMO != 0 && IAFKOFHBCBI != null)
		{
			BPFIAEGFEME.set_Item(BELEJMIPJMO, new GOEJFAJKNMM
			{
				AGADLMCMBAM = IAFKOFHBCBI,
				EJFHPFKJNIF = HCCFHBCHIKG
			});
		}
	}

	public bool EJFKOLNJNDA(uint BELEJMIPJMO, out NOIBENINIII IAFKOFHBCBI)
	{
		IAFKOFHBCBI = null;
		if (BELEJMIPJMO == 0)
		{
			return false;
		}
		if (!BPFIAEGFEME.TryGetValue(BELEJMIPJMO, out var value))
		{
			return false;
		}
		IAFKOFHBCBI = value.AGADLMCMBAM;
		return IAFKOFHBCBI != null;
	}
}

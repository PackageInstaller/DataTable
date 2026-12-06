using System;
using System.Collections.Generic;

public class FHMLOLGIBEK
{
	private readonly Dictionary<string, MPGBOFJGMBL> BJCDMHEIIPM = new Dictionary<string, MPGBOFJGMBL>(StringComparer.OrdinalIgnoreCase);

	public const int IGNHJDNHOAG = 0;

	public const int OHGABAAPFOO = -1;

	public const int NGEEMFDDFDF = -2;

	public IEnumerable<KeyValuePair<string, MPGBOFJGMBL>> LEMAGFDIIFN
	{
		get
		{
			foreach (KeyValuePair<string, MPGBOFJGMBL> item in BJCDMHEIIPM)
			{
				yield return item;
			}
		}
	}

	public int HBADCEFODGB(string LOFOELMBDBM, PAFJLEONFGO IHCHOJFOAAJ, int MFOLKCPLDKF)
	{
		if (string.IsNullOrWhiteSpace(LOFOELMBDBM))
		{
			return -2;
		}
		if (MFOLKCPLDKF < 0 || MFOLKCPLDKF > 3)
		{
			return -2;
		}
		if (BJCDMHEIIPM.ContainsKey(LOFOELMBDBM))
		{
			return -1;
		}
		BJCDMHEIIPM.set_Item(LOFOELMBDBM, new MPGBOFJGMBL(IHCHOJFOAAJ, MFOLKCPLDKF));
		return 0;
	}

	public virtual long BLPOGMINFID(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ, long JFCLCGEAGBI, long CALJLCJCLLJ, long FAJEDEMCPIB)
	{
		throw new InvalidOperationException("ExpressionResolver.Call3 not implemented");
	}

	public virtual long CDMNEJIPLCK(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ, long JFCLCGEAGBI)
	{
		throw new InvalidOperationException("ExpressionResolver.Call1 not implemented");
	}

	public virtual long OKGLGKGAFGI(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ)
	{
		throw new InvalidOperationException("ExpressionResolver.Call0 not implemented");
	}

	public virtual long MBOIACGKMKJ(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ, long JFCLCGEAGBI, long CALJLCJCLLJ)
	{
		throw new InvalidOperationException("ExpressionResolver.Call2 not implemented");
	}

	public bool JLMICOGNMBA(string LOFOELMBDBM, out MPGBOFJGMBL MIDLICMCNBB)
	{
		if (string.IsNullOrWhiteSpace(LOFOELMBDBM))
		{
			MIDLICMCNBB = default;
			return false;
		}
		return BJCDMHEIIPM.TryGetValue(LOFOELMBDBM, out MIDLICMCNBB);
	}
}

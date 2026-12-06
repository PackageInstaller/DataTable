using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IJDPKFLPOED : KIKJAOJAJON
{
	private readonly HashSet<uint> CAOLNCAKAPH = new HashSet<uint>();

	public Dictionary<ulong, FALEJFKFJAB> PKKDENGPOGD = new Dictionary<ulong, FALEJFKFJAB>();

	public ulong NEIEELJLPGH;

	[CompilerGenerated]
	private bool EBCIPBBJGED__BackingField;

	public override bool CCMOBHOJGFE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool JPABMBDJMBG
	{
		[CompilerGenerated]
		get
		{
			return EBCIPBBJGED__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EBCIPBBJGED__BackingField = value;
		}
	}

	public IReadOnlyCollection<uint> LENNGJOLFLO => CAOLNCAKAPH;

	public FALEJFKFJAB HJDOGMMOIGF
	{
		get
		{
			if (NEIEELJLPGH == 0L)
			{
				return null;
			}
			return PKKDENGPOGD.get_Item(NEIEELJLPGH);
		}
	}

	public bool IJBDHFHCNMG(uint OKIEOHGDNME)
	{
		if (OKIEOHGDNME != 0)
		{
			return CAOLNCAKAPH.Contains(OKIEOHGDNME);
		}
		return false;
	}

	public override void NIJCKENBIHJ()
	{
		CAOLNCAKAPH.Clear();
		JPABMBDJMBG = false;
	}

	public override void LPGHBBNLIFA()
	{
		NIJCKENBIHJ();
	}

	public int ECPIBPNNPGB(IEnumerable<uint> DCBDEHJCPJM, List<uint> NGEEBJOALLH)
	{
		NGEEBJOALLH?.Clear();
		if (DCBDEHJCPJM == null)
		{
			return 0;
		}
		foreach (uint item in DCBDEHJCPJM)
		{
			if (item != 0 && CAOLNCAKAPH.Add(item))
			{
				NGEEBJOALLH?.Add(item);
			}
		}
		JPABMBDJMBG = true;
		return NGEEBJOALLH?.Count ?? 0;
	}

	public void CKELFJDNFHI(IEnumerable<uint> DCBDEHJCPJM)
	{
		CAOLNCAKAPH.Clear();
		if (DCBDEHJCPJM != null)
		{
			foreach (uint item in DCBDEHJCPJM)
			{
				if (item != 0)
				{
					CAOLNCAKAPH.Add(item);
				}
			}
		}
		JPABMBDJMBG = true;
	}
}

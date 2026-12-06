using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DGLHFLFCPLH : HHJPNBNEKKO
{
	[CompilerGenerated]
	private readonly Queue<CLBHJDDCAFI> ACHMBPJFHMI__BackingField;

	public List<long> HFAPKIDPFIN = new List<long>();

	public Queue<CLBHJDDCAFI> BPAMDEBIHLO
	{
		[CompilerGenerated]
		get
		{
			return ACHMBPJFHMI__BackingField;
		}
	}

	public DGLHFLFCPLH(FNMEMOPNLLJ DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
		ACHMBPJFHMI__BackingField = new Queue<CLBHJDDCAFI>(DMLAAAJAFLL.DLHONEBEKMH.BPAMDEBIHLO.Count);
		foreach (NHCDBDGHMLG item in DMLAAAJAFLL.DLHONEBEKMH.BPAMDEBIHLO)
		{
			BPAMDEBIHLO.Enqueue(new CLBHJDDCAFI(item));
		}
	}
}

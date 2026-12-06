using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CLBHJDDCAFI
{
	private NHCDBDGHMLG ECIOFBPLHNM;

	[CompilerGenerated]
	private readonly List<HHJPNBNEKKO> DOGBMNMADJO__BackingField;

	public long NNABKFKCLGO => ECIOFBPLHNM.KKGEHCPMFDC.GPNEDNDNELJ;

	public List<HHJPNBNEKKO> JIGJBMGEHKN
	{
		[CompilerGenerated]
		get
		{
			return DOGBMNMADJO__BackingField;
		}
	}

	public CLBHJDDCAFI(NHCDBDGHMLG DMLAAAJAFLL)
	{
		ECIOFBPLHNM = DMLAAAJAFLL;
		DOGBMNMADJO__BackingField = new List<HHJPNBNEKKO>(DMLAAAJAFLL.JIGJBMGEHKN.Count);
		foreach (FNMEMOPNLLJ item in DMLAAAJAFLL.JIGJBMGEHKN)
		{
			JIGJBMGEHKN.Add(HHJPNBNEKKO.CPHAJOBJLKL(item));
		}
	}
}

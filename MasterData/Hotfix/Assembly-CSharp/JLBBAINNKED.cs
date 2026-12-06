using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class JLBBAINNKED : MHENBDMLMAE
{
	[CompilerGenerated]
	private uint JKLFPFBLFCE__BackingField;

	private List<uint> EBJNFNGHBKH = new List<uint>();

	public uint KCLNHFELMPA
	{
		[CompilerGenerated]
		get
		{
			return JKLFPFBLFCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JKLFPFBLFCE__BackingField = value;
		}
	}

	public IReadOnlyCollection<uint> AMJCAEDKJLA => EBJNFNGHBKH;

	public JLBBAINNKED PKBKGFGNFBL(uint ECANDMNPEGK)
	{
		KCLNHFELMPA = ECANDMNPEGK;
		return this;
	}

	public JLBBAINNKED NCLHENMODDH(IReadOnlyCollection<uint> BCPIGMGFIFF)
	{
		EBJNFNGHBKH.Clear();
		if (BCPIGMGFIFF != null)
		{
			EBJNFNGHBKH.AddRange(BCPIGMGFIFF);
		}
		return this;
	}

	public void Clear()
	{
		KCLNHFELMPA = 0u;
		EBJNFNGHBKH.Clear();
	}
}

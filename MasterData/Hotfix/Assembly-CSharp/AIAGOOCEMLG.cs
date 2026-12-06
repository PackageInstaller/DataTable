using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class AIAGOOCEMLG : MHENBDMLMAE
{
	[CompilerGenerated]
	private uint FIGKOPINFIE__BackingField;

	[CompilerGenerated]
	private long NHFHABCAAMA__BackingField;

	[CompilerGenerated]
	private readonly HashSet<uint> IGKCGGBJNMB__BackingField = new HashSet<uint>();

	public uint LFFPHGGMAKG
	{
		[CompilerGenerated]
		get
		{
			return FIGKOPINFIE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FIGKOPINFIE__BackingField = value;
		}
	}

	public long IDNKJJAPJJP
	{
		[CompilerGenerated]
		get
		{
			return NHFHABCAAMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHFHABCAAMA__BackingField = value;
		}
	}

	public HashSet<uint> FPLDOGAHHJO
	{
		[CompilerGenerated]
		get
		{
			return IGKCGGBJNMB__BackingField;
		}
	}

	public void GBAPMIJFLKO(uint ADGAEJOCILH)
	{
		FPLDOGAHHJO.Add(ADGAEJOCILH);
	}

	public void Clear()
	{
		LFFPHGGMAKG = 0u;
		IDNKJJAPJJP = 0L;
		FPLDOGAHHJO.Clear();
	}

	public void FEFCMDCNIAL(uint JAMPMGBKFAA, long DKCLKEFFCMG)
	{
		LFFPHGGMAKG = JAMPMGBKFAA;
		IDNKJJAPJJP = DKCLKEFFCMG;
	}
}

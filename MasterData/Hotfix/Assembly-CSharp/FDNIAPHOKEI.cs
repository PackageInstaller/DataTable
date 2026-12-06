using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class FDNIAPHOKEI
{
	[CompilerGenerated]
	private uint JICHAGCCKAN__BackingField;

	[CompilerGenerated]
	private List<uint> EGPBPFABEBC__BackingField;

	public uint EGCOAJNHLFH
	{
		[CompilerGenerated]
		get
		{
			return JICHAGCCKAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JICHAGCCKAN__BackingField = value;
		}
	}

	public List<uint> CCCAPBJCJFE
	{
		[CompilerGenerated]
		get
		{
			return EGPBPFABEBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EGPBPFABEBC__BackingField = value;
		}
	}

	public FDNIAPHOKEI(FDNIAPHOKEI MKAOPMHFNKE)
	{
		EGCOAJNHLFH = MKAOPMHFNKE.EGCOAJNHLFH;
		CCCAPBJCJFE = new List<uint>(MKAOPMHFNKE.CCCAPBJCJFE);
	}

	public bool FBPCFNNAPPB(PACDLCIAFCK JJMOIGJDDKD)
	{
		int num = 0;
		foreach (PPBLPOHELCD item in JJMOIGJDDKD.NPFPOGHDAFD)
		{
			if (CCCAPBJCJFE.Contains(item.NJAPFKJDJBP))
			{
				num++;
			}
		}
		return num >= EGCOAJNHLFH;
	}

	public bool OJBNMMMLPIB(uint CLBMCAIIECA)
	{
		if (CLBMCAIIECA == 0)
		{
			return false;
		}
		if (CCCAPBJCJFE.Count == 0)
		{
			return false;
		}
		foreach (uint item in CCCAPBJCJFE)
		{
			if (item == 10)
			{
				return true;
			}
		}
		return false;
	}

	public FDNIAPHOKEI()
	{
		CCCAPBJCJFE = new List<uint>();
	}

	public FDNIAPHOKEI(NIDMNEDCDPG.FNFFCOIACNP.FAKJHDOAEPO MKAOPMHFNKE)
	{
		EGCOAJNHLFH = MKAOPMHFNKE.EGCOAJNHLFH;
		CCCAPBJCJFE = new List<uint>();
		foreach (uint item in MKAOPMHFNKE.HKIJPPHJGGG)
		{
			CCCAPBJCJFE.Add(item);
		}
	}
}

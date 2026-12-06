using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class NHEGBAKNBNO
{
	public readonly string BEDLNMOFOIA;

	public readonly bool IFBGPBINBAJ;

	public int HKBKMKOIBMD = 1;

	[CompilerGenerated]
	private int BPCKMBJPCLD__BackingField;

	[CompilerGenerated]
	private int FDAGANGHDHD__BackingField;

	private Dictionary<int, int> BPCCABOCGHD = new Dictionary<int, int>(5);

	public int JAMCKBELMHF
	{
		[CompilerGenerated]
		get
		{
			return BPCKMBJPCLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPCKMBJPCLD__BackingField = value;
		}
	}

	public int BLJIOGBOKNK
	{
		[CompilerGenerated]
		get
		{
			return FDAGANGHDHD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDAGANGHDHD__BackingField = value;
		}
	}

	public int OGJDJDKNNCA(int FHPEIBHNCNJ)
	{
		BPCCABOCGHD.TryGetValue(FHPEIBHNCNJ, out var value);
		return value;
	}

	public NHEGBAKNBNO(string LJOKKHADJFE, bool IFBGPBINBAJ)
	{
		BEDLNMOFOIA = LJOKKHADJFE;
		this.IFBGPBINBAJ = IFBGPBINBAJ;
	}

	public void ENHGKCMCIEN(int PCBGAALPLEI)
	{
		if (PCBGAALPLEI < 0)
		{
			JAMCKBELMHF++;
		}
		BLJIOGBOKNK++;
		if (BPCCABOCGHD.TryGetValue(PCBGAALPLEI, out var _))
		{
			BPCCABOCGHD.get_Item(PCBGAALPLEI)++;
		}
		else
		{
			BPCCABOCGHD.Add(PCBGAALPLEI, 1);
		}
	}
}

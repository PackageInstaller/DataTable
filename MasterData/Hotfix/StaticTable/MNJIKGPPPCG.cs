using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MNJIKGPPPCG
{
	[CompilerGenerated]
	private readonly uint MJJGLICACOB__BackingField;

	[CompilerGenerated]
	private readonly uint DMHAMGDNCPF__BackingField;

	[CompilerGenerated]
	private readonly uint JHOMFKDFHEO__BackingField;

	[CompilerGenerated]
	private readonly int FINOGNIHGAJ__BackingField;

	[CompilerGenerated]
	private readonly uint FFOCOHNOPKH__BackingField;

	[CompilerGenerated]
	private readonly bool OFCFPOPPIPP__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyDictionary<uint, int> BGLHDMPGELE__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<uint> IGHAJIJFKFA__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<uint> CNGLOPALBEL__BackingField;

	public uint PMOOCKOEDPL
	{
		[CompilerGenerated]
		get
		{
			return MJJGLICACOB__BackingField;
		}
	}

	public uint KMNKMNIONNC
	{
		[CompilerGenerated]
		get
		{
			return DMHAMGDNCPF__BackingField;
		}
	}

	public uint LFACCBKELPA
	{
		[CompilerGenerated]
		get
		{
			return JHOMFKDFHEO__BackingField;
		}
	}

	public int JBAADMBMJJE
	{
		[CompilerGenerated]
		get
		{
			return FINOGNIHGAJ__BackingField;
		}
	}

	public uint CDHNAILDNMG
	{
		[CompilerGenerated]
		get
		{
			return FFOCOHNOPKH__BackingField;
		}
	}

	public bool CNLDHFJMBID
	{
		[CompilerGenerated]
		get
		{
			return OFCFPOPPIPP__BackingField;
		}
	}

	public IReadOnlyDictionary<uint, int> GPMFKNFGFNF
	{
		[CompilerGenerated]
		get
		{
			return BGLHDMPGELE__BackingField;
		}
	}

	public IReadOnlyList<uint> AGFJNGBDOJH
	{
		[CompilerGenerated]
		get
		{
			return IGHAJIJFKFA__BackingField;
		}
	}

	public IReadOnlyList<uint> JGJEOPLGMCP
	{
		[CompilerGenerated]
		get
		{
			return CNGLOPALBEL__BackingField;
		}
	}

	public MNJIKGPPPCG(string BPLFOBPCFBO)
	{
		string[] array = BPLFOBPCFBO.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		Dictionary<uint, int> dictionary = (Dictionary<uint, int>)(BGLHDMPGELE__BackingField = new Dictionary<uint, int>());
		List<uint> list = (List<uint>)(IGHAJIJFKFA__BackingField = new List<uint>());
		List<uint> list2 = (List<uint>)(CNGLOPALBEL__BackingField = new List<uint>());
		if (array.Length < 6)
		{
			return;
		}
		MJJGLICACOB__BackingField = uint.Parse(array[0]);
		DMHAMGDNCPF__BackingField = uint.Parse(array[1]);
		JHOMFKDFHEO__BackingField = uint.Parse(array[2]);
		FINOGNIHGAJ__BackingField = int.Parse(array[3]);
		FFOCOHNOPKH__BackingField = uint.Parse(array[4]);
		OFCFPOPPIPP__BackingField = CDHNAILDNMG == 0;
		string[] array2 = array[5].Split(FOLNGIKNDAM.BMJKGGMKMKC);
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i].Length > 0)
			{
				string[] array3 = array2[i].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (!dictionary.ContainsKey(uint.Parse(array3[0])))
				{
					dictionary.Add(uint.Parse(array3[0]), int.Parse(array3[1]));
				}
			}
		}
		foreach (KeyValuePair<uint, int> item in GPMFKNFGFNF)
		{
			if (item.Value == 1)
			{
				list.Add(item.Key);
			}
			else if (item.Value == 2)
			{
				list2.Add(item.Key);
			}
		}
	}
}

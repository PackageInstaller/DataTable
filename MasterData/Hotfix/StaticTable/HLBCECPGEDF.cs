using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class HLBCECPGEDF
{
	[CompilerGenerated]
	private readonly uint MJJGLICACOB__BackingField;

	[CompilerGenerated]
	private readonly uint NANHPJPPLLN__BackingField;

	[CompilerGenerated]
	private readonly int FINOGNIHGAJ__BackingField;

	[CompilerGenerated]
	private readonly uint DMHAMGDNCPF__BackingField;

	[CompilerGenerated]
	private readonly uint PFJEFFDFIPB__BackingField;

	[CompilerGenerated]
	private readonly bool PHALMODBIAG__BackingField;

	[CompilerGenerated]
	private readonly HDDFCIKLGMI DJJBOMGCMMH__BackingField;

	[CompilerGenerated]
	private readonly bool KGNKPHOIPDE__BackingField;

	[CompilerGenerated]
	private List<uint> HMLKFJBFBEM__BackingField = new List<uint>(8);

	public Dictionary<uint, bool> GHLIMAJPBNN = new Dictionary<uint, bool>(4);

	public Dictionary<uint, List<uint>> HIFDMFAAIOK = new Dictionary<uint, List<uint>>(4);

	[CompilerGenerated]
	private readonly bool OFCFPOPPIPP__BackingField;

	[CompilerGenerated]
	private readonly bool GFHMEJIDFPH__BackingField;

	public uint PMOOCKOEDPL
	{
		[CompilerGenerated]
		get
		{
			return MJJGLICACOB__BackingField;
		}
	}

	public uint FJBHLDKGPEO
	{
		[CompilerGenerated]
		get
		{
			return NANHPJPPLLN__BackingField;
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

	public uint KMNKMNIONNC
	{
		[CompilerGenerated]
		get
		{
			return DMHAMGDNCPF__BackingField;
		}
	}

	public uint JKCOINKIILJ
	{
		[CompilerGenerated]
		get
		{
			return PFJEFFDFIPB__BackingField;
		}
	}

	public bool KAGAPBMHEEC
	{
		[CompilerGenerated]
		get
		{
			return PHALMODBIAG__BackingField;
		}
	}

	public HDDFCIKLGMI LHDBHFGNLEJ
	{
		[CompilerGenerated]
		get
		{
			return DJJBOMGCMMH__BackingField;
		}
	}

	public bool FJEPJGLIGNL
	{
		[CompilerGenerated]
		get
		{
			return KGNKPHOIPDE__BackingField;
		}
	}

	public List<uint> MMMFCHIGGKC
	{
		[CompilerGenerated]
		get
		{
			return HMLKFJBFBEM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HMLKFJBFBEM__BackingField = value;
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

	public bool GCHCBHBKPML
	{
		[CompilerGenerated]
		get
		{
			return GFHMEJIDFPH__BackingField;
		}
	}

	public HLBCECPGEDF(string BPLFOBPCFBO)
	{
		string[] array = BPLFOBPCFBO.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		if (array.Length >= 5)
		{
			MJJGLICACOB__BackingField = uint.Parse(array[0]);
			NANHPJPPLLN__BackingField = uint.Parse(array[1]);
			FINOGNIHGAJ__BackingField = int.Parse(array[2]);
			DMHAMGDNCPF__BackingField = uint.Parse(array[3]);
			PFJEFFDFIPB__BackingField = uint.Parse(array[4]);
			if (array.Length >= 6)
			{
				PHALMODBIAG__BackingField = bool.Parse(array[5]);
			}
			if (array.Length >= 7)
			{
				DJJBOMGCMMH__BackingField = (HDDFCIKLGMI)int.Parse(array[6]);
			}
			if (array.Length >= 8)
			{
				string[] array2 = array[7].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Split(FOLNGIKNDAM.LBPMBKDOPID);
					uint num = uint.Parse(array3[0]);
					MMMFCHIGGKC.Add(num);
					if (array3.Length > 1)
					{
						string[] array4 = array3[1].Split(FOLNGIKNDAM.GLJPJKMCGDD);
						List<uint> list = new List<uint>();
						HIFDMFAAIOK.Add(num, list);
						string[] array5 = array4;
						foreach (string s in array5)
						{
							list.Add(uint.Parse(s));
						}
					}
					if (!GHLIMAJPBNN.ContainsKey(num))
					{
						if (array3.Length > 2 && bool.TryParse(array3[2], out var result))
						{
							GHLIMAJPBNN.Add(uint.Parse(array3[0]), result);
						}
						else
						{
							GHLIMAJPBNN.Add(uint.Parse(array3[0]), value: false);
						}
					}
				}
			}
			if (array.Length >= 9)
			{
				GFHMEJIDFPH__BackingField = bool.Parse(array[8]);
			}
			OFCFPOPPIPP__BackingField = JKCOINKIILJ == 0;
		}
		foreach (KeyValuePair<uint, List<uint>> item in HIFDMFAAIOK)
		{
			List<uint> value = item.Value;
			if (value.Count > 1 && value.get_Item(0) == FJBHLDKGPEO)
			{
				KGNKPHOIPDE__BackingField = true;
			}
		}
	}
}

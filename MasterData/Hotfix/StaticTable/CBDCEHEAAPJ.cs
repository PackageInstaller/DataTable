using System.Runtime.CompilerServices;

public class CBDCEHEAAPJ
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
	private readonly bool OFCFPOPPIPP__BackingField;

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

	public bool CNLDHFJMBID
	{
		[CompilerGenerated]
		get
		{
			return OFCFPOPPIPP__BackingField;
		}
	}

	public CBDCEHEAAPJ(string BPLFOBPCFBO)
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
			OFCFPOPPIPP__BackingField = JKCOINKIILJ == 0;
		}
	}
}

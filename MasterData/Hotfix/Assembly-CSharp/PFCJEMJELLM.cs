using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class PFCJEMJELLM
{
	[CompilerGenerated]
	private readonly bool EMEDHIMMMKD__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<FFIOJCLDDIG> NOLBNJBOEAA__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<int> CJJPKEOPLLI__BackingField;

	[CompilerGenerated]
	private readonly bool JCBFLEGBKOI__BackingField;

	[CompilerGenerated]
	private readonly bool NDEADDNDKFE__BackingField;

	[CompilerGenerated]
	private readonly bool GFAEAGJEHOO__BackingField;

	[CompilerGenerated]
	private readonly bool ICKKHBCIKHP__BackingField;

	[CompilerGenerated]
	private readonly uint KODOCKONOPD__BackingField;

	public bool CONIBBFHHBP
	{
		[CompilerGenerated]
		get
		{
			return EMEDHIMMMKD__BackingField;
		}
	}

	public IReadOnlyList<FFIOJCLDDIG> AJOEDALGNEF
	{
		[CompilerGenerated]
		get
		{
			return NOLBNJBOEAA__BackingField;
		}
	}

	public IReadOnlyList<int> KGEDJKBHMHO
	{
		[CompilerGenerated]
		get
		{
			return CJJPKEOPLLI__BackingField;
		}
	}

	public bool JMLFDEMINEM
	{
		[CompilerGenerated]
		get
		{
			return JCBFLEGBKOI__BackingField;
		}
	}

	public bool PEOLNNHABGF
	{
		[CompilerGenerated]
		get
		{
			return NDEADDNDKFE__BackingField;
		}
	}

	public bool ILELJGNOPOL
	{
		[CompilerGenerated]
		get
		{
			return GFAEAGJEHOO__BackingField;
		}
	}

	public bool GACGPBCKFGJ
	{
		[CompilerGenerated]
		get
		{
			return ICKKHBCIKHP__BackingField;
		}
	}

	public uint FDINEFJJAFO
	{
		[CompilerGenerated]
		get
		{
			return KODOCKONOPD__BackingField;
		}
	}

	public PFCJEMJELLM(bool PCGHKMEOLNH, IReadOnlyList<FFIOJCLDDIG> GPEHHPKFDHM, IReadOnlyList<int> PNNCPLLOFNI, bool PKMCOOJOKCB, bool KDFPNFKPEGG, bool FHAHABNOBFJ, bool JNPCNHGCBOL, uint HDNJPFBLHDG)
	{
		EMEDHIMMMKD__BackingField = PCGHKMEOLNH;
		NOLBNJBOEAA__BackingField = CFNAOEAFCEB(GPEHHPKFDHM);
		CJJPKEOPLLI__BackingField = CFNAOEAFCEB(PNNCPLLOFNI);
		JCBFLEGBKOI__BackingField = PKMCOOJOKCB;
		NDEADDNDKFE__BackingField = KDFPNFKPEGG;
		GFAEAGJEHOO__BackingField = FHAHABNOBFJ;
		ICKKHBCIKHP__BackingField = JNPCNHGCBOL;
		KODOCKONOPD__BackingField = HDNJPFBLHDG;
	}

	private static T[] CFNAOEAFCEB<T>(IReadOnlyList<T> IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA == null || IMJEPJKHLDA.Count == 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[IMJEPJKHLDA.Count];
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			array[i] = IMJEPJKHLDA.get_Item(i);
		}
		return array;
	}
}

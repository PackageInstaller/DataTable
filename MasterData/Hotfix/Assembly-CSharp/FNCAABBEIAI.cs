using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
[Conditional("UNITY_EDITOR")]
public sealed class FNCAABBEIAI : Attribute
{
	[CompilerGenerated]
	private bool CMANNHEELEA__BackingField;

	[CompilerGenerated]
	private bool LBEDMCKFMKJ__BackingField;

	[CompilerGenerated]
	private bool KNGEHFHGGHO__BackingField;

	public bool BBCCGPPILNE
	{
		[CompilerGenerated]
		get
		{
			return CMANNHEELEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CMANNHEELEA__BackingField = value;
		}
	}

	public bool MEONJHBFJOA
	{
		[CompilerGenerated]
		get
		{
			return LBEDMCKFMKJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LBEDMCKFMKJ__BackingField = value;
		}
	}

	public bool PMINGGJHPPH
	{
		[CompilerGenerated]
		get
		{
			return KNGEHFHGGHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KNGEHFHGGHO__BackingField = value;
		}
	}

	public FNCAABBEIAI(bool HIPKNFMNCPB = true, bool AOBIEKHMNPA = true, bool OFDNEJJJNFB = true)
	{
		BBCCGPPILNE = HIPKNFMNCPB;
		MEONJHBFJOA = AOBIEKHMNPA;
		PMINGGJHPPH = OFDNEJJJNFB;
	}
}

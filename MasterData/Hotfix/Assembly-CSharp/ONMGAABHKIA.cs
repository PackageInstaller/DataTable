using System;
using System.Runtime.CompilerServices;

public abstract class ONMGAABHKIA<TType, TValue, TAll> : global::IONMAHHIBNF<TType, TValue, TAll> where TType : Enum where TValue : class where TAll : class
{
	[CompilerGenerated]
	private BDMBBEEBBJP GCIBALJECAF__BackingField;

	protected BDMBBEEBBJP GIHKAGKCKEL
	{
		[CompilerGenerated]
		get
		{
			return GCIBALJECAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCIBALJECAF__BackingField = value;
		}
	}

	protected abstract void DGGGMAHOJIM();

	public ONMGAABHKIA(BDMBBEEBBJP LHNLBNABPBD)
	{
		GIHKAGKCKEL = LHNLBNABPBD;
		FOIJKDDFAOE();
	}

	protected sealed override void BOOANDLFHCI()
	{
		DGGGMAHOJIM();
	}

	public sealed override void ACDFHMLBLJA()
	{
		base.ACDFHMLBLJA();
		GIHKAGKCKEL.CBJCMKLPMJD.BKENNGMFAGL(HBLNEOIIEKK || LANLPCMKMGD);
	}

	protected abstract void FOIJKDDFAOE();

	public sealed override void DGKMANKOHKI(bool NOKDELEGNHK = false)
	{
		if (NOKDELEGNHK)
		{
			LANLPCMKMGD = true;
		}
		HBLNEOIIEKK = true;
		GIHKAGKCKEL.CBJCMKLPMJD.BKENNGMFAGL(HBLNEOIIEKK || LANLPCMKMGD);
	}
}

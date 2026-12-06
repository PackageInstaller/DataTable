using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class FDHPPPDPEDM
{
	[CompilerGenerated]
	private readonly long KOGBBBOOAGI__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<ENKAOBOOAPG> DHIGHEAKNJH__BackingField;

	[CompilerGenerated]
	private readonly int DPHIALEHBHI__BackingField;

	[CompilerGenerated]
	private readonly NJKMOAHODND IDPLGAANBHK__BackingField;

	public long LOJJJJDGOKB
	{
		[CompilerGenerated]
		get
		{
			return KOGBBBOOAGI__BackingField;
		}
	}

	public IReadOnlyList<ENKAOBOOAPG> LDLNLDKLPCA
	{
		[CompilerGenerated]
		get
		{
			return DHIGHEAKNJH__BackingField;
		}
	}

	public int EKBMMOPBGBE
	{
		[CompilerGenerated]
		get
		{
			return DPHIALEHBHI__BackingField;
		}
	}

	public NJKMOAHODND AKJBFLJOEOP
	{
		[CompilerGenerated]
		get
		{
			return IDPLGAANBHK__BackingField;
		}
	}

	public bool GFGCFABIDAL => LDLNLDKLPCA.Count > 0;

	private static ENKAOBOOAPG[] CFNAOEAFCEB(IReadOnlyList<ENKAOBOOAPG> IINEHHIDJBB)
	{
		if (IINEHHIDJBB == null || IINEHHIDJBB.Count == 0)
		{
			return Array.Empty<ENKAOBOOAPG>();
		}
		ENKAOBOOAPG[] array = new ENKAOBOOAPG[IINEHHIDJBB.Count];
		for (int i = 0; i < IINEHHIDJBB.Count; i++)
		{
			array[i] = IINEHHIDJBB.get_Item(i);
		}
		return array;
	}

	public FDHPPPDPEDM(long CGPDPNMJNGG, IReadOnlyList<ENKAOBOOAPG> IINEHHIDJBB, int GDFBLPNEOKB, NJKMOAHODND FEIMEFLPJGM)
	{
		KOGBBBOOAGI__BackingField = CGPDPNMJNGG;
		DHIGHEAKNJH__BackingField = CFNAOEAFCEB(IINEHHIDJBB);
		DPHIALEHBHI__BackingField = Math.Max(0, GDFBLPNEOKB);
		IDPLGAANBHK__BackingField = FEIMEFLPJGM;
	}
}

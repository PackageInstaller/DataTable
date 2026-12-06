using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KHALMBNHAMD<TSubPanel, TEnum> where TSubPanel : FCIOAMHJMGM where TEnum : Enum
{
	[CompilerGenerated]
	private TSubPanel LODGDCKJMIJ__BackingField;

	[CompilerGenerated]
	private TEnum HHACBLPHBEB__BackingField;

	protected readonly Dictionary<TEnum, TSubPanel> JIMDALMNEBJ = new Dictionary<TEnum, TSubPanel>(EqualityComparer<TEnum>.Default);

	protected Func<TEnum, TSubPanel> JFOLFEGBNEH;

	protected Action<TEnum, TEnum> ONGENCCJBIG;

	public TSubPanel MBIMCDNKBDI
	{
		[CompilerGenerated]
		get
		{
			return LODGDCKJMIJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LODGDCKJMIJ__BackingField = value;
		}
	}

	public TEnum MEHMEIGAFLP
	{
		[CompilerGenerated]
		get
		{
			return HHACBLPHBEB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HHACBLPHBEB__BackingField = value;
		}
	}

	public void EKOJJODBGMG(Action<TEnum, TEnum> JJKNCOLEFOO)
	{
		ONGENCCJBIG = JJKNCOLEFOO;
	}

	public void GCOIBHGFMOC()
	{
		foreach (TSubPanel value in JIMDALMNEBJ.Values)
		{
			value?.GCOIBHGFMOC();
		}
	}

	public virtual void CNDBBOIPNFJ(TEnum JIEEJMLJFAF, TEnum IGDBKJGBNMK)
	{
		if (!JIMDALMNEBJ.TryGetValue(JIEEJMLJFAF, out var value))
		{
			Func<TEnum, TSubPanel> jFOLFEGBNEH = JFOLFEGBNEH;
			value = ((jFOLFEGBNEH != null) ? jFOLFEGBNEH(JIEEJMLJFAF) : null);
			JIMDALMNEBJ.Add(JIEEJMLJFAF, value);
		}
		JIMDALMNEBJ.get_Item(JIEEJMLJFAF)?.BNMIMODLHDJ();
		if (!JIMDALMNEBJ.TryGetValue(IGDBKJGBNMK, out var value2))
		{
			Func<TEnum, TSubPanel> jFOLFEGBNEH2 = JFOLFEGBNEH;
			value2 = ((jFOLFEGBNEH2 != null) ? jFOLFEGBNEH2(IGDBKJGBNMK) : null);
			JIMDALMNEBJ.Add(IGDBKJGBNMK, value2);
		}
		MEHMEIGAFLP = IGDBKJGBNMK;
		MBIMCDNKBDI = value2;
		JIMDALMNEBJ.get_Item(IGDBKJGBNMK)?.FJCKNDEFDKB();
		ONGENCCJBIG?.Invoke(JIEEJMLJFAF, IGDBKJGBNMK);
	}

	public virtual void CPOEGDGBKNB(TEnum HHFGNAALMIH)
	{
		CNDBBOIPNFJ(MEHMEIGAFLP, HHFGNAALMIH);
	}

	public void LPJIKLHNGFA(Func<TEnum, TSubPanel> MGPIJNJBPOH)
	{
		JFOLFEGBNEH = MGPIJNJBPOH;
	}
}

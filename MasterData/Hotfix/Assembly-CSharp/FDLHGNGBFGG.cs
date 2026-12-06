using System;

public class FDLHGNGBFGG<TSubPanel, TEnum, TSubPanelData> : global::KHALMBNHAMD<TSubPanel, TEnum> where TSubPanel : FCIOAMHJMGM where TEnum : Enum
{
	private Func<TEnum, TSubPanelData> KFAMNKDODCM;

	public T GMBACJEEACH<T>(TEnum PAPJDGEPNMB) where T : TSubPanel
	{
		if (!JIMDALMNEBJ.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return null;
		}
		return value as T;
	}

	public override void CNDBBOIPNFJ(TEnum JIEEJMLJFAF, TEnum IGDBKJGBNMK)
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
		if (KFAMNKDODCM != null)
		{
			TSubPanelData dMLAAAJAFLL = KFAMNKDODCM(IGDBKJGBNMK);
			if (JIMDALMNEBJ.get_Item(IGDBKJGBNMK) is global::ONKMKGKDLOA<TSubPanelData> oNKMKGKDLOA)
			{
				oNKMKGKDLOA.PKBKGFGNFBL(dMLAAAJAFLL);
			}
		}
		MEHMEIGAFLP = IGDBKJGBNMK;
		MBIMCDNKBDI = value2;
		JIMDALMNEBJ.get_Item(IGDBKJGBNMK)?.FJCKNDEFDKB();
		ONGENCCJBIG?.Invoke(JIEEJMLJFAF, IGDBKJGBNMK);
	}

	public void LPJIKLHNGFA(Func<TEnum, TSubPanel> MGPIJNJBPOH, Func<TEnum, TSubPanelData> KFAMNKDODCM)
	{
		LPJIKLHNGFA(MGPIJNJBPOH);
		this.KFAMNKDODCM = KFAMNKDODCM;
	}
}

using System;
using System.Collections.Generic;

public class GCHPAJJBLFN
{
	private readonly HashSet<NOIBENINIII> FNCPKBFFHCJ = new HashSet<NOIBENINIII>();

	private readonly HashSet<NOIBENINIII> KNICGKAHJDB = new HashSet<NOIBENINIII>();

	private readonly HashSet<NOIBENINIII> FFOMOLGADIG = new HashSet<NOIBENINIII>();

	private readonly HashSet<NOIBENINIII> JFJHPDNFOOA = new HashSet<NOIBENINIII>();

	private readonly List<NOIBENINIII> KJNBJAMGGHG = new List<NOIBENINIII>();

	private readonly Action<NOIBENINIII> NKKELBLHGLE;

	private readonly Action<NOIBENINIII> IKCFGKPGHKC;

	private readonly Func<NOIBENINIII, bool> JECBIBPJFEM;

	public void JFDNGNLAPGA(in List<NOIBENINIII> EFNMHDGBFLO)
	{
		KNICGKAHJDB.Clear();
		FFOMOLGADIG.Clear();
		JFJHPDNFOOA.Clear();
		foreach (NOIBENINIII item in EFNMHDGBFLO)
		{
			KNICGKAHJDB.Add(item);
		}
		KJNBJAMGGHG.Clear();
		KJNBJAMGGHG.AddRange(FNCPKBFFHCJ);
		foreach (NOIBENINIII item2 in KJNBJAMGGHG)
		{
			if (!KNICGKAHJDB.Contains(item2) || !PDGEBGDCCKI(item2))
			{
				FFOMOLGADIG.Add(item2);
			}
		}
		foreach (NOIBENINIII item3 in EFNMHDGBFLO)
		{
			if (!FNCPKBFFHCJ.Contains(item3) && PDGEBGDCCKI(item3))
			{
				JFJHPDNFOOA.Add(item3);
				FNCPKBFFHCJ.Add(item3);
			}
		}
		foreach (NOIBENINIII item4 in FFOMOLGADIG)
		{
			FNCPKBFFHCJ.Remove(item4);
			IKCFGKPGHKC?.Invoke(item4);
		}
		foreach (NOIBENINIII item5 in JFJHPDNFOOA)
		{
			NKKELBLHGLE?.Invoke(item5);
			FNCPKBFFHCJ.Add(item5);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (NOIBENINIII item in FNCPKBFFHCJ)
		{
			IKCFGKPGHKC?.Invoke(item);
		}
		FNCPKBFFHCJ.Clear();
	}

	public GCHPAJJBLFN(Action<NOIBENINIII> JAJLPLAJDGB, Action<NOIBENINIII> GADPKDHJAGC, Func<NOIBENINIII, bool> IALPFDPHNIL)
	{
		NKKELBLHGLE = JAJLPLAJDGB;
		IKCFGKPGHKC = GADPKDHJAGC;
		JECBIBPJFEM = IALPFDPHNIL;
	}

	private bool PDGEBGDCCKI(NOIBENINIII DKCCIKDMMLJ)
	{
		return JECBIBPJFEM(DKCCIKDMMLJ);
	}
}

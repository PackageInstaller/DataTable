using System.Collections.Generic;
using UnityEngine;

public sealed class EFIHPCHBFAM
{
	private readonly Dictionary<string, Vector3> LHGJAAAEAKC = new Dictionary<string, Vector3>();

	private readonly Dictionary<string, Transform> LNILNCIODOO = new Dictionary<string, Transform>();

	public int PLOJGEPEHHL => LHGJAAAEAKC.Count + LNILNCIODOO.Count;

	public void NIJCKENBIHJ()
	{
		LHGJAAAEAKC.Clear();
		LNILNCIODOO.Clear();
	}

	public void HBADCEFODGB(string IHCHOJFOAAJ, Vector3 OPADFCOKLIM)
	{
		if (!string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			LNILNCIODOO.Remove(IHCHOJFOAAJ);
			LHGJAAAEAKC.set_Item(IHCHOJFOAAJ, OPADFCOKLIM);
		}
	}

	public void HBADCEFODGB(string IHCHOJFOAAJ, Transform IEELGIJIDAL)
	{
		if (!string.IsNullOrEmpty(IHCHOJFOAAJ) && !(IEELGIJIDAL == null))
		{
			LHGJAAAEAKC.Remove(IHCHOJFOAAJ);
			LNILNCIODOO.set_Item(IHCHOJFOAAJ, IEELGIJIDAL);
		}
	}

	public Transform GOOJGCFCKPK(string IHCHOJFOAAJ)
	{
		if (string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			return null;
		}
		LNILNCIODOO.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public bool LJOPGANNILO(string IHCHOJFOAAJ, out Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM = Vector3.zero;
		if (string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			return false;
		}
		if (LHGJAAAEAKC.TryGetValue(IHCHOJFOAAJ, out OPADFCOKLIM))
		{
			return true;
		}
		if (LNILNCIODOO.TryGetValue(IHCHOJFOAAJ, out var value) && value != null)
		{
			OPADFCOKLIM = value.position;
			return true;
		}
		return false;
	}

	public void DJDAMNBFPJK(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Vector3> item in LHGJAAAEAKC)
		{
			PLDNADKNAIA.Add(item.Key);
		}
		foreach (KeyValuePair<string, Transform> item2 in LNILNCIODOO)
		{
			PLDNADKNAIA.Add(item2.Key);
		}
	}

	public void GNCHLMIOCBK(string IHCHOJFOAAJ)
	{
		if (!string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			LHGJAAAEAKC.Remove(IHCHOJFOAAJ);
			LNILNCIODOO.Remove(IHCHOJFOAAJ);
		}
	}
}

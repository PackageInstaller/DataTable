using System;
using System.Collections.Generic;

public sealed class CFJNEFGKILH
{
	private readonly Dictionary<string, Func<OGCPIJPJHII>> EPHEALFDDNI = new Dictionary<string, Func<OGCPIJPJHII>>();

	private readonly Dictionary<string, Func<AFEKPIAMADN>> OECOGAGJPMH = new Dictionary<string, Func<AFEKPIAMADN>>();

	public int KPNKHMFCCJO => EPHEALFDDNI.Count;

	public int BCOLFNNDGKO => OECOGAGJPMH.Count;

	public bool FGAJJNGJPBP(string PAPJDGEPNMB)
	{
		if (!string.IsNullOrEmpty(PAPJDGEPNMB))
		{
			return OECOGAGJPMH.ContainsKey(PAPJDGEPNMB);
		}
		return false;
	}

	public bool LIJJKGNDBNC(string PAPJDGEPNMB, out AFEKPIAMADN FJPEDDJOIPP)
	{
		FJPEDDJOIPP = null;
		if (string.IsNullOrEmpty(PAPJDGEPNMB) || !OECOGAGJPMH.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return false;
		}
		FJPEDDJOIPP = value();
		return FJPEDDJOIPP != null;
	}

	public void GFCMFMFFJHF(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Func<AFEKPIAMADN>> item in OECOGAGJPMH)
		{
			PLDNADKNAIA.Add(item.Key);
		}
	}

	public void HBAFCIOBJPO(string PAPJDGEPNMB, Func<OGCPIJPJHII> BKBECJGLENL)
	{
		if (!string.IsNullOrEmpty(PAPJDGEPNMB) && BKBECJGLENL != null)
		{
			EPHEALFDDNI.set_Item(PAPJDGEPNMB, BKBECJGLENL);
		}
	}

	public bool EAEMLIJHKGK(string PAPJDGEPNMB)
	{
		if (!string.IsNullOrEmpty(PAPJDGEPNMB))
		{
			return EPHEALFDDNI.ContainsKey(PAPJDGEPNMB);
		}
		return false;
	}

	public void IIHDKEOFGGI(string PAPJDGEPNMB, Func<AFEKPIAMADN> BKBECJGLENL)
	{
		if (!string.IsNullOrEmpty(PAPJDGEPNMB) && BKBECJGLENL != null)
		{
			OECOGAGJPMH.set_Item(PAPJDGEPNMB, BKBECJGLENL);
		}
	}

	public void GBGPMDONAFL(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Func<OGCPIJPJHII>> item in EPHEALFDDNI)
		{
			PLDNADKNAIA.Add(item.Key);
		}
	}

	public bool LMHNCNPMNAG(string PAPJDGEPNMB, out OGCPIJPJHII BPLIKDPNKHF)
	{
		BPLIKDPNKHF = null;
		if (string.IsNullOrEmpty(PAPJDGEPNMB) || !EPHEALFDDNI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return false;
		}
		BPLIKDPNKHF = value();
		return BPLIKDPNKHF != null;
	}

	public void NIJCKENBIHJ()
	{
		EPHEALFDDNI.Clear();
		OECOGAGJPMH.Clear();
	}
}

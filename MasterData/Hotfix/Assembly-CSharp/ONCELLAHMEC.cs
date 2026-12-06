using System;
using System.Collections.Generic;
using UnityEngine;

public class ONCELLAHMEC
{
	private Dictionary<string, IPKDBKJBABP> NAOIKPIKGKJ = new Dictionary<string, IPKDBKJBABP>();

	private List<IPKDBKJBABP> MOEEOBJJMGN = new List<IPKDBKJBABP>();

	public int PLOJGEPEHHL => MOEEOBJJMGN.Count;

	public void DFDGLBKDCCA()
	{
		foreach (IPKDBKJBABP item in MOEEOBJJMGN)
		{
			try
			{
				item.GCOIBHGFMOC();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to release panel " + item.OIMGENJLJHB + ": " + ex.StackTrace);
			}
		}
		NAOIKPIKGKJ.Clear();
		MOEEOBJJMGN.Clear();
	}

	public void JIMDJANDPPD()
	{
		foreach (IPKDBKJBABP item in MOEEOBJJMGN)
		{
			try
			{
				item.FJCKNDEFDKB();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to show panel " + item.OIMGENJLJHB + ": " + ex.StackTrace);
			}
		}
	}

	public void LFFNPCOHINC()
	{
		foreach (IPKDBKJBABP item in MOEEOBJJMGN)
		{
			try
			{
				item.LPGHBBNLIFA();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to init panel " + item.OIMGENJLJHB + ": " + ex.StackTrace);
			}
		}
	}

	public void HMEDFPFPEAH(string JCIKJEDBFDM)
	{
		if (NAOIKPIKGKJ.TryGetValue(JCIKJEDBFDM, out var value))
		{
			try
			{
				value.FJCKNDEFDKB();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to show panel " + JCIKJEDBFDM + ": " + ex.StackTrace);
			}
		}
	}

	public void FCPBJKEGIEA(params string[] CNDKJDACNAA)
	{
		foreach (string jCIKJEDBFDM in CNDKJDACNAA)
		{
			BJKJLDGBGOL(jCIKJEDBFDM);
		}
	}

	public void HGOHECHPDNE(string JCIKJEDBFDM)
	{
		if (NAOIKPIKGKJ.TryGetValue(JCIKJEDBFDM, out var value))
		{
			try
			{
				value.BNMIMODLHDJ();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to hide panel " + JCIKJEDBFDM + ": " + ex.StackTrace);
			}
		}
	}

	public void CPJBEGADIPP()
	{
		foreach (IPKDBKJBABP item in MOEEOBJJMGN)
		{
			try
			{
				item.OOBMAFNFHCM();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to refresh panel " + item.OIMGENJLJHB + ": " + ex.StackTrace);
			}
		}
	}

	public void EPNHNOGMGID(params string[] CNDKJDACNAA)
	{
		foreach (string jCIKJEDBFDM in CNDKJDACNAA)
		{
			HGOHECHPDNE(jCIKJEDBFDM);
		}
	}

	public T KGDDFJHHIJE<T>(string JCIKJEDBFDM) where T : class, IPKDBKJBABP
	{
		if (NAOIKPIKGKJ.TryGetValue(JCIKJEDBFDM, out var value))
		{
			return value as T;
		}
		return null;
	}

	public void HNJLIKIMLOA(params string[] CNDKJDACNAA)
	{
		foreach (string jCIKJEDBFDM in CNDKJDACNAA)
		{
			HMEDFPFPEAH(jCIKJEDBFDM);
		}
	}

	public void HDOHIOILNED()
	{
		foreach (IPKDBKJBABP item in MOEEOBJJMGN)
		{
			try
			{
				item.BNMIMODLHDJ();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to hide panel " + item.OIMGENJLJHB + ": " + ex.StackTrace);
			}
		}
	}

	public void HEOGKCMOCPC(IPKDBKJBABP DOOKDDOEPED)
	{
		if (DOOKDDOEPED == null)
		{
			Debug.LogError("PanelContainer: Cannot register null panel!");
			return;
		}
		string text = DOOKDDOEPED.OIMGENJLJHB;
		if (NAOIKPIKGKJ.ContainsKey(text))
		{
			Debug.LogWarning("PanelContainer: Panel " + text + " already registered, replacing...");
		}
		NAOIKPIKGKJ.set_Item(text, DOOKDDOEPED);
		MOEEOBJJMGN.Add(DOOKDDOEPED);
	}

	public void BJKJLDGBGOL(string JCIKJEDBFDM)
	{
		if (NAOIKPIKGKJ.TryGetValue(JCIKJEDBFDM, out var value))
		{
			try
			{
				value.OOBMAFNFHCM();
			}
			catch (Exception ex)
			{
				Debug.LogError("PanelContainer: Failed to refresh panel " + JCIKJEDBFDM + ": " + ex.StackTrace);
			}
		}
	}
}

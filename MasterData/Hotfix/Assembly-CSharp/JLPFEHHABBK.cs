using System;
using System.Collections.Generic;
using LogEngine;

public class JLPFEHHABBK<T>
{
	private bool OKBNLKBOALB;

	private List<Action<T>> KKFIKCIJABG = new List<Action<T>>();

	private List<Action<T>> OPHPFEAPDMO = new List<Action<T>>();

	private List<Action<T>> HGPJPKPOLJB = new List<Action<T>>();

	public void JEKAPBCHDAD(Action<T> EKKHGACDHMG)
	{
		if (OKBNLKBOALB)
		{
			OPHPFEAPDMO.Add(EKKHGACDHMG);
		}
		else
		{
			KKFIKCIJABG.Add(EKKHGACDHMG);
		}
	}

	public void PHJCPMLFECH(Action<T> EKKHGACDHMG)
	{
		if (!KKFIKCIJABG.Remove(EKKHGACDHMG))
		{
			OPHPFEAPDMO.Remove(EKKHGACDHMG);
		}
	}

	public void GCOIBHGFMOC()
	{
		KKFIKCIJABG = null;
		OKBNLKBOALB = false;
	}

	public void HEKHPDNAFMB(T IMBDBDFDNLH)
	{
		OKBNLKBOALB = true;
		HGPJPKPOLJB.Clear();
		HGPJPKPOLJB.AddRange(KKFIKCIJABG);
		IGHKOJGIKKO(IMBDBDFDNLH, HGPJPKPOLJB);
		HGPJPKPOLJB.Clear();
		OKBNLKBOALB = false;
		if (OPHPFEAPDMO.Count > 0)
		{
			KKFIKCIJABG.AddRange(OPHPFEAPDMO);
			HGPJPKPOLJB.AddRange(OPHPFEAPDMO);
			OPHPFEAPDMO.Clear();
			IGHKOJGIKKO(IMBDBDFDNLH, HGPJPKPOLJB);
			HGPJPKPOLJB.Clear();
		}
	}

	private void IGHKOJGIKKO(T IMBDBDFDNLH, List<Action<T>> JPNKHDOIHPA)
	{
		for (int i = 0; i < JPNKHDOIHPA.Count; i++)
		{
			try
			{
				JPNKHDOIHPA.get_Item(i)(IMBDBDFDNLH);
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}
}

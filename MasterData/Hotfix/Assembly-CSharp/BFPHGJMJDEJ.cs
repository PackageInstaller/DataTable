using System;
using System.Collections.Generic;
using System.Reflection;
using LogEngine;

[DefaultMember("Item")]
public class BFPHGJMJDEJ<T>
{
	private List<T> NJCPAAGCFIA;

	private HashSet<T> BDFCOLAPMEF;

	private HashSet<T> BMPEEOGNBIB;

	private bool KCMNGOIOAKL;

	public int PLOJGEPEHHL => NJCPAAGCFIA.Count;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public T JOKJKBCBJAG(int JFDBEBMJNEE)
	{
		return NJCPAAGCFIA.get_Item(JFDBEBMJNEE);
	}

	public void HPBNKJPDKIC(int JFDBEBMJNEE, T IMBDBDFDNLH)
	{
		NJCPAAGCFIA.set_Item(JFDBEBMJNEE, value);
	}

	public void BIGIHOBPKKB(Action<T> EKKHGACDHMG)
	{
		KCMNGOIOAKL = true;
		foreach (T nJCPAAGCFIum in NJCPAAGCFIA)
		{
			try
			{
				EKKHGACDHMG?.Invoke(nJCPAAGCFIum);
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
		KCMNGOIOAKL = false;
		if (BDFCOLAPMEF != null)
		{
			foreach (T item in BDFCOLAPMEF)
			{
				NJCPAAGCFIA.Add(item);
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB == null)
		{
			return;
		}
		foreach (T item2 in BMPEEOGNBIB)
		{
			NJCPAAGCFIA.Remove(item2);
		}
		BMPEEOGNBIB.Clear();
	}

	public void BPHECINOEEH(T OIAPNLFMIFI)
	{
		if (KCMNGOIOAKL)
		{
			if (BMPEEOGNBIB == null)
			{
				BMPEEOGNBIB = new HashSet<T>();
			}
			BMPEEOGNBIB.Add(OIAPNLFMIFI);
		}
		else
		{
			NJCPAAGCFIA.Remove(OIAPNLFMIFI);
		}
	}

	public bool IFJABGMAMOB(T OIAPNLFMIFI)
	{
		return NJCPAAGCFIA.Contains(OIAPNLFMIFI);
	}

	public BFPHGJMJDEJ(int HGBFLAPDKOG = 0)
	{
		NJCPAAGCFIA = new List<T>(HGBFLAPDKOG);
	}

	public void NIJCKENBIHJ()
	{
		NJCPAAGCFIA.Clear();
		if (BDFCOLAPMEF != null)
		{
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB != null)
		{
			BMPEEOGNBIB.Clear();
		}
	}

	public void LDLOOKIHCMO(T OIAPNLFMIFI)
	{
		if (KCMNGOIOAKL)
		{
			if (BDFCOLAPMEF == null)
			{
				BDFCOLAPMEF = new HashSet<T>();
			}
			BDFCOLAPMEF.Add(OIAPNLFMIFI);
		}
		else
		{
			NJCPAAGCFIA.Add(OIAPNLFMIFI);
		}
	}
}

using System.Collections.Generic;
using LogEngine;

public sealed class PFCHGJPMELP
{
	private readonly List<JDBLOLMMDJP> LGEPKHPKJCE = new List<JDBLOLMMDJP>();

	private readonly List<JDBLOLMMDJP> ADOCAFKMMDI = new List<JDBLOLMMDJP>();

	public void GCHGHJONMIB()
	{
		if (LGEPKHPKJCE.Count > 0 || ADOCAFKMMDI.Count > 0)
		{
			LoggerHelper.Error("<color=red>World在Awake中发现存在Service!</color>");
		}
		LGEPKHPKJCE.Clear();
		ADOCAFKMMDI.Clear();
	}

	public bool DPJJKIIPOOP<T>() where T : JDBLOLMMDJP
	{
		T hNPIOOMGDAA = NKGFNBPBCGI<T>();
		return DPJJKIIPOOP(hNPIOOMGDAA);
	}

	public void HPKAAMFOCCB()
	{
		foreach (JDBLOLMMDJP item in LGEPKHPKJCE)
		{
			((PLKEENAIDCK)item).HPKAAMFOCCB();
		}
	}

	public T NKGFNBPBCGI<T>() where T : JDBLOLMMDJP
	{
		if (ADOCAFKMMDI.Count > 0)
		{
			LGEPKHPKJCE.AddRange(ADOCAFKMMDI);
			ADOCAFKMMDI.Clear();
		}
		foreach (JDBLOLMMDJP item in LGEPKHPKJCE)
		{
			if (item is T result)
			{
				return result;
			}
		}
		return null;
	}

	public void KBIEPEIGKDF()
	{
		foreach (JDBLOLMMDJP item in LGEPKHPKJCE)
		{
			((PLKEENAIDCK)item).KBIEPEIGKDF();
		}
	}

	public void HIEEPMPIBJD()
	{
		foreach (JDBLOLMMDJP item in LGEPKHPKJCE)
		{
			((IIMAKPCFDJK)item).HIEEPMPIBJD();
		}
	}

	public T FBINHPELHDE<T>() where T : JDBLOLMMDJP, new()
	{
		return NKGFNBPBCGI<T>() ?? JMIJKFHFCBK<T>();
	}

	public void BGEOHDGJPOC()
	{
		foreach (JDBLOLMMDJP item in LGEPKHPKJCE)
		{
			((KLIJODJNBGE)item).BGEOHDGJPOC();
		}
		LGEPKHPKJCE.Clear();
	}

	public bool DPJJKIIPOOP<T>(T HNPIOOMGDAA) where T : JDBLOLMMDJP
	{
		if (HNPIOOMGDAA == null)
		{
			return false;
		}
		if (!LGEPKHPKJCE.Remove(HNPIOOMGDAA))
		{
			return false;
		}
		((KLIJODJNBGE)HNPIOOMGDAA).BGEOHDGJPOC();
		return true;
	}

	public T JMIJKFHFCBK<T>() where T : JDBLOLMMDJP, new()
	{
		T val = new T();
		((KLIJODJNBGE)val).GCHGHJONMIB();
		ADOCAFKMMDI.Add(val);
		return val;
	}

	public void Update()
	{
		if (ADOCAFKMMDI.Count > 0)
		{
			LGEPKHPKJCE.AddRange(ADOCAFKMMDI);
			ADOCAFKMMDI.Clear();
		}
		foreach (JDBLOLMMDJP item in LGEPKHPKJCE)
		{
			((PLKEENAIDCK)item).Update();
		}
	}
}

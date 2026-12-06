using System.Collections.Generic;
using LogEngine;

public class PGMOLKLFINC<T> where T : class
{
	public HashSet<T> MDOEPDEILIN;

	public bool BBNMMPHOICO;

	public Dictionary<T, bool> LKGABACBFJG;

	public int PLOJGEPEHHL => MDOEPDEILIN.Count;

	public void INNHAOBEHPO()
	{
		BBNMMPHOICO = false;
		if (LKGABACBFJG == null)
		{
			return;
		}
		foreach (KeyValuePair<T, bool> item in LKGABACBFJG)
		{
			if (item.Value)
			{
				MDOEPDEILIN.Add(item.Key);
			}
			else
			{
				MDOEPDEILIN.Remove(item.Key);
			}
		}
		LKGABACBFJG.Clear();
	}

	public void LOCKCGNJKJN()
	{
		BBNMMPHOICO = true;
	}

	public void NIJCKENBIHJ(bool JEGNMDHHOPP = false)
	{
		if (BBNMMPHOICO && !JEGNMDHHOPP)
		{
			if (LKGABACBFJG == null)
			{
				LKGABACBFJG = new Dictionary<T, bool>();
			}
			{
				foreach (T item in MDOEPDEILIN)
				{
					if (LKGABACBFJG.TryGetValue(item, out var value))
					{
						if (!value)
						{
						}
					}
					else
					{
						LKGABACBFJG.Add(item, value: false);
					}
				}
				return;
			}
		}
		MDOEPDEILIN.Clear();
	}

	public bool BPHECINOEEH(T OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		if (BBNMMPHOICO)
		{
			if (LKGABACBFJG == null)
			{
				LKGABACBFJG = new Dictionary<T, bool>();
			}
			if (LKGABACBFJG.TryGetValue(OIAPNLFMIFI, out var value))
			{
				if (value)
				{
					return false;
				}
				LoggerHelper.Info("向缓存队列重复删除事件");
				return false;
			}
			LKGABACBFJG.Add(OIAPNLFMIFI, value: false);
			return true;
		}
		return MDOEPDEILIN.Remove(OIAPNLFMIFI);
	}

	public bool LDLOOKIHCMO(T OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		if (BBNMMPHOICO)
		{
			if (LKGABACBFJG == null)
			{
				LKGABACBFJG = new Dictionary<T, bool>();
			}
			if (LKGABACBFJG.TryGetValue(OIAPNLFMIFI, out var value))
			{
				if (value)
				{
					LoggerHelper.Error("向缓存队列重复添加事件 ");
					return false;
				}
				return false;
			}
			LKGABACBFJG.Add(OIAPNLFMIFI, value: true);
			return true;
		}
		return MDOEPDEILIN.Add(OIAPNLFMIFI);
	}

	public PGMOLKLFINC(int HGBFLAPDKOG)
	{
		MDOEPDEILIN = new HashSet<T>();
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class JJJPBPAKGCM
{
	private readonly List<uint> ECAMOPAFDIN = new List<uint>();

	private readonly HashSet<uint> HJEKKBAOAMA = new HashSet<uint>();

	private readonly HashSet<uint> JHGDGFKHJAB = new HashSet<uint>();

	private readonly Dictionary<uint, GHCJGELIJML> DMAODADHHEL = new Dictionary<uint, GHCJGELIJML>();

	private bool LECCCBMNDID;

	public int PLOJGEPEHHL => ECAMOPAFDIN.Count;

	public void NIJCKENBIHJ()
	{
		ECAMOPAFDIN.Clear();
		HJEKKBAOAMA.Clear();
		JHGDGFKHJAB.Clear();
		DMAODADHHEL.Clear();
		LECCCBMNDID = false;
	}

	private static bool ALCJBGEJJBM(GHCJGELIJML NLNIODAMACF)
	{
		if (NLNIODAMACF != null && NLNIODAMACF.NLCEOGLCJCH != KLHLNPFLBCH.Weekly)
		{
			return JLMMBKBOCMB.ANLECJJBPMN(NLNIODAMACF.NLCEOGLCJCH) <= JLMMBKBOCMB.ANLECJJBPMN(KLHLNPFLBCH.Weekly);
		}
		return false;
	}

	public bool KGCAKNEOCGF(IEnumerable<GHCJGELIJML> FDHAKJMAHMA)
	{
		if (FDHAKJMAHMA == null)
		{
			return false;
		}
		bool flag = false;
		foreach (GHCJGELIJML item in FDHAKJMAHMA)
		{
			if (ALCJBGEJJBM(item) && !JHGDGFKHJAB.Contains(item.NIGNAOPNOIE) && HJEKKBAOAMA.Add(item.NIGNAOPNOIE))
			{
				ECAMOPAFDIN.Add(item.NIGNAOPNOIE);
				DMAODADHHEL.set_Item(item.NIGNAOPNOIE, item);
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		MANNDOPOGJA();
		return true;
	}

	public bool GGMBBFPLMHH(uint MBEJEOAELJK)
	{
		bool result = JHGDGFKHJAB.Remove(MBEJEOAELJK);
		int num = ECAMOPAFDIN.IndexOf(MBEJEOAELJK);
		if (num >= 0)
		{
			if (num == 0)
			{
				LECCCBMNDID = false;
			}
			LNCCPPNBIDH(num);
			result = true;
		}
		return result;
	}

	[CompilerGenerated]
	private int BDLOLBFPIAK(uint DIKGEGCBPNH, uint IKPJFAAONCM)
	{
		DMAODADHHEL.TryGetValue(DIKGEGCBPNH, out var value);
		DMAODADHHEL.TryGetValue(IKPJFAAONCM, out var value2);
		if (value == null || value2 == null)
		{
			return DIKGEGCBPNH.CompareTo(IKPJFAAONCM);
		}
		return JLMMBKBOCMB.LHLHEADHNPO(value, value2);
	}

	private void LNCCPPNBIDH(int JFDBEBMJNEE)
	{
		uint num = ECAMOPAFDIN.get_Item(JFDBEBMJNEE);
		ECAMOPAFDIN.RemoveAt(JFDBEBMJNEE);
		HJEKKBAOAMA.Remove(num);
		DMAODADHHEL.Remove(num);
	}

	public bool IBNGOMEDHEE(uint MBEJEOAELJK)
	{
		if (ECAMOPAFDIN.Count == 0 || ECAMOPAFDIN.get_Item(0) != MBEJEOAELJK)
		{
			return false;
		}
		LNCCPPNBIDH(0);
		JHGDGFKHJAB.Add(MBEJEOAELJK);
		LECCCBMNDID = false;
		return true;
	}

	private static bool HHICKGKGMDJ(GHCJGELIJML NLNIODAMACF)
	{
		if (ALCJBGEJJBM(NLNIODAMACF))
		{
			if (NLNIODAMACF.BFNMHCFDELN != PABGMDOBDPM.Doing)
			{
				return NLNIODAMACF.BFNMHCFDELN == PABGMDOBDPM.CanFinish;
			}
			return true;
		}
		return false;
	}

	public bool ELHHPGGJPHC(APLPBDBPMJG MBBHKLONBBA, out GHCJGELIJML NLNIODAMACF)
	{
		NLNIODAMACF = null;
		if (MBBHKLONBBA == null)
		{
			return false;
		}
		while (ECAMOPAFDIN.Count > 0)
		{
			uint dONIJOKCEHD = ECAMOPAFDIN.get_Item(0);
			if (MBBHKLONBBA.BDBFECLFMJG(dONIJOKCEHD, out NLNIODAMACF) && HHICKGKGMDJ(NLNIODAMACF))
			{
				LECCCBMNDID = true;
				return true;
			}
			LNCCPPNBIDH(0);
			LECCCBMNDID = false;
		}
		return false;
	}

	private void MANNDOPOGJA()
	{
		int num = ((LECCCBMNDID && ECAMOPAFDIN.Count > 0) ? 1 : 0);
		if (ECAMOPAFDIN.Count - num > 1)
		{
			ECAMOPAFDIN.Sort(num, ECAMOPAFDIN.Count - num, Comparer<uint>.Create((uint DIKGEGCBPNH, uint IKPJFAAONCM) =>
			{
				DMAODADHHEL.TryGetValue(DIKGEGCBPNH, out var value);
				DMAODADHHEL.TryGetValue(IKPJFAAONCM, out var value2);
				return (value == null || value2 == null) ? DIKGEGCBPNH.CompareTo(IKPJFAAONCM) : JLMMBKBOCMB.LHLHEADHNPO(value, value2);
			}));
		}
	}
}

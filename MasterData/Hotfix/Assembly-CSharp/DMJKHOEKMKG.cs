using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DMJKHOEKMKG
{
	private Dictionary<string, string> NOMHLPEAECE = new Dictionary<string, string>();

	public void AONJIOIEOGI(string MNCLPFDDMCC, string HIIEBLHKJGL)
	{
		NOMHLPEAECE.set_Item(MNCLPFDDMCC, HIIEBLHKJGL);
	}

	public string KJJPOJBBBNL(string MNCLPFDDMCC)
	{
		string value = "";
		if (!NOMHLPEAECE.TryGetValue(MNCLPFDDMCC, out value))
		{
			return "";
		}
		return value;
	}

	public Color OBBOBPGNILO(string MNCLPFDDMCC, Color DEMILDDLMBN)
	{
		string value = "";
		if (!NOMHLPEAECE.TryGetValue(MNCLPFDDMCC, out value))
		{
			return DEMILDDLMBN;
		}
		return CKPHOEBPNLN.BCPJEEBHFKL(value, 0, Color.white);
	}

	public void LDLOOKIHCMO(string EFAOABPGIJN)
	{
		int i = 0;
		int length = EFAOABPGIJN.Length;
		string key = string.Empty;
		string empty = string.Empty;
		int num = 0;
		bool flag = false;
		for (; i < length; i++)
		{
			if (EFAOABPGIJN.get_Chars(i) == '=')
			{
				key = EFAOABPGIJN.Substring(num, i - num);
				num = i + 1;
				flag = true;
			}
			else if (EFAOABPGIJN.get_Chars(i) == ' ')
			{
				if (!flag)
				{
					Debug.LogErrorFormat("error param!");
					return;
				}
				empty = EFAOABPGIJN.Substring(num, i - num);
				num = i + 1;
				NOMHLPEAECE.set_Item(key, empty);
				flag = false;
			}
		}
		if (flag)
		{
			empty = EFAOABPGIJN.Substring(num);
			NOMHLPEAECE.set_Item(key, empty);
		}
	}

	public void LEMAOACPFLG(ref string MNCLPFDDMCC)
	{
		NOMHLPEAECE.Remove(MNCLPFDDMCC);
	}

	public string KJJPOJBBBNL(string MNCLPFDDMCC, string IEMBGKKIHJK)
	{
		string value = "";
		if (!NOMHLPEAECE.TryGetValue(MNCLPFDDMCC, out value))
		{
			return IEMBGKKIHJK;
		}
		return value;
	}

	public string IOACKHAMFAJ(string MNCLPFDDMCC)
	{
		string value = "";
		NOMHLPEAECE.TryGetValue(MNCLPFDDMCC, out value);
		return value;
	}

	public int OPENFIEDLLL(string MNCLPFDDMCC, int IEMBGKKIHJK)
	{
		string value = "";
		if (!NOMHLPEAECE.TryGetValue(MNCLPFDDMCC, out value))
		{
			return IEMBGKKIHJK;
		}
		int result = IEMBGKKIHJK;
		if (!int.TryParse(value, out result))
		{
			return IEMBGKKIHJK;
		}
		return result;
	}

	public bool KMGNCPIJAFH(string MNCLPFDDMCC)
	{
		return NOMHLPEAECE.ContainsKey(MNCLPFDDMCC);
	}

	public float MBDOIPJCHHC(string MNCLPFDDMCC, float IEMBGKKIHJK)
	{
		string value = "";
		if (!NOMHLPEAECE.TryGetValue(MNCLPFDDMCC, out value))
		{
			return IEMBGKKIHJK;
		}
		float result = IEMBGKKIHJK;
		if (!float.TryParse(value, out result))
		{
			return IEMBGKKIHJK;
		}
		return result;
	}

	public bool EKCALNNGBMP(string MNCLPFDDMCC, bool IEMBGKKIHJK)
	{
		string value = "";
		if (!NOMHLPEAECE.TryGetValue(MNCLPFDDMCC, out value))
		{
			return IEMBGKKIHJK;
		}
		bool result = IEMBGKKIHJK;
		if (!bool.TryParse(value, out result))
		{
			int result2 = 0;
			if (int.TryParse(value, out result2))
			{
				if (result2 != 0)
				{
					return true;
				}
				return false;
			}
			return IEMBGKKIHJK;
		}
		return result;
	}

	public override string ToString()
	{
		global::BJFOHJBJDFL<StringBuilder> bJFOHJBJDFL = AFNJPFGGDIH.DEEGJFCEPEH();
		try
		{
			StringBuilder iMBDBDFDNLH = bJFOHJBJDFL.IMBDBDFDNLH;
			iMBDBDFDNLH.AppendFormat("count:{0}", NOMHLPEAECE.Count);
			iMBDBDFDNLH.AppendLine();
			foreach (KeyValuePair<string, string> item in NOMHLPEAECE)
			{
				iMBDBDFDNLH.NAFGGNFJLPI("key:{0} value:{1}", item.Key, item.Value);
			}
			string result = iMBDBDFDNLH.ToString();
			iMBDBDFDNLH.Length = 0;
			return result;
		}
		finally
		{
			((IDisposable)bJFOHJBJDFL/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public int HCGABMGNKML()
	{
		return NOMHLPEAECE.Count;
	}

	public void GCOIBHGFMOC()
	{
		NOMHLPEAECE.Clear();
	}
}

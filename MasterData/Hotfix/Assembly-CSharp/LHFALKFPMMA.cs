using System.Collections.Generic;
using GF2.FixedMath;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public static class LHFALKFPMMA
{
	public static Vector3 DABFGEAIMIC(this RepeatedField<uint> IMBDBDFDNLH)
	{
		Vector3 zero = Vector3.zero;
		if (IMBDBDFDNLH.Count > 0)
		{
			zero.x = (float)IMBDBDFDNLH[0] / 100f;
		}
		if (IMBDBDFDNLH.Count > 1)
		{
			zero.y = (float)IMBDBDFDNLH[1] / 100f;
		}
		if (IMBDBDFDNLH.Count > 2)
		{
			zero.z = (float)IMBDBDFDNLH[2] / 100f;
		}
		return zero;
	}

	public static float BHHAHMOFEHE(this float IMBDBDFDNLH)
	{
		return IMBDBDFDNLH * IMBDBDFDNLH;
	}

	public static int BHHAHMOFEHE(this int IMBDBDFDNLH)
	{
		return IMBDBDFDNLH * IMBDBDFDNLH;
	}

	private static bool OEMIFBMNKJC<T>(string DMLAAAJAFLL, out T IMBDBDFDNLH)
	{
		IMBDBDFDNLH = default;
		if (typeof(T) == typeof(int))
		{
			if (!int.TryParse(DMLAAAJAFLL, out var result))
			{
				return false;
			}
			IMBDBDFDNLH = (T)(object)result;
			return true;
		}
		if (typeof(T) == typeof(uint))
		{
			if (!uint.TryParse(DMLAAAJAFLL, out var result2))
			{
				return false;
			}
			IMBDBDFDNLH = (T)(object)result2;
			return true;
		}
		if (typeof(T) == typeof(string))
		{
			IMBDBDFDNLH = (T)(object)DMLAAAJAFLL;
			return true;
		}
		return false;
	}

	public static List<KeyValuePair<TKey, TValue>> IHDGGACEADH<TKey, TValue>(this MapField<TKey, TValue> DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return null;
		}
		List<KeyValuePair<TKey, TValue>> list = new List<KeyValuePair<TKey, TValue>>();
		foreach (KeyValuePair<TKey, TValue> item in DMLAAAJAFLL)
		{
			list.Add(new KeyValuePair<TKey, TValue>(item.Key, item.Value));
		}
		return list;
	}

	public static BNDOBNBJFBP AEMJODJAIPA(this Vector3 PLBJLNMMDCI, float GNOCJFGCECL = 0f)
	{
		if (PLBJLNMMDCI == Vector3.zero && GNOCJFGCECL == 0f)
		{
			return null;
		}
		return new BNDOBNBJFBP
		{
			IKJFNPEOLAC = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(PLBJLNMMDCI.x), JDOHLMPODPI.HHFMPOOCNNB)),
			GDHJNDIODKJ = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(PLBJLNMMDCI.y), JDOHLMPODPI.HHFMPOOCNNB)),
			EBPAPNPPMIB = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(PLBJLNMMDCI.z), JDOHLMPODPI.HHFMPOOCNNB)),
			IONGNCKDGBP = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(GNOCJFGCECL), JDOHLMPODPI.HHFMPOOCNNB))
		};
	}

	public static Vector3 DABFGEAIMIC(this RepeatedField<int> IMBDBDFDNLH)
	{
		Vector3 zero = Vector3.zero;
		if (IMBDBDFDNLH.Count > 0)
		{
			zero.x = (float)IMBDBDFDNLH[0] / 100f;
		}
		if (IMBDBDFDNLH.Count > 1)
		{
			zero.y = (float)IMBDBDFDNLH[1] / 100f;
		}
		if (IMBDBDFDNLH.Count > 2)
		{
			zero.z = (float)IMBDBDFDNLH[2] / 100f;
		}
		return zero;
	}

	public static Vector3 DABFGEAIMIC(this int[] IMBDBDFDNLH)
	{
		Vector3 zero = Vector3.zero;
		if (IMBDBDFDNLH.Length != 0)
		{
			zero.x = (float)IMBDBDFDNLH[0] / 100f;
		}
		if (IMBDBDFDNLH.Length > 1)
		{
			zero.y = (float)IMBDBDFDNLH[1] / 100f;
		}
		if (IMBDBDFDNLH.Length > 2)
		{
			zero.z = (float)IMBDBDFDNLH[2] / 100f;
		}
		return zero;
	}

	public static BNDOBNBJFBP AEMJODJAIPA(this EMNMIEHMDCH IAIFFMAPALJ)
	{
		return new BNDOBNBJFBP
		{
			IKJFNPEOLAC = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(IAIFFMAPALJ.NNIKPDKALCI.x), JDOHLMPODPI.HHFMPOOCNNB)),
			GDHJNDIODKJ = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(IAIFFMAPALJ.NNIKPDKALCI.y), JDOHLMPODPI.HHFMPOOCNNB)),
			EBPAPNPPMIB = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(IAIFFMAPALJ.NNIKPDKALCI.z), JDOHLMPODPI.HHFMPOOCNNB)),
			IONGNCKDGBP = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(IAIFFMAPALJ.GKNDENADGJN.eulerAngles.y), JDOHLMPODPI.HHFMPOOCNNB))
		};
	}

	public static List<KeyValuePair<TKey, TValue>> IHDGGACEADH<TKey, TValue>(this string DMLAAAJAFLL)
	{
		if (string.IsNullOrEmpty(DMLAAAJAFLL))
		{
			return null;
		}
		List<KeyValuePair<TKey, TValue>> list = new List<KeyValuePair<TKey, TValue>>();
		string[] array = DMLAAAJAFLL.Split(',');
		foreach (string text in array)
		{
			if (!text.Contains(":"))
			{
				continue;
			}
			string[] array2 = text.Split(':');
			if (array2.Length >= 2)
			{
				if (!OEMIFBMNKJC<TKey>(array2[0], out var IMBDBDFDNLH) || !OEMIFBMNKJC<TValue>(array2[1], out var IMBDBDFDNLH2))
				{
					LoggerHelper.Error("Failed to convert key/value pair '" + text + "' to " + typeof(TKey).Name + "/" + typeof(TValue).Name + ". Supported types: int, uint, string.");
				}
				else
				{
					list.Add(new KeyValuePair<TKey, TValue>(IMBDBDFDNLH, IMBDBDFDNLH2));
				}
			}
		}
		return list;
	}

	public static BNDOBNBJFBP AEMJODJAIPA(this Vector3 PLBJLNMMDCI, Quaternion LLKOLAIIBDB)
	{
		return new BNDOBNBJFBP
		{
			IKJFNPEOLAC = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(PLBJLNMMDCI.x), JDOHLMPODPI.HHFMPOOCNNB)),
			GDHJNDIODKJ = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(PLBJLNMMDCI.y), JDOHLMPODPI.HHFMPOOCNNB)),
			EBPAPNPPMIB = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(PLBJLNMMDCI.z), JDOHLMPODPI.HHFMPOOCNNB)),
			IONGNCKDGBP = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(LLKOLAIIBDB.eulerAngles.y), JDOHLMPODPI.HHFMPOOCNNB))
		};
	}
}

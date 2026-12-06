using System;
using System.Collections;
using System.Collections.Generic;

[AKKEFECJKHH]
public class FDDNKAKLHJP : DIAOJFJKICD
{
	private Dictionary<Type, global::PPJPCMMKKCL<object>> CHOFFPGEOAG = new Dictionary<Type, global::PPJPCMMKKCL<object>>();

	public void POKFADCPIHE(IDictionary LFDMOFIHHII)
	{
		if (LFDMOFIHHII == null || !DFFBIHKPFDF(LFDMOFIHHII.GetType(), LFDMOFIHHII))
		{
			return;
		}
		foreach (object key in LFDMOFIHHII.Keys)
		{
			if (key is ADBLGNPIBCJ bPNAMLNEDMJ)
			{
				OHBIFCKAMBO(bPNAMLNEDMJ);
			}
		}
		foreach (object value in LFDMOFIHHII.Values)
		{
			if (value is ADBLGNPIBCJ bPNAMLNEDMJ2)
			{
				OHBIFCKAMBO(bPNAMLNEDMJ2);
			}
		}
		LFDMOFIHHII.Clear();
	}

	public T[] GMBACJEEACH<T>(Type NKBMALKBOCC, int CCFNJIAIHMB)
	{
		if (NKBMALKBOCC == null)
		{
			return null;
		}
		T[] array = null;
		if (CHOFFPGEOAG.TryGetValue(NKBMALKBOCC, out var value))
		{
			foreach (object item in value)
			{
				if (((T[])item).Length == CCFNJIAIHMB)
				{
					array = (T[])item;
					value.Remove(item);
					break;
				}
			}
		}
		return array ?? ((T[])Activator.CreateInstance(NKBMALKBOCC, CCFNJIAIHMB));
	}

	public void CNCPCIANMPM<TL, V>(TL GIANBBJADPH) where TL : ICollection<V>
	{
		if (GIANBBJADPH == null || !DFFBIHKPFDF(GIANBBJADPH.GetType(), GIANBBJADPH))
		{
			return;
		}
		foreach (V item in GIANBBJADPH)
		{
			if (item is ADBLGNPIBCJ bPNAMLNEDMJ)
			{
				OHBIFCKAMBO(bPNAMLNEDMJ);
			}
		}
		GIANBBJADPH.Clear();
	}

	public void OHBIFCKAMBO(ADBLGNPIBCJ BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && DFFBIHKPFDF(BPNAMLNEDMJ.GetType(), BPNAMLNEDMJ))
		{
			BPNAMLNEDMJ.APPDBDPPKNO(this);
		}
	}

	public void HLLDFDHEBDH<T>(T[] GIANBBJADPH)
	{
		if (GIANBBJADPH == null || !DFFBIHKPFDF(GIANBBJADPH.GetType(), GIANBBJADPH))
		{
			return;
		}
		for (int i = 0; i < GIANBBJADPH.Length; i++)
		{
			if (GIANBBJADPH[i] is ADBLGNPIBCJ bPNAMLNEDMJ)
			{
				OHBIFCKAMBO(bPNAMLNEDMJ);
			}
		}
		Array.Clear(GIANBBJADPH, 0, GIANBBJADPH.Length);
	}

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<Type, global::PPJPCMMKKCL<object>> item in CHOFFPGEOAG)
		{
			item.Value.Clear();
			JNIOMFNJBID.EJCOJJOOHFG(item.Value);
		}
		CHOFFPGEOAG.Clear();
	}

	public void POKFADCPIHE<TD, K, V>(TD GIANBBJADPH) where TD : IDictionary<K, V>
	{
		if (GIANBBJADPH == null || !DFFBIHKPFDF(GIANBBJADPH.GetType(), GIANBBJADPH))
		{
			return;
		}
		foreach (KeyValuePair<K, V> item in GIANBBJADPH)
		{
			if (item.Key is ADBLGNPIBCJ bPNAMLNEDMJ)
			{
				OHBIFCKAMBO(bPNAMLNEDMJ);
			}
			if (item.Value is ADBLGNPIBCJ bPNAMLNEDMJ2)
			{
				OHBIFCKAMBO(bPNAMLNEDMJ2);
			}
		}
		GIANBBJADPH.Clear();
	}

	public T GMBACJEEACH<T>(Type NKBMALKBOCC)
	{
		if (NKBMALKBOCC == null)
		{
			return default;
		}
		T val = default;
		if (CHOFFPGEOAG.TryGetValue(NKBMALKBOCC, out var value) && value.Count != 0)
		{
			using (HashSet<object>.Enumerator enumerator = value.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					val = (T)enumerator.Current;
				}
			}
			if (val != null && !value.Remove(val))
			{
				NKPCJIMOOLG.HCACLDKOOCC($"hashSet remove fail!!!!, hashCode : {val.GetHashCode()}");
			}
		}
		if (val != null)
		{
			return val;
		}
		return (T)Activator.CreateInstance(NKBMALKBOCC);
	}

	public void CNCPCIANMPM(IList JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ == null || !DFFBIHKPFDF(JPFCMHEDDEJ.GetType(), JPFCMHEDDEJ))
		{
			return;
		}
		foreach (object item in JPFCMHEDDEJ)
		{
			if (item is ADBLGNPIBCJ bPNAMLNEDMJ)
			{
				OHBIFCKAMBO(bPNAMLNEDMJ);
			}
		}
		JPFCMHEDDEJ.Clear();
	}

	private bool DFFBIHKPFDF(Type PAPJDGEPNMB, object BPNAMLNEDMJ)
	{
		if (!CHOFFPGEOAG.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<object>>.BPNNBLKPKGL();
			CHOFFPGEOAG.Add(PAPJDGEPNMB, value);
		}
		if (value.Contains(BPNAMLNEDMJ))
		{
			return false;
		}
		value.Add(BPNAMLNEDMJ);
		return true;
	}
}

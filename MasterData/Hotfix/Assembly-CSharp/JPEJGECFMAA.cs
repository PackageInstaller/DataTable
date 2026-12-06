using System.Collections.Generic;
using GF.DarKov.ECS;
using UnityEngine;

public class JPEJGECFMAA
{
	private readonly struct MJOJPLMKCEG(string MDLJCPCEJCM, string JNMGEKPDOCF, string DMDHHKAKIGL)
	{
		public readonly string BDFDDDMNJBL = MDLJCPCEJCM;

		public readonly string BOMFNOBHNJA = JNMGEKPDOCF;

		public readonly string AOHJHBNOAIM = DMDHHKAKIGL;
	}

	public Dictionary<string, UnionValue> MHJJIJFELHB = new Dictionary<string, UnionValue>();

	public Dictionary<string, FLKACIIKLNC> PMBNMNCHHNI = new Dictionary<string, FLKACIIKLNC>();

	public Dictionary<string, long> NEOLPKLHCKJ = new Dictionary<string, long>();

	public Dictionary<string, object> FGEMCGPJPKB = new Dictionary<string, object>();

	private readonly Dictionary<string, MJOJPLMKCEG> INDMJCIPHGJ = new Dictionary<string, MJOJPLMKCEG>();

	public bool OOCOIBFDPPE(string JJHIEGJDPCP, out int IOACKHAMFAJ)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			IOACKHAMFAJ = UnionValue.MEKONCAOKFG(value);
			return true;
		}
		IOACKHAMFAJ = 0;
		return false;
	}

	public void MGHDDJJGMBG(string JJHIEGJDPCP, float IMBDBDFDNLH)
	{
		UnionValue unionValue = default;
		unionValue = UnionValue.MEKONCAOKFG(IMBDBDFDNLH);
		MHJJIJFELHB.set_Item(JJHIEGJDPCP, unionValue);
		PMBNMNCHHNI.set_Item(JJHIEGJDPCP, FLKACIIKLNC.UnionValue);
	}

	public Vector3 MIMKBJLCCNP(string JJHIEGJDPCP)
	{
		string key = IEMNALIBAPM(JJHIEGJDPCP, "vectorX");
		string key2 = IEMNALIBAPM(JJHIEGJDPCP, "vectorY");
		string key3 = IEMNALIBAPM(JJHIEGJDPCP, "vectorZ");
		if (MHJJIJFELHB.TryGetValue(key, out var value) && MHJJIJFELHB.TryGetValue(key2, out var value2) && MHJJIJFELHB.TryGetValue(key3, out var value3))
		{
			return new Vector3(UnionValue.MEKONCAOKFG(value), UnionValue.MEKONCAOKFG(value2), UnionValue.MEKONCAOKFG(value3));
		}
		return Vector3.zero;
	}

	public int OOCOIBFDPPE(string JJHIEGJDPCP)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return UnionValue.MEKONCAOKFG(value);
		}
		return 0;
	}

	public T FFIDBACBGBP<T>(string JJHIEGJDPCP) where T : class
	{
		if (!FGEMCGPJPKB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return null;
		}
		return value as T;
	}

	public bool CCLNPLIBHLP(string JJHIEGJDPCP, out Vector2 IOACKHAMFAJ)
	{
		string key = IEMNALIBAPM(JJHIEGJDPCP, "vectorX");
		string key2 = IEMNALIBAPM(JJHIEGJDPCP, "vectorY");
		if (MHJJIJFELHB.TryGetValue(key, out var value) && MHJJIJFELHB.TryGetValue(key2, out var value2))
		{
			IOACKHAMFAJ = new Vector2(UnionValue.MEKONCAOKFG(value), UnionValue.MEKONCAOKFG(value2));
			return true;
		}
		IOACKHAMFAJ = Vector2.zero;
		return false;
	}

	public bool MDCMFDINKNC(string JJHIEGJDPCP, out UnionType CIAJKEHBBNE)
	{
		CIAJKEHBBNE = UnionType.None;
		if (!PMBNMNCHHNI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		if (value != FLKACIIKLNC.UnionValue)
		{
			return false;
		}
		if (!MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value2))
		{
			return false;
		}
		CIAJKEHBBNE = value2.ValueType;
		return true;
	}

	public void KJKLIJABDBG(string JJHIEGJDPCP, Vector3 IMBDBDFDNLH)
	{
		string key = IEMNALIBAPM(JJHIEGJDPCP, "vectorX");
		UnionValue unionValue = default;
		unionValue = UnionValue.MEKONCAOKFG(IMBDBDFDNLH.x);
		string key2 = IEMNALIBAPM(JJHIEGJDPCP, "vectorY");
		UnionValue unionValue2 = default;
		unionValue2 = UnionValue.MEKONCAOKFG(IMBDBDFDNLH.y);
		string key3 = IEMNALIBAPM(JJHIEGJDPCP, "vectorZ");
		UnionValue unionValue3 = default;
		unionValue3 = UnionValue.MEKONCAOKFG(IMBDBDFDNLH.z);
		MHJJIJFELHB.set_Item(key, unionValue);
		MHJJIJFELHB.set_Item(key2, unionValue2);
		MHJJIJFELHB.set_Item(key3, unionValue3);
		PMBNMNCHHNI.set_Item(JJHIEGJDPCP, FLKACIIKLNC.Vector3);
	}

	public uint JHAPJIMPIDE(string JJHIEGJDPCP)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return UnionValue.MEKONCAOKFG(value);
		}
		return 0u;
	}

	public void NDAOGGFFPGD(string JJHIEGJDPCP, Vector2 IMBDBDFDNLH)
	{
		string key = IEMNALIBAPM(JJHIEGJDPCP, "vectorX");
		UnionValue unionValue = default;
		unionValue = UnionValue.MEKONCAOKFG(IMBDBDFDNLH.x);
		string key2 = IEMNALIBAPM(JJHIEGJDPCP, "vectorY");
		UnionValue unionValue2 = default;
		unionValue2 = UnionValue.MEKONCAOKFG(IMBDBDFDNLH.y);
		MHJJIJFELHB.set_Item(key, unionValue);
		MHJJIJFELHB.set_Item(key2, unionValue2);
		PMBNMNCHHNI.set_Item(JJHIEGJDPCP, FLKACIIKLNC.Vector2);
	}

	public bool JHAPJIMPIDE(string JJHIEGJDPCP, out uint IOACKHAMFAJ)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			IOACKHAMFAJ = UnionValue.MEKONCAOKFG(value);
			return true;
		}
		IOACKHAMFAJ = 0u;
		return false;
	}

	public float EMNDFIBKDBE(string JJHIEGJDPCP)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return UnionValue.MEKONCAOKFG(value);
		}
		return 0f;
	}

	public Vector2 CCLNPLIBHLP(string JJHIEGJDPCP)
	{
		string key = IEMNALIBAPM(JJHIEGJDPCP, "vectorX");
		string key2 = IEMNALIBAPM(JJHIEGJDPCP, "vectorY");
		if (MHJJIJFELHB.TryGetValue(key, out var value) && MHJJIJFELHB.TryGetValue(key2, out var value2))
		{
			return new Vector2(UnionValue.MEKONCAOKFG(value), UnionValue.MEKONCAOKFG(value2));
		}
		return Vector2.zero;
	}

	public void JLMFMPLFJFL(string JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		UnionValue unionValue = default;
		unionValue = UnionValue.MEKONCAOKFG(IMBDBDFDNLH);
		MHJJIJFELHB.set_Item(JJHIEGJDPCP, unionValue);
		PMBNMNCHHNI.set_Item(JJHIEGJDPCP, FLKACIIKLNC.UnionValue);
	}

	public void HOFNHGOGACB(string JJHIEGJDPCP, bool IMBDBDFDNLH)
	{
		UnionValue unionValue = default;
		unionValue = UnionValue.MEKONCAOKFG(IMBDBDFDNLH);
		MHJJIJFELHB.set_Item(JJHIEGJDPCP, unionValue);
		PMBNMNCHHNI.set_Item(JJHIEGJDPCP, FLKACIIKLNC.UnionValue);
	}

	public void HCLEBFNIMHE(string JJHIEGJDPCP, uint IMBDBDFDNLH)
	{
		UnionValue unionValue = default;
		unionValue = UnionValue.MEKONCAOKFG(IMBDBDFDNLH);
		MHJJIJFELHB.set_Item(JJHIEGJDPCP, unionValue);
		PMBNMNCHHNI.set_Item(JJHIEGJDPCP, FLKACIIKLNC.UnionValue);
	}

	private MJOJPLMKCEG JIDBPBGHICH(string JJHIEGJDPCP)
	{
		if (!INDMJCIPHGJ.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = new MJOJPLMKCEG(JJHIEGJDPCP + "_preventing_conflicts_vectorX", JJHIEGJDPCP + "_preventing_conflicts_vectorY", JJHIEGJDPCP + "_preventing_conflicts_vectorZ");
			INDMJCIPHGJ.set_Item(JJHIEGJDPCP, value);
		}
		return value;
	}

	public bool MIMKBJLCCNP(string JJHIEGJDPCP, out Vector3 IOACKHAMFAJ)
	{
		string key = IEMNALIBAPM(JJHIEGJDPCP, "vectorX");
		string key2 = IEMNALIBAPM(JJHIEGJDPCP, "vectorY");
		string key3 = IEMNALIBAPM(JJHIEGJDPCP, "vectorZ");
		if (MHJJIJFELHB.TryGetValue(key, out var value) && MHJJIJFELHB.TryGetValue(key2, out var value2) && MHJJIJFELHB.TryGetValue(key3, out var value3))
		{
			IOACKHAMFAJ = new Vector3(UnionValue.MEKONCAOKFG(value), UnionValue.MEKONCAOKFG(value2), UnionValue.MEKONCAOKFG(value3));
			return true;
		}
		IOACKHAMFAJ = Vector3.zero;
		return false;
	}

	private string IEMNALIBAPM(string JJHIEGJDPCP, string NGKJKFEJOLI)
	{
		MJOJPLMKCEG mJOJPLMKCEG = JIDBPBGHICH(JJHIEGJDPCP);
		return NGKJKFEJOLI switch
		{
			"vectorX" => mJOJPLMKCEG.BDFDDDMNJBL, 
			"vectorY" => mJOJPLMKCEG.BOMFNOBHNJA, 
			"vectorZ" => mJOJPLMKCEG.AOHJHBNOAIM, 
			_ => JJHIEGJDPCP + "_preventing_conflicts_" + NGKJKFEJOLI, 
		};
	}

	public bool EMNDFIBKDBE(string JJHIEGJDPCP, out float IOACKHAMFAJ)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			IOACKHAMFAJ = UnionValue.MEKONCAOKFG(value);
			return true;
		}
		IOACKHAMFAJ = 0f;
		return false;
	}

	public void KAIBLACOIOI(string JJHIEGJDPCP, long IMBDBDFDNLH)
	{
		NEOLPKLHCKJ.set_Item(JJHIEGJDPCP, IMBDBDFDNLH);
		PMBNMNCHHNI.set_Item(JJHIEGJDPCP, FLKACIIKLNC.UnionValue);
	}

	public long JIEGBJCGBEH(string JJHIEGJDPCP)
	{
		if (NEOLPKLHCKJ.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return 0L;
	}

	public void NDMHNCNECEO(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		FGEMCGPJPKB.set_Item(JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public bool HMJGALHBBFB<T>()
	{
		return HMJGALHBBFB(typeof(T).FullName);
	}

	public bool HMJGALHBBFB(string JJHIEGJDPCP)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return UnionValue.MEKONCAOKFG(value);
		}
		return false;
	}

	public object FFIDBACBGBP(string JJHIEGJDPCP)
	{
		if (!FGEMCGPJPKB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return null;
		}
		return value;
	}

	public void HOFNHGOGACB<T>(bool IMBDBDFDNLH)
	{
		HOFNHGOGACB(typeof(T).FullName, IMBDBDFDNLH);
	}

	public void EOOMCHGMCGI(string JJHIEGJDPCP)
	{
		FGEMCGPJPKB.Remove(JJHIEGJDPCP);
	}

	public void KJIKAAIHAGN(string JJHIEGJDPCP)
	{
		PMBNMNCHHNI.TryGetValue(JJHIEGJDPCP, out var value);
		if (value == FLKACIIKLNC.Vector2)
		{
			string key = IEMNALIBAPM(JJHIEGJDPCP, "vectorX");
			string key2 = IEMNALIBAPM(JJHIEGJDPCP, "vectorY");
			MHJJIJFELHB.Remove(key);
			MHJJIJFELHB.Remove(key2);
		}
		else
		{
			MHJJIJFELHB.Remove(JJHIEGJDPCP);
		}
		PMBNMNCHHNI.Remove(JJHIEGJDPCP);
	}
}

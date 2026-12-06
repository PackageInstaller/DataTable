using System;
using System.Collections.Generic;
using GF.DarKov;
using GF.DarKov.ECS;
using LogEngine;
using UnityEngine;

public class IKGIAKKDHIC
{
	public delegate void KNBIBGNPILO(string JJHIEGJDPCP);

	private JPEJGECFMAA JMPFMEIHELG = new JPEJGECFMAA();

	private Dictionary<string, KNBIBGNPILO> KKIDFIJCBJF = new Dictionary<string, KNBIBGNPILO>();

	private Dictionary<string, ParameterType> NMGGODBFLDB = new Dictionary<string, ParameterType>();

	public float EMNDFIBKDBE(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.EMNDFIBKDBE(JJHIEGJDPCP);
	}

	public bool HMJGALHBBFB(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.HMJGALHBBFB(JJHIEGJDPCP);
	}

	public void JLMFMPLFJFL(string JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		if (OOCOIBFDPPE(JJHIEGJDPCP) != IMBDBDFDNLH)
		{
			JMPFMEIHELG.JLMFMPLFJFL(JJHIEGJDPCP, IMBDBDFDNLH);
			IKAPHEIMCDL(JJHIEGJDPCP);
		}
	}

	public void HOFNHGOGACB(string JJHIEGJDPCP, bool IMBDBDFDNLH)
	{
		if (HMJGALHBBFB(JJHIEGJDPCP) != IMBDBDFDNLH)
		{
			JMPFMEIHELG.HOFNHGOGACB(JJHIEGJDPCP, IMBDBDFDNLH);
			IKAPHEIMCDL(JJHIEGJDPCP);
		}
	}

	public object FFIDBACBGBP(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.FFIDBACBGBP(JJHIEGJDPCP);
	}

	private bool POJJAJLFHIK(bool IMBDBDFDNLH, AnimatorConditionMode GDOKHMHOCKH)
	{
		switch (GDOKHMHOCKH)
		{
		case AnimatorConditionMode.If:
			return IMBDBDFDNLH;
		case AnimatorConditionMode.IfNot:
			return !IMBDBDFDNLH;
		default:
			LoggerHelper.Error($"case error!");
			return false;
		}
	}

	public Dictionary<string, FLKACIIKLNC> JCIMMNKBFND()
	{
		return new Dictionary<string, FLKACIIKLNC>(JMPFMEIHELG.PMBNMNCHHNI);
	}

	public void IFCJIADCJDM(string JJHIEGJDPCP, uint IMBDBDFDNLH)
	{
		if (FJMAIAINJKD(JJHIEGJDPCP) != IMBDBDFDNLH)
		{
			JMPFMEIHELG.HCLEBFNIMHE(JJHIEGJDPCP, IMBDBDFDNLH);
			IKAPHEIMCDL(JJHIEGJDPCP);
		}
	}

	public bool JPGGJIDOMLD(ConditionData FJPEDDJOIPP)
	{
		string parameter = FJPEDDJOIPP.parameter;
		AnimatorConditionMode mode = FJPEDDJOIPP.mode;
		switch (NMGGODBFLDB.get_Item(parameter))
		{
		case ParameterType.Boolean:
		{
			bool iMBDBDFDNLH = HMJGALHBBFB(parameter);
			return POJJAJLFHIK(iMBDBDFDNLH, mode);
		}
		case ParameterType.Integer:
			return JPGGJIDOMLD(OOCOIBFDPPE(parameter), FJPEDDJOIPP.threshold, mode);
		case ParameterType.Float:
			return JPGGJIDOMLD(EMNDFIBKDBE(parameter), FJPEDDJOIPP.threshold, mode);
		case ParameterType.Trigger:
			LoggerHelper.Error($"暂不支持Trigger!");
			return false;
		default:
			return false;
		}
	}

	public bool MDCMFDINKNC(string JJHIEGJDPCP, out UnionType CIAJKEHBBNE)
	{
		return JMPFMEIHELG.MDCMFDINKNC(JJHIEGJDPCP, out CIAJKEHBBNE);
	}

	public T FFIDBACBGBP<T>(string JJHIEGJDPCP) where T : class
	{
		return JMPFMEIHELG.FFIDBACBGBP<T>(JJHIEGJDPCP);
	}

	public void EOOMCHGMCGI(string JJHIEGJDPCP)
	{
		JMPFMEIHELG.EOOMCHGMCGI(JJHIEGJDPCP);
	}

	public void NDMHNCNECEO(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		JMPFMEIHELG.NDMHNCNECEO(JJHIEGJDPCP, IMBDBDFDNLH);
		IKAPHEIMCDL(JJHIEGJDPCP);
	}

	public void HEFNMPNECFI(ParameterData OHONBAIHFMB)
	{
		NMGGODBFLDB.set_Item(OHONBAIHFMB.name, OHONBAIHFMB.type);
		switch (OHONBAIHFMB.type)
		{
		case ParameterType.Boolean:
			HOFNHGOGACB(OHONBAIHFMB.name, OHONBAIHFMB.boolValue);
			break;
		case ParameterType.Integer:
			JLMFMPLFJFL(OHONBAIHFMB.name, OHONBAIHFMB.intValue);
			break;
		case ParameterType.Float:
			MGHDDJJGMBG(OHONBAIHFMB.name, OHONBAIHFMB.floatValue);
			break;
		case ParameterType.Trigger:
			LoggerHelper.Error($"暂不支持Trigger!");
			break;
		}
	}

	public long JIEGBJCGBEH(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.JIEGBJCGBEH(JJHIEGJDPCP);
	}

	public void MGHDDJJGMBG(string JJHIEGJDPCP, float IMBDBDFDNLH)
	{
		if (!Mathf.Approximately(EMNDFIBKDBE(JJHIEGJDPCP), IMBDBDFDNLH))
		{
			JMPFMEIHELG.MGHDDJJGMBG(JJHIEGJDPCP, IMBDBDFDNLH);
			IKAPHEIMCDL(JJHIEGJDPCP);
		}
	}

	public void KJKLIJABDBG(string JJHIEGJDPCP, Vector3 IMBDBDFDNLH)
	{
		if (!(MIMKBJLCCNP(JJHIEGJDPCP) == IMBDBDFDNLH))
		{
			JMPFMEIHELG.KJKLIJABDBG(JJHIEGJDPCP, IMBDBDFDNLH);
			IKAPHEIMCDL(JJHIEGJDPCP);
		}
	}

	public Dictionary<string, ParameterType> HBEELHPBIGK()
	{
		return new Dictionary<string, ParameterType>(NMGGODBFLDB);
	}

	public Vector2 CCLNPLIBHLP(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.CCLNPLIBHLP(JJHIEGJDPCP);
	}

	public void MODICEEOPPK(string JJHIEGJDPCP, KNBIBGNPILO JJKNCOLEFOO)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			throw new ArgumentNullException("key");
		}
		if (JJKNCOLEFOO == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (KKIDFIJCBJF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			KNBIBGNPILO kNBIBGNPILO = (KNBIBGNPILO)Delegate.Remove(value, JJKNCOLEFOO);
			if (kNBIBGNPILO != null)
			{
				KKIDFIJCBJF.set_Item(JJHIEGJDPCP, kNBIBGNPILO);
			}
			else
			{
				KKIDFIJCBJF.Remove(JJHIEGJDPCP);
			}
		}
		else
		{
			Debug.LogWarning($"No listeners found for key: {JJHIEGJDPCP}");
		}
	}

	private bool JOJLCKEOGEL(bool IMBDBDFDNLH)
	{
		return IMBDBDFDNLH;
	}

	public uint FJMAIAINJKD(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.JHAPJIMPIDE(JJHIEGJDPCP);
	}

	public void DBIALFIGICB()
	{
		KKIDFIJCBJF.Clear();
	}

	public int OOCOIBFDPPE(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.OOCOIBFDPPE(JJHIEGJDPCP);
	}

	public void BKLNOBHICGJ(string JJHIEGJDPCP, KNBIBGNPILO JJKNCOLEFOO)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			throw new ArgumentNullException("key");
		}
		if (JJKNCOLEFOO == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (KKIDFIJCBJF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			KKIDFIJCBJF.set_Item(JJHIEGJDPCP, (KNBIBGNPILO)Delegate.Combine(value, JJKNCOLEFOO));
		}
		else
		{
			KKIDFIJCBJF.set_Item(JJHIEGJDPCP, JJKNCOLEFOO);
		}
	}

	public static bool JPGGJIDOMLD(float IMBDBDFDNLH, float FFJNBOFAEKN, AnimatorConditionMode GDOKHMHOCKH)
	{
		switch (GDOKHMHOCKH)
		{
		case AnimatorConditionMode.Greater:
			return IMBDBDFDNLH > FFJNBOFAEKN;
		case AnimatorConditionMode.Less:
			return IMBDBDFDNLH < FFJNBOFAEKN;
		case AnimatorConditionMode.Equals:
			return Mathf.Approximately(IMBDBDFDNLH, FFJNBOFAEKN);
		case AnimatorConditionMode.NotEqual:
			return !Mathf.Approximately(IMBDBDFDNLH, FFJNBOFAEKN);
		default:
			LoggerHelper.Error($"case error!");
			return false;
		}
	}

	public void KAIBLACOIOI(string JJHIEGJDPCP, long IMBDBDFDNLH)
	{
		if (JIEGBJCGBEH(JJHIEGJDPCP) != IMBDBDFDNLH)
		{
			JMPFMEIHELG.KAIBLACOIOI(JJHIEGJDPCP, IMBDBDFDNLH);
			IKAPHEIMCDL(JJHIEGJDPCP);
		}
	}

	public void IKAPHEIMCDL(string JJHIEGJDPCP)
	{
		if (string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			throw new ArgumentNullException("key");
		}
		if (KKIDFIJCBJF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value?.Invoke(JJHIEGJDPCP);
		}
	}

	public Vector3 MIMKBJLCCNP(string JJHIEGJDPCP)
	{
		return JMPFMEIHELG.MIMKBJLCCNP(JJHIEGJDPCP);
	}

	public void NDAOGGFFPGD(string JJHIEGJDPCP, Vector2 IMBDBDFDNLH)
	{
		if (!(CCLNPLIBHLP(JJHIEGJDPCP) == IMBDBDFDNLH))
		{
			JMPFMEIHELG.NDAOGGFFPGD(JJHIEGJDPCP, IMBDBDFDNLH);
			IKAPHEIMCDL(JJHIEGJDPCP);
		}
	}

	public void NKDMAOCDIPD(string JJHIEGJDPCP)
	{
		KKIDFIJCBJF.Remove(JJHIEGJDPCP);
	}

	public void HOFNHGOGACB<T>(bool IMBDBDFDNLH)
	{
		HOFNHGOGACB(typeof(T).FullName, IMBDBDFDNLH);
	}

	public bool HMJGALHBBFB<T>()
	{
		return HMJGALHBBFB(typeof(T).FullName);
	}
}

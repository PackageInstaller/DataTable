using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

public class ANIDPMKMELE
{
	private BOBHLFMFMNG AMAAGLKOCEL;

	private Type NIBPJNFAFLJ;

	private MethodBase FGEAAFIPBCE;

	private FIBLGIKNEMA[] DCGAMHMLOCC;

	private LHGMPGGDOEC[] LJOEBNCPLAE;

	private int[] CENKBBEKJHC;

	private int[] AKNKFGGEPII;

	private bool[] BOFEGDENNMD;

	private object[] JJABLGKBLFI;

	private bool MAMICODHFJI = true;

	private int HCEKGBCLOKP = 1;

	private bool MEFHPGNHEAK;

	private object[] FJOHFBDLKDH;

	private int[] BHKEOCACCPC;

	private Type BFCNPPBPKCN;

	[CompilerGenerated]
	private bool IMLEJIHFNCL__BackingField;

	private static List<int> LPBLINDPJNP = new List<int>();

	private static List<int> JCPCBKOJKPI = new List<int>();

	private static List<FIBLGIKNEMA> NHJOMGFOCEK = new List<FIBLGIKNEMA>();

	private static List<LHGMPGGDOEC> DLKDGKGHOAF = new List<LHGMPGGDOEC>();

	private static List<bool> IGMGCLHLDHH = new List<bool>();

	private static List<object> KIILBIABLKE = new List<object>();

	public bool EACFDHDEIGI
	{
		[CompilerGenerated]
		get
		{
			return IMLEJIHFNCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMLEJIHFNCL__BackingField = value;
		}
	}

	public ANIDPMKMELE(BOBHLFMFMNG AMAAGLKOCEL, Type NIBPJNFAFLJ, MethodBase FGEAAFIPBCE)
	{
		this.AMAAGLKOCEL = AMAAGLKOCEL;
		this.NIBPJNFAFLJ = NIBPJNFAFLJ;
		this.FGEAAFIPBCE = FGEAAFIPBCE;
		EACFDHDEIGI = false;
	}

	public bool BKOOEELFODE(IntPtr KAMIBMCMPJA)
	{
		int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
		int num2 = HCEKGBCLOKP;
		for (int i = 0; i < DCGAMHMLOCC.Length && (i != DCGAMHMLOCC.Length - 1 || !(BFCNPPBPKCN != null)); i++)
		{
			if (num2 > num && !BOFEGDENNMD[i])
			{
				return false;
			}
			if (num2 <= num && !DCGAMHMLOCC[i](KAMIBMCMPJA, num2))
			{
				return false;
			}
			if (num2 <= num || !BOFEGDENNMD[i])
			{
				num2++;
			}
		}
		if (!(BFCNPPBPKCN != null))
		{
			return num2 == num + 1;
		}
		if (num2 >= num + 1)
		{
			return true;
		}
		return DCGAMHMLOCC[DCGAMHMLOCC.Length - 1](KAMIBMCMPJA, num2);
	}

	public void LPGHBBNLIFA(PPNCNGDNLPK CBOJDCNKJFI, HNBEBEBABFI LEJEIFEMOAL)
	{
		if ((typeof(Delegate) != NIBPJNFAFLJ && typeof(Delegate).IsAssignableFrom(NIBPJNFAFLJ)) || !FGEAAFIPBCE.IsStatic || FGEAAFIPBCE.IsConstructor)
		{
			HCEKGBCLOKP = 2;
			if (!FGEAAFIPBCE.IsConstructor)
			{
				MEFHPGNHEAK = true;
			}
		}
		ParameterInfo[] parameters = FGEAAFIPBCE.GetParameters();
		BHKEOCACCPC = ((parameters.Length == 0) ? Array.Empty<int>() : new int[parameters.Length]);
		LPBLINDPJNP.Clear();
		JCPCBKOJKPI.Clear();
		NHJOMGFOCEK.Clear();
		DLKDGKGHOAF.Clear();
		IGMGCLHLDHH.Clear();
		KIILBIABLKE.Clear();
		for (int i = 0; i < parameters.Length; i++)
		{
			BHKEOCACCPC[i] = -1;
			if (!parameters[i].IsIn && parameters[i].IsOut)
			{
				JCPCBKOJKPI.Add(i);
				continue;
			}
			if (parameters[i].ParameterType.IsByRef)
			{
				Type elementType = parameters[i].ParameterType.GetElementType();
				if (OGMOMFODFEC.CHAMPOMIIDE(elementType) && elementType != typeof(decimal))
				{
					BHKEOCACCPC[i] = LPBLINDPJNP.Count;
				}
				JCPCBKOJKPI.Add(i);
			}
			LPBLINDPJNP.Add(i);
			Type pAPJDGEPNMB = ((parameters[i].IsDefined(typeof(ParamArrayAttribute), inherit: false) || (!parameters[i].ParameterType.IsArray && parameters[i].ParameterType.IsByRef)) ? parameters[i].ParameterType.GetElementType() : parameters[i].ParameterType);
			NHJOMGFOCEK.Add(CBOJDCNKJFI.JNDHJDKPDEO(pAPJDGEPNMB));
			DLKDGKGHOAF.Add(LEJEIFEMOAL.KDEODJLNJAL(pAPJDGEPNMB));
			IGMGCLHLDHH.Add(parameters[i].IsOptional);
			object obj = parameters[i].DefaultValue;
			if (parameters[i].IsOptional)
			{
				if (obj != null && obj.GetType() != parameters[i].ParameterType)
				{
					if (obj.GetType() == typeof(Missing))
					{
						obj = (IELPCHNHIAE.MECLEDEDMPC(parameters[i].ParameterType) ? Activator.CreateInstance(parameters[i].ParameterType) : Missing.Value);
					}
					else
					{
						obj = Convert.ChangeType(obj, parameters[i].ParameterType);
					}
				}
				EACFDHDEIGI = true;
			}
			KIILBIABLKE.Add(parameters[i].IsOptional ? obj : null);
		}
		DCGAMHMLOCC = ((NHJOMGFOCEK.Count == 0) ? Array.Empty<FIBLGIKNEMA>() : NHJOMGFOCEK.ToArray());
		LJOEBNCPLAE = ((DLKDGKGHOAF.Count == 0) ? Array.Empty<LHGMPGGDOEC>() : DLKDGKGHOAF.ToArray());
		CENKBBEKJHC = ((LPBLINDPJNP.Count == 0) ? Array.Empty<int>() : LPBLINDPJNP.ToArray());
		AKNKFGGEPII = ((JCPCBKOJKPI.Count == 0) ? Array.Empty<int>() : JCPCBKOJKPI.ToArray());
		BOFEGDENNMD = ((IGMGCLHLDHH.Count == 0) ? Array.Empty<bool>() : IGMGCLHLDHH.ToArray());
		JJABLGKBLFI = ((KIILBIABLKE.Count == 0) ? Array.Empty<object>() : KIILBIABLKE.ToArray());
		if (parameters.Length != 0 && parameters[parameters.Length - 1].IsDefined(typeof(ParamArrayAttribute), inherit: false))
		{
			BFCNPPBPKCN = parameters[parameters.Length - 1].ParameterType.GetElementType();
		}
		FJOHFBDLKDH = new object[parameters.Length];
		if (FGEAAFIPBCE is MethodInfo)
		{
			MAMICODHFJI = (FGEAAFIPBCE as MethodInfo).ReturnType == typeof(void);
		}
		else if (FGEAAFIPBCE is ConstructorInfo)
		{
			MAMICODHFJI = false;
		}
	}

	public int NBEIDALGGAH(IntPtr KAMIBMCMPJA)
	{
		try
		{
			object obj = null;
			MethodBase methodBase = FGEAAFIPBCE;
			if (HCEKGBCLOKP > 1)
			{
				obj = AMAAGLKOCEL.LAJPFDEADNI(KAMIBMCMPJA, 1);
				if (obj is Delegate)
				{
					methodBase = ((Delegate)obj).Method;
				}
			}
			int num = HPOICJENMAH.GCMKMKHKMMI(KAMIBMCMPJA);
			int num2 = HCEKGBCLOKP;
			for (int i = 0; i < LJOEBNCPLAE.Length; i++)
			{
				if (num2 > num)
				{
					if (BFCNPPBPKCN != null && i == LJOEBNCPLAE.Length - 1)
					{
						FJOHFBDLKDH[CENKBBEKJHC[i]] = Array.CreateInstance(BFCNPPBPKCN, 0);
					}
					else
					{
						FJOHFBDLKDH[CENKBBEKJHC[i]] = JJABLGKBLFI[i];
					}
					continue;
				}
				if (BFCNPPBPKCN != null && i == LJOEBNCPLAE.Length - 1)
				{
					FJOHFBDLKDH[CENKBBEKJHC[i]] = AMAAGLKOCEL.KDFHGNKFADF(KAMIBMCMPJA, num2, BFCNPPBPKCN);
				}
				else
				{
					FJOHFBDLKDH[CENKBBEKJHC[i]] = LJOEBNCPLAE[i](KAMIBMCMPJA, num2, null);
				}
				num2++;
			}
			object obj2 = null;
			obj2 = (methodBase.IsConstructor ? ((ConstructorInfo)FGEAAFIPBCE).Invoke(FJOHFBDLKDH) : FGEAAFIPBCE.Invoke(MEFHPGNHEAK ? obj : null, FJOHFBDLKDH));
			if (MEFHPGNHEAK && IELPCHNHIAE.MECLEDEDMPC(NIBPJNFAFLJ))
			{
				AMAAGLKOCEL.Update(KAMIBMCMPJA, 1, obj);
			}
			int num3 = 0;
			if (!MAMICODHFJI)
			{
				AMAAGLKOCEL.BMMKCGPJIJK(KAMIBMCMPJA, obj2);
				num3++;
			}
			for (int j = 0; j < AKNKFGGEPII.Length; j++)
			{
				if (BHKEOCACCPC[AKNKFGGEPII[j]] != -1)
				{
					AMAAGLKOCEL.Update(KAMIBMCMPJA, HCEKGBCLOKP + BHKEOCACCPC[AKNKFGGEPII[j]], FJOHFBDLKDH[AKNKFGGEPII[j]]);
				}
				AMAAGLKOCEL.BMMKCGPJIJK(KAMIBMCMPJA, FJOHFBDLKDH[AKNKFGGEPII[j]]);
				num3++;
			}
			return num3;
		}
		finally
		{
			for (int k = 0; k < FJOHFBDLKDH.Length; k++)
			{
				FJOHFBDLKDH[k] = null;
			}
		}
	}
}

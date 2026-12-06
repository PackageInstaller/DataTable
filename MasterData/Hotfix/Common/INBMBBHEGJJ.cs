using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public static class INBMBBHEGJJ
{
	private static Assembly[] JBPGCKDPNEJ;

	private static Dictionary<AssemblyName, Assembly> MOOEGMGOEPP;

	private static Dictionary<Assembly, Type[]> LGFJJBEOBBJ;

	private static readonly Dictionary<string, Type> BOHADMGMAIC;

	public static IEnumerable<T> LNBEENOKPJA<T>(this Type PAPJDGEPNMB) where T : Attribute
	{
		return PAPJDGEPNMB.GetCustomAttributes(typeof(T), inherit: false).Cast<T>();
	}

	private static Assembly GGCFBCIFKOC(AssemblyName LOFOELMBDBM)
	{
		MOOEGMGOEPP.TryGetValue(LOFOELMBDBM, out var value);
		return value;
	}

	static INBMBBHEGJJ()
	{
		MOOEGMGOEPP = new Dictionary<AssemblyName, Assembly>();
		LGFJJBEOBBJ = new Dictionary<Assembly, Type[]>();
		BOHADMGMAIC = new Dictionary<string, Type>();
		JBPGCKDPNEJ = AppDomain.CurrentDomain.GetAssemblies();
		Assembly[] jBPGCKDPNEJ = JBPGCKDPNEJ;
		foreach (Assembly assembly in jBPGCKDPNEJ)
		{
			MOOEGMGOEPP.Add(assembly.GetName(), assembly);
			LGFJJBEOBBJ.Add(assembly, assembly.GetTypes());
		}
	}

	public static Type BAMDHCGFGGC(string OLOJGNKGBPF)
	{
		return EHDNNEELLOF(OLOJGNKGBPF);
	}

	public static Type EHDNNEELLOF(string GIDBNECCLLE)
	{
		Type value = null;
		if (BOHADMGMAIC.TryGetValue(GIDBNECCLLE, out value))
		{
			return value;
		}
		value = Type.GetType(GIDBNECCLLE);
		if (value != null)
		{
			BOHADMGMAIC.Add(GIDBNECCLLE, value);
			return value;
		}
		Assembly[] jBPGCKDPNEJ = JBPGCKDPNEJ;
		foreach (Assembly assembly in jBPGCKDPNEJ)
		{
			value = Type.GetType(GIDBNECCLLE + ", " + assembly.FullName);
			if (value != null)
			{
				BOHADMGMAIC.Add(GIDBNECCLLE, value);
				return value;
			}
		}
		return null;
	}

	private static Type HCBIGAHHAPP(Assembly KAOEPIIHEFN, string ILNNHDBMNMF, bool PNPJPGICLKD)
	{
		if (!(KAOEPIIHEFN == null))
		{
			return KAOEPIIHEFN.GetType(ILNNHDBMNMF, throwOnError: false, PNPJPGICLKD);
		}
		return Type.GetType(ILNNHDBMNMF, throwOnError: false, PNPJPGICLKD);
	}

	public static FieldInfo[] OJNLKLPCOEM(this Type GIANBBJADPH, bool BHDEHJKGHLH, BindingFlags BIHOOBHOMMJ)
	{
		List<FieldInfo> list = new List<FieldInfo>();
		list.AddRange(GIANBBJADPH.GetFields(BIHOOBHOMMJ));
		if (BHDEHJKGHLH)
		{
			Type type = GIANBBJADPH;
			while ((type = type.BaseType) != null)
			{
				FieldInfo[] fields = type.GetFields(BIHOOBHOMMJ);
				foreach (FieldInfo fieldInfo in fields)
				{
					bool flag = true;
					foreach (FieldInfo item in list)
					{
						if (item.DeclaringType == fieldInfo.DeclaringType && item.Name == fieldInfo.Name)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(fieldInfo);
					}
				}
			}
		}
		return list.ToArray();
	}

	public static IEnumerable<T> LNBEENOKPJA<T>(this Type PAPJDGEPNMB, bool MBOHGOADELN) where T : Attribute
	{
		return PAPJDGEPNMB.GetCustomAttributes(typeof(T), MBOHGOADELN).Cast<T>();
	}

	public static PropertyInfo[] HHFDGJNCPNO(this Type GIANBBJADPH, bool BHDEHJKGHLH, BindingFlags BIHOOBHOMMJ)
	{
		List<PropertyInfo> list = new List<PropertyInfo>();
		list.AddRange(GIANBBJADPH.GetProperties(BIHOOBHOMMJ));
		if (BHDEHJKGHLH)
		{
			Type type = GIANBBJADPH;
			while ((type = type.BaseType) != null)
			{
				PropertyInfo[] properties = type.GetProperties(BIHOOBHOMMJ);
				foreach (PropertyInfo propertyInfo in properties)
				{
					bool flag = true;
					foreach (PropertyInfo item in list)
					{
						if (item.DeclaringType == propertyInfo.DeclaringType && item.Name == propertyInfo.Name)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(propertyInfo);
					}
				}
			}
		}
		return list.ToArray();
	}

	public static object AMPBNACFOFN(this MemberInfo LCMOKGNKCFN, object ODALPMPBLLD)
	{
		return LCMOKGNKCFN.MemberType switch
		{
			MemberTypes.Field => ((FieldInfo)LCMOKGNKCFN).GetValue(ODALPMPBLLD), 
			MemberTypes.Property => ((PropertyInfo)LCMOKGNKCFN).GetValue(ODALPMPBLLD), 
			_ => throw new NotImplementedException(), 
		};
	}
}

using System;
using System.Linq;

internal static class IELPCHNHIAE
{
	public static string BDLKHFPEKDF(this Type PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == typeof(int))
		{
			return "int";
		}
		if (PAPJDGEPNMB == typeof(short))
		{
			return "short";
		}
		if (PAPJDGEPNMB == typeof(byte))
		{
			return "byte";
		}
		if (PAPJDGEPNMB == typeof(bool))
		{
			return "bool";
		}
		if (PAPJDGEPNMB == typeof(long))
		{
			return "long";
		}
		if (PAPJDGEPNMB == typeof(float))
		{
			return "float";
		}
		if (PAPJDGEPNMB == typeof(double))
		{
			return "double";
		}
		if (PAPJDGEPNMB == typeof(decimal))
		{
			return "decimal";
		}
		if (PAPJDGEPNMB == typeof(string))
		{
			return "string";
		}
		if (PAPJDGEPNMB.CADDFNLGIKB())
		{
			return PAPJDGEPNMB.FullName.Split('`')[0] + "<" + string.Join(", ", (from x in PAPJDGEPNMB.GetGenericArguments()
				select x.BDLKHFPEKDF()).ToArray()) + ">";
		}
		return PAPJDGEPNMB.FullName;
	}

	public static bool MGOPGJFCLBJ(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsClass;
	}

	public static Type DMHPJOGJPNP(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.BaseType;
	}

	public static bool AAHHAIDKIOP(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsEnum;
	}

	public static bool MECLEDEDMPC(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsValueType;
	}

	public static bool GBMNLAHHMMH(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsAbstract;
	}

	public static bool FGABPLBMMFK(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsPrimitive;
	}

	public static bool ODELIPEFDEN(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsPublic;
	}

	public static bool EPFBCHHGMFL(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsNestedPublic;
	}

	public static bool CADDFNLGIKB(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsGenericType;
	}

	public static bool HGCIKENLBIB(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsSealed;
	}

	public static bool MJGDAOFGMLO(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsInterface;
	}

	public static bool GDJDHNJEEAI(this Type PAPJDGEPNMB)
	{
		return PAPJDGEPNMB.IsGenericTypeDefinition;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public class AJKIMAIGHID : BPIGECPAGPF
{
	public const int IGNHJDNHOAG = 0;

	public const int EPCLEIAGBJO = -1;

	public const int GLHFHMNCPGJ = -2;

	public const int IBPCPFFHAEF = -3;

	public const int GEMDGIDODHL = -4;

	private readonly bool EGPFONLLBFE;

	private readonly string ICHGIPJLLOM;

	private readonly Type IPDKHIHMIDP;

	internal AJKIMAIGHID(string JJHIEGJDPCP)
	{
		EGPFONLLBFE = false;
		ICHGIPJLLOM = JJHIEGJDPCP ?? string.Empty;
	}

	public KJDPLLNIBGE AMAINBNGKAK(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		try
		{
			if (EGPFONLLBFE)
			{
				MethodInfo method = typeof(ENDHLKKDEPG).GetMethod("TryGetItem");
				if ((object)method == null)
				{
					return KJDPLLNIBGE.FAIL;
				}
				MethodInfo methodInfo = method.MakeGenericMethod(IPDKHIHMIDP);
				object[] array = new object[1];
				if (!(bool)methodInfo.Invoke(JDNMKPCKAOB, array))
				{
					return KJDPLLNIBGE.FAIL;
				}
				return (!PGAKJLKBGPC(array[0], ICHGIPJLLOM)) ? KJDPLLNIBGE.FAIL : KJDPLLNIBGE.SUCC;
			}
			foreach (KeyValuePair<Type, object> item in JDNMKPCKAOB.ILFIDIPOOFM)
			{
				if (PGAKJLKBGPC(item.Value, ICHGIPJLLOM))
				{
					return KJDPLLNIBGE.SUCC;
				}
			}
			return KJDPLLNIBGE.FAIL;
		}
		catch
		{
			return KJDPLLNIBGE.FAIL;
		}
	}

	internal AJKIMAIGHID(Type LICPLPHKAEE, string JJHIEGJDPCP)
	{
		EGPFONLLBFE = true;
		IPDKHIHMIDP = LICPLPHKAEE ?? throw new ArgumentNullException("bbType");
		ICHGIPJLLOM = JJHIEGJDPCP ?? string.Empty;
	}

	private static bool PGAKJLKBGPC(object BPNAMLNEDMJ, string JJHIEGJDPCP)
	{
		if (BPNAMLNEDMJ == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return false;
		}
		if (BPNAMLNEDMJ is IDictionary dictionary)
		{
			return dictionary.Contains(JJHIEGJDPCP);
		}
		Type type = BPNAMLNEDMJ.GetType();
		Type[] interfaces = type.GetInterfaces();
		bool flag = default;
		foreach (Type type2 in interfaces)
		{
			if (!type2.IsGenericType || !(type2.GetGenericTypeDefinition() == typeof(IDictionary<, >)) || !(type2.GetGenericArguments()[0] == typeof(string)))
			{
				continue;
			}
			MethodInfo method = type2.GetMethod("ContainsKey");
			if (method != null)
			{
				object obj;
				int num;
				if ((obj = method.Invoke(BPNAMLNEDMJ, new object[1] { JJHIEGJDPCP })) is bool)
				{
					flag = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
				if (((uint)num & (flag ? 1u : 0u)) != 0)
				{
					return true;
				}
			}
		}
		MethodInfo method2 = type.GetMethod("ContainsKey", new Type[1] { typeof(string) });
		if (method2 != null && method2.ReturnType == typeof(bool))
		{
			object obj;
			bool flag2 = default;
			int num2;
			if ((obj = method2.Invoke(BPNAMLNEDMJ, new object[1] { JJHIEGJDPCP })) is bool)
			{
				flag2 = (bool)obj;
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
			if (((uint)num2 & (flag2 ? 1u : 0u)) != 0)
			{
				return true;
			}
		}
		if (type.GetProperty(JJHIEGJDPCP, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public) != null)
		{
			return true;
		}
		if (type.GetField(JJHIEGJDPCP, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public) != null)
		{
			return true;
		}
		return false;
	}
}

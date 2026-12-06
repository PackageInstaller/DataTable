using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

public class BPCEEJMMFJF : BPIGECPAGPF
{
	public const int IGNHJDNHOAG = 0;

	public const int EPCLEIAGBJO = -1;

	public const int GLHFHMNCPGJ = -2;

	public const int IBPCPFFHAEF = -3;

	public const int GEMDGIDODHL = -4;

	public const int KBJNJEICJLC = -5;

	public const int HKIIAFDEGDG = -6;

	private readonly bool EGPFONLLBFE;

	private readonly string ICHGIPJLLOM;

	private readonly Type IPDKHIHMIDP;

	private readonly string FDLGDNLDOLH;

	private readonly decimal IDNNLBHFPOD;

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
				if (CKKOKKPDAEM(array[0], ICHGIPJLLOM, out var IMBDBDFDNLH) && JFPKAMDJIOO(IMBDBDFDNLH, out var GLMFLEDLPEK))
				{
					return (!KFFFOLPGEBE(GLMFLEDLPEK, IDNNLBHFPOD)) ? KJDPLLNIBGE.FAIL : KJDPLLNIBGE.SUCC;
				}
				return KJDPLLNIBGE.FAIL;
			}
			foreach (KeyValuePair<Type, object> item in JDNMKPCKAOB.ILFIDIPOOFM)
			{
				if (CKKOKKPDAEM(item.Value, ICHGIPJLLOM, out var IMBDBDFDNLH2) && JFPKAMDJIOO(IMBDBDFDNLH2, out var GLMFLEDLPEK2) && KFFFOLPGEBE(GLMFLEDLPEK2, IDNNLBHFPOD))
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

	private static bool JFPKAMDJIOO(object NECKPKCEBJM, out decimal GLMFLEDLPEK)
	{
		GLMFLEDLPEK = 0m;
		if (NECKPKCEBJM == null)
		{
			return false;
		}
		try
		{
			if (NECKPKCEBJM is string s)
			{
				if (decimal.TryParse(s, out GLMFLEDLPEK))
				{
					return true;
				}
				return false;
			}
			GLMFLEDLPEK = Convert.ToDecimal(NECKPKCEBJM);
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal BPCEEJMMFJF(string JJHIEGJDPCP, string MEOJCIHJJNN, decimal DKHAJKOJBHF)
	{
		EGPFONLLBFE = false;
		ICHGIPJLLOM = JJHIEGJDPCP ?? string.Empty;
		FDLGDNLDOLH = MEOJCIHJJNN;
		IDNNLBHFPOD = DKHAJKOJBHF;
	}

	private bool KFFFOLPGEBE(decimal NEBKGLLPBPC, decimal DKHAJKOJBHF)
	{
		return FDLGDNLDOLH switch
		{
			"<" => NEBKGLLPBPC < DKHAJKOJBHF, 
			"<=" => NEBKGLLPBPC <= DKHAJKOJBHF, 
			"==" => NEBKGLLPBPC == DKHAJKOJBHF, 
			">=" => NEBKGLLPBPC >= DKHAJKOJBHF, 
			">" => NEBKGLLPBPC > DKHAJKOJBHF, 
			_ => false, 
		};
	}

	internal BPCEEJMMFJF(Type LICPLPHKAEE, string JJHIEGJDPCP, string MEOJCIHJJNN, decimal DKHAJKOJBHF)
	{
		EGPFONLLBFE = true;
		IPDKHIHMIDP = LICPLPHKAEE ?? throw new ArgumentNullException("bbType");
		ICHGIPJLLOM = JJHIEGJDPCP ?? string.Empty;
		FDLGDNLDOLH = MEOJCIHJJNN;
		IDNNLBHFPOD = DKHAJKOJBHF;
	}

	private static bool CKKOKKPDAEM(object BPNAMLNEDMJ, string JJHIEGJDPCP, out object IMBDBDFDNLH)
	{
		IMBDBDFDNLH = null;
		if (BPNAMLNEDMJ == null || string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return false;
		}
		if (BPNAMLNEDMJ is IDictionary dictionary && dictionary.Contains(JJHIEGJDPCP))
		{
			IMBDBDFDNLH = dictionary.get_Item((object)JJHIEGJDPCP);
			return true;
		}
		Type type = BPNAMLNEDMJ.GetType();
		Type[] interfaces = type.GetInterfaces();
		foreach (Type type2 in interfaces)
		{
			if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(IDictionary<, >) && type2.GetGenericArguments()[0] == typeof(string))
			{
				MethodInfo method = type2.GetMethod("ContainsKey");
				PropertyInfo property = type.GetProperty("Item", new Type[1] { typeof(string) });
				if (method != null && (bool)method.Invoke(BPNAMLNEDMJ, new object[1] { JJHIEGJDPCP }) && property != null)
				{
					IMBDBDFDNLH = property.GetValue(BPNAMLNEDMJ, new object[1] { JJHIEGJDPCP });
					return true;
				}
			}
		}
		MethodInfo method2 = type.GetMethod("ContainsKey", new Type[1] { typeof(string) });
		if (method2 != null && method2.ReturnType == typeof(bool) && (bool)method2.Invoke(BPNAMLNEDMJ, new object[1] { JJHIEGJDPCP }))
		{
			PropertyInfo property2 = type.GetProperty("Item", new Type[1] { typeof(string) });
			if (property2 != null)
			{
				IMBDBDFDNLH = property2.GetValue(BPNAMLNEDMJ, new object[1] { JJHIEGJDPCP });
				return true;
			}
		}
		PropertyInfo property3 = type.GetProperty(JJHIEGJDPCP, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
		if (property3 != null)
		{
			IMBDBDFDNLH = property3.GetValue(BPNAMLNEDMJ);
			return true;
		}
		FieldInfo field = type.GetField(JJHIEGJDPCP, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
		if (field != null)
		{
			IMBDBDFDNLH = field.GetValue(BPNAMLNEDMJ);
			return true;
		}
		return false;
	}
}

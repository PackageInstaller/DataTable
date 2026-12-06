using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using StringToLambda;

[DebuggerStepThrough]
public class LMLHAEDHAJJ
{
	private SymbolParseResult HOGCADMMPNL;

	private IEnumerable<string> KIAOPHKEFLG = Enumerable.Empty<string>();

	private IEnumerable<Assembly> HLNIAHLBJFK = Enumerable.Empty<Assembly>();

	private static Assembly[] BEMFLPHOHGK;

	public static LMLHAEDHAJJ CMODBFABODH => new LMLHAEDHAJJ();

	private static Assembly[] IIEELFFDCFL
	{
		get
		{
			if (BEMFLPHOHGK == null)
			{
				BEMFLPHOHGK = AppDomain.CurrentDomain.GetAssemblies();
			}
			return BEMFLPHOHGK;
		}
	}

	private bool MHCJMFJDMHK(string LDELLFNIHOL, bool GDGDHIPJMHF = true)
	{
		if (NMACNIOGHKJ.MEKONCAOKFG(HOGCADMMPNL.MCHDLFOLIFB()) != LDELLFNIHOL)
		{
			if (GDGDHIPJMHF)
			{
				throw new ApplicationException($"{LDELLFNIHOL} isn't the next token");
			}
			return false;
		}
		return true;
	}

	private Type IBEJKIBJEEH(string GIDBNECCLLE)
	{
		Type type = Type.GetType(GIDBNECCLLE);
		if (type != null)
		{
			return type;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			type = assemblies[i].GetType(GIDBNECCLLE, throwOnError: false, ignoreCase: false);
			if (type != null)
			{
				return type;
			}
		}
		if (HLNIAHLBJFK != null && HLNIAHLBJFK.Any())
		{
			foreach (Assembly item in HLNIAHLBJFK)
			{
				type = item.GetType(GIDBNECCLLE, throwOnError: false, ignoreCase: false);
				if (type != null)
				{
					return type;
				}
			}
		}
		if (IIEELFFDCFL != null && IIEELFFDCFL.Any())
		{
			assemblies = IIEELFFDCFL;
			for (int i = 0; i < assemblies.Length; i++)
			{
				type = assemblies[i].GetType(GIDBNECCLLE, throwOnError: false, ignoreCase: false);
				if (type != null)
				{
					return type;
				}
			}
		}
		return null;
	}

	internal Type EHDNNEELLOF(string GIDBNECCLLE)
	{
		if (string.IsNullOrEmpty(GIDBNECCLLE))
		{
			return null;
		}
		bool flag = false;
		if (GIDBNECCLLE.DIANHIPDKNF("?"))
		{
			flag = true;
			GIDBNECCLLE = GIDBNECCLLE.Substring(0, GIDBNECCLLE.Length - 1);
		}
		Type type;
		switch (GIDBNECCLLE)
		{
		case "bool":
			type = typeof(bool);
			break;
		case "byte":
			type = typeof(byte);
			break;
		case "sbyte":
			type = typeof(sbyte);
			break;
		case "char":
			type = typeof(char);
			break;
		case "decimal":
			type = typeof(decimal);
			break;
		case "double":
			type = typeof(double);
			break;
		case "float":
			type = typeof(float);
			break;
		case "int":
			type = typeof(int);
			break;
		case "uint":
			type = typeof(uint);
			break;
		case "long":
			type = typeof(long);
			break;
		case "ulong":
			type = typeof(ulong);
			break;
		case "object":
			type = typeof(object);
			break;
		case "short":
			type = typeof(short);
			break;
		case "ushort":
			type = typeof(ushort);
			break;
		case "string":
			type = typeof(string);
			break;
		default:
			type = IBEJKIBJEEH(GIDBNECCLLE);
			if (!(type == null))
			{
				break;
			}
			foreach (string item in KIAOPHKEFLG)
			{
				type = IBEJKIBJEEH(item + "." + GIDBNECCLLE);
				if (type != null)
				{
					break;
				}
			}
			break;
		}
		if (flag && type != null)
		{
			type = typeof(Nullable<>).MakeGenericType(type);
		}
		return type;
	}

	public Type JLMICOGNMBA(string KGCNKKIKFGL)
	{
		HOGCADMMPNL = HDPEHCEACEJ.LCDPGLOIAGK(KGCNKKIKFGL);
		return FNFLHOLFOJF();
	}

	public LMLHAEDHAJJ HLAMHKPBGPM(IEnumerable<string> KIAOPHKEFLG)
	{
		this.KIAOPHKEFLG = KIAOPHKEFLG ?? Enumerable.Empty<string>();
		return this;
	}

	public LMLHAEDHAJJ NJMEKKFBGEA(IEnumerable<Assembly> KKBFJHIJKJD)
	{
		HLNIAHLBJFK = KKBFJHIJKJD ?? Enumerable.Empty<Assembly>();
		return this;
	}

	public LMLHAEDHAJJ NJMEKKFBGEA(params Assembly[] KKBFJHIJKJD)
	{
		HLNIAHLBJFK = KKBFJHIJKJD ?? Enumerable.Empty<Assembly>();
		return this;
	}

	internal Type FNFLHOLFOJF(string GIDBNECCLLE = null, bool NLJOILIJPOH = false)
	{
		Type type = null;
		StringBuilder stringBuilder = new StringBuilder(string.IsNullOrEmpty(GIDBNECCLLE) ? NMACNIOGHKJ.MEKONCAOKFG(HOGCADMMPNL.MCHDLFOLIFB()) : GIDBNECCLLE);
		do
		{
			if (NMACNIOGHKJ.MEKONCAOKFG(HOGCADMMPNL.HNBLIDDFDFM()) == "<")
			{
				HOGCADMMPNL.IMCEAAIMCFL();
				List<Type> list = new List<Type>();
				while (true)
				{
					Type type2 = FNFLHOLFOJF(null, NLJOILIJPOH);
					if (null == type2)
					{
						return null;
					}
					list.Add(type2);
					if (!(NMACNIOGHKJ.MEKONCAOKFG(HOGCADMMPNL.HNBLIDDFDFM()) == ","))
					{
						break;
					}
					HOGCADMMPNL.IMCEAAIMCFL();
				}
				MHCJMFJDMHK(">");
				stringBuilder.AppendFormat("`{0}[{1}]", list.Count, string.Join(",", list.Select((Type p) => "[" + p.AssemblyQualifiedName + "]").ToArray()));
			}
			type = EHDNNEELLOF(stringBuilder.ToString());
			if (!(type == null))
			{
				continue;
			}
			if (!MHCJMFJDMHK(".", GDGDHIPJMHF: false))
			{
				if (NLJOILIJPOH)
				{
					break;
				}
				throw new ParseUnfindTypeException(stringBuilder.ToString(), HOGCADMMPNL.Index);
			}
			stringBuilder.Append(".");
			stringBuilder.Append(NMACNIOGHKJ.MEKONCAOKFG(HOGCADMMPNL.MCHDLFOLIFB()));
		}
		while (type == null);
		return type;
	}

	public LMLHAEDHAJJ HLAMHKPBGPM(params string[] KIAOPHKEFLG)
	{
		this.KIAOPHKEFLG = KIAOPHKEFLG ?? Enumerable.Empty<string>();
		return this;
	}

	static LMLHAEDHAJJ()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	internal LMLHAEDHAJJ(ref SymbolParseResult HOGCADMMPNL)
	{
		this.HOGCADMMPNL = HOGCADMMPNL;
	}

	private LMLHAEDHAJJ()
	{
	}
}

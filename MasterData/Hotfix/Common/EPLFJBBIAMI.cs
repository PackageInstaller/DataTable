using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using StringToLambda;

[DebuggerStepThrough]
public static class EPLFJBBIAMI
{
	private static class NNGJOFECNCP<T1, T2>
	{
		[CompilerGenerated]
		private sealed class AFKFOCGNHPP
		{
			public LambdaExpression lambdaExp;

			public AFKFOCGNHPP()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}

			internal T2 DEHLCFLEFLN(T1 t1)
			{
				if (NNGJOFECNCP<T1, T2>.DIIOFADNPHA == null)
				{
					NNGJOFECNCP<T1, T2>.DIIOFADNPHA = new object[1];
				}
				NNGJOFECNCP<T1, T2>.DIIOFADNPHA[0] = t1;
				return (T2)OLJBIHLOEMG.OHPBGNFGAIO(lambdaExp, NNGJOFECNCP<T1, T2>.DIIOFADNPHA);
			}
		}

		private static readonly Dictionary<string, Func<T1, T2>> BCIACAKCJLK = new Dictionary<string, Func<T1, T2>>(32);

		private static readonly Dictionary<string, LambdaExpression> MOEDJEAJCHP = new Dictionary<string, LambdaExpression>(32);

		private static readonly Type[] BOHADMGMAIC = new Type[1] { typeof(T1) };

		[ThreadStatic]
		private static object[] DIIOFADNPHA;

		private static Func<T1, T2> JEKAHEMAKPH(LambdaExpression ADIHBCMCOBE)
		{
			AFKFOCGNHPP aFKFOCGNHPP = new AFKFOCGNHPP();
			aFKFOCGNHPP.lambdaExp = ADIHBCMCOBE;
			return (T1 t1) =>
			{
				if (DIIOFADNPHA == null)
				{
					DIIOFADNPHA = new object[1];
				}
				DIIOFADNPHA[0] = t1;
				return (T2)OLJBIHLOEMG.OHPBGNFGAIO(aFKFOCGNHPP.lambdaExp, DIIOFADNPHA);
			};
		}

		private static string HGCPBCFEJOF(string IMJEPJKHLDA, string[] OIPNMIIEPGM)
		{
			if (OIPNMIIEPGM == null || OIPNMIIEPGM.Length == 0)
			{
				return IMJEPJKHLDA;
			}
			return IMJEPJKHLDA + "|" + string.Join(",", OIPNMIIEPGM);
		}

		public static Func<T1, T2> GILJMFPJCDB(string IMJEPJKHLDA, string[] OIPNMIIEPGM)
		{
			string key = HGCPBCFEJOF(IMJEPJKHLDA, OIPNMIIEPGM);
			if (BCIACAKCJLK.TryGetValue(key, out var value))
			{
				return value;
			}
			lock (BCIACAKCJLK)
			{
				if (BCIACAKCJLK.TryGetValue(key, out value))
				{
					return value;
				}
				List<ParameterExpression> list = new List<ParameterExpression>(OIPNMIIEPGM?.Length ?? 1);
				if (OIPNMIIEPGM != null)
				{
					for (int i = 0; i < OIPNMIIEPGM.Length; i++)
					{
						list.Add(Expression.Parameter(typeof(T1), OIPNMIIEPGM[i]));
					}
				}
				Expression<Func<T1, T2>> expression = Expression.Lambda<Func<T1, T2>>(new MILLDNHJCKM(HDPEHCEACEJ.LCDPGLOIAGK(IMJEPJKHLDA), BOHADMGMAIC).EECINPLEELP(list), list);
				Func<T1, T2> func = JEKAHEMAKPH(expression);
				MOEDJEAJCHP.set_Item(key, (LambdaExpression)expression);
				BCIACAKCJLK.set_Item(key, func);
				return func;
			}
		}
	}

	public static T KIEJAKPPPOK<T>(string IMJEPJKHLDA, Assembly[] KKBFJHIJKJD, params string[] APBNKGDCGNO)
	{
		return new MILLDNHJCKM(HDPEHCEACEJ.LCDPGLOIAGK(IMJEPJKHLDA), typeof(T), APBNKGDCGNO, KKBFJHIJKJD).OBPFBAOFELF<T>().Compile();
	}

	public static Expression<T> MCJIKJFDIIN<T>(string IMJEPJKHLDA, params string[] APBNKGDCGNO)
	{
		return new MILLDNHJCKM(HDPEHCEACEJ.LCDPGLOIAGK(IMJEPJKHLDA), typeof(T), APBNKGDCGNO).OBPFBAOFELF<T>();
	}

	public static Func<T1, T2> KIEJAKPPPOK<T1, T2>(string IMJEPJKHLDA, params string[] OIPNMIIEPGM)
	{
		return NNGJOFECNCP<T1, T2>.GILJMFPJCDB(IMJEPJKHLDA, OIPNMIIEPGM);
	}

	public static Func<object[], object> KIEJAKPPPOK(string IMJEPJKHLDA, List<ParameterExpression> CLLDLIIOOMJ)
	{
		SymbolParseResult hOGCADMMPNL = HDPEHCEACEJ.LCDPGLOIAGK(IMJEPJKHLDA);
		List<Type> list = new List<Type>();
		foreach (ParameterExpression item in CLLDLIIOOMJ)
		{
			list.Add(item.Type);
		}
		Expression body = new MILLDNHJCKM(hOGCADMMPNL, list.ToArray()).EECINPLEELP(CLLDLIIOOMJ);
		return (Func<object[], object>)((ConstantExpression)new OLJBIHLOEMG().FOLMPPBCEAD(Expression.Lambda(body, CLLDLIIOOMJ))).Value;
	}

	public static T KIEJAKPPPOK<T>(string IMJEPJKHLDA, params string[] APBNKGDCGNO)
	{
		return new MILLDNHJCKM(HDPEHCEACEJ.LCDPGLOIAGK(IMJEPJKHLDA), typeof(T), APBNKGDCGNO).OBPFBAOFELF<T>().Compile();
	}
}

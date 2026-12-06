using System;
using System.Collections.Generic;
using System.Linq.Expressions;

public class MKBJFJMJJPJ
{
	private static readonly char[] JKJFNGGIDCK = new char[1] { '(' };

	private static readonly char[] MMBBIJCDKIJ = new char[1] { ')' };

	private static readonly Dictionary<char, Func<Expression, Expression, BinaryExpression>> JEKALBKFLCM = new Dictionary<char, Func<Expression, Expression, BinaryExpression>>
	{
		{
			'+',
			Expression.Add
		},
		{
			'-',
			Expression.Subtract
		},
		{
			'*',
			Expression.Multiply
		},
		{
			'/',
			Expression.Divide
		},
		{
			'<',
			Expression.LessThan
		},
		{
			'>',
			Expression.GreaterThan
		},
		{
			'=',
			Expression.Equal
		}
	};

	private static readonly string[] IDBGGOGCIEJ = new string[6] { "<=", ">=", "==", "!=", "<", ">" };

	private static Expression IKINOCJEDJK(string OCMDNBHCBEH, ParameterExpression OIPNMIIEPGM)
	{
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < OCMDNBHCBEH.Length; i++)
		{
			char c = OCMDNBHCBEH.get_Chars(i);
			if (c == ')')
			{
				num4++;
			}
			if (c == '(')
			{
				num4--;
			}
			switch (c)
			{
			case '?':
				if (num3 == 0)
				{
					num = i;
				}
				num3++;
				continue;
			case ':':
				num3--;
				if (num3 != 0 || num4 != 0 || num == -1)
				{
					continue;
				}
				break;
			default:
				continue;
			}
			num2 = i;
			break;
		}
		if (num != -1 && num2 != -1)
		{
			string oCMDNBHCBEH = OCMDNBHCBEH.Substring(0, num);
			string oCMDNBHCBEH2 = OCMDNBHCBEH.Substring(num + 1, num2 - num - 1);
			return Expression.Condition(ifFalse: IKINOCJEDJK(OCMDNBHCBEH.Substring(num2 + 1), OIPNMIIEPGM), test: DNBBOAHNGLK(oCMDNBHCBEH, OIPNMIIEPGM), ifTrue: IKINOCJEDJK(oCMDNBHCBEH2, OIPNMIIEPGM));
		}
		return DNBBOAHNGLK(OCMDNBHCBEH, OIPNMIIEPGM);
	}

	public MKBJFJMJJPJ()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static Expression NNBGMLIAFIN(string OCMDNBHCBEH, ParameterExpression OIPNMIIEPGM)
	{
		int num = 0;
		for (int num2 = OCMDNBHCBEH.Length - 1; num2 >= 0; num2--)
		{
			char c = OCMDNBHCBEH.get_Chars(num2);
			if (c == ')')
			{
				num++;
			}
			if (c == '(')
			{
				num--;
			}
			if (num == 0 && (c == '*' || c == '/'))
			{
				Expression arg = NNBGMLIAFIN(OCMDNBHCBEH.Substring(0, num2), OIPNMIIEPGM);
				Expression arg2 = AGKGPIPLMHF(OCMDNBHCBEH.Substring(num2 + 1), OIPNMIIEPGM);
				return JEKALBKFLCM.get_Item(c)(arg, arg2);
			}
		}
		return AGKGPIPLMHF(OCMDNBHCBEH, OIPNMIIEPGM);
	}

	private static Expression AEBEIGNJJIK(string OCMDNBHCBEH, ParameterExpression OIPNMIIEPGM)
	{
		OCMDNBHCBEH = OCMDNBHCBEH.Replace(" ", "");
		return IKINOCJEDJK(OCMDNBHCBEH, OIPNMIIEPGM);
	}

	public static Expression<Func<double[], double>> MCJIKJFDIIN(string OCMDNBHCBEH)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(double[]), "args");
		return Expression.Lambda<Func<double[], double>>(AEBEIGNJJIK(OCMDNBHCBEH, parameterExpression), new ParameterExpression[1] { parameterExpression });
	}

	private static Expression DNBBOAHNGLK(string OCMDNBHCBEH, ParameterExpression OIPNMIIEPGM)
	{
		if (!OCMDNBHCBEH.Contains("?") || !OCMDNBHCBEH.Contains(":"))
		{
			string[] iDBGGOGCIEJ = IDBGGOGCIEJ;
			foreach (string text in iDBGGOGCIEJ)
			{
				int num = OCMDNBHCBEH.IndexOf(text, StringComparison.Ordinal);
				if (num > 0)
				{
					Expression left = MHJEAOOKMJB(OCMDNBHCBEH.Substring(0, num), OIPNMIIEPGM);
					Expression right = MHJEAOOKMJB(OCMDNBHCBEH.Substring(num + text.Length), OIPNMIIEPGM);
					return text switch
					{
						"<=" => (Expression)Expression.LessThanOrEqual(left, right), 
						">=" => Expression.GreaterThanOrEqual(left, right), 
						"==" => Expression.Equal(left, right), 
						"!=" => Expression.NotEqual(left, right), 
						"<" => Expression.LessThan(left, right), 
						">" => Expression.GreaterThan(left, right), 
						_ => throw new NotSupportedException("Operator " + text + " is not supported"), 
					};
				}
			}
		}
		return MHJEAOOKMJB(OCMDNBHCBEH, OIPNMIIEPGM);
	}

	private static Expression MHJEAOOKMJB(string OCMDNBHCBEH, ParameterExpression OIPNMIIEPGM)
	{
		int num = 0;
		for (int num2 = OCMDNBHCBEH.Length - 1; num2 >= 0; num2--)
		{
			char c = OCMDNBHCBEH.get_Chars(num2);
			if (c == ')')
			{
				num++;
			}
			if (c == '(')
			{
				num--;
			}
			if (num == 0 && (c == '+' || c == '-') && num2 > 0 && !JEKALBKFLCM.ContainsKey(OCMDNBHCBEH.get_Chars(num2 - 1)))
			{
				Expression arg = MHJEAOOKMJB(OCMDNBHCBEH.Substring(0, num2), OIPNMIIEPGM);
				Expression arg2 = NNBGMLIAFIN(OCMDNBHCBEH.Substring(num2 + 1), OIPNMIIEPGM);
				return JEKALBKFLCM.get_Item(c)(arg, arg2);
			}
		}
		return NNBGMLIAFIN(OCMDNBHCBEH, OIPNMIIEPGM);
	}

	private static Expression AGKGPIPLMHF(string OCMDNBHCBEH, ParameterExpression OIPNMIIEPGM)
	{
		if (string.IsNullOrEmpty(OCMDNBHCBEH))
		{
			throw new ArgumentException("Empty expression");
		}
		if (OCMDNBHCBEH.get_Chars(0) == '(' && OCMDNBHCBEH.get_Chars(OCMDNBHCBEH.Length - 1) == ')')
		{
			return AEBEIGNJJIK(OCMDNBHCBEH.Substring(1, OCMDNBHCBEH.Length - 2), OIPNMIIEPGM);
		}
		OCMDNBHCBEH = OCMDNBHCBEH.TrimStart(JKJFNGGIDCK).TrimEnd(MMBBIJCDKIJ);
		if (double.TryParse(OCMDNBHCBEH, out var result))
		{
			return Expression.Constant(result);
		}
		if (bool.TryParse(OCMDNBHCBEH, out var result2))
		{
			return Expression.Constant(result2);
		}
		if (OCMDNBHCBEH.DMILCPDEDKK("args[") && OCMDNBHCBEH.DIANHIPDKNF("]") && int.TryParse(OCMDNBHCBEH.Substring(5, OCMDNBHCBEH.Length - 6), out var result3))
		{
			return Expression.ArrayIndex(OIPNMIIEPGM, Expression.Constant(result3));
		}
		throw new ArgumentException("Unrecognized expression: " + OCMDNBHCBEH);
	}
}

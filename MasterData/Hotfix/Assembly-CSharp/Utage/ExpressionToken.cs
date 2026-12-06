using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class ExpressionToken
{
	public enum TokenType
	{
		Lpa,
		Rpa,
		Comma,
		Unary,
		Binary,
		Substitution,
		Number,
		Value,
		Function
	}

	private const string Lpa = "(";

	private const string Rpa = ")";

	private const string Comma = ",";

	private const string Not = "!";

	private const string Prod = "*";

	private const string Div = "/";

	private const string Mod = "%";

	public const string Plus = "+";

	public const string Minus = "-";

	private const string GreaterEq = ">=";

	private const string LessEq = "<=";

	private const string Greater = ">";

	private const string Less = "<";

	private const string EqEq = "==";

	private const string NotEq = "!=";

	private const string And = "&&";

	private const string Or = "||";

	private const string Eq = "=";

	private const string PlusEq = "+=";

	private const string MinusEq = "-=";

	private const string ProdEq = "*=";

	private const string DivEq = "/=";

	private const string ModEq = "%=";

	public static readonly ExpressionToken LpaToken = new ExpressionToken("(", isAlphabet: false, TokenType.Lpa, 0);

	public static readonly ExpressionToken RpaToken = new ExpressionToken(")", isAlphabet: false, TokenType.Rpa, 0);

	public static readonly ExpressionToken CommaToken = new ExpressionToken(",", isAlphabet: false, TokenType.Comma, 0);

	public static readonly ExpressionToken UniPlus = new ExpressionToken("+", isAlphabet: false, TokenType.Unary, 1);

	public static readonly ExpressionToken UniMinus = new ExpressionToken("-", isAlphabet: false, TokenType.Unary, 1);

	private static readonly ExpressionToken[] OperatorArray = new ExpressionToken[23]
	{
		LpaToken,
		RpaToken,
		CommaToken,
		new ExpressionToken(">=", isAlphabet: false, TokenType.Binary, 4),
		new ExpressionToken("<=", isAlphabet: false, TokenType.Binary, 4),
		new ExpressionToken(">", isAlphabet: false, TokenType.Binary, 4),
		new ExpressionToken("<", isAlphabet: false, TokenType.Binary, 4),
		new ExpressionToken("==", isAlphabet: false, TokenType.Binary, 5),
		new ExpressionToken("!=", isAlphabet: false, TokenType.Binary, 5),
		new ExpressionToken("&&", isAlphabet: false, TokenType.Binary, 6),
		new ExpressionToken("||", isAlphabet: false, TokenType.Binary, 7),
		new ExpressionToken("=", isAlphabet: false, TokenType.Substitution, 8),
		new ExpressionToken("+=", isAlphabet: false, TokenType.Substitution, 8),
		new ExpressionToken("-=", isAlphabet: false, TokenType.Substitution, 8),
		new ExpressionToken("*=", isAlphabet: false, TokenType.Substitution, 8),
		new ExpressionToken("/=", isAlphabet: false, TokenType.Substitution, 8),
		new ExpressionToken("%=", isAlphabet: false, TokenType.Substitution, 8),
		new ExpressionToken("!", isAlphabet: false, TokenType.Unary, 1),
		new ExpressionToken("*", isAlphabet: false, TokenType.Binary, 2),
		new ExpressionToken("/", isAlphabet: false, TokenType.Binary, 2),
		new ExpressionToken("%", isAlphabet: false, TokenType.Binary, 2),
		new ExpressionToken("+", isAlphabet: false, TokenType.Binary, 3),
		new ExpressionToken("-", isAlphabet: false, TokenType.Binary, 3)
	};

	private string name;

	private bool isAlphabet;

	private TokenType type;

	private int priority;

	private object variable;

	private int numFunctionArg;

	private const string FuncRandom = "Random";

	private const string FuncRandomF = "RandomF";

	private const string FuncCeil = "Ceil";

	private const string FuncCeilToInt = "CeilToInt";

	private const string FuncFloor = "Floor";

	private const string FuncFloorToInt = "FloorToInt";

	public string Name => name;

	public TokenType Type => type;

	public int Priority => priority;

	public object Variable
	{
		get
		{
			return variable;
		}
		set
		{
			variable = value;
		}
	}

	public int NumFunctionArg => numFunctionArg;

	public bool IsValueType
	{
		get
		{
			TokenType tokenType = Type;
			if ((uint)(tokenType - 6) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public ExpressionToken(string name, bool isAlphabet, TokenType type, int priority, object variable)
	{
		Create(name, isAlphabet, type, priority, variable);
	}

	public ExpressionToken(string name, bool isAlphabet, TokenType type, int priority)
	{
		Create(name, isAlphabet, type, priority, null);
	}

	private void Create(string name, bool isAlphabet, TokenType type, int priority, object variable)
	{
		this.name = name;
		this.isAlphabet = isAlphabet;
		this.type = type;
		this.priority = priority;
		this.variable = variable;
	}

	public static bool CheckSeparator(char c)
	{
		//IL_0004: Invalid comparison between I4 and Unknown
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)checked((sbyte)/*Error near IL_0003: Stack underflow*/) <= (int)/*Error near IL_0003: ldarg 1 (out-of-bounds)*/)
			{
				if ((int)/*Error near IL_0009: Stack underflow*/ <= 2)
				{
					/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if (/*Error near IL_0045: Stack underflow*/ <= /*Error near IL_0045: Stack underflow*/)
				{
					if (/*Error near IL_0047: Stack underflow*/ > /*Error near IL_0047: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0049: Stack underflow*/ > /*Error near IL_0049: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0049: Invalid branch target*/;
				}
				if (/*Error near IL_0069: Stack underflow*/ < /*Error near IL_0069: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_006e: Stack underflow*/ == /*Error near IL_006e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_006e: Read out of bounds.*/;
			}
			/*Error near IL_0040: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		/*Error near IL_0013: Not a type handle*/;
	}

	public static ExpressionToken FindOperator(string exp, int index)
	{
		ExpressionToken[] operatorArray = OperatorArray;
		foreach (ExpressionToken expressionToken in operatorArray)
		{
			if (!expressionToken.isAlphabet && expressionToken.name.Length <= exp.Length - index && exp.IndexOf(expressionToken.name, index, expressionToken.name.Length) == index)
			{
				return expressionToken;
			}
		}
		return null;
	}

	public static ExpressionToken CreateToken(string name)
	{
		if (name.Length == 0)
		{
			Debug.LogError(" Token is enmpty");
		}
		if (int.TryParse(name, out var result))
		{
			return new ExpressionToken(name, isAlphabet: false, TokenType.Number, 0, result);
		}
		if (WrapperUnityVersion.TryParseFloatGlobal(name, out var val))
		{
			return new ExpressionToken(name, isAlphabet: false, TokenType.Number, 0, val);
		}
		if (bool.TryParse(name, out var result2))
		{
			return new ExpressionToken(name, isAlphabet: false, TokenType.Number, 0, result2);
		}
		if (TryParseString(name, out var outStr))
		{
			return new ExpressionToken(name, isAlphabet: false, TokenType.Number, 0, outStr);
		}
		if (TryParseFunction(name, out var token))
		{
			return token;
		}
		return new ExpressionToken(name, isAlphabet: false, TokenType.Value, 0);
	}

	private unsafe static bool TryParseString(string str, out string outStr)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0046: Invalid comparison between Unknown and I
		//IL_0041: Invalid comparison between Ref and F8
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I8
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_001e->IL0044: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ >= 5)
			{
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
				{
					/*Error near IL_0042: Invalid branch target*/;
				}
				if (/*Error near IL_0011: Stack underflow*/ <= /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001b: Stack underflow*/ >= /*Error near IL_001b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001e: Stack underflow*/ <= 3)
				{
					goto IL_0044;
				}
				if ((long)/*Error near IL_002c: Stack underflow*/ >= (int)(byte)(/*Error near IL_001f: Stack underflow*/ & /*Error near IL_001f: Stack underflow*/) / 3545196045181465399L)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002e: Stack underflow*/ < /*Error near IL_002e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0035: Stack underflow*/ >= 785799520)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_0037: Stack underflow*/ != 0)
			{
				if (Unsafe.AreSame(ref Unsafe.As<string, byte>(ref outStr), ref *(byte*)3.371224284466919E-57))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0048: Stack underflow*/ > /*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004d: Stack underflow*/ > /*Error near IL_004d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			goto IL_004d;
		}
		uint num = (uint)/*Error near IL_0044: Stack underflow*/;
		goto IL_0044;
		IL_004d:
		_ = 8;
		/*Error: End of method reached without returning.*/;
		IL_0044:
		if ((nint)/*Error near IL_0048: Stack underflow*/ > (nint)((Array)(/*Error near IL_0045: Stack underflow*/ & num)).LongLength)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_004d: Stack underflow*/ > /*Error near IL_004d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_004d;
	}

	public static ExpressionToken OperateSubstition(ExpressionToken value1, ExpressionToken token, ExpressionToken value2, Func<string, object, bool> callbackSetValue)
	{
		value1.variable = CalcSubstition(value1.variable, token, value2.variable);
		if (value1.type == TokenType.Value && !callbackSetValue(value1.name, value1.variable))
		{
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperateSubstition, token.name, value1.variable));
		}
		return value1;
	}

	private static object CalcSubstition(object value1, ExpressionToken token, object value2)
	{
		if (token.name == "=")
		{
			return value2;
		}
		if (value1 is int)
		{
			if (value2 is int)
			{
				return CalcSubstitionSub((int)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcSubstitionSub((int)value1, token, (float)value2);
			}
			if (value2 is string)
			{
				return CalcSubstitionSub((int)value1, token, (string)value2);
			}
		}
		else if (value1 is float)
		{
			if (value2 is int)
			{
				return CalcSubstitionSub((float)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcSubstitionSub((float)value1, token, (float)value2);
			}
			if (value2 is string)
			{
				return CalcSubstitionSub((float)value1, token, (string)value2);
			}
		}
		else if (value1 is string)
		{
			if (value2 is int)
			{
				return CalcSubstitionSub((string)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcSubstitionSub((string)value1, token, (float)value2);
			}
			if (value2 is string)
			{
				return CalcSubstitionSub((string)value1, token, (string)value2);
			}
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcSubstitionSub(int value1, ExpressionToken token, int value2)
	{
		return token.name switch
		{
			"+=" => (object)(value1 + value2), 
			"-=" => value1 - value2, 
			"*=" => value1 * value2, 
			"/=" => value1 / value2, 
			"%=" => value1 % value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcSubstitionSub(int value1, ExpressionToken token, float value2)
	{
		return token.name switch
		{
			"+=" => (object)((float)value1 + value2), 
			"-=" => (float)value1 - value2, 
			"*=" => (float)value1 * value2, 
			"/=" => (float)value1 / value2, 
			"%=" => (float)value1 % value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcSubstitionSub(float value1, ExpressionToken token, int value2)
	{
		return token.name switch
		{
			"+=" => (object)(value1 + (float)value2), 
			"-=" => value1 - (float)value2, 
			"*=" => value1 * (float)value2, 
			"/=" => value1 / (float)value2, 
			"%=" => value1 % (float)value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcSubstitionSub(float value1, ExpressionToken token, float value2)
	{
		return token.name switch
		{
			"+=" => (object)(value1 + value2), 
			"-=" => value1 - value2, 
			"*=" => value1 * value2, 
			"/=" => value1 / value2, 
			"%=" => value1 % value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcSubstitionSub(string value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (text == "+=")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcSubstitionSub(string value1, ExpressionToken token, int value2)
	{
		string text = token.name;
		if (text == "+=")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcSubstitionSub(string value1, ExpressionToken token, float value2)
	{
		string text = token.name;
		if (text == "+=")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcSubstitionSub(int value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (text == "+=")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcSubstitionSub(float value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (text == "+=")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	public static ExpressionToken OperateUnary(ExpressionToken value, ExpressionToken token)
	{
		return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, CalcUnary(value.variable, token));
	}

	private static object CalcUnary(object value, ExpressionToken token)
	{
		switch (token.name)
		{
		case "!":
			if (value is bool)
			{
				return !(bool)value;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		case "+":
			if (value is float)
			{
				return value;
			}
			if (value is int)
			{
				return value;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		case "-":
			if (value is float)
			{
				return 0f - (float)value;
			}
			if (value is int)
			{
				return -(int)value;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		default:
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
	}

	public static ExpressionToken OperateBinary(ExpressionToken value1, ExpressionToken token, ExpressionToken value2)
	{
		return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, CalcBinary(value1.variable, token, value2.variable));
	}

	private static object CalcBinary(object value1, ExpressionToken token, object value2)
	{
		switch (token.name)
		{
		case "*":
		case "/":
		case "%":
		case "+":
		case "-":
		case ">":
		case "<":
		case ">=":
		case "<=":
			return CalcBinaryNumber(value1, token, value2);
		case "==":
		case "!=":
			return CalcBinaryEq(value1, token, value2);
		case "&&":
		case "||":
			return CalcBinaryAndOr(value1, token, value2);
		default:
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
	}

	private static object CalcBinaryNumber(object value1, ExpressionToken token, object value2)
	{
		if (value1 is int)
		{
			if (value2 is int)
			{
				return CalcBinaryNumberSub((int)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcBinaryNumberSub((int)value1, token, (float)value2);
			}
			if (value2 is string)
			{
				return CalcBinaryNumberSub((int)value1, token, (string)value2);
			}
		}
		else if (value1 is float)
		{
			if (value2 is int)
			{
				return CalcBinaryNumberSub((float)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcBinaryNumberSub((float)value1, token, (float)value2);
			}
			if (value2 is string)
			{
				return CalcBinaryNumberSub((float)value1, token, (string)value2);
			}
		}
		else if (value1 is string)
		{
			if (value2 is int)
			{
				return CalcBinaryNumberSub((string)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcBinaryNumberSub((string)value1, token, (float)value2);
			}
			if (value2 is string)
			{
				return CalcBinaryNumberSub((string)value1, token, (string)value2);
			}
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryNumberSub(int value1, ExpressionToken token, int value2)
	{
		return token.name switch
		{
			"*" => (object)(value1 * value2), 
			"/" => value1 / value2, 
			"%" => value1 % value2, 
			"+" => value1 + value2, 
			"-" => value1 - value2, 
			">" => value1 > value2, 
			"<" => value1 < value2, 
			">=" => value1 >= value2, 
			"<=" => value1 <= value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcBinaryNumberSub(int value1, ExpressionToken token, float value2)
	{
		return token.name switch
		{
			"*" => (object)((float)value1 * value2), 
			"/" => (float)value1 / value2, 
			"%" => (float)value1 % value2, 
			"+" => (float)value1 + value2, 
			"-" => (float)value1 - value2, 
			">" => (float)value1 > value2, 
			"<" => (float)value1 < value2, 
			">=" => (float)value1 >= value2, 
			"<=" => (float)value1 <= value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcBinaryNumberSub(float value1, ExpressionToken token, int value2)
	{
		return token.name switch
		{
			"*" => (object)(value1 * (float)value2), 
			"/" => value1 / (float)value2, 
			"%" => value1 % (float)value2, 
			"+" => value1 + (float)value2, 
			"-" => value1 - (float)value2, 
			">" => value1 > (float)value2, 
			"<" => value1 < (float)value2, 
			">=" => value1 >= (float)value2, 
			"<=" => value1 <= (float)value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcBinaryNumberSub(float value1, ExpressionToken token, float value2)
	{
		return token.name switch
		{
			"*" => (object)(value1 * value2), 
			"/" => value1 / value2, 
			"%" => value1 % value2, 
			"+" => value1 + value2, 
			"-" => value1 - value2, 
			">" => value1 > value2, 
			"<" => value1 < value2, 
			">=" => value1 >= value2, 
			"<=" => value1 <= value2, 
			_ => throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name)), 
		};
	}

	private static object CalcBinaryNumberSub(string value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (text == "+")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryNumberSub(string value1, ExpressionToken token, float value2)
	{
		string text = token.name;
		if (text == "+")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryNumberSub(string value1, ExpressionToken token, int value2)
	{
		string text = token.name;
		if (text == "+")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryNumberSub(string value1, ExpressionToken token, bool value2)
	{
		string text = token.name;
		if (text == "+")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryNumberSub(float value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (text == "+")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryNumberSub(int value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (text == "+")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryNumberSub(bool value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (text == "+")
		{
			return value1 + value2;
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryEq(object value1, ExpressionToken token, object value2)
	{
		if (value1 is int)
		{
			if (value2 is int)
			{
				return CalcBinaryEqSub((int)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcBinaryEqSub((int)value1, token, (float)value2);
			}
		}
		else if (value1 is float)
		{
			if (value2 is int)
			{
				return CalcBinaryEqSub((float)value1, token, (int)value2);
			}
			if (value2 is float)
			{
				return CalcBinaryEqSub((float)value1, token, (float)value2);
			}
		}
		else if (value1 is bool)
		{
			if (value2 is bool)
			{
				return CalcBinaryEqSub((bool)value1, token, (bool)value2);
			}
		}
		else if (value1 is string && value2 is string)
		{
			return CalcBinaryEqSub((string)value1, token, (string)value2);
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryEqSub(int value1, ExpressionToken token, int value2)
	{
		string text = token.name;
		if (!(text == "=="))
		{
			if (text == "!=")
			{
				return value1 != value2;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
		return value1 == value2;
	}

	private static object CalcBinaryEqSub(int value1, ExpressionToken token, float value2)
	{
		string text = token.name;
		if (!(text == "=="))
		{
			if (text == "!=")
			{
				return (float)value1 != value2;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
		return (float)value1 == value2;
	}

	private static object CalcBinaryEqSub(float value1, ExpressionToken token, int value2)
	{
		string text = token.name;
		if (!(text == "=="))
		{
			if (text == "!=")
			{
				return value1 != (float)value2;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
		return value1 == (float)value2;
	}

	private static object CalcBinaryEqSub(float value1, ExpressionToken token, float value2)
	{
		string text = token.name;
		if (!(text == "=="))
		{
			if (text == "!=")
			{
				return value1 != value2;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
		return value1 == value2;
	}

	private static object CalcBinaryEqSub(bool value1, ExpressionToken token, bool value2)
	{
		string text = token.name;
		if (!(text == "=="))
		{
			if (text == "!=")
			{
				return value1 != value2;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
		return value1 == value2;
	}

	private static object CalcBinaryEqSub(string value1, ExpressionToken token, string value2)
	{
		string text = token.name;
		if (!(text == "=="))
		{
			if (text == "!=")
			{
				return value1 != value2;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
		return value1 == value2;
	}

	private static object CalcBinaryAndOr(object value1, ExpressionToken token, object value2)
	{
		if (value1 is bool && value2 is bool)
		{
			return CalcBinaryAndOrSub((bool)value1, token, (bool)value2);
		}
		throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
	}

	private static object CalcBinaryAndOrSub(bool value1, ExpressionToken token, bool value2)
	{
		string text = token.name;
		if (!(text == "&&"))
		{
			if (text == "||")
			{
				return value1 | value2;
			}
			throw new Exception(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.ExpressionOperator, token.name));
		}
		return value1 & value2;
	}

	private static bool TryParseFunction(string name, out ExpressionToken token)
	{
		switch (name)
		{
		case "Random":
		case "RandomF":
			token = new ExpressionToken(name, isAlphabet: false, TokenType.Function, 0);
			token.numFunctionArg = 2;
			return true;
		case "Ceil":
		case "CeilToInt":
		case "Floor":
		case "FloorToInt":
			token = new ExpressionToken(name, isAlphabet: false, TokenType.Function, 0);
			token.numFunctionArg = 1;
			return true;
		default:
			token = null;
			return false;
		}
	}

	public static ExpressionToken OperateFunction(ExpressionToken token, ExpressionToken[] args)
	{
		switch (token.name)
		{
		case "Random":
		{
			int num2 = UnityEngine.Random.Range(ExpressionCast.ToInt(args[0].variable), ExpressionCast.ToInt(args[1].variable) + 1);
			return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, num2);
		}
		case "RandomF":
		{
			float num = UnityEngine.Random.Range(ExpressionCast.ToFloat(args[0].variable), ExpressionCast.ToFloat(args[1].variable));
			return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, num);
		}
		case "Ceil":
			return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, Mathf.Ceil(ExpressionCast.ToFloat(args[0].variable)));
		case "CeilToInt":
			return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, Mathf.CeilToInt(ExpressionCast.ToFloat(args[0].variable)));
		case "Floor":
			return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, Mathf.Floor(ExpressionCast.ToFloat(args[0].variable)));
		case "FloorToInt":
			return new ExpressionToken("", isAlphabet: false, TokenType.Number, 0, Mathf.FloorToInt(ExpressionCast.ToFloat(args[0].variable)));
		default:
			throw new Exception("Unkonw Function :" + token.name);
		}
	}
}

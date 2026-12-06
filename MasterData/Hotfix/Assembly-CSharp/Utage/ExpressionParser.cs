using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class ExpressionParser
{
	private string exp;

	private string errorMsg;

	private List<ExpressionToken> tokens;

	public string Exp => exp;

	public string ErrorMsg => errorMsg;

	private void AddErrorMsg(string msg)
	{
		if (string.IsNullOrEmpty(errorMsg))
		{
			errorMsg = "";
		}
		else
		{
			errorMsg += "\n";
		}
		errorMsg += msg;
	}

	public ExpressionParser(string exp, Func<string, object> callbackGetValue, Func<string, object, bool> callbackCheckSetValue, bool isBoolean)
	{
		Create(exp, callbackGetValue, callbackCheckSetValue, isBoolean);
	}

	public ExpressionParser(string exp, Func<string, object> callbackGetValue, Func<string, object, bool> callbackCheckSetValue)
	{
		Create(exp, callbackGetValue, callbackCheckSetValue, isBoolean: false);
	}

	private void Create(string exp, Func<string, object> callbackGetValue, Func<string, object, bool> callbackCheckSetValue, bool isBoolean)
	{
		this.exp = exp;
		tokens = ToReversePolishNotation(exp);
		if (string.IsNullOrEmpty(ErrorMsg))
		{
			if (isBoolean)
			{
				CalcExpBoolean(callbackGetValue, callbackCheckSetValue);
			}
			else
			{
				CalcExp(callbackGetValue, callbackCheckSetValue);
			}
		}
	}

	public object CalcExp(Func<string, object> callbackGetValue, Func<string, object, bool> callbackSetValue)
	{
		bool flag = false;
		foreach (ExpressionToken token in tokens)
		{
			if (token.Type == ExpressionToken.TokenType.Value)
			{
				object obj = callbackGetValue(token.Name);
				if (obj == null)
				{
					AddErrorMsg(LanguageErrorMsg.LocalizeTextFormat(Utage.ErrorMsg.ExpUnknownParameter, token.Name));
					flag = true;
				}
				else
				{
					token.Variable = obj;
				}
			}
		}
		if (!flag)
		{
			return Calc(callbackSetValue);
		}
		return null;
	}

	public bool CalcExpBoolean(Func<string, object> callbackGetValue, Func<string, object, bool> callbackSetValue)
	{
		object obj = CalcExp(callbackGetValue, callbackSetValue);
		if (obj != null && obj.GetType() == typeof(bool))
		{
			return (bool)obj;
		}
		AddErrorMsg(LanguageErrorMsg.LocalizeTextFormat(Utage.ErrorMsg.ExpResultNotBool));
		return false;
	}

	private object Calc(Func<string, object, bool> callbackSetValue)
	{
		try
		{
			Stack<ExpressionToken> stack = new Stack<ExpressionToken>();
			foreach (ExpressionToken token in tokens)
			{
				switch (token.Type)
				{
				case ExpressionToken.TokenType.Substitution:
				{
					ExpressionToken value = stack.Pop();
					ExpressionToken value2 = stack.Pop();
					stack.Push(ExpressionToken.OperateSubstition(value2, token, value, callbackSetValue));
					break;
				}
				case ExpressionToken.TokenType.Unary:
					stack.Push(ExpressionToken.OperateUnary(stack.Pop(), token));
					break;
				case ExpressionToken.TokenType.Binary:
				{
					ExpressionToken value = stack.Pop();
					ExpressionToken value2 = stack.Pop();
					stack.Push(ExpressionToken.OperateBinary(value2, token, value));
					break;
				}
				case ExpressionToken.TokenType.Number:
				case ExpressionToken.TokenType.Value:
					stack.Push(token);
					break;
				case ExpressionToken.TokenType.Function:
				{
					int numFunctionArg = token.NumFunctionArg;
					ExpressionToken[] array = new ExpressionToken[numFunctionArg];
					for (int i = 0; i < numFunctionArg; i++)
					{
						array[numFunctionArg - i - 1] = stack.Pop();
					}
					stack.Push(ExpressionToken.OperateFunction(token, array));
					break;
				}
				}
			}
			if (stack.Count != 1)
			{
				throw new Exception(LanguageErrorMsg.LocalizeTextFormat(Utage.ErrorMsg.ExpIllegal));
			}
			return stack.Peek().Variable;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message + ex.StackTrace);
			AddErrorMsg(ex.Message);
			return null;
		}
	}

	private List<ExpressionToken> ToReversePolishNotation(string exp)
	{
		List<ExpressionToken> tokenArray = SplitToken(exp);
		if (!CheckTokenCount(tokenArray))
		{
			AddErrorMsg(LanguageErrorMsg.LocalizeTextFormat(Utage.ErrorMsg.ExpIllegal));
		}
		return ToReversePolishNotationSub(tokenArray);
	}

	private static List<ExpressionToken> SplitToken(string exp)
	{
		List<ExpressionToken> list = new List<ExpressionToken>();
		list.Add(ExpressionToken.LpaToken);
		int index = 0;
		string strToken = "";
		while (index < exp.Length)
		{
			char c = exp.get_Chars(index);
			bool flag = false;
			switch (c)
			{
			case '"':
				SkipGroup('"', '"', ref strToken, exp, ref index);
				flag = true;
				list.Add(ExpressionToken.CreateToken(strToken));
				strToken = "";
				break;
			case '[':
				SkipGroup('[', ']', ref strToken, exp, ref index);
				flag = true;
				break;
			}
			if (flag)
			{
				continue;
			}
			if (char.IsWhiteSpace(c))
			{
				if (!string.IsNullOrEmpty(strToken))
				{
					list.Add(ExpressionToken.CreateToken(strToken));
				}
				strToken = "";
				index++;
				continue;
			}
			ExpressionToken expressionToken = ExpressionToken.FindOperator(exp, index);
			if (expressionToken == null)
			{
				strToken += c;
				index++;
				continue;
			}
			if (!string.IsNullOrEmpty(strToken))
			{
				ExpressionToken item = ExpressionToken.CreateToken(strToken);
				list.Add(item);
			}
			bool flag2 = list.Count > 0 && list.get_Item(list.Count - 1).IsValueType;
			if (!flag2 && expressionToken.Name == "-")
			{
				list.Add(ExpressionToken.UniMinus);
			}
			else if (!flag2 && expressionToken.Name == "+")
			{
				list.Add(ExpressionToken.UniPlus);
			}
			else
			{
				list.Add(expressionToken);
			}
			strToken = "";
			index += expressionToken.Name.Length;
		}
		if (!string.IsNullOrEmpty(strToken))
		{
			list.Add(ExpressionToken.CreateToken(strToken));
		}
		list.Add(ExpressionToken.RpaToken);
		return list;
	}

	private unsafe static bool SkipGroup(char begin, char end, ref string strToken, string exp, ref int index)
	{
		//IL_003a: Invalid comparison between Unknown and F8
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_000c: Invalid comparison between Unknown and F8
		//IL_0096: Invalid comparison between Unknown and F8
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_008f: Unsupported input type for neg.
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I8
		//IL_0034: Invalid comparison between Unknown and I8
		//IL_006b: Unsupported input type for neg.
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between I4 and F4
		//IL_003b: Unsupported input type for neg.
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074->IL0074: Incompatible stack heights: 1 vs 0
		//IL_003f->IL003f: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0008: Stack underflow*/ == (sbyte)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
			{
				if ((int)/*Error near IL_004e: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0050: Stack underflow*/ <= /*Error near IL_0050: Stack underflow*/)
				{
					if ((int)/*Error near IL_0053: Stack underflow*/ > (int)(sbyte)/*Error near IL_0051: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					*(_003F*)(nint)/*Error near IL_0054: Stack underflow*/ = /*Error near IL_0054: Stack underflow*/;
					if (/*Error near IL_0057: Stack underflow*/ > /*Error near IL_0057: Stack underflow*/)
					{
						if (/*Error near IL_005c: Stack underflow*/ < /*Error near IL_005c: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 3.8443333E-05f;
						/*Error near IL_0061: ldloc 203 (out-of-bounds)*/;
						/*Error near IL_0063: Invalid calli metadata token*/;
					}
					if (/*Error near IL_008f: Stack underflow*/ > /*Error near IL_008f: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					goto IL_008f;
				}
				if (/*Error near IL_008b: Stack underflow*/ <= /*Error near IL_0087: ldloca 55 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_008d: Stack underflow*/ <= /*Error near IL_008d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0098: Stack underflow*/ <= 5.486691052242204E-124)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_009d: Stack underflow*/ < /*Error near IL_009d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				goto IL_009d;
			}
			if (!((double)/*Error near IL_000e: Stack underflow*/ <= 2.0))
			{
				if ((int)/*Error near IL_0013: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0018: Stack underflow*/ > /*Error near IL_0018: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001c: Stack underflow*/ >= 70)
				{
					Unsafe.Write((void*)(nint)/*Error near IL_005c: Stack underflow*/, (object)(/*Error near IL_005b: Stack underflow*/ & (uint)/*Error near IL_005a: Stack underflow*/));
					_ = 3.8443333E-05f;
					/*Error near IL_0061: ldloc 203 (out-of-bounds)*/;
					/*Error near IL_0063: Invalid calli metadata token*/;
				}
				if (/*Error near IL_001e: Stack underflow*/ != /*Error near IL_001e: Stack underflow*/)
				{
					/*Error near IL_009c: Unknown opcode: 0xCE*/;
				}
				if ((long)checked(/*Error near IL_0020: Stack underflow*/ * unchecked(/*Error near IL_001f: Stack underflow*/ / /*Error near IL_001f: Stack underflow*/)) != 3973052518753057077L)
				{
					goto IL_008f;
				}
				if ((long)/*Error near IL_0036: Stack underflow*/ <= 7501935079301255480L)
				{
					if (/*Error near IL_003b: Stack underflow*/ > /*Error near IL_003b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_003e: Stack underflow*/ < 0 - /*Error near IL_003c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_003f: Stack underflow*/& /*Error near IL_003f: Stack underflow*/;
				}
				else
				{
					if (/*Error near IL_006b: Stack underflow*/ != /*Error near IL_006b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_003F val = 0 - /*Error near IL_006c: Stack underflow*/;
					if (2f > 3.152927E-15f)
					{
						if (/*Error near IL_0095: Stack underflow*/ > val)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0098: Stack underflow*/ <= /*Error near IL_0098: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_009d: Stack underflow*/ < /*Error near IL_009d: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						goto IL_009d;
					}
				}
			}
		}
		else if ((double)/*Error near IL_003f: Stack underflow*/ > (double)/*Error near IL_003a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0074: Unknown opcode: 0xCE*/;
		IL_008f:
		if (/*Error near IL_0095: Stack underflow*/ > 0 - /*Error near IL_0090: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0098: Stack underflow*/ <= /*Error near IL_0098: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_009d: Stack underflow*/ < /*Error near IL_009d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_009d;
		IL_009d:
		/*Error near IL_009d: Unknown opcode: 0xCC*/;
	}

	private static bool CheckStringSeparate(char c, string strToken)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000d: Invalid calli metadata token*/;
		}
		if ((int)/*Error near IL_0014: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 38;
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private bool CheckTokenCount(List<ExpressionToken> tokenArray)
	{
		int num = 0;
		foreach (ExpressionToken item in tokenArray)
		{
			switch (item.Type)
			{
			case ExpressionToken.TokenType.Binary:
			case ExpressionToken.TokenType.Substitution:
				num--;
				break;
			case ExpressionToken.TokenType.Number:
			case ExpressionToken.TokenType.Value:
				num++;
				break;
			case ExpressionToken.TokenType.Function:
				num += 1 - item.NumFunctionArg;
				break;
			}
		}
		if (num != 1)
		{
			Debug.LogError(num);
		}
		return num == 1;
	}

	private List<ExpressionToken> ToReversePolishNotationSub(List<ExpressionToken> tokens)
	{
		List<ExpressionToken> list = new List<ExpressionToken>();
		Stack<ExpressionToken> stack = new Stack<ExpressionToken>();
		foreach (ExpressionToken token in tokens)
		{
			try
			{
				switch (token.Type)
				{
				case ExpressionToken.TokenType.Lpa:
					stack.Push(token);
					break;
				case ExpressionToken.TokenType.Rpa:
					while (stack.Count != 0)
					{
						ExpressionToken expressionToken3 = stack.Peek();
						if (expressionToken3.Type == ExpressionToken.TokenType.Lpa)
						{
							stack.Pop();
							break;
						}
						list.Add(stack.Pop());
					}
					break;
				case ExpressionToken.TokenType.Unary:
				case ExpressionToken.TokenType.Binary:
				case ExpressionToken.TokenType.Substitution:
				case ExpressionToken.TokenType.Function:
				{
					ExpressionToken expressionToken2 = stack.Peek();
					while (stack.Count != 0 && token.Priority > expressionToken2.Priority && expressionToken2.Type != ExpressionToken.TokenType.Lpa)
					{
						list.Add(expressionToken2);
						stack.Pop();
						expressionToken2 = stack.Peek();
					}
					stack.Push(token);
					break;
				}
				case ExpressionToken.TokenType.Number:
				case ExpressionToken.TokenType.Value:
					list.Add(token);
					break;
				case ExpressionToken.TokenType.Comma:
					while (true)
					{
						ExpressionToken expressionToken = stack.Peek();
						if (expressionToken.Type != ExpressionToken.TokenType.Lpa)
						{
							list.Add(stack.Pop());
							continue;
						}
						break;
					}
					break;
				default:
					AddErrorMsg(LanguageErrorMsg.LocalizeTextFormat(Utage.ErrorMsg.UnknownType, token.Type.ToString()));
					break;
				}
			}
			catch (Exception ex)
			{
				AddErrorMsg(ex.ToString());
			}
		}
		return list;
	}
}

using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public static class FormulaHelper
{
	public interface IformulaFunctionParse
	{
		bool TryParseFunc(string rIdentStr, out FormulaOperator op);
	}

	public const string AttributeDamageAdditionKey = "ADA";

	public const string AttributeDamageReductionKey = "ADR";

	public const string DamageAdditionKey = "DA";

	public const string DamageReductionKey = "DR";

	private static Dictionary<EFormulaOperandType, Stack<IFormulaOperand>> m_OperandPool;

	private static Stack<FormulaOperator> m_Operators;

	private static FormulaFunction[] _FunctionCache;

	public static IformulaFunctionParse functionParser;

	public static bool Calculate<T>(Formula rFormula, out T rResult, IFormulaObject rSelf = null, IFormulaObject rTarget = null)
	{
		List<object> rePolish = rFormula.rePolish;
		Stack<IFormulaOperand> rCalOpe = rFormula.tempStack;
		rCalOpe.Clear();
		for (int i = 0; i < rePolish.Count; i++)
		{
			if (rePolish.get_Item(i) is IFormulaOperand formulaOperand)
			{
				rCalOpe.Push(formulaOperand);
			}
			else
			{
				CalcOperatorBase(rePolish.get_Item(i) as FormulaOperator, ref rCalOpe, rSelf, rTarget, rFormula);
			}
		}
		if (rCalOpe.Count == 1)
		{
			if (rCalOpe.Pop().TryGet<T>(out rResult, rSelf, rTarget, rFormula))
			{
				return true;
			}
			return false;
		}
		LogGame.LogError($"Get Battle Formual Value Error,final operand is not one");
		rResult = default;
		return false;
	}

	public static bool TryParse(string rChunk, Formula rFormula)
	{
		List<object> rRePolish = rFormula.rePolish;
		int nIndex = 0;
		bool flag = false;
		Stack<FormulaOperator> val = new Stack<FormulaOperator>();
		char rChar;
		while (TryPeek(rChunk, nIndex, out rChar))
		{
			bool flag2 = false;
			switch (rChar)
			{
			case '\0':
			case '\t':
			case '\n':
			case '\v':
			case '\f':
			case '\r':
			case ' ':
			case '\u00a0':
				nIndex++;
				flag2 = false;
				break;
			case ',':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.CA), ref rRePolish))
				{
					return false;
				}
				break;
			case '(':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.LB), ref rRePolish))
				{
					return false;
				}
				break;
			case ')':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.RB), ref rRePolish))
				{
					return false;
				}
				flag2 = true;
				break;
			case '+':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.ADD), ref rRePolish))
				{
					return false;
				}
				break;
			case '-':
				nIndex++;
				if (flag)
				{
					if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.SUB), ref rRePolish))
					{
						return false;
					}
				}
				else if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.NS), ref rRePolish))
				{
					return false;
				}
				break;
			case '*':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.MUL), ref rRePolish))
				{
					return false;
				}
				break;
			case '/':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.DIV), ref rRePolish))
				{
					return false;
				}
				break;
			case '%':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.MOD), ref rRePolish))
				{
					return false;
				}
				break;
			case '^':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.POW), ref rRePolish))
				{
					return false;
				}
				break;
			case '<':
				nIndex++;
				if (TestPeek(rChunk, ref nIndex, '='))
				{
					if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.LE), ref rRePolish))
					{
						return false;
					}
				}
				else if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.LT), ref rRePolish))
				{
					return false;
				}
				break;
			case '>':
				nIndex++;
				if (TestPeek(rChunk, ref nIndex, '='))
				{
					if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.GE), ref rRePolish))
					{
						return false;
					}
				}
				else if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.GT), ref rRePolish))
				{
					return false;
				}
				break;
			case '!':
				nIndex++;
				if (TestPeek(rChunk, ref nIndex, '='))
				{
					if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.UT), ref rRePolish))
					{
						return false;
					}
				}
				else if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.NOT), ref rRePolish))
				{
					return false;
				}
				break;
			case '=':
				nIndex++;
				if (TestPeek(rChunk, ref nIndex, '='))
				{
					if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.ET), ref rRePolish))
					{
						return false;
					}
					break;
				}
				PrintCurPosParseError(0, nIndex, rChunk);
				return false;
			case '&':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.AND), ref rRePolish))
				{
					return false;
				}
				break;
			case '|':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.OR), ref rRePolish))
				{
					return false;
				}
				break;
			case '?':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.QU), ref rRePolish))
				{
					return false;
				}
				break;
			case ':':
				nIndex++;
				if (!AddAndDealOperator(val, FetchOperator(FormulaOperator.OperatorType.CO), ref rRePolish))
				{
					return false;
				}
				break;
			default:
			{
				if (rChar == '.' || char.IsDigit(rChar))
				{
					nIndex++;
					int num = ParseNum(rChunk, nIndex, out var rOperand);
					if (num > 0)
					{
						rRePolish.Add(rOperand);
						flag2 = true;
						nIndex += num - 1;
						break;
					}
					PrintCurPosParseError(0, nIndex, rChunk);
					return false;
				}
				int num2 = ParseIdentifier(rChunk, nIndex, out var op, out var bIsOperator, out var nAttrSign);
				if (num2 > 0)
				{
					if (bIsOperator)
					{
						AddAndDealOperator(val, op as FormulaOperator, ref rRePolish);
					}
					else
					{
						rRePolish.Add(op);
						flag2 = true;
						switch (nAttrSign)
						{
						case 1:
							rFormula.selfAttr.Add(op as FormulaOperandAttr);
							break;
						case 2:
							rFormula.targetAttr.Add(op as FormulaOperandAttr);
							break;
						}
					}
					nIndex += num2;
					break;
				}
				PrintCurPosParseError(0, nIndex, rChunk);
				return false;
			}
			}
			flag = flag2;
		}
		while (val.Count > 0)
		{
			rRePolish.Add(val.Pop());
		}
		return true;
	}

	private static void CalcOperatorBase(FormulaOperator op, ref Stack<IFormulaOperand> rCalOpe, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFormula)
	{
		switch (op.Type)
		{
		case FormulaOperator.OperatorType.NS:
		{
			IFormulaOperand formulaOperand10 = rCalOpe.Pop();
			if (formulaOperand10.TryGet<LFloat>(out var rResult7, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand11 = FetchOperand(EFormulaOperandType.Num);
				formulaOperand11.Set(-rResult7);
				rCalOpe.Push(formulaOperand11);
				formulaOperand10.TryFree();
				break;
			}
			throw new Exception("-ns opertor need one number");
		}
		case FormulaOperator.OperatorType.ADD:
		{
			IFormulaOperand formulaOperand26 = rCalOpe.Pop();
			IFormulaOperand formulaOperand27 = rCalOpe.Pop();
			if (formulaOperand26.TryGet<LFloat>(out var rResult17, rSelf, rTarget, rFormula) && formulaOperand27.TryGet<LFloat>(out var rResult18, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand28 = FetchOperand(EFormulaOperandType.Num);
				formulaOperand28.Set(rResult17 + rResult18);
				rCalOpe.Push(formulaOperand28);
				formulaOperand26.TryFree();
				formulaOperand27.TryFree();
				break;
			}
			throw new Exception("+ opertor need two number");
		}
		case FormulaOperator.OperatorType.SUB:
		{
			IFormulaOperand formulaOperand4 = rCalOpe.Pop();
			IFormulaOperand formulaOperand5 = rCalOpe.Pop();
			if (formulaOperand4.TryGet<LFloat>(out var rResult3, rSelf, rTarget, rFormula) && formulaOperand5.TryGet<LFloat>(out var rResult4, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand6 = FetchOperand(EFormulaOperandType.Num);
				formulaOperand6.Set(rResult4 - rResult3);
				rCalOpe.Push(formulaOperand6);
				formulaOperand4.TryFree();
				formulaOperand5.TryFree();
				break;
			}
			throw new Exception("- opertor need two number");
		}
		case FormulaOperator.OperatorType.MUL:
		{
			IFormulaOperand formulaOperand18 = rCalOpe.Pop();
			IFormulaOperand formulaOperand19 = rCalOpe.Pop();
			if (formulaOperand18.TryGet<LFloat>(out var rResult12, rSelf, rTarget, rFormula) && formulaOperand19.TryGet<LFloat>(out var rResult13, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand20 = FetchOperand(EFormulaOperandType.Num);
				formulaOperand20.Set(rResult12 * rResult13);
				rCalOpe.Push(formulaOperand20);
				formulaOperand18.TryFree();
				formulaOperand19.TryFree();
				break;
			}
			throw new Exception("* opertor need two number");
		}
		case FormulaOperator.OperatorType.MOD:
		{
			IFormulaOperand formulaOperand41 = rCalOpe.Pop();
			IFormulaOperand formulaOperand42 = rCalOpe.Pop();
			if (formulaOperand41.TryGet<LFloat>(out var rResult27, rSelf, rTarget, rFormula) && formulaOperand42.TryGet<LFloat>(out var rResult28, rSelf, rTarget, rFormula))
			{
				if (rResult27 == 0)
				{
					throw new Exception("% opertor opd1 can't be zero");
				}
				IFormulaOperand formulaOperand43 = FetchOperand(EFormulaOperandType.Num);
				formulaOperand43.Set(rResult28 % rResult27);
				rCalOpe.Push(formulaOperand43);
				formulaOperand41.TryFree();
				formulaOperand42.TryFree();
				break;
			}
			throw new Exception("% opertor need two number");
		}
		case FormulaOperator.OperatorType.DIV:
		{
			IFormulaOperand formulaOperand38 = rCalOpe.Pop();
			IFormulaOperand formulaOperand39 = rCalOpe.Pop();
			if (formulaOperand38.TryGet<LFloat>(out var rResult25, rSelf, rTarget, rFormula) && formulaOperand39.TryGet<LFloat>(out var rResult26, rSelf, rTarget, rFormula))
			{
				if (rResult25 == 0)
				{
					throw new Exception("/ opertor opd1 can't be zero");
				}
				IFormulaOperand formulaOperand40 = FetchOperand(EFormulaOperandType.Num);
				formulaOperand40.Set(rResult26 / rResult25);
				rCalOpe.Push(formulaOperand40);
				formulaOperand38.TryFree();
				formulaOperand39.TryFree();
				break;
			}
			throw new Exception("/ opertor need two number");
		}
		case FormulaOperator.OperatorType.POW:
		{
			IFormulaOperand formulaOperand35 = rCalOpe.Pop();
			IFormulaOperand formulaOperand36 = rCalOpe.Pop();
			if (formulaOperand35.TryGet<LFloat>(out var rResult23, rSelf, rTarget, rFormula) && formulaOperand36.TryGet<LFloat>(out var rResult24, rSelf, rTarget, rFormula))
			{
				if (rResult23._val % 10000 != 0L)
				{
					throw new Exception("Pow 运算幂参数必须为整数");
				}
				IFormulaOperand formulaOperand37 = FetchOperand(EFormulaOperandType.Num);
				formulaOperand37.Set(LMath.Pow(rResult24, rResult23));
				rCalOpe.Push(formulaOperand37);
				formulaOperand35.TryFree();
				formulaOperand36.TryFree();
				break;
			}
			throw new Exception("Pow opertor need two number");
		}
		case FormulaOperator.OperatorType.GE:
		{
			IFormulaOperand formulaOperand15 = rCalOpe.Pop();
			IFormulaOperand formulaOperand16 = rCalOpe.Pop();
			if (formulaOperand15.TryGet<LFloat>(out var rResult10, rSelf, rTarget, rFormula) && formulaOperand16.TryGet<LFloat>(out var rResult11, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand17 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand17.Set(rResult11 >= rResult10);
				rCalOpe.Push(formulaOperand17);
				formulaOperand15.TryFree();
				formulaOperand16.TryFree();
				break;
			}
			throw new Exception(">= operator need two number");
		}
		case FormulaOperator.OperatorType.GT:
		{
			IFormulaOperand formulaOperand7 = rCalOpe.Pop();
			IFormulaOperand formulaOperand8 = rCalOpe.Pop();
			if (formulaOperand7.TryGet<LFloat>(out var rResult5, rSelf, rTarget, rFormula) && formulaOperand8.TryGet<LFloat>(out var rResult6, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand9 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand9.Set(rResult6 > rResult5);
				rCalOpe.Push(formulaOperand9);
				formulaOperand7.TryFree();
				formulaOperand8.TryFree();
				break;
			}
			throw new Exception("> operator need two number");
		}
		case FormulaOperator.OperatorType.LE:
		{
			IFormulaOperand formulaOperand29 = rCalOpe.Pop();
			IFormulaOperand formulaOperand30 = rCalOpe.Pop();
			if (formulaOperand29.TryGet<LFloat>(out var rResult19, rSelf, rTarget, rFormula) && formulaOperand30.TryGet<LFloat>(out var rResult20, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand31 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand31.Set(rResult20 <= rResult19);
				rCalOpe.Push(formulaOperand31);
				formulaOperand29.TryFree();
				formulaOperand30.TryFree();
				break;
			}
			throw new Exception("<= operator need two number");
		}
		case FormulaOperator.OperatorType.LT:
		{
			IFormulaOperand formulaOperand21 = rCalOpe.Pop();
			IFormulaOperand formulaOperand22 = rCalOpe.Pop();
			if (formulaOperand21.TryGet<LFloat>(out var rResult14, rSelf, rTarget, rFormula) && formulaOperand22.TryGet<LFloat>(out var rResult15, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand23 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand23.Set(rResult15 < rResult14);
				rCalOpe.Push(formulaOperand23);
				formulaOperand21.TryFree();
				formulaOperand22.TryFree();
				break;
			}
			throw new Exception("< operator need two number");
		}
		case FormulaOperator.OperatorType.UT:
		{
			IFormulaOperand formulaOperand44 = rCalOpe.Pop();
			IFormulaOperand formulaOperand45 = rCalOpe.Pop();
			if (formulaOperand44.TryGet<LFloat>(out var rResult29, rSelf, rTarget, rFormula) && formulaOperand45.TryGet<LFloat>(out var rResult30, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand46 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand46.Set(rResult30 != rResult29);
				rCalOpe.Push(formulaOperand46);
				formulaOperand44.TryFree();
				formulaOperand45.TryFree();
				break;
			}
			throw new Exception("!= operator need two number");
		}
		case FormulaOperator.OperatorType.ET:
		{
			IFormulaOperand formulaOperand32 = rCalOpe.Pop();
			IFormulaOperand formulaOperand33 = rCalOpe.Pop();
			if (formulaOperand32.TryGet<LFloat>(out var rResult21, rSelf, rTarget, rFormula) && formulaOperand33.TryGet<LFloat>(out var rResult22, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand34 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand34.Set(rResult22 == rResult21);
				rCalOpe.Push(formulaOperand34);
				formulaOperand32.TryFree();
				formulaOperand33.TryFree();
				break;
			}
			throw new Exception("== operator need two number");
		}
		case FormulaOperator.OperatorType.NOT:
		{
			IFormulaOperand formulaOperand24 = rCalOpe.Pop();
			if (formulaOperand24.TryGet<bool>(out var rResult16, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand25 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand25.Set(!rResult16);
				rCalOpe.Push(formulaOperand25);
				formulaOperand24.TryFree();
				break;
			}
			throw new Exception("! operator need one bool");
		}
		case FormulaOperator.OperatorType.AND:
		{
			IFormulaOperand formulaOperand12 = rCalOpe.Pop();
			IFormulaOperand formulaOperand13 = rCalOpe.Pop();
			if (formulaOperand12.TryGet<bool>(out var rResult8, rSelf, rTarget, rFormula) && formulaOperand13.TryGet<bool>(out var rResult9, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand14 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand14.Set(rResult8 & rResult9);
				rCalOpe.Push(formulaOperand14);
				formulaOperand12.TryFree();
				formulaOperand13.TryFree();
				break;
			}
			throw new Exception("& operator need two bool");
		}
		case FormulaOperator.OperatorType.OR:
		{
			IFormulaOperand formulaOperand = rCalOpe.Pop();
			IFormulaOperand formulaOperand2 = rCalOpe.Pop();
			if (formulaOperand.TryGet<bool>(out var rResult, rSelf, rTarget, rFormula) && formulaOperand2.TryGet<bool>(out var rResult2, rSelf, rTarget, rFormula))
			{
				IFormulaOperand formulaOperand3 = FetchOperand(EFormulaOperandType.Bool);
				formulaOperand3.Set(rResult | rResult2);
				rCalOpe.Push(formulaOperand3);
				formulaOperand.TryFree();
				formulaOperand2.TryFree();
				break;
			}
			throw new Exception("| operator need two bool");
		}
		case FormulaOperator.OperatorType.FUNC:
			GetCustomFunction(op.FuncType).Calculate(rCalOpe, rSelf, rTarget, rFormula);
			break;
		}
	}

	private static bool AddAndDealOperator(Stack<FormulaOperator> operators, FormulaOperator op, ref List<object> rRePolish)
	{
		FormulaOperator.OperatorType type = op.Type;
		if (type != FormulaOperator.OperatorType.LB)
		{
			if (type != FormulaOperator.OperatorType.RB)
			{
				if (type == FormulaOperator.OperatorType.CA)
				{
					while (operators.Count > 0)
					{
						FormulaOperator formulaOperator = operators.Peek();
						if (formulaOperator.Type == FormulaOperator.OperatorType.LB)
						{
							break;
						}
						operators.Pop();
						rRePolish.Add(formulaOperator);
					}
					return true;
				}
				if (operators.Count == 0 || operators.Peek().Type == FormulaOperator.OperatorType.LB)
				{
					operators.Push(op);
					return true;
				}
				if (FormulaOperator.ComparePriority(op.Type, operators.Peek().Type) > 0)
				{
					operators.Push(op);
				}
				else
				{
					while (operators.Count > 0)
					{
						FormulaOperator formulaOperator2 = operators.Peek();
						if (FormulaOperator.ComparePriority(op.Type, formulaOperator2.Type) <= 0 && formulaOperator2.Type != FormulaOperator.OperatorType.LB)
						{
							rRePolish.Add(operators.Pop());
							if (operators.Count == 0)
							{
								operators.Push(op);
								break;
							}
							continue;
						}
						operators.Push(op);
						break;
					}
				}
				return true;
			}
			while (operators.Count > 0)
			{
				FormulaOperator formulaOperator3 = operators.Pop();
				if (formulaOperator3.Type == FormulaOperator.OperatorType.LB)
				{
					break;
				}
				rRePolish.Add(formulaOperator3);
			}
			return true;
		}
		operators.Push(op);
		return true;
	}

	private static int ParseNum(string rChunk, int nStartIndex, out IFormulaOperand rOperand)
	{
		decimal result = 0m;
		int startIndex = nStartIndex - 1;
		int i = nStartIndex;
		int num = 1;
		char rChar;
		for (; TryPeek(rChunk, i, out rChar); i++)
		{
			if (rChar != '.' && !char.IsDigit(rChar))
			{
				break;
			}
			num++;
		}
		if (!decimal.TryParse(rChunk.Substring(startIndex, num), out result))
		{
			rOperand = null;
			return 0;
		}
		rOperand = FetchOperand(EFormulaOperandType.Num, bByFormula: true);
		rOperand.Set(new LFloat(isUseRawVal: true, (long)(result * 10000m)));
		return num;
	}

	private static int ParseIdentifier(string rChunk, int nStartIndex, out object op, out bool bIsOperator, out int nAttrSign)
	{
		int num = 0;
		int num2 = nStartIndex;
		op = null;
		bIsOperator = false;
		nAttrSign = 0;
		char rChar;
		while (TryPeek(rChunk, num2, out rChar))
		{
			if (rChar == '@' || rChar == '#' || rChar == '$' || rChar == '_' || char.IsLetter(rChar))
			{
				num++;
				num2++;
				continue;
			}
			if (!char.IsDigit(rChar) || num <= 0)
			{
				break;
			}
			num++;
			num2++;
		}
		if (num <= 0)
		{
			return num;
		}
		string text = rChunk.Substring(nStartIndex, num);
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		FormulaOperator op2;
		if (text == "true")
		{
			IFormulaOperand formulaOperand = FetchOperand(EFormulaOperandType.Bool, bByFormula: true);
			formulaOperand.Set(value: true);
			op = formulaOperand;
		}
		else if (text == "false")
		{
			IFormulaOperand formulaOperand2 = FetchOperand(EFormulaOperandType.Bool, bByFormula: true);
			formulaOperand2.Set(value: false);
			op = formulaOperand2;
		}
		else if (text.get_Chars(0) == '@' || text.get_Chars(0) == '#')
		{
			IFormulaOperand formulaOperand3 = FetchOperand(EFormulaOperandType.Attr, bByFormula: true);
			if (text.get_Chars(0) == '@')
			{
				nAttrSign = 1;
			}
			else
			{
				nAttrSign = 2;
			}
			text = text.Substring(1);
			formulaOperand3.SetParam<LFloat>(text);
			op = formulaOperand3;
		}
		else if (text.get_Chars(0) == '$')
		{
			text = text.Substring(1);
			switch (text)
			{
			case "DA":
			case "DR":
			case "ADA":
			case "ADR":
			{
				IFormulaOperand formulaOperand4 = FetchOperand(EFormulaOperandType.DynamicKey, bByFormula: true);
				formulaOperand4.Set(text);
				op = formulaOperand4;
				break;
			}
			default:
			{
				if (int.TryParse(text, out var result) && result >= 0)
				{
					FormulaOperandDynamic formulaOperandDynamic = FetchOperand(EFormulaOperandType.DynamicIndex, bByFormula: true) as FormulaOperandDynamic;
					formulaOperandDynamic.Set(result);
					op = formulaOperandDynamic;
				}
				break;
			}
			}
		}
		else if (TryParseFunc(text, out op2))
		{
			bIsOperator = true;
			op = op2;
		}
		else
		{
			IFormulaOperand formulaOperand5 = FetchOperand(EFormulaOperandType.String, bByFormula: true);
			formulaOperand5.Set(text);
			op = formulaOperand5;
		}
		return num;
	}

	private static bool TryPeek(string rChunk, int nIndex, out char rChar)
	{
		if (nIndex >= rChunk.Length)
		{
			rChar = ' ';
			return false;
		}
		rChar = rChunk.get_Chars(nIndex);
		return true;
	}

	private static bool TestPeek(string rChunk, ref int nIndex, char rTargetChar)
	{
		if (nIndex < rChunk.Length && rChunk.get_Chars(nIndex) == rTargetChar)
		{
			nIndex++;
			return true;
		}
		return false;
	}

	static FormulaHelper()
	{
		m_OperandPool = new Dictionary<EFormulaOperandType, Stack<IFormulaOperand>>();
		m_Operators = new Stack<FormulaOperator>();
		InitializeFunction();
	}

	public static void Set<T>(this IFormulaOperand rSelf, T value)
	{
		if (rSelf != null)
		{
			(rSelf as TFormulaOperand<T>).SetValue(value);
		}
	}

	public static void SetParam<T>(this IFormulaOperand rSelf, object rParam1 = null, object rParam2 = null, object rParam3 = null)
	{
		if (rSelf != null)
		{
			(rSelf as TFormulaOperand<T>).SetParam(rParam1, rParam2, rParam3);
		}
	}

	public static bool TryGet<T>(this IFormulaOperand rOpd, out T rResult, IFormulaObject rSelf, IFormulaObject rTarget, Formula rFormula)
	{
		if (rOpd is TFormulaOperand<T> tFormulaOperand)
		{
			rResult = tFormulaOperand.GetValue(rSelf, rTarget);
			return true;
		}
		if (rFormula == null)
		{
			rResult = default;
			return false;
		}
		if (!(rOpd is FormulaOperandDynamic formulaOperandDynamic))
		{
			if (rOpd is FormulaOperandDynamicKey formulaOperandDynamicKey)
			{
				string value = formulaOperandDynamicKey.GetValue(rSelf, rTarget);
				return rFormula.TryGetDynamicValue<T>(value, out rResult, rSelf, rTarget);
			}
			rResult = default;
			return false;
		}
		int value2 = formulaOperandDynamic.GetValue(rSelf, rTarget);
		return rFormula.TryGetDynamic<T>(value2, out rResult, rSelf, rTarget);
	}

	public static IFormulaOperand FetchOperand(EFormulaOperandType rType, bool bByFormula = false)
	{
		IFormulaOperand formulaOperand = default;
		if (m_OperandPool.TryGetValue(rType, out var value) && value.TryPop(ref formulaOperand))
		{
			formulaOperand.parseByFormula = bByFormula;
			return formulaOperand;
		}
		formulaOperand = rType switch
		{
			EFormulaOperandType.Bool => (IFormulaOperand)new FormulaOperandBool(), 
			EFormulaOperandType.Num => new FormulaOperandNum(), 
			EFormulaOperandType.Attr => new FormulaOperandAttr(), 
			EFormulaOperandType.DynamicIndex => new FormulaOperandDynamic(), 
			EFormulaOperandType.String => new FormulaOperandStr(), 
			EFormulaOperandType.DynamicKey => new FormulaOperandDynamicKey(), 
			_ => throw new ArgumentException("使用了未定义的计算参数"), 
		};
		formulaOperand.parseByFormula = bByFormula;
		return formulaOperand;
	}

	public static void TryFree(this IFormulaOperand rSelf, bool bForce = false)
	{
		if (!rSelf.parseByFormula | bForce)
		{
			EFormulaOperandType opType = rSelf.opType;
			if (!m_OperandPool.TryGetValue(opType, out var value))
			{
				m_OperandPool.set_Item(opType, new Stack<IFormulaOperand>());
				value = m_OperandPool.get_Item(opType);
			}
			rSelf.Reset();
			value.Push(rSelf);
		}
	}

	public static void ClearPool()
	{
		m_OperandPool.Clear();
		m_Operators.Clear();
	}

	public static FormulaOperator FetchOperator(FormulaOperator.OperatorType rType)
	{
		FormulaOperator formulaOperator = default;
		if (!m_Operators.TryPop(ref formulaOperator))
		{
			formulaOperator = new FormulaOperator();
		}
		return formulaOperator.Initialize(rType);
	}

	public static FormulaOperator FetchOperator(FormulaOperator.OperatorType rType, int nFuncType)
	{
		FormulaOperator formulaOperator = default;
		if (!m_Operators.TryPop(ref formulaOperator))
		{
			formulaOperator = new FormulaOperator();
		}
		return formulaOperator.Initialize(rType, nFuncType);
	}

	public static void Free(this FormulaOperator self)
	{
		self.Reset();
		m_Operators.Push(self);
	}

	public static bool TryParseFunc(string rIdentStr, out FormulaOperator op)
	{
		if (Enum.TryParse<EFormulaFunctionType>(rIdentStr, ignoreCase: true, out var result))
		{
			op = FetchOperator(FormulaOperator.OperatorType.FUNC, (int)result);
			return true;
		}
		op = null;
		return functionParser?.TryParseFunc(rIdentStr, out op) ?? false;
	}

	public static FormulaFunction GetCustomFunction(EFormulaFunctionType rType)
	{
		if (rType < EFormulaFunctionType.MAXCOUNT)
		{
			return _FunctionCache[(int)rType];
		}
		throw new ArgumentException("未获取到对应类型的FormulaFunc");
	}

	private static FormulaFunction GetCustomFunction(int nIndex)
	{
		if (nIndex < _FunctionCache.Length)
		{
			return _FunctionCache[nIndex];
		}
		throw new ArgumentException("未获取到对应类型的FormulaFunc");
	}

	private static void InitializeFunction(int nCount = 0)
	{
		if (nCount == 0)
		{
			nCount = 34;
		}
		_FunctionCache = new FormulaFunction[nCount];
		_FunctionCache[1] = new FormulaFunction_Min();
		_FunctionCache[2] = new FormulaFunction_Max();
		_FunctionCache[3] = new FormulaFunction_Clamp();
		_FunctionCache[4] = new FormulaFunction_Abs();
		_FunctionCache[5] = new FormulaFunction_Sqrt();
		_FunctionCache[6] = new FormulaFunction_Floor();
		_FunctionCache[7] = new FormulaFunction_Ceil();
		_FunctionCache[8] = new FormulaFunction_Round();
		_FunctionCache[9] = new FormulaFunction_If();
		_FunctionCache[10] = new FormulaFunction_FNum();
		_FunctionCache[11] = new FormulaFunction_FBool();
		_FunctionCache[12] = new FormulaFunction_Switch5();
		_FunctionCache[13] = new FormulaFunction_BattleRand();
		_FunctionCache[14] = new FormulaFunction_BuffStack();
		_FunctionCache[15] = new FormulaFunction_CustomInt();
		_FunctionCache[16] = new FormulaFunction_Skill();
		_FunctionCache[17] = new FormulaFunction_Team();
		_FunctionCache[18] = new FormulaFunction_MaxAttribute();
		_FunctionCache[19] = new FormulaFunction_CustomProperty();
		_FunctionCache[20] = new FormulaFunction_Backstab();
		_FunctionCache[21] = new FormulaFunction_Distance();
		_FunctionCache[22] = new FormulaFunction_Combo();
		_FunctionCache[23] = new FormulaFunction_Shield();
		_FunctionCache[24] = new FormulaFunction_GetSkill();
		_FunctionCache[25] = new FormulaFunction_IsLastHitTarget();
		_FunctionCache[26] = new FormulaFunction_BuffTagStack();
		_FunctionCache[27] = new FormulaFunction_ReplaceUnitByCid();
		_FunctionCache[28] = new FormulaFunction_WeaknessPoint();
		_FunctionCache[29] = new FormulaFunction_AvgAttribute();
		_FunctionCache[30] = new FormulaFunction_SkillVar();
		_FunctionCache[31] = new FormulaFunction_IsExtraTurn();
		_FunctionCache[32] = new FormulaFunction_BuffGroupStack();
		_FunctionCache[33] = new FormulaFunction_BattleRound();
	}

	private static void PrintCurPosParseError(int nFormulaID, int nIndex, string rChunk, object rMessage = null)
	{
		LogGame.LogError($"Parse Battle Formual({nFormulaID.ToString()}) error,col:{nIndex.ToString()}, value:{rChunk}, {rMessage?.ToString()}");
	}
}

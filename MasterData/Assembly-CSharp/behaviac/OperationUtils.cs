using System;

namespace behaviac;

public static class OperationUtils
{
	public static EOperatorType _0024rc(string _1)
	{
		return _1 switch
		{
			"Invalid" => EOperatorType.E_INVALID, 
			"Assign" => EOperatorType.E_ASSIGN, 
			"Assignment" => EOperatorType.E_ASSIGN, 
			"Add" => EOperatorType.E_ADD, 
			"Sub" => EOperatorType.E_SUB, 
			"Mul" => EOperatorType.E_MUL, 
			"Div" => EOperatorType.E_DIV, 
			"Equal" => EOperatorType.E_EQUAL, 
			"NotEqual" => EOperatorType.E_NOTEQUAL, 
			"Greater" => EOperatorType.E_GREATER, 
			"GreaterEqual" => EOperatorType.E_GREATEREQUAL, 
			"Less" => EOperatorType.E_LESS, 
			"LessEqual" => EOperatorType.E_LESSEQUAL, 
			_ => EOperatorType.E_INVALID, 
		};
	}

	public static bool _0024Rc<T>(T _1, T _1, EOperatorType _1)
	{
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsValueType)
		{
			bool flag = _1 == null;
			bool flag2 = _1 == null;
			if (flag & flag2)
			{
				switch (_1)
				{
				case EOperatorType.E_EQUAL:
					return true;
				case EOperatorType.E_NOTEQUAL:
					return false;
				}
			}
			else if (flag | flag2)
			{
				switch (_1)
				{
				case EOperatorType.E_EQUAL:
					return false;
				case EOperatorType.E_NOTEQUAL:
					return true;
				}
			}
		}
		if (ComparerRegister._0024Hc<T>() != null)
		{
			switch (_1)
			{
			case EOperatorType.E_EQUAL:
				return Operator<T>._0024oc(_1, _1);
			case EOperatorType.E_NOTEQUAL:
				return Operator<T>._0024Oc(_1, _1);
			case EOperatorType.E_GREATER:
				return Operator<T>._0024pc(_1, _1);
			case EOperatorType.E_GREATEREQUAL:
				return Operator<T>._0024Pc(_1, _1);
			case EOperatorType.E_LESS:
				return Operator<T>._0024qc(_1, _1);
			case EOperatorType.E_LESSEQUAL:
				return Operator<T>._0024Qc(_1, _1);
			}
		}
		if (!typeFromHandle.IsValueType && (object)_1 == (object)_1)
		{
			return true;
		}
		if (Utils._0024NC(typeFromHandle))
		{
			bool flag3 = Operator<T>._0024nc(_1, _1);
			switch (_1)
			{
			case EOperatorType.E_EQUAL:
				return flag3;
			case EOperatorType.E_NOTEQUAL:
				return !flag3;
			}
		}
		else if (Utils._0024MC(typeFromHandle))
		{
			bool flag4 = Operator<T>._0024Nc(_1, _1);
			switch (_1)
			{
			case EOperatorType.E_EQUAL:
				return flag4;
			case EOperatorType.E_NOTEQUAL:
				return !flag4;
			}
		}
		else if (Utils._0024mC(typeFromHandle))
		{
			switch (_1)
			{
			case EOperatorType.E_EQUAL:
				return Operator<T>._0024oc(_1, _1);
			case EOperatorType.E_NOTEQUAL:
				return Operator<T>._0024Oc(_1, _1);
			}
		}
		return false;
	}

	public static T _0024sc<T>(T _1, T _1, EOperatorType _1)
	{
		Type typeFromHandle = typeof(T);
		if (!Utils._0024oC(typeFromHandle) && !Utils._0024nC(typeFromHandle) && !Utils._0024NC(typeFromHandle) && !Utils._0024MC(typeFromHandle) && !Utils._0024LC(typeFromHandle) && !Utils._0024mC(typeFromHandle) && !(typeFromHandle == typeof(char)))
		{
			switch (_1)
			{
			case EOperatorType.E_ADD:
				return Operator<T>._0024Kc(_1, _1);
			case EOperatorType.E_SUB:
				return Operator<T>._0024lc(_1, _1);
			case EOperatorType.E_MUL:
				return Operator<T>._0024Lc(_1, _1);
			case EOperatorType.E_DIV:
				return Operator<T>._0024mc(_1, _1);
			}
		}
		return _1;
	}
}

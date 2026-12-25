using System;

namespace behaviac;

public static class OperationUtils
{
	public static EOperatorType _0024rc(string p1)
	{
		return p1 switch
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

	public static bool _0024Rc<T>(T p1, T p2, EOperatorType p3)
	{
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsValueType)
		{
			bool flag = p1 == null;
			bool flag2 = p2 == null;
			if (flag & flag2)
			{
				switch (p3)
				{
				case EOperatorType.E_EQUAL:
					return true;
				case EOperatorType.E_NOTEQUAL:
					return false;
				}
			}
			else if (flag | flag2)
			{
				switch (p3)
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
			switch (p3)
			{
			case EOperatorType.E_EQUAL:
				return Operator<T>._0024oc(p1, p2);
			case EOperatorType.E_NOTEQUAL:
				return Operator<T>._0024Oc(p1, p2);
			case EOperatorType.E_GREATER:
				return Operator<T>._0024pc(p1, p2);
			case EOperatorType.E_GREATEREQUAL:
				return Operator<T>._0024Pc(p1, p2);
			case EOperatorType.E_LESS:
				return Operator<T>._0024qc(p1, p2);
			case EOperatorType.E_LESSEQUAL:
				return Operator<T>._0024Qc(p1, p2);
			}
		}
		if (!typeFromHandle.IsValueType && (object)p1 == (object)p2)
		{
			return true;
		}
		if (Utils._0024NC(typeFromHandle))
		{
			bool flag3 = Operator<T>._0024nc(p1, p2);
			switch (p3)
			{
			case EOperatorType.E_EQUAL:
				return flag3;
			case EOperatorType.E_NOTEQUAL:
				return !flag3;
			}
		}
		else if (Utils._0024MC(typeFromHandle))
		{
			bool flag4 = Operator<T>._0024Nc(p1, p2);
			switch (p3)
			{
			case EOperatorType.E_EQUAL:
				return flag4;
			case EOperatorType.E_NOTEQUAL:
				return !flag4;
			}
		}
		else if (Utils._0024mC(typeFromHandle))
		{
			switch (p3)
			{
			case EOperatorType.E_EQUAL:
				return Operator<T>._0024oc(p1, p2);
			case EOperatorType.E_NOTEQUAL:
				return Operator<T>._0024Oc(p1, p2);
			}
		}
		return false;
	}

	public static T _0024sc<T>(T p1, T p2, EOperatorType p3)
	{
		Type typeFromHandle = typeof(T);
		if (!Utils._0024oC(typeFromHandle) && !Utils._0024nC(typeFromHandle) && !Utils._0024NC(typeFromHandle) && !Utils._0024MC(typeFromHandle) && !Utils._0024LC(typeFromHandle) && !Utils._0024mC(typeFromHandle) && !(typeFromHandle == typeof(char)))
		{
			switch (p3)
			{
			case EOperatorType.E_ADD:
				return Operator<T>._0024Kc(p1, p2);
			case EOperatorType.E_SUB:
				return Operator<T>._0024lc(p1, p2);
			case EOperatorType.E_MUL:
				return Operator<T>._0024Lc(p1, p2);
			case EOperatorType.E_DIV:
				return Operator<T>._0024mc(p1, p2);
			}
		}
		return p1;
	}
}

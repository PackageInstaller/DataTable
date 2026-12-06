using System;

namespace behaviac;

public static class OperationUtils
{
	public static EOperatorType ParseOperatorType(string operatorType)
	{
		return operatorType switch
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

	public static bool Compare<T>(T left, T right, EOperatorType comparisonType)
	{
		bool flag = left == null;
		bool flag2 = right == null;
		if (flag & flag2)
		{
			switch (comparisonType)
			{
			case EOperatorType.E_EQUAL:
				return true;
			case EOperatorType.E_NOTEQUAL:
				return false;
			}
		}
		else if (flag | flag2)
		{
			switch (comparisonType)
			{
			case EOperatorType.E_EQUAL:
				return false;
			case EOperatorType.E_NOTEQUAL:
				return true;
			}
		}
		if (ComparerRegister.Get<T>() != null)
		{
			switch (comparisonType)
			{
			case EOperatorType.E_EQUAL:
				return Operator<T>.Equal(left, right);
			case EOperatorType.E_NOTEQUAL:
				return Operator<T>.NotEqual(left, right);
			case EOperatorType.E_GREATER:
				return Operator<T>.GreaterThan(left, right);
			case EOperatorType.E_GREATEREQUAL:
				return Operator<T>.GreaterThanOrEqual(left, right);
			case EOperatorType.E_LESS:
				return Operator<T>.LessThan(left, right);
			case EOperatorType.E_LESSEQUAL:
				return Operator<T>.LessThanOrEqual(left, right);
			}
		}
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsValueType)
		{
			object obj = left;
			object obj2 = right;
			if (obj == obj2)
			{
				return true;
			}
		}
		if (Utils.IsCustomStructType(typeFromHandle))
		{
			bool flag3 = Operator<T>.ClassEqual(left, right);
			switch (comparisonType)
			{
			case EOperatorType.E_EQUAL:
				return flag3;
			case EOperatorType.E_NOTEQUAL:
				return !flag3;
			}
		}
		else if (Utils.IsArrayType(typeFromHandle))
		{
			bool flag4 = Operator<T>.ListEqual(left, right);
			switch (comparisonType)
			{
			case EOperatorType.E_EQUAL:
				return flag4;
			case EOperatorType.E_NOTEQUAL:
				return !flag4;
			}
		}
		else if (Utils.IsEnumType(typeFromHandle))
		{
			switch (comparisonType)
			{
			case EOperatorType.E_EQUAL:
				return Operator<T>.Equal(left, right);
			case EOperatorType.E_NOTEQUAL:
				return Operator<T>.NotEqual(left, right);
			}
		}
		return false;
	}

	public static T Compute<T>(T left, T right, EOperatorType computeType)
	{
		Type typeFromHandle = typeof(T);
		if (!Utils.IsAgentType(typeFromHandle) && !Utils.IsCustomClassType(typeFromHandle) && !Utils.IsCustomStructType(typeFromHandle) && !Utils.IsArrayType(typeFromHandle) && !Utils.IsStringType(typeFromHandle) && !Utils.IsEnumType(typeFromHandle) && !(typeFromHandle == typeof(char)))
		{
			switch (computeType)
			{
			case EOperatorType.E_ADD:
				return Operator<T>.Add(left, right);
			case EOperatorType.E_SUB:
				return Operator<T>.Subtract(left, right);
			case EOperatorType.E_MUL:
				return Operator<T>.Multiply(left, right);
			case EOperatorType.E_DIV:
				return Operator<T>.Divide(left, right);
			}
		}
		return left;
	}
}

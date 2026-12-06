using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace behaviac;

public interface ICompareValue
{
	bool ItemEqual(IList ll, IList rl, int index);

	bool MemberEqual<U>(U lo, U ro, FieldInfo field);
}
public class ICompareValue<T> : ICompareValue
{
	public bool ItemEqual(IList ll, IList rl, int index)
	{
		List<T> list = (List<T>)ll;
		List<T> list2 = (List<T>)rl;
		T left = list.get_Item(index);
		T right = list2.get_Item(index);
		return OperationUtils.Compare(left, right, EOperatorType.E_EQUAL);
	}

	public bool MemberEqual<U>(U lo, U ro, FieldInfo field)
	{
		T left = (T)field.GetValue(lo);
		T right = (T)field.GetValue(ro);
		return OperationUtils.Compare(left, right, EOperatorType.E_EQUAL);
	}

	public virtual bool Equal(T lhs, T rhs)
	{
		return false;
	}

	public virtual bool NotEqual(T lhs, T rhs)
	{
		return false;
	}

	public virtual bool Greater(T lhs, T rhs)
	{
		return false;
	}

	public virtual bool GreaterEqual(T lhs, T rhs)
	{
		return false;
	}

	public virtual bool Less(T lhs, T rhs)
	{
		return false;
	}

	public virtual bool LessEqual(T lhs, T rhs)
	{
		return false;
	}
}

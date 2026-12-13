using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace behaviac;

public interface ICompareValue
{
	bool _0024guc(IList _1, IList _1, int _1);

	bool _0024Guc<U>(U _1, U _1, FieldInfo _1);
}
public class ICompareValue<T> : ICompareValue
{
	public bool _0024guc(IList _1, IList _1, int _1)
	{
		List<T> list = (List<T>)_1;
		List<T> list2 = (List<T>)_1;
		T val = list.get_Item(_1);
		T val2 = list2.get_Item(_1);
		return OperationUtils._0024Rc(val, val2, EOperatorType.E_EQUAL);
	}

	public bool _0024Guc<U>(U _1, U _1, FieldInfo _1)
	{
		T val = (T)_1.GetValue(_1);
		T val2 = (T)_1.GetValue(_1);
		return OperationUtils._0024Rc(val, val2, EOperatorType.E_EQUAL);
	}

	public virtual bool _0024HTc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024iTc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024ITc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024jTc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024JTc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024kTc(T _1, T _1)
	{
		return false;
	}
}

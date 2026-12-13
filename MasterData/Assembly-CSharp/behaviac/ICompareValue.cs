using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace behaviac;

public interface ICompareValue
{
	bool _0024cYc(IList _1, IList _1, int _1);

	bool _0024CYc<U>(U _1, U _1, FieldInfo _1);
}
public class ICompareValue<T> : ICompareValue
{
	public bool _0024cYc(IList _1, IList _1, int _1)
	{
		List<T> list = (List<T>)_1;
		List<T> list2 = (List<T>)_1;
		T val = list.get_Item(_1);
		T val2 = list2.get_Item(_1);
		return OperationUtils._0024Rc(val, val2, EOperatorType.E_EQUAL);
	}

	public bool _0024CYc<U>(U _1, U _1, FieldInfo _1)
	{
		T val = (T)_1.GetValue(_1);
		T val2 = (T)_1.GetValue(_1);
		return OperationUtils._0024Rc(val, val2, EOperatorType.E_EQUAL);
	}

	public virtual bool _0024Dyc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024eyc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024Eyc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024fyc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024Fyc(T _1, T _1)
	{
		return false;
	}

	public virtual bool _0024gyc(T _1, T _1)
	{
		return false;
	}
}

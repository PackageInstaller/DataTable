using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace behaviac;

public interface ICompareValue
{
	bool _0024xzc(IList p1, IList p2, int p3);

	bool _0024Xzc<U>(U p1, U p2, FieldInfo p3);
}
public class ICompareValue<T> : ICompareValue
{
	public bool _0024xzc(IList p1, IList p2, int p3)
	{
		List<T> list = (List<T>)p1;
		List<T> list2 = (List<T>)p2;
		T p4 = list.get_Item(p3);
		T p5 = list2.get_Item(p3);
		return OperationUtils._0024Rc(p4, p5, EOperatorType.E_EQUAL);
	}

	public bool _0024Xzc<U>(U p1, U p2, FieldInfo p3)
	{
		T p4 = (T)p3.GetValue(p1);
		T p5 = (T)p3.GetValue(p2);
		return OperationUtils._0024Rc(p4, p5, EOperatorType.E_EQUAL);
	}

	public virtual bool _0024YYc(T p1, T p2)
	{
		return false;
	}

	public virtual bool _0024zYc(T p1, T p2)
	{
		return false;
	}

	public virtual bool _0024ZYc(T p1, T p2)
	{
		return false;
	}

	public virtual bool _0024azc(T p1, T p2)
	{
		return false;
	}

	public virtual bool _0024Azc(T p1, T p2)
	{
		return false;
	}

	public virtual bool _0024bzc(T p1, T p2)
	{
		return false;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;

namespace behaviac;

public class CInstanceMember<T> : IInstanceMember
{
	protected string _instance = "Self";

	protected IInstanceMember _indexMember;

	public CInstanceMember()
	{
		_indexMember = null;
	}

	public CInstanceMember(string p1, IInstanceMember p2)
	{
		_instance = p1;
		_indexMember = p2;
	}

	public CInstanceMember(CInstanceMember<T> p1)
	{
		_instance = p1._instance;
		_indexMember = p1._indexMember;
	}

	public int _0024Hzc(Agent p1)
	{
		return ((IList)_0024Izc(p1))?.Count ?? 0;
	}

	public void _0024izc(Agent p1, IInstanceMember p2, int p3)
	{
		T p4 = ((List<T>)(IList)p2._0024Izc(p1)).get_Item(p3);
		_0024jzc(p1, p4);
	}

	public virtual T _0024Ozc(Agent p1)
	{
		return default;
	}

	public object _0024Izc(Agent p1)
	{
		return _0024Ozc(p1);
	}

	public virtual void _0024jzc(Agent p1, T p2)
	{
	}

	public void _0024jzc(Agent p1, object p2)
	{
		_0024jzc(p1, (T)p2);
	}

	public void _0024kzc(Agent p1, IInstanceMember p2)
	{
		if (typeof(T).IsValueType)
		{
			T p3 = (T)Convert.ChangeType(p2._0024Izc(p1), typeof(T));
			_0024jzc(p1, p3);
		}
		else
		{
			object p4 = p2._0024Izc(p1);
			_0024jzc(p1, p4);
		}
	}

	public void _0024Jzc(Agent p1, IInstanceMember p2)
	{
		_0024BB(p1, (CInstanceMember<T>)p2);
	}

	public void _0024BB(Agent p1, CInstanceMember<T> p2)
	{
		_0024jzc(p1, p2._0024Ozc(p1));
	}

	public bool _0024Kzc(Agent p1, IInstanceMember p2, EOperatorType p3)
	{
		T p4 = _0024Ozc(p1);
		T p5 = ((CInstanceMember<T>)p2)._0024Ozc(p1);
		return OperationUtils._0024Rc(p4, p5, p3);
	}

	public void _0024lzc(Agent p1, IInstanceMember p2, IInstanceMember p3, EOperatorType p4)
	{
		T p5 = ((CInstanceMember<T>)p2)._0024Ozc(p1);
		T p6 = ((CInstanceMember<T>)p3)._0024Ozc(p1);
		_0024jzc(p1, OperationUtils._0024sc(p5, p6, p4));
	}

	public virtual void _0024Dzc(Agent p1)
	{
	}
}

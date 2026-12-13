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

	public CInstanceMember(string _1, IInstanceMember _1)
	{
		_instance = _1;
		_indexMember = _1;
	}

	public CInstanceMember(CInstanceMember<T> _1)
	{
		_instance = _1._instance;
		_indexMember = _1._indexMember;
	}

	public int _0024QTc(Agent _1)
	{
		return ((IList)_0024RTc(_1))?.Count ?? 0;
	}

	public void _0024rTc(Agent _1, IInstanceMember _1, int _1)
	{
		T val = ((List<T>)(IList)_1._0024RTc(_1)).get_Item(_1);
		_0024sTc(_1, val);
	}

	public virtual T _0024XTc(Agent _1)
	{
		return default;
	}

	public object _0024RTc(Agent _1)
	{
		return _0024XTc(_1);
	}

	public virtual void _0024sTc(Agent _1, T _1)
	{
	}

	public void _0024sTc(Agent _1, object _1)
	{
		_0024sTc(_1, (T)_1);
	}

	public void _0024tTc(Agent _1, IInstanceMember _1)
	{
		if (typeof(T).IsValueType)
		{
			T val = (T)Convert.ChangeType(_1._0024RTc(_1), typeof(T));
			_0024sTc(_1, val);
		}
		else
		{
			object obj = _1._0024RTc(_1);
			_0024sTc(_1, obj);
		}
	}

	public void _0024STc(Agent _1, IInstanceMember _1)
	{
		_0024BB(_1, (CInstanceMember<T>)_1);
	}

	public void _0024BB(Agent _1, CInstanceMember<T> _1)
	{
		_0024sTc(_1, _1._0024XTc(_1));
	}

	public bool _0024TTc(Agent _1, IInstanceMember _1, EOperatorType _1)
	{
		T val = _0024XTc(_1);
		T val2 = ((CInstanceMember<T>)_1)._0024XTc(_1);
		return OperationUtils._0024Rc(val, val2, _1);
	}

	public void _0024uTc(Agent _1, IInstanceMember _1, IInstanceMember _1, EOperatorType _1)
	{
		T val = ((CInstanceMember<T>)_1)._0024XTc(_1);
		T val2 = ((CInstanceMember<T>)_1)._0024XTc(_1);
		_0024sTc(_1, OperationUtils._0024sc(val, val2, _1));
	}

	public virtual void _0024MTc(Agent _1)
	{
	}
}

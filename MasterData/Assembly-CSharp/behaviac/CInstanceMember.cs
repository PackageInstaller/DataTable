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

	public int _0024Myc(Agent _1)
	{
		return ((IList)_0024Nyc(_1))?.Count ?? 0;
	}

	public void _0024nyc(Agent _1, IInstanceMember _1, int _1)
	{
		T val = ((List<T>)(IList)_1._0024Nyc(_1)).get_Item(_1);
		_0024oyc(_1, val);
	}

	public virtual T _0024Tyc(Agent _1)
	{
		return default;
	}

	public object _0024Nyc(Agent _1)
	{
		return _0024Tyc(_1);
	}

	public virtual void _0024oyc(Agent _1, T _1)
	{
	}

	public void _0024oyc(Agent _1, object _1)
	{
		_0024oyc(_1, (T)_1);
	}

	public void _0024pyc(Agent _1, IInstanceMember _1)
	{
		if (typeof(T).IsValueType)
		{
			T val = (T)Convert.ChangeType(_1._0024Nyc(_1), typeof(T));
			_0024oyc(_1, val);
		}
		else
		{
			object obj = _1._0024Nyc(_1);
			_0024oyc(_1, obj);
		}
	}

	public void _0024Oyc(Agent _1, IInstanceMember _1)
	{
		_0024BB(_1, (CInstanceMember<T>)_1);
	}

	public void _0024BB(Agent _1, CInstanceMember<T> _1)
	{
		_0024oyc(_1, _1._0024Tyc(_1));
	}

	public bool _0024Pyc(Agent _1, IInstanceMember _1, EOperatorType _1)
	{
		T val = _0024Tyc(_1);
		T val2 = ((CInstanceMember<T>)_1)._0024Tyc(_1);
		return OperationUtils._0024Rc(val, val2, _1);
	}

	public void _0024qyc(Agent _1, IInstanceMember _1, IInstanceMember _1, EOperatorType _1)
	{
		T val = ((CInstanceMember<T>)_1)._0024Tyc(_1);
		T val2 = ((CInstanceMember<T>)_1)._0024Tyc(_1);
		_0024oyc(_1, OperationUtils._0024sc(val, val2, _1));
	}

	public virtual void _0024Iyc(Agent _1)
	{
	}
}

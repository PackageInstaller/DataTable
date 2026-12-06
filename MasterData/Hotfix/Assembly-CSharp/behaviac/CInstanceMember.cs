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

	public CInstanceMember(string instance, IInstanceMember indexMember)
	{
		_instance = instance;
		_indexMember = indexMember;
	}

	public CInstanceMember(CInstanceMember<T> rhs)
	{
		_instance = rhs._instance;
		_indexMember = rhs._indexMember;
	}

	public int GetCount(Agent self)
	{
		return ((IList)GetValueObject(self))?.Count ?? 0;
	}

	public void SetValue(Agent self, IInstanceMember right, int index)
	{
		T value = ((List<T>)(IList)right.GetValueObject(self)).get_Item(index);
		SetValue(self, value);
	}

	public virtual T GetValue(Agent self)
	{
		return default;
	}

	public object GetValueObject(Agent self)
	{
		return GetValue(self);
	}

	public virtual void SetValue(Agent self, T value)
	{
	}

	public void SetValue(Agent self, object value)
	{
		SetValue(self, (T)value);
	}

	public void SetValueAs(Agent self, IInstanceMember right)
	{
		if (typeof(T).IsValueType)
		{
			T value = (T)Convert.ChangeType(right.GetValueObject(self), typeof(T));
			SetValue(self, value);
		}
		else
		{
			object valueObject = right.GetValueObject(self);
			SetValue(self, valueObject);
		}
	}

	public void SetValue(Agent self, IInstanceMember right)
	{
		SetValue(self, (CInstanceMember<T>)right);
	}

	public void SetValue(Agent self, CInstanceMember<T> right)
	{
		SetValue(self, right.GetValue(self));
	}

	public bool Compare(Agent self, IInstanceMember right, EOperatorType comparisonType)
	{
		T value = GetValue(self);
		T value2 = ((CInstanceMember<T>)right).GetValue(self);
		return OperationUtils.Compare(value, value2, comparisonType);
	}

	public void Compute(Agent self, IInstanceMember right1, IInstanceMember right2, EOperatorType computeType)
	{
		T value = ((CInstanceMember<T>)right1).GetValue(self);
		T value2 = ((CInstanceMember<T>)right2).GetValue(self);
		SetValue(self, OperationUtils.Compute(value, value2, computeType));
	}

	public virtual void Run(Agent self)
	{
	}
}

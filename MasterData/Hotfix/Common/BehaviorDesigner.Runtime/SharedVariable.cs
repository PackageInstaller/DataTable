using System;
using System.Collections;
using System.Collections.Generic;
using GF2.Battle.Meta;

namespace BehaviorDesigner.Runtime;

public abstract class SharedVariable
{
	[SerializedField]
	private bool mIsShared;

	[SerializedField]
	private bool mIsGlobal;

	[SerializedField]
	private bool mIsDynamic;

	[SerializedField]
	private string mName;

	[SerializedField]
	private string mToolTip;

	[SerializedField]
	private bool mNetworkSync;

	[SerializedField]
	private bool mDisableResetValue;

	public bool IsShared
	{
		get
		{
			return mIsShared;
		}
		set
		{
			mIsShared = value;
		}
	}

	public bool IsGlobal
	{
		get
		{
			return mIsGlobal;
		}
		set
		{
			mIsGlobal = value;
		}
	}

	public bool IsDynamic
	{
		get
		{
			return mIsDynamic;
		}
		set
		{
			mIsDynamic = value;
		}
	}

	public string Name
	{
		get
		{
			return mName;
		}
		set
		{
			mName = value;
		}
	}

	public string Tooltip
	{
		get
		{
			return mToolTip;
		}
		set
		{
			mToolTip = value;
		}
	}

	public bool DisableResetValue
	{
		get
		{
			return mDisableResetValue;
		}
		set
		{
			mDisableResetValue = value;
		}
	}

	public bool NetworkSync
	{
		get
		{
			return mNetworkSync;
		}
		set
		{
			mNetworkSync = value;
		}
	}

	public bool IsNone
	{
		get
		{
			if (mIsShared)
			{
				return string.IsNullOrEmpty(mName);
			}
			return false;
		}
	}

	public void ValueChanged()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public abstract object GetValueCopy();

	public abstract object GetValue();

	public abstract void SetValue(object value);

	public abstract void SetValueWithDeepCopy(object value);

	protected SharedVariable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
public abstract class SharedVariable<T> : SharedVariable
{
	[SerializedField]
	protected T mValue;

	private static readonly bool DeepCopy = typeof(IList).IsAssignableFrom(typeof(T));

	public T Value
	{
		get
		{
			return mValue;
		}
		set
		{
			mValue = value;
			ValueChanged();
		}
	}

	public override object GetValue()
	{
		return Value;
	}

	public override void SetValue(object value)
	{
		mValue = (T)value;
	}

	public override object GetValueCopy()
	{
		if (mValue == null || !DeepCopy)
		{
			return mValue;
		}
		T val = Activator.CreateInstance<T>();
		if (val is IList list && mValue is IList list2)
		{
			foreach (object item in list2)
			{
				list.Add(item);
			}
		}
		else
		{
			Logger.LogError("SharedVariable.GetValueCopy failed " + GetType().Name);
		}
		return val;
	}

	public override void SetValueWithDeepCopy(object value)
	{
		if (value == null || !DeepCopy)
		{
			mValue = (T)value;
		}
		else if ((object)mValue != value)
		{
			if (mValue == null)
			{
				mValue = Activator.CreateInstance<T>();
			}
			if (!CopyIList(value))
			{
				Logger.LogError("SharedVariable<T>.SetValueWithDeepCopy error occured, unsupported type:" + GetType().Name);
				mValue = (T)value;
			}
		}
	}

	private bool CopyIList(object value)
	{
		IList listVal;
		if ((listVal = mValue as IList) == null)
		{
			return false;
		}
		if (((IList)value).Count == 0)
		{
			listVal.Clear();
		}
		else if (!MatchSpecificType<uint>() && !MatchSpecificType<Unique>() && !MatchSpecificType<long>() && !MatchSpecificType<int>() && !MatchSpecificType<ulong>())
		{
			Logger.LogError("SharedVariable<T>.SetValueWithDeepCopy unsupported list<" + typeof(T).GetGenericArguments()[0].Name + ">");
			listVal.Clear();
			foreach (object item in (IList)value)
			{
				listVal.Add(item);
			}
		}
		return true;
		bool MatchSpecificType<E>() where E : struct
		{
			if (!(listVal is List<E> list))
			{
				return false;
			}
			list.Clear();
			foreach (E item2 in (List<E>)value)
			{
				list.Add(item2);
			}
			return true;
		}
	}

	public override string ToString()
	{
		if (Value != null)
		{
			return Value.ToString();
		}
		return "(null)";
	}

	protected SharedVariable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x24*/;
		}
	}
}

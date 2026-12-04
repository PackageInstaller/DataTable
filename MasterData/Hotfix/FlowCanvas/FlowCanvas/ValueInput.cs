using System;
using ParadoxNotion;

namespace FlowCanvas;

public abstract class ValueInput : Port
{
	public object value => GetObjectValue();

	public bool skipSelfInstanceAssignment { get; set; }

	public bool isRequired { get; set; }

	public abstract object defaultValue { get; set; }

	public abstract object serializedValue { get; set; }

	public abstract bool isDefaultValue { get; }

	public abstract override Type type { get; }

	public ValueInput(FlowNode parent, string name, string ID)
		: base(parent, name, ID)
	{
	}

	public static ValueInput<T> CreateInstance<T>(FlowNode parent, string name, string ID)
	{
		return new ValueInput<T>(parent, name, ID);
	}

	public static ValueInput CreateInstance(Type t, FlowNode parent, string name, string ID)
	{
		return (ValueInput)Activator.CreateInstance(typeof(ValueInput<>).RTMakeGenericType(t), parent, name, ID);
	}

	public ValueInput SetDefaultAndSerializedValue(object v)
	{
		defaultValue = v;
		serializedValue = v;
		return this;
	}

	public abstract void BindTo(ValueOutput target);

	public abstract void UnBind();

	public abstract object GetObjectValue();
}
public class ValueInput<T> : ValueInput
{
	private Action<T> callback;

	private T _value;

	private T _defaultValue;

	public new T value
	{
		get
		{
			T val = _value;
			if (getter != null)
			{
				val = getter();
			}
			if (callback != null)
			{
				callback(val);
			}
			return val;
		}
	}

	public override object defaultValue
	{
		get
		{
			return _defaultValue;
		}
		set
		{
			_defaultValue = (T)value;
		}
	}

	public override object serializedValue
	{
		get
		{
			return _value;
		}
		set
		{
			_value = (T)value;
		}
	}

	public override bool isDefaultValue => ObjectUtils.AnyEquals(serializedValue, defaultValue);

	public override Type type => typeof(T);

	public event ValueHandler<T> getter;

	public ValueInput(FlowNode parent, string name, string ID)
		: base(parent, name, ID)
	{
	}

	public ValueInput<T> SetDefaultAndSerializedValue(T v)
	{
		_defaultValue = v;
		_value = v;
		return this;
	}

	public ValueInput<T> SkipSelfInstanceAssignment(bool skip = true)
	{
		skipSelfInstanceAssignment = skip;
		return this;
	}

	public ValueInput<T> FlagRequired(bool required = true)
	{
		isRequired = required;
		return this;
	}

	public T GetValue()
	{
		return value;
	}

	public override object GetObjectValue()
	{
		return value;
	}

	public override void BindTo(ValueOutput source)
	{
		if (source is ValueOutput<T>)
		{
			getter = (source as ValueOutput<T>).getter;
		}
		else
		{
			getter = TypeConverter.GetConverterFuncFromTo<T>(source.type, typeof(T), source.GetObjectValue);
		}
	}

	public void Append(Action<T> callback)
	{
		this.callback = (Action<T>)Delegate.Combine(this.callback, callback);
	}

	public override void UnBind()
	{
		getter = null;
		callback = null;
	}

	public static explicit operator T(ValueInput<T> port)
	{
		return port.value;
	}
}

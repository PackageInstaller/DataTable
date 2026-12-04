using System;

namespace IQIGame.Onigao.Framework;

public abstract class PreferenceBase<T> where T : IEquatable<T>
{
	private bool inited;

	private T value;

	private T defaultValue { get; }

	public string key { get; private set; }

	public T Value
	{
		get
		{
			if (!inited)
			{
				value = ReadValue(defaultValue);
				inited = true;
			}
			return value;
		}
		set
		{
			T val = value;
			if (!inited)
			{
				SaveValue(value);
				inited = true;
				this.value = val;
			}
			else if (!val.Equals(this.value))
			{
				SaveValue(value);
				this.value = val;
			}
		}
	}

	public PreferenceBase(string key, T defaultValue)
	{
		this.key = key;
		this.defaultValue = defaultValue;
		value = defaultValue;
	}

	protected abstract T ReadValue(T defaultValue);

	protected abstract void SaveValue(T value);

	public override string ToString()
	{
		return value.ToString();
	}
}

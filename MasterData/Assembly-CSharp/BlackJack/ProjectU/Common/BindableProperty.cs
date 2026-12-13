using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BindableProperty<T> where T : IEquatable<T>
{
	public delegate void ValueChangedHandler(T _1, T _1);

	[CompilerGenerated]
	private ValueChangedHandler _0024YVA;

	private T _0024zVA;

	public T Value
	{
		get
		{
			return _0024zVA;
		}
		set
		{
			if (!_0024zVA.Equals(value))
			{
				T val = _0024zVA;
				_0024zVA = value;
				_0024eOb(val, _0024zVA);
			}
		}
	}

	public event ValueChangedHandler OnValueChanged
	{
		[CompilerGenerated]
		add
		{
			ValueChangedHandler valueChangedHandler = _0024YVA;
			ValueChangedHandler valueChangedHandler2;
			do
			{
				valueChangedHandler2 = valueChangedHandler;
				ValueChangedHandler value2 = (ValueChangedHandler)Delegate.Combine(valueChangedHandler2, value);
				valueChangedHandler = Interlocked.CompareExchange(ref _0024YVA, value2, valueChangedHandler2);
			}
			while ((object)valueChangedHandler != valueChangedHandler2);
		}
		[CompilerGenerated]
		remove
		{
			ValueChangedHandler valueChangedHandler = _0024YVA;
			ValueChangedHandler valueChangedHandler2;
			do
			{
				valueChangedHandler2 = valueChangedHandler;
				ValueChangedHandler value2 = (ValueChangedHandler)Delegate.Remove(valueChangedHandler2, value);
				valueChangedHandler = Interlocked.CompareExchange(ref _0024YVA, value2, valueChangedHandler2);
			}
			while ((object)valueChangedHandler != valueChangedHandler2);
		}
	}

	private void _0024eOb(T _1, T _1)
	{
		if (_0024YVA != null)
		{
			_0024YVA(_1, _1);
		}
	}

	public override string ToString()
	{
		if (Value == null)
		{
			return "null";
		}
		return Value.ToString();
	}
}

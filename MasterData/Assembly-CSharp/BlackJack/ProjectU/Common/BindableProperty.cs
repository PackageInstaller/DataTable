using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BindableProperty<T> where T : IEquatable<T>
{
	public delegate void ValueChangedHandler(T _1, T _1);

	[CompilerGenerated]
	private ValueChangedHandler _0024PXA;

	private T _0024qXA;

	public T Value
	{
		get
		{
			return _0024qXA;
		}
		set
		{
			if (!_0024qXA.Equals(value))
			{
				T val = _0024qXA;
				_0024qXA = value;
				_0024HOb(val, _0024qXA);
			}
		}
	}

	public event ValueChangedHandler OnValueChanged
	{
		[CompilerGenerated]
		add
		{
			ValueChangedHandler valueChangedHandler = _0024PXA;
			ValueChangedHandler valueChangedHandler2;
			do
			{
				valueChangedHandler2 = valueChangedHandler;
				ValueChangedHandler value2 = (ValueChangedHandler)Delegate.Combine(valueChangedHandler2, value);
				valueChangedHandler = Interlocked.CompareExchange(ref _0024PXA, value2, valueChangedHandler2);
			}
			while ((object)valueChangedHandler != valueChangedHandler2);
		}
		[CompilerGenerated]
		remove
		{
			ValueChangedHandler valueChangedHandler = _0024PXA;
			ValueChangedHandler valueChangedHandler2;
			do
			{
				valueChangedHandler2 = valueChangedHandler;
				ValueChangedHandler value2 = (ValueChangedHandler)Delegate.Remove(valueChangedHandler2, value);
				valueChangedHandler = Interlocked.CompareExchange(ref _0024PXA, value2, valueChangedHandler2);
			}
			while ((object)valueChangedHandler != valueChangedHandler2);
		}
	}

	private void _0024HOb(T _1, T _1)
	{
		if (_0024PXA != null)
		{
			_0024PXA(_1, _1);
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

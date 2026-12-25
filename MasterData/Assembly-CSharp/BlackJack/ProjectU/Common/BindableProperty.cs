using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BindableProperty<T> where T : IEquatable<T>
{
	public delegate void ValueChangedHandler(T p1, T p2);

	[CompilerGenerated]
	private ValueChangedHandler _0024nyA;

	private T _0024NyA;

	public T Value
	{
		get
		{
			return _0024NyA;
		}
		set
		{
			if (!_0024NyA.Equals(value))
			{
				T p = _0024NyA;
				_0024NyA = value;
				_0024ppb(p, _0024NyA);
			}
		}
	}

	public event ValueChangedHandler OnValueChanged
	{
		[CompilerGenerated]
		add
		{
			ValueChangedHandler valueChangedHandler = _0024nyA;
			ValueChangedHandler valueChangedHandler2;
			do
			{
				valueChangedHandler2 = valueChangedHandler;
				ValueChangedHandler value2 = (ValueChangedHandler)Delegate.Combine(valueChangedHandler2, value);
				valueChangedHandler = Interlocked.CompareExchange(ref _0024nyA, value2, valueChangedHandler2);
			}
			while ((object)valueChangedHandler != valueChangedHandler2);
		}
		[CompilerGenerated]
		remove
		{
			ValueChangedHandler valueChangedHandler = _0024nyA;
			ValueChangedHandler valueChangedHandler2;
			do
			{
				valueChangedHandler2 = valueChangedHandler;
				ValueChangedHandler value2 = (ValueChangedHandler)Delegate.Remove(valueChangedHandler2, value);
				valueChangedHandler = Interlocked.CompareExchange(ref _0024nyA, value2, valueChangedHandler2);
			}
			while ((object)valueChangedHandler != valueChangedHandler2);
		}
	}

	private void _0024ppb(T p1, T p2)
	{
		if (_0024nyA != null)
		{
			_0024nyA(p1, p2);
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

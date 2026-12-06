using System;
using System.Collections.Generic;
using System.Globalization;

namespace UniRx;

[Serializable]
public struct Timestamped<T>(T value, DateTimeOffset timestamp) : IEquatable<Timestamped<T>>
{
	private readonly DateTimeOffset _timestamp = timestamp;

	private readonly T _value = value;

	public T Value => _value;

	public DateTimeOffset Timestamp => _timestamp;

	public bool Equals(Timestamped<T> other)
	{
		if (other.Timestamp.Equals(Timestamp))
		{
			return EqualityComparer<T>.Default.Equals(Value, other.Value);
		}
		return false;
	}

	public static bool operator ==(Timestamped<T> first, Timestamped<T> second)
	{
		return first.Equals(second);
	}

	public static bool operator !=(Timestamped<T> first, Timestamped<T> second)
	{
		return !first.Equals(second);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Timestamped<T> other))
		{
			return false;
		}
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int num = ((Value == null) ? 1979 : Value.GetHashCode());
		return _timestamp.GetHashCode() ^ num;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}@{1}", Value, Timestamp);
	}
}
public static class Timestamped
{
	public static Timestamped<T> Create<T>(T value, DateTimeOffset timestamp)
	{
		return new Timestamped<T>(value, timestamp);
	}
}

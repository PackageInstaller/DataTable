using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers;

public struct NormalArgs<T1, T2>(T1 v1, T2 v2) : IEquatable<NormalArgs<T1, T2>>
{
	public T1 v1 = v1;

	public T2 v2 = v2;

	public bool Equals(NormalArgs<T1, T2> other)
	{
		if (EqualityComparer<T1>.Default.Equals(v1, other.v1))
		{
			return EqualityComparer<T2>.Default.Equals(v2, other.v2);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is NormalArgs<T1, T2> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (17 * 31 + ((v1 != null) ? EqualityComparer<T1>.Default.GetHashCode(v1) : 0)) * 31 + ((v2 != null) ? EqualityComparer<T2>.Default.GetHashCode(v2) : 0);
	}

	public static bool operator ==(NormalArgs<T1, T2> left, NormalArgs<T1, T2> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(NormalArgs<T1, T2> left, NormalArgs<T1, T2> right)
	{
		return !left.Equals(right);
	}
}
public struct NormalArgs<T1, T2, T3>(T1 v1, T2 v2, T3 v3) : IEquatable<NormalArgs<T1, T2, T3>>
{
	public T1 v1 = v1;

	public T2 v2 = v2;

	public T3 v3 = v3;

	public bool Equals(NormalArgs<T1, T2, T3> other)
	{
		if (EqualityComparer<T1>.Default.Equals(v1, other.v1) && EqualityComparer<T2>.Default.Equals(v2, other.v2))
		{
			return EqualityComparer<T3>.Default.Equals(v3, other.v3);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is NormalArgs<T1, T2, T3> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((17 * 31 + ((v1 != null) ? EqualityComparer<T1>.Default.GetHashCode(v1) : 0)) * 31 + ((v2 != null) ? EqualityComparer<T2>.Default.GetHashCode(v2) : 0)) * 31 + ((v3 != null) ? EqualityComparer<T3>.Default.GetHashCode(v3) : 0);
	}

	public static bool operator ==(NormalArgs<T1, T2, T3> left, NormalArgs<T1, T2, T3> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(NormalArgs<T1, T2, T3> left, NormalArgs<T1, T2, T3> right)
	{
		return !left.Equals(right);
	}
}
public struct NormalArgs<T1, T2, T3, T4>(T1 v1, T2 v2, T3 v3, T4 v4) : IEquatable<NormalArgs<T1, T2, T3, T4>>
{
	public T1 v1 = v1;

	public T2 v2 = v2;

	public T3 v3 = v3;

	public T4 v4 = v4;

	public bool Equals(NormalArgs<T1, T2, T3, T4> other)
	{
		if (EqualityComparer<T1>.Default.Equals(v1, other.v1) && EqualityComparer<T2>.Default.Equals(v2, other.v2) && EqualityComparer<T3>.Default.Equals(v3, other.v3))
		{
			return EqualityComparer<T4>.Default.Equals(v4, other.v4);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is NormalArgs<T1, T2, T3, T4> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((17 * 31 + ((v1 != null) ? EqualityComparer<T1>.Default.GetHashCode(v1) : 0)) * 31 + ((v2 != null) ? EqualityComparer<T2>.Default.GetHashCode(v2) : 0)) * 31 + ((v3 != null) ? EqualityComparer<T3>.Default.GetHashCode(v3) : 0)) * 31 + ((v4 != null) ? EqualityComparer<T4>.Default.GetHashCode(v4) : 0);
	}

	public static bool operator ==(NormalArgs<T1, T2, T3, T4> left, NormalArgs<T1, T2, T3, T4> right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(NormalArgs<T1, T2, T3, T4> left, NormalArgs<T1, T2, T3, T4> right)
	{
		return !left.Equals(right);
	}
}

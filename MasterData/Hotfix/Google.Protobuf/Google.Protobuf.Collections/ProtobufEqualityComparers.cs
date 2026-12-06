using System;
using System.Collections.Generic;

namespace Google.Protobuf.Collections;

public static class ProtobufEqualityComparers : Object
{
	private class BitwiseDoubleEqualityComparerImpl : EqualityComparer<double>
	{
		public override bool Equals(double x, double y)
		{
			return BitConverter.DoubleToInt64Bits(x) == BitConverter.DoubleToInt64Bits(y);
		}

		public unsafe override int GetHashCode(double obj)
		{
			long num = BitConverter.DoubleToInt64Bits(obj);
			return ((Int64*)(&num))->GetHashCode();
		}
	}

	private class BitwiseSingleEqualityComparerImpl : EqualityComparer<float>
	{
		public override bool Equals(float x, float y)
		{
			return BitConverter.DoubleToInt64Bits((double)x) == BitConverter.DoubleToInt64Bits((double)y);
		}

		public unsafe override int GetHashCode(float obj)
		{
			long num = BitConverter.DoubleToInt64Bits((double)obj);
			return ((Int64*)(&num))->GetHashCode();
		}
	}

	private class BitwiseNullableDoubleEqualityComparerImpl : EqualityComparer<Nullable<double>>
	{
		public override bool Equals(Nullable<double> x, Nullable<double> y)
		{
			if (x.HasValue || y.HasValue)
			{
				if (x.HasValue && y.HasValue)
				{
					return BitwiseDoubleEqualityComparer.Equals(x.Value, y.Value);
				}
				return false;
			}
			return true;
		}

		public override int GetHashCode(Nullable<double> obj)
		{
			if (obj.HasValue)
			{
				return BitwiseDoubleEqualityComparer.GetHashCode(obj.Value);
			}
			return 293864;
		}
	}

	private class BitwiseNullableSingleEqualityComparerImpl : EqualityComparer<Nullable<float>>
	{
		public override bool Equals(Nullable<float> x, Nullable<float> y)
		{
			if (x.HasValue || y.HasValue)
			{
				if (x.HasValue && y.HasValue)
				{
					return BitwiseSingleEqualityComparer.Equals(x.Value, y.Value);
				}
				return false;
			}
			return true;
		}

		public override int GetHashCode(Nullable<float> obj)
		{
			if (obj.HasValue)
			{
				return BitwiseSingleEqualityComparer.GetHashCode(obj.Value);
			}
			return 293864;
		}
	}

	public static EqualityComparer<double> BitwiseDoubleEqualityComparer { get; } = new BitwiseDoubleEqualityComparerImpl();

	public static EqualityComparer<float> BitwiseSingleEqualityComparer { get; } = new BitwiseSingleEqualityComparerImpl();

	public static EqualityComparer<Nullable<double>> BitwiseNullableDoubleEqualityComparer { get; } = new BitwiseNullableDoubleEqualityComparerImpl();

	public static EqualityComparer<Nullable<float>> BitwiseNullableSingleEqualityComparer { get; } = new BitwiseNullableSingleEqualityComparerImpl();

	public static EqualityComparer<T> GetEqualityComparer<T>()
	{
		if (!(typeof(T) == typeof(Double)))
		{
			if (!(typeof(T) == typeof(Single)))
			{
				if (!(typeof(T) == typeof(Nullable<double>)))
				{
					if (!(typeof(T) == typeof(Nullable<float>)))
					{
						return EqualityComparer<T>.Default;
					}
					return (EqualityComparer<T>)(object)BitwiseNullableSingleEqualityComparer;
				}
				return (EqualityComparer<T>)(object)BitwiseNullableDoubleEqualityComparer;
			}
			return (EqualityComparer<T>)(object)BitwiseSingleEqualityComparer;
		}
		return (EqualityComparer<T>)(object)BitwiseDoubleEqualityComparer;
	}
}

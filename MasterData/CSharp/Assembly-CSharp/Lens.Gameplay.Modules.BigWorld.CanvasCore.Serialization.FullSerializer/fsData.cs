using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

public struct fsData : IEquatable<fsData>
{
	private object _value;

	private fsDataSharedValue _sharedValue = default;

	private static readonly fsDataTypeClass TypeDouble = new fsDataTypeClass(fsDataType.Double);

	private static readonly fsDataTypeClass TypeInt64 = new fsDataTypeClass(fsDataType.Int64);

	private static readonly fsDataTypeClass TypeBoolean = new fsDataTypeClass(fsDataType.Boolean);

	public static fsData Null => default;

	public fsDataType Type
	{
		get
		{
			if (_value == null)
			{
				return fsDataType.Null;
			}
			if (_value is fsDataTypeClass fsDataTypeClass2)
			{
				return fsDataTypeClass2.type;
			}
			if (_value is string)
			{
				return fsDataType.String;
			}
			if (_value is Dictionary<string, fsData>)
			{
				return fsDataType.Object;
			}
			if (_value is List<fsData>)
			{
				return fsDataType.Array;
			}
			throw new InvalidOperationException("unknown JSON data type");
		}
	}

	public bool IsNull => _value == null;

	public bool IsDouble
	{
		get
		{
			if (_value is fsDataTypeClass fsDataTypeClass2)
			{
				return fsDataTypeClass2.type == fsDataType.Double;
			}
			return false;
		}
	}

	public bool IsInt64
	{
		get
		{
			if (_value is fsDataTypeClass fsDataTypeClass2)
			{
				return fsDataTypeClass2.type == fsDataType.Int64;
			}
			return false;
		}
	}

	public bool IsBool
	{
		get
		{
			if (_value is fsDataTypeClass fsDataTypeClass2)
			{
				return fsDataTypeClass2.type == fsDataType.Boolean;
			}
			return false;
		}
	}

	public bool IsString => _value is string;

	public bool IsDictionary => _value is Dictionary<string, fsData>;

	public bool IsList => _value is List<fsData>;

	public double AsDouble
	{
		get
		{
			if (!IsDouble)
			{
				return ThrowCastException<double>();
			}
			return _sharedValue.doubleValue;
		}
	}

	public long AsInt64
	{
		get
		{
			if (!IsInt64)
			{
				return ThrowCastException<long>();
			}
			return _sharedValue.longValue;
		}
	}

	public bool AsBool
	{
		get
		{
			if (!IsBool)
			{
				return ThrowCastException<bool>();
			}
			return _sharedValue.boolValue;
		}
	}

	public string AsString => Cast<string>();

	public Dictionary<string, fsData> AsDictionary => Cast<Dictionary<string, fsData>>();

	public List<fsData> AsList => Cast<List<fsData>>();

	public fsData(bool boolean)
	{
		_sharedValue.boolValue = boolean;
		_value = TypeBoolean;
	}

	public fsData(double f)
	{
		_sharedValue.doubleValue = f;
		_value = TypeDouble;
	}

	public fsData(long i)
	{
		_sharedValue.longValue = i;
		_value = TypeInt64;
	}

	public fsData(string str)
	{
		_value = str;
	}

	public fsData(Dictionary<string, fsData> dict)
	{
		_value = dict;
	}

	public fsData(List<fsData> list)
	{
		_value = list;
	}

	public static fsData CreateDictionary()
	{
		return new fsData(new Dictionary<string, fsData>(fsGlobalConfig.IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase));
	}

	public static fsData CreateList()
	{
		return new fsData(new List<fsData>());
	}

	public static fsData CreateList(int capacity)
	{
		return new fsData(new List<fsData>(capacity));
	}

	internal void BecomeDictionary()
	{
		_value = new Dictionary<string, fsData>(StringComparer.Ordinal);
	}

	internal fsData Clone()
	{
		return new fsData
		{
			_value = _value,
			_sharedValue = _sharedValue
		};
	}

	private T Cast<T>()
	{
		if (_value is T)
		{
			return (T)_value;
		}
		return ThrowCastException<T>();
	}

	private T ThrowCastException<T>()
	{
		throw new InvalidCastException($"Unable to cast <{this}> (with type = {_value.GetType()}) to type {typeof(T)}");
	}

	public override string ToString()
	{
		return fsJsonPrinter.CompressedJson(this);
	}

	public override bool Equals(object obj)
	{
		if (obj != null)
		{
			return Equals((fsData)obj);
		}
		return false;
	}

	public bool Equals(fsData other)
	{
		if (Type != other.Type)
		{
			return false;
		}
		switch (Type)
		{
		case fsDataType.Null:
			return true;
		case fsDataType.Double:
			if (AsDouble != other.AsDouble)
			{
				return Math.Abs(AsDouble - other.AsDouble) < double.Epsilon;
			}
			return true;
		case fsDataType.Int64:
			return AsInt64 == other.AsInt64;
		case fsDataType.Boolean:
			return AsBool == other.AsBool;
		case fsDataType.String:
			return AsString == other.AsString;
		case fsDataType.Array:
		{
			List<fsData> asList = AsList;
			List<fsData> asList2 = other.AsList;
			if (asList.Count != asList2.Count)
			{
				return false;
			}
			for (int i = 0; i < asList.Count; i++)
			{
				if (!asList.get_Item(i).Equals(asList2.get_Item(i)))
				{
					return false;
				}
			}
			return true;
		}
		case fsDataType.Object:
		{
			Dictionary<string, fsData> asDictionary = AsDictionary;
			Dictionary<string, fsData> asDictionary2 = other.AsDictionary;
			if (asDictionary.Count != asDictionary2.Count)
			{
				return false;
			}
			foreach (string key in asDictionary.Keys)
			{
				if (!asDictionary2.ContainsKey(key))
				{
					return false;
				}
				if (!asDictionary.get_Item(key).Equals(asDictionary2.get_Item(key)))
				{
					return false;
				}
			}
			return true;
		}
		default:
			throw new Exception("Unknown data type");
		}
	}

	public static bool operator ==(fsData a, fsData b)
	{
		if (a.IsDouble && b.IsDouble)
		{
			return Math.Abs(a.AsDouble - b.AsDouble) < double.Epsilon;
		}
		return a.Equals(b);
	}

	public static bool operator !=(fsData a, fsData b)
	{
		return !(a == b);
	}

	public override int GetHashCode()
	{
		if (!(_value is fsDataTypeClass))
		{
			return _value.GetHashCode();
		}
		return _sharedValue.GetHashCode();
	}

	public void Reset()
	{
		_value = null;
		_sharedValue = default;
	}
}

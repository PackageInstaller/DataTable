using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace FlyingWormConsole3.LiteNetLib.Utils;

public class NetSerializer
{
	private enum CallType
	{
		Basic,
		Array,
		List
	}

	private abstract class FastCall<T>
	{
		public CallType Type;

		public virtual void Init(MethodInfo _1, MethodInfo _1, CallType _1)
		{
			Type = _1;
		}

		public abstract void Read(T _1, NetDataReader _1);

		public abstract void Write(T _1, NetDataWriter _1);

		public abstract void ReadArray(T _1, NetDataReader _1);

		public abstract void WriteArray(T _1, NetDataWriter _1);

		public abstract void ReadList(T _1, NetDataReader _1);

		public abstract void WriteList(T _1, NetDataWriter _1);
	}

	private abstract class FastCallSpecific<TClass, TProperty> : FastCall<TClass>
	{
		protected Func<TClass, TProperty> Getter;

		protected Action<TClass, TProperty> Setter;

		protected Func<TClass, TProperty[]> GetterArr;

		protected Action<TClass, TProperty[]> SetterArr;

		protected Func<TClass, List<TProperty>> GetterList;

		protected Action<TClass, List<TProperty>> SetterList;

		public override void ReadArray(TClass _1, NetDataReader _1)
		{
			throw new InvalidTypeException("Unsupported type: " + typeof(TProperty)?.ToString() + "[]");
		}

		public override void WriteArray(TClass _1, NetDataWriter _1)
		{
			throw new InvalidTypeException("Unsupported type: " + typeof(TProperty)?.ToString() + "[]");
		}

		public override void ReadList(TClass _1, NetDataReader _1)
		{
			throw new InvalidTypeException("Unsupported type: List<" + typeof(TProperty)?.ToString() + ">");
		}

		public override void WriteList(TClass _1, NetDataWriter _1)
		{
			throw new InvalidTypeException("Unsupported type: List<" + typeof(TProperty)?.ToString() + ">");
		}

		protected TProperty[] ReadArrayHelper(TClass _1, NetDataReader _1)
		{
			ushort uShort = _1.GetUShort();
			TProperty[] array = GetterArr(_1);
			array = ((array == null || array.Length != uShort) ? new TProperty[uShort] : array);
			SetterArr(_1, array);
			return array;
		}

		protected TProperty[] WriteArrayHelper(TClass _1, NetDataWriter _1)
		{
			TProperty[] array = GetterArr(_1);
			_1.Put((ushort)array.Length);
			return array;
		}

		protected List<TProperty> ReadListHelper(TClass _1, NetDataReader _1, out int _1)
		{
			_1 = _1.GetUShort();
			List<TProperty> list = GetterList(_1);
			if (list == null)
			{
				list = new List<TProperty>(_1);
				SetterList(_1, list);
			}
			return list;
		}

		protected List<TProperty> WriteListHelper(TClass _1, NetDataWriter _1, out int _1)
		{
			List<TProperty> list = GetterList(_1);
			if (list == null)
			{
				_1 = 0;
				_1.Put(0);
				return null;
			}
			_1 = list.Count;
			_1.Put((ushort)_1);
			return list;
		}

		public override void Init(MethodInfo _1, MethodInfo _1, CallType _1)
		{
			base.Init(_1, _1, _1);
			switch (_1)
			{
			case CallType.Array:
				GetterArr = (Func<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty[]>), _1);
				SetterArr = (Action<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty[]>), _1);
				break;
			case CallType.List:
				GetterList = (Func<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Func<TClass, List<TProperty>>), _1);
				SetterList = (Action<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Action<TClass, List<TProperty>>), _1);
				break;
			default:
				Getter = (Func<TClass, TProperty>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty>), _1);
				Setter = (Action<TClass, TProperty>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty>), _1);
				break;
			}
		}
	}

	private abstract class FastCallSpecificAuto<TClass, TProperty> : FastCallSpecific<TClass, TProperty>
	{
		protected abstract void ElementRead(NetDataReader _1, out TProperty _1);

		protected abstract void ElementWrite(NetDataWriter _1, ref TProperty _1);

		public override void Read(TClass _1, NetDataReader _1)
		{
			ElementRead(_1, out var _2);
			Setter(_1, _2);
		}

		public override void Write(TClass _1, NetDataWriter _1)
		{
			TProperty _2 = Getter(_1);
			ElementWrite(_1, ref _2);
		}

		public override void ReadArray(TClass _1, NetDataReader _1)
		{
			TProperty[] array = ReadArrayHelper(_1, _1);
			for (int i = 0; i < array.Length; i++)
			{
				ElementRead(_1, out array[i]);
			}
		}

		public override void WriteArray(TClass _1, NetDataWriter _1)
		{
			TProperty[] array = WriteArrayHelper(_1, _1);
			for (int i = 0; i < array.Length; i++)
			{
				ElementWrite(_1, ref array[i]);
			}
		}
	}

	private sealed class FastCallStatic<TClass, TProperty> : FastCallSpecific<TClass, TProperty>
	{
		private readonly Action<NetDataWriter, TProperty> _writer;

		private readonly Func<NetDataReader, TProperty> _reader;

		public FastCallStatic(Action<NetDataWriter, TProperty> _1, Func<NetDataReader, TProperty> _1)
		{
			_writer = _1;
			_reader = _1;
		}

		public override void Read(TClass _1, NetDataReader _1)
		{
			Setter(_1, _reader(_1));
		}

		public override void Write(TClass _1, NetDataWriter _1)
		{
			_writer(_1, Getter(_1));
		}

		public override void ReadList(TClass _1, NetDataReader _1)
		{
			List<TProperty> list = ReadListHelper(_1, _1, out var _2);
			int count = list.Count;
			for (int i = 0; i < _2; i++)
			{
				if (i < count)
				{
					list.set_Item(i, _reader(_1));
				}
				else
				{
					list.Add(_reader(_1));
				}
			}
			if (_2 < count)
			{
				list.RemoveRange(_2, count - _2);
			}
		}

		public override void WriteList(TClass _1, NetDataWriter _1)
		{
			List<TProperty> list = WriteListHelper(_1, _1, out var _2);
			for (int i = 0; i < _2; i++)
			{
				_writer(_1, list.get_Item(i));
			}
		}

		public override void ReadArray(TClass _1, NetDataReader _1)
		{
			TProperty[] array = ReadArrayHelper(_1, _1);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i] = _reader(_1);
			}
		}

		public override void WriteArray(TClass _1, NetDataWriter _1)
		{
			TProperty[] array = WriteArrayHelper(_1, _1);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				_writer(_1, array[i]);
			}
		}
	}

	private sealed class FastCallStruct<TClass, TProperty> : FastCallSpecific<TClass, TProperty> where TProperty : struct, INetSerializable
	{
		private TProperty _p;

		public override void Read(TClass _1, NetDataReader _1)
		{
			_p.Deserialize(_1);
			Setter(_1, _p);
		}

		public override void Write(TClass _1, NetDataWriter _1)
		{
			_p = Getter(_1);
			_p.Serialize(_1);
		}

		public override void ReadList(TClass _1, NetDataReader _1)
		{
			List<TProperty> list = ReadListHelper(_1, _1, out var _2);
			int count = list.Count;
			for (int i = 0; i < _2; i++)
			{
				TProperty val = default;
				val.Deserialize(_1);
				if (i < count)
				{
					list.set_Item(i, val);
				}
				else
				{
					list.Add(val);
				}
			}
			if (_2 < count)
			{
				list.RemoveRange(_2, count - _2);
			}
		}

		public override void WriteList(TClass _1, NetDataWriter _1)
		{
			List<TProperty> list = WriteListHelper(_1, _1, out var _2);
			for (int i = 0; i < _2; i++)
			{
				list.get_Item(i).Serialize(_1);
			}
		}

		public override void ReadArray(TClass _1, NetDataReader _1)
		{
			TProperty[] array = ReadArrayHelper(_1, _1);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Deserialize(_1);
			}
		}

		public override void WriteArray(TClass _1, NetDataWriter _1)
		{
			TProperty[] array = WriteArrayHelper(_1, _1);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Serialize(_1);
			}
		}
	}

	private sealed class FastCallClass<TClass, TProperty> : FastCallSpecific<TClass, TProperty> where TProperty : class, INetSerializable
	{
		private readonly Func<TProperty> _constructor;

		public FastCallClass(Func<TProperty> _1)
		{
			_constructor = _1;
		}

		public override void Read(TClass _1, NetDataReader _1)
		{
			TProperty val = _constructor();
			val.Deserialize(_1);
			Setter(_1, val);
		}

		public override void Write(TClass _1, NetDataWriter _1)
		{
			Getter(_1)?.Serialize(_1);
		}

		public override void ReadList(TClass _1, NetDataReader _1)
		{
			List<TProperty> list = ReadListHelper(_1, _1, out var _2);
			int count = list.Count;
			for (int i = 0; i < _2; i++)
			{
				if (i < count)
				{
					list.get_Item(i).Deserialize(_1);
					continue;
				}
				TProperty val = _constructor();
				val.Deserialize(_1);
				list.Add(val);
			}
			if (_2 < count)
			{
				list.RemoveRange(_2, count - _2);
			}
		}

		public override void WriteList(TClass _1, NetDataWriter _1)
		{
			List<TProperty> list = WriteListHelper(_1, _1, out var _2);
			for (int i = 0; i < _2; i++)
			{
				list.get_Item(i).Serialize(_1);
			}
		}

		public override void ReadArray(TClass _1, NetDataReader _1)
		{
			TProperty[] array = ReadArrayHelper(_1, _1);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i] = _constructor();
				array[i].Deserialize(_1);
			}
		}

		public override void WriteArray(TClass _1, NetDataWriter _1)
		{
			TProperty[] array = WriteArrayHelper(_1, _1);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Serialize(_1);
			}
		}
	}

	private class IntSerializer<T> : FastCallSpecific<T, int>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetInt());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetIntArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class UIntSerializer<T> : FastCallSpecific<T, uint>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetUInt());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetUIntArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class ShortSerializer<T> : FastCallSpecific<T, short>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetShort());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetShortArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class UShortSerializer<T> : FastCallSpecific<T, ushort>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetUShort());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetUShortArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class LongSerializer<T> : FastCallSpecific<T, long>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetLong());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetLongArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class ULongSerializer<T> : FastCallSpecific<T, ulong>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetULong());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetULongArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class ByteSerializer<T> : FastCallSpecific<T, byte>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetByte());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetBytesWithLength());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutBytesWithLength(GetterArr(_1));
		}
	}

	private class SByteSerializer<T> : FastCallSpecific<T, sbyte>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetSByte());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetSBytesWithLength());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutSBytesWithLength(GetterArr(_1));
		}
	}

	private class FloatSerializer<T> : FastCallSpecific<T, float>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetFloat());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetFloatArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class DoubleSerializer<T> : FastCallSpecific<T, double>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetDouble());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetDoubleArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class BoolSerializer<T> : FastCallSpecific<T, bool>
	{
		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetBool());
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetBoolArray());
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1));
		}
	}

	private class CharSerializer<T> : FastCallSpecificAuto<T, char>
	{
		protected override void ElementWrite(NetDataWriter _1, ref char _1)
		{
			_1.Put(_1);
		}

		protected override void ElementRead(NetDataReader _1, out char _1)
		{
			_1 = _1.GetChar();
		}
	}

	private class IPEndPointSerializer<T> : FastCallSpecificAuto<T, IPEndPoint>
	{
		protected override void ElementWrite(NetDataWriter _1, ref IPEndPoint _1)
		{
			_1.Put(_1);
		}

		protected override void ElementRead(NetDataReader _1, out IPEndPoint _1)
		{
			_1 = _1.GetNetEndPoint();
		}
	}

	private class StringSerializer<T> : FastCallSpecific<T, string>
	{
		private readonly int _maxLength;

		public StringSerializer(int _1)
		{
			_maxLength = ((_1 > 0) ? _1 : 32767);
		}

		public override void Read(T _1, NetDataReader _1)
		{
			Setter(_1, _1.GetString(_maxLength));
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put(Getter(_1), _maxLength);
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			SetterArr(_1, _1.GetStringArray(_maxLength));
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			_1.PutArray(GetterArr(_1), _maxLength);
		}
	}

	private class EnumByteSerializer<T> : FastCall<T>
	{
		protected readonly PropertyInfo Property;

		protected readonly Type PropertyType;

		public EnumByteSerializer(PropertyInfo _1, Type _1)
		{
			Property = _1;
			PropertyType = _1;
		}

		public override void Read(T _1, NetDataReader _1)
		{
			Property.SetValue(_1, Enum.ToObject(PropertyType, _1.GetByte()), null);
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put((byte)Property.GetValue(_1, null));
		}

		public override void ReadArray(T _1, NetDataReader _1)
		{
			throw new InvalidTypeException("Unsupported type: Enum[]");
		}

		public override void WriteArray(T _1, NetDataWriter _1)
		{
			throw new InvalidTypeException("Unsupported type: Enum[]");
		}

		public override void ReadList(T _1, NetDataReader _1)
		{
			throw new InvalidTypeException("Unsupported type: List<Enum>");
		}

		public override void WriteList(T _1, NetDataWriter _1)
		{
			throw new InvalidTypeException("Unsupported type: List<Enum>");
		}
	}

	private class EnumIntSerializer<T> : EnumByteSerializer<T>
	{
		public EnumIntSerializer(PropertyInfo _1, Type _1)
			: base(_1, _1)
		{
		}

		public override void Read(T _1, NetDataReader _1)
		{
			Property.SetValue(_1, Enum.ToObject(PropertyType, _1.GetInt()), null);
		}

		public override void Write(T _1, NetDataWriter _1)
		{
			_1.Put((int)Property.GetValue(_1, null));
		}
	}

	private sealed class ClassInfo<T>
	{
		public static ClassInfo<T> Instance;

		private readonly FastCall<T>[] _serializers;

		private readonly int _membersCount;

		public ClassInfo(List<FastCall<T>> _1)
		{
			_membersCount = _1.Count;
			_serializers = _1.ToArray();
		}

		public void Write(T _1, NetDataWriter _1)
		{
			for (int i = 0; i < _membersCount; i++)
			{
				FastCall<T> fastCall = _serializers[i];
				if (fastCall.Type == CallType.Basic)
				{
					fastCall.Write(_1, _1);
				}
				else if (fastCall.Type == CallType.Array)
				{
					fastCall.WriteArray(_1, _1);
				}
				else
				{
					fastCall.WriteList(_1, _1);
				}
			}
		}

		public void Read(T _1, NetDataReader _1)
		{
			for (int i = 0; i < _membersCount; i++)
			{
				FastCall<T> fastCall = _serializers[i];
				if (fastCall.Type == CallType.Basic)
				{
					fastCall.Read(_1, _1);
				}
				else if (fastCall.Type == CallType.Array)
				{
					fastCall.ReadArray(_1, _1);
				}
				else
				{
					fastCall.ReadList(_1, _1);
				}
			}
		}
	}

	private abstract class CustomType
	{
		public abstract FastCall<T> Get<T>();
	}

	private sealed class CustomTypeStruct<TProperty> : CustomType where TProperty : struct, INetSerializable
	{
		public override FastCall<T> Get<T>()
		{
			return new FastCallStruct<T, TProperty>();
		}
	}

	private sealed class CustomTypeClass<TProperty> : CustomType where TProperty : class, INetSerializable
	{
		private readonly Func<TProperty> _constructor;

		public CustomTypeClass(Func<TProperty> _1)
		{
			_constructor = _1;
		}

		public override FastCall<T> Get<T>()
		{
			return new FastCallClass<T, TProperty>(_constructor);
		}
	}

	private sealed class CustomTypeStatic<TProperty> : CustomType
	{
		private readonly Action<NetDataWriter, TProperty> _writer;

		private readonly Func<NetDataReader, TProperty> _reader;

		public CustomTypeStatic(Action<NetDataWriter, TProperty> _1, Func<NetDataReader, TProperty> _1)
		{
			_writer = _1;
			_reader = _1;
		}

		public override FastCall<T> Get<T>()
		{
			return new FastCallStatic<T, TProperty>(_writer, _reader);
		}
	}

	private NetDataWriter _writer;

	private readonly int _maxStringLength;

	private readonly Dictionary<Type, CustomType> _registeredTypes = new Dictionary<Type, CustomType>();

	public void RegisterNestedType<T>() where T : struct, INetSerializable
	{
		_registeredTypes.Add(typeof(T), new CustomTypeStruct<T>());
	}

	public void RegisterNestedType<T>(Func<T> _1) where T : class, INetSerializable
	{
		_registeredTypes.Add(typeof(T), new CustomTypeClass<T>(_1));
	}

	public void RegisterNestedType<T>(Action<NetDataWriter, T> _1, Func<NetDataReader, T> _1)
	{
		_registeredTypes.Add(typeof(T), new CustomTypeStatic<T>(_1, _1));
	}

	public NetSerializer()
		: this(0)
	{
	}

	public NetSerializer(int _1)
	{
		_maxStringLength = _1;
	}

	private ClassInfo<T> RegisterInternal<T>()
	{
		if (ClassInfo<T>.Instance != null)
		{
			return ClassInfo<T>.Instance;
		}
		PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty | BindingFlags.SetProperty);
		List<FastCall<T>> list = new List<FastCall<T>>();
		foreach (PropertyInfo propertyInfo in properties)
		{
			Type propertyType = propertyInfo.PropertyType;
			Type type = (propertyType.IsArray ? propertyType.GetElementType() : propertyType);
			CallType callType = (propertyType.IsArray ? CallType.Array : CallType.Basic);
			if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
			{
				type = propertyType.GetGenericArguments()[0];
				callType = CallType.List;
			}
			MethodInfo getMethod = propertyInfo.GetGetMethod();
			MethodInfo setMethod = propertyInfo.GetSetMethod();
			if (getMethod == null || setMethod == null)
			{
				continue;
			}
			FastCall<T> fastCall = null;
			if (propertyType.IsEnum)
			{
				Type underlyingType = Enum.GetUnderlyingType(propertyType);
				if (underlyingType == typeof(byte))
				{
					fastCall = new EnumByteSerializer<T>(propertyInfo, propertyType);
				}
				else
				{
					if (!(underlyingType == typeof(int)))
					{
						throw new InvalidTypeException("Not supported enum underlying type: " + underlyingType.Name);
					}
					fastCall = new EnumIntSerializer<T>(propertyInfo, propertyType);
				}
			}
			else if (type == typeof(string))
			{
				fastCall = new StringSerializer<T>(_maxStringLength);
			}
			else if (type == typeof(bool))
			{
				fastCall = new BoolSerializer<T>();
			}
			else if (type == typeof(byte))
			{
				fastCall = new ByteSerializer<T>();
			}
			else if (type == typeof(sbyte))
			{
				fastCall = new SByteSerializer<T>();
			}
			else if (type == typeof(short))
			{
				fastCall = new ShortSerializer<T>();
			}
			else if (type == typeof(ushort))
			{
				fastCall = new UShortSerializer<T>();
			}
			else if (type == typeof(int))
			{
				fastCall = new IntSerializer<T>();
			}
			else if (type == typeof(uint))
			{
				fastCall = new UIntSerializer<T>();
			}
			else if (type == typeof(long))
			{
				fastCall = new LongSerializer<T>();
			}
			else if (type == typeof(ulong))
			{
				fastCall = new ULongSerializer<T>();
			}
			else if (type == typeof(float))
			{
				fastCall = new FloatSerializer<T>();
			}
			else if (type == typeof(double))
			{
				fastCall = new DoubleSerializer<T>();
			}
			else if (type == typeof(char))
			{
				fastCall = new CharSerializer<T>();
			}
			else if (type == typeof(IPEndPoint))
			{
				fastCall = new IPEndPointSerializer<T>();
			}
			else
			{
				_registeredTypes.TryGetValue(type, out var value);
				if (value != null)
				{
					fastCall = value.Get<T>();
				}
			}
			if (fastCall != null)
			{
				fastCall.Init(getMethod, setMethod, callType);
				list.Add(fastCall);
				continue;
			}
			throw new InvalidTypeException("Unknown property type: " + propertyType.FullName);
		}
		ClassInfo<T>.Instance = new ClassInfo<T>(list);
		return ClassInfo<T>.Instance;
	}

	public void Register<T>()
	{
		RegisterInternal<T>();
	}

	public T Deserialize<T>(NetDataReader _1) where T : class, new()
	{
		ClassInfo<T> classInfo = RegisterInternal<T>();
		T val = new T();
		try
		{
			classInfo.Read(val, _1);
			return val;
		}
		catch
		{
			return null;
		}
	}

	public bool Deserialize<T>(NetDataReader _1, T _1) where T : class, new()
	{
		ClassInfo<T> classInfo = RegisterInternal<T>();
		try
		{
			classInfo.Read(_1, _1);
		}
		catch
		{
			return false;
		}
		return true;
	}

	public void Serialize<T>(NetDataWriter _1, T _1) where T : class, new()
	{
		RegisterInternal<T>().Write(_1, _1);
	}

	public byte[] Serialize<T>(T _1) where T : class, new()
	{
		if (_writer == null)
		{
			_writer = new NetDataWriter();
		}
		_writer.Reset();
		Serialize(_writer, _1);
		return _writer.CopyData();
	}
}

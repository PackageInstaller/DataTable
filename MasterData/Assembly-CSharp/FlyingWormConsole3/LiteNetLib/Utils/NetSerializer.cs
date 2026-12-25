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

		public virtual void Init(MethodInfo p1, MethodInfo p2, CallType p3)
		{
			Type = p3;
		}

		public abstract void Read(T p1, NetDataReader p2);

		public abstract void Write(T p1, NetDataWriter p2);

		public abstract void ReadArray(T p1, NetDataReader p2);

		public abstract void WriteArray(T p1, NetDataWriter p2);

		public abstract void ReadList(T p1, NetDataReader p2);

		public abstract void WriteList(T p1, NetDataWriter p2);
	}

	private abstract class FastCallSpecific<TClass, TProperty> : FastCall<TClass>
	{
		protected Func<TClass, TProperty> Getter;

		protected Action<TClass, TProperty> Setter;

		protected Func<TClass, TProperty[]> GetterArr;

		protected Action<TClass, TProperty[]> SetterArr;

		protected Func<TClass, List<TProperty>> GetterList;

		protected Action<TClass, List<TProperty>> SetterList;

		public override void ReadArray(TClass p1, NetDataReader p2)
		{
			throw new InvalidTypeException("Unsupported type: " + typeof(TProperty)?.ToString() + "[]");
		}

		public override void WriteArray(TClass p1, NetDataWriter p2)
		{
			throw new InvalidTypeException("Unsupported type: " + typeof(TProperty)?.ToString() + "[]");
		}

		public override void ReadList(TClass p1, NetDataReader p2)
		{
			throw new InvalidTypeException("Unsupported type: List<" + typeof(TProperty)?.ToString() + ">");
		}

		public override void WriteList(TClass p1, NetDataWriter p2)
		{
			throw new InvalidTypeException("Unsupported type: List<" + typeof(TProperty)?.ToString() + ">");
		}

		protected TProperty[] ReadArrayHelper(TClass p1, NetDataReader p2)
		{
			ushort uShort = p2.GetUShort();
			TProperty[] array = GetterArr(p1);
			array = ((array == null || array.Length != uShort) ? new TProperty[uShort] : array);
			SetterArr(p1, array);
			return array;
		}

		protected TProperty[] WriteArrayHelper(TClass p1, NetDataWriter p2)
		{
			TProperty[] array = GetterArr(p1);
			p2.Put((ushort)array.Length);
			return array;
		}

		protected List<TProperty> ReadListHelper(TClass p1, NetDataReader p2, out int p3)
		{
			p3 = p2.GetUShort();
			List<TProperty> list = GetterList(p1);
			if (list == null)
			{
				list = new List<TProperty>(p3);
				SetterList(p1, list);
			}
			return list;
		}

		protected List<TProperty> WriteListHelper(TClass p1, NetDataWriter p2, out int p3)
		{
			List<TProperty> list = GetterList(p1);
			if (list == null)
			{
				p3 = 0;
				p2.Put(0);
				return null;
			}
			p3 = list.Count;
			p2.Put((ushort)p3);
			return list;
		}

		public override void Init(MethodInfo p1, MethodInfo p2, CallType p3)
		{
			base.Init(p1, p2, p3);
			switch (p3)
			{
			case CallType.Array:
				GetterArr = (Func<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty[]>), p1);
				SetterArr = (Action<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty[]>), p2);
				break;
			case CallType.List:
				GetterList = (Func<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Func<TClass, List<TProperty>>), p1);
				SetterList = (Action<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Action<TClass, List<TProperty>>), p2);
				break;
			default:
				Getter = (Func<TClass, TProperty>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty>), p1);
				Setter = (Action<TClass, TProperty>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty>), p2);
				break;
			}
		}
	}

	private abstract class FastCallSpecificAuto<TClass, TProperty> : FastCallSpecific<TClass, TProperty>
	{
		protected abstract void ElementRead(NetDataReader p1, out TProperty p2);

		protected abstract void ElementWrite(NetDataWriter p1, ref TProperty p2);

		public override void Read(TClass p1, NetDataReader p2)
		{
			ElementRead(p2, out var p3);
			Setter(p1, p3);
		}

		public override void Write(TClass p1, NetDataWriter p2)
		{
			TProperty p3 = Getter(p1);
			ElementWrite(p2, ref p3);
		}

		public override void ReadArray(TClass p1, NetDataReader p2)
		{
			TProperty[] array = ReadArrayHelper(p1, p2);
			for (int i = 0; i < array.Length; i++)
			{
				ElementRead(p2, out array[i]);
			}
		}

		public override void WriteArray(TClass p1, NetDataWriter p2)
		{
			TProperty[] array = WriteArrayHelper(p1, p2);
			for (int i = 0; i < array.Length; i++)
			{
				ElementWrite(p2, ref array[i]);
			}
		}
	}

	private sealed class FastCallStatic<TClass, TProperty> : FastCallSpecific<TClass, TProperty>
	{
		private readonly Action<NetDataWriter, TProperty> _writer;

		private readonly Func<NetDataReader, TProperty> _reader;

		public FastCallStatic(Action<NetDataWriter, TProperty> p1, Func<NetDataReader, TProperty> p2)
		{
			_writer = p1;
			_reader = p2;
		}

		public override void Read(TClass p1, NetDataReader p2)
		{
			Setter(p1, _reader(p2));
		}

		public override void Write(TClass p1, NetDataWriter p2)
		{
			_writer(p2, Getter(p1));
		}

		public override void ReadList(TClass p1, NetDataReader p2)
		{
			List<TProperty> list = ReadListHelper(p1, p2, out var p3);
			int count = list.Count;
			for (int i = 0; i < p3; i++)
			{
				if (i < count)
				{
					list.set_Item(i, _reader(p2));
				}
				else
				{
					list.Add(_reader(p2));
				}
			}
			if (p3 < count)
			{
				list.RemoveRange(p3, count - p3);
			}
		}

		public override void WriteList(TClass p1, NetDataWriter p2)
		{
			List<TProperty> list = WriteListHelper(p1, p2, out var p3);
			for (int i = 0; i < p3; i++)
			{
				_writer(p2, list.get_Item(i));
			}
		}

		public override void ReadArray(TClass p1, NetDataReader p2)
		{
			TProperty[] array = ReadArrayHelper(p1, p2);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i] = _reader(p2);
			}
		}

		public override void WriteArray(TClass p1, NetDataWriter p2)
		{
			TProperty[] array = WriteArrayHelper(p1, p2);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				_writer(p2, array[i]);
			}
		}
	}

	private sealed class FastCallStruct<TClass, TProperty> : FastCallSpecific<TClass, TProperty> where TProperty : struct, INetSerializable
	{
		private TProperty _p;

		public override void Read(TClass p1, NetDataReader p2)
		{
			_p.Deserialize(p2);
			Setter(p1, _p);
		}

		public override void Write(TClass p1, NetDataWriter p2)
		{
			_p = Getter(p1);
			_p.Serialize(p2);
		}

		public override void ReadList(TClass p1, NetDataReader p2)
		{
			List<TProperty> list = ReadListHelper(p1, p2, out var p3);
			int count = list.Count;
			for (int i = 0; i < p3; i++)
			{
				TProperty val = default;
				val.Deserialize(p2);
				if (i < count)
				{
					list.set_Item(i, val);
				}
				else
				{
					list.Add(val);
				}
			}
			if (p3 < count)
			{
				list.RemoveRange(p3, count - p3);
			}
		}

		public override void WriteList(TClass p1, NetDataWriter p2)
		{
			List<TProperty> list = WriteListHelper(p1, p2, out var p3);
			for (int i = 0; i < p3; i++)
			{
				list.get_Item(i).Serialize(p2);
			}
		}

		public override void ReadArray(TClass p1, NetDataReader p2)
		{
			TProperty[] array = ReadArrayHelper(p1, p2);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Deserialize(p2);
			}
		}

		public override void WriteArray(TClass p1, NetDataWriter p2)
		{
			TProperty[] array = WriteArrayHelper(p1, p2);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Serialize(p2);
			}
		}
	}

	private sealed class FastCallClass<TClass, TProperty> : FastCallSpecific<TClass, TProperty> where TProperty : class, INetSerializable
	{
		private readonly Func<TProperty> _constructor;

		public FastCallClass(Func<TProperty> p1)
		{
			_constructor = p1;
		}

		public override void Read(TClass p1, NetDataReader p2)
		{
			TProperty val = _constructor();
			val.Deserialize(p2);
			Setter(p1, val);
		}

		public override void Write(TClass p1, NetDataWriter p2)
		{
			Getter(p1)?.Serialize(p2);
		}

		public override void ReadList(TClass p1, NetDataReader p2)
		{
			List<TProperty> list = ReadListHelper(p1, p2, out var p3);
			int count = list.Count;
			for (int i = 0; i < p3; i++)
			{
				if (i < count)
				{
					list.get_Item(i).Deserialize(p2);
					continue;
				}
				TProperty val = _constructor();
				val.Deserialize(p2);
				list.Add(val);
			}
			if (p3 < count)
			{
				list.RemoveRange(p3, count - p3);
			}
		}

		public override void WriteList(TClass p1, NetDataWriter p2)
		{
			List<TProperty> list = WriteListHelper(p1, p2, out var p3);
			for (int i = 0; i < p3; i++)
			{
				list.get_Item(i).Serialize(p2);
			}
		}

		public override void ReadArray(TClass p1, NetDataReader p2)
		{
			TProperty[] array = ReadArrayHelper(p1, p2);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i] = _constructor();
				array[i].Deserialize(p2);
			}
		}

		public override void WriteArray(TClass p1, NetDataWriter p2)
		{
			TProperty[] array = WriteArrayHelper(p1, p2);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Serialize(p2);
			}
		}
	}

	private class IntSerializer<T> : FastCallSpecific<T, int>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetInt());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetIntArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class UIntSerializer<T> : FastCallSpecific<T, uint>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetUInt());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetUIntArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class ShortSerializer<T> : FastCallSpecific<T, short>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetShort());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetShortArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class UShortSerializer<T> : FastCallSpecific<T, ushort>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetUShort());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetUShortArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class LongSerializer<T> : FastCallSpecific<T, long>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetLong());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetLongArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class ULongSerializer<T> : FastCallSpecific<T, ulong>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetULong());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetULongArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class ByteSerializer<T> : FastCallSpecific<T, byte>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetByte());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetBytesWithLength());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutBytesWithLength(GetterArr(p1));
		}
	}

	private class SByteSerializer<T> : FastCallSpecific<T, sbyte>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetSByte());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetSBytesWithLength());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutSBytesWithLength(GetterArr(p1));
		}
	}

	private class FloatSerializer<T> : FastCallSpecific<T, float>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetFloat());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetFloatArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class DoubleSerializer<T> : FastCallSpecific<T, double>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetDouble());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetDoubleArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class BoolSerializer<T> : FastCallSpecific<T, bool>
	{
		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetBool());
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetBoolArray());
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1));
		}
	}

	private class CharSerializer<T> : FastCallSpecificAuto<T, char>
	{
		protected override void ElementWrite(NetDataWriter p1, ref char p2)
		{
			p1.Put(p2);
		}

		protected override void ElementRead(NetDataReader p1, out char p2)
		{
			p2 = p1.GetChar();
		}
	}

	private class IPEndPointSerializer<T> : FastCallSpecificAuto<T, IPEndPoint>
	{
		protected override void ElementWrite(NetDataWriter p1, ref IPEndPoint p2)
		{
			p1.Put(p2);
		}

		protected override void ElementRead(NetDataReader p1, out IPEndPoint p2)
		{
			p2 = p1.GetNetEndPoint();
		}
	}

	private class StringSerializer<T> : FastCallSpecific<T, string>
	{
		private readonly int _maxLength;

		public StringSerializer(int p1)
		{
			_maxLength = ((p1 > 0) ? p1 : 32767);
		}

		public override void Read(T p1, NetDataReader p2)
		{
			Setter(p1, p2.GetString(_maxLength));
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put(Getter(p1), _maxLength);
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			SetterArr(p1, p2.GetStringArray(_maxLength));
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			p2.PutArray(GetterArr(p1), _maxLength);
		}
	}

	private class EnumByteSerializer<T> : FastCall<T>
	{
		protected readonly PropertyInfo Property;

		protected readonly Type PropertyType;

		public EnumByteSerializer(PropertyInfo p1, Type p2)
		{
			Property = p1;
			PropertyType = p2;
		}

		public override void Read(T p1, NetDataReader p2)
		{
			Property.SetValue(p1, Enum.ToObject(PropertyType, p2.GetByte()), null);
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put((byte)Property.GetValue(p1, null));
		}

		public override void ReadArray(T p1, NetDataReader p2)
		{
			throw new InvalidTypeException("Unsupported type: Enum[]");
		}

		public override void WriteArray(T p1, NetDataWriter p2)
		{
			throw new InvalidTypeException("Unsupported type: Enum[]");
		}

		public override void ReadList(T p1, NetDataReader p2)
		{
			throw new InvalidTypeException("Unsupported type: List<Enum>");
		}

		public override void WriteList(T p1, NetDataWriter p2)
		{
			throw new InvalidTypeException("Unsupported type: List<Enum>");
		}
	}

	private class EnumIntSerializer<T> : EnumByteSerializer<T>
	{
		public EnumIntSerializer(PropertyInfo p1, Type p2)
			: base(p1, p2)
		{
		}

		public override void Read(T p1, NetDataReader p2)
		{
			Property.SetValue(p1, Enum.ToObject(PropertyType, p2.GetInt()), null);
		}

		public override void Write(T p1, NetDataWriter p2)
		{
			p2.Put((int)Property.GetValue(p1, null));
		}
	}

	private sealed class ClassInfo<T>
	{
		public static ClassInfo<T> Instance;

		private readonly FastCall<T>[] _serializers;

		private readonly int _membersCount;

		public ClassInfo(List<FastCall<T>> p1)
		{
			_membersCount = p1.Count;
			_serializers = p1.ToArray();
		}

		public void Write(T p1, NetDataWriter p2)
		{
			for (int i = 0; i < _membersCount; i++)
			{
				FastCall<T> fastCall = _serializers[i];
				if (fastCall.Type == CallType.Basic)
				{
					fastCall.Write(p1, p2);
				}
				else if (fastCall.Type == CallType.Array)
				{
					fastCall.WriteArray(p1, p2);
				}
				else
				{
					fastCall.WriteList(p1, p2);
				}
			}
		}

		public void Read(T p1, NetDataReader p2)
		{
			for (int i = 0; i < _membersCount; i++)
			{
				FastCall<T> fastCall = _serializers[i];
				if (fastCall.Type == CallType.Basic)
				{
					fastCall.Read(p1, p2);
				}
				else if (fastCall.Type == CallType.Array)
				{
					fastCall.ReadArray(p1, p2);
				}
				else
				{
					fastCall.ReadList(p1, p2);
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

		public CustomTypeClass(Func<TProperty> p1)
		{
			_constructor = p1;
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

		public CustomTypeStatic(Action<NetDataWriter, TProperty> p1, Func<NetDataReader, TProperty> p2)
		{
			_writer = p1;
			_reader = p2;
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

	public void RegisterNestedType<T>(Func<T> p1) where T : class, INetSerializable
	{
		_registeredTypes.Add(typeof(T), new CustomTypeClass<T>(p1));
	}

	public void RegisterNestedType<T>(Action<NetDataWriter, T> p1, Func<NetDataReader, T> p2)
	{
		_registeredTypes.Add(typeof(T), new CustomTypeStatic<T>(p1, p2));
	}

	public NetSerializer()
		: this(0)
	{
	}

	public NetSerializer(int p1)
	{
		_maxStringLength = p1;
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
			CallType p = (propertyType.IsArray ? CallType.Array : CallType.Basic);
			if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
			{
				type = propertyType.GetGenericArguments()[0];
				p = CallType.List;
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
				fastCall.Init(getMethod, setMethod, p);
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

	public T Deserialize<T>(NetDataReader p1) where T : class, new()
	{
		ClassInfo<T> classInfo = RegisterInternal<T>();
		T val = new T();
		try
		{
			classInfo.Read(val, p1);
			return val;
		}
		catch
		{
			return null;
		}
	}

	public bool Deserialize<T>(NetDataReader p1, T p2) where T : class, new()
	{
		ClassInfo<T> classInfo = RegisterInternal<T>();
		try
		{
			classInfo.Read(p2, p1);
		}
		catch
		{
			return false;
		}
		return true;
	}

	public void Serialize<T>(NetDataWriter p1, T p2) where T : class, new()
	{
		RegisterInternal<T>().Write(p2, p1);
	}

	public byte[] Serialize<T>(T p1) where T : class, new()
	{
		if (_writer == null)
		{
			_writer = new NetDataWriter();
		}
		_writer.Reset();
		Serialize(_writer, p1);
		return _writer.CopyData();
	}
}

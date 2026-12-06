using System;
using System.Collections.Generic;

namespace behaviac;

public class ComparerRegister
{
	private static Dictionary<Type, ICompareValue> ms_valueComparers;

	private static void Register()
	{
		CompareValueBool value = new CompareValueBool();
		ms_valueComparers.Add(typeof(bool), value);
		CompareValueInt value2 = new CompareValueInt();
		ms_valueComparers.Add(typeof(int), value2);
		CompareValueLong value3 = new CompareValueLong();
		ms_valueComparers.Add(typeof(long), value3);
		CompareValueShort value4 = new CompareValueShort();
		ms_valueComparers.Add(typeof(short), value4);
		CompareValueByte value5 = new CompareValueByte();
		ms_valueComparers.Add(typeof(sbyte), value5);
		CompareValueUInt value6 = new CompareValueUInt();
		ms_valueComparers.Add(typeof(uint), value6);
		CompareValueULong value7 = new CompareValueULong();
		ms_valueComparers.Add(typeof(ulong), value7);
		CompareValueUShort value8 = new CompareValueUShort();
		ms_valueComparers.Add(typeof(ushort), value8);
		CompareValueUByte value9 = new CompareValueUByte();
		ms_valueComparers.Add(typeof(byte), value9);
		CompareValueChar value10 = new CompareValueChar();
		ms_valueComparers.Add(typeof(char), value10);
		CompareValueFloat value11 = new CompareValueFloat();
		ms_valueComparers.Add(typeof(float), value11);
		CompareValueDouble value12 = new CompareValueDouble();
		ms_valueComparers.Add(typeof(double), value12);
		CompareValueString value13 = new CompareValueString();
		ms_valueComparers.Add(typeof(string), value13);
		CompareValueObject value14 = new CompareValueObject();
		ms_valueComparers.Add(typeof(object), value14);
	}

	public static void Init()
	{
		if (ms_valueComparers == null)
		{
			ms_valueComparers = new Dictionary<Type, ICompareValue>();
			Register();
		}
	}

	public static void Cleanup()
	{
		ms_valueComparers.Clear();
		ms_valueComparers = null;
	}

	public static void RegisterType<T, TCOMPARER>() where TCOMPARER : ICompareValue, new()
	{
		TCOMPARER val = new TCOMPARER();
		ms_valueComparers.Add(typeof(T), val);
	}

	public static ICompareValue<T> Get<T>()
	{
		Type typeFromHandle = typeof(T);
		if (ms_valueComparers.ContainsKey(typeFromHandle))
		{
			return (ICompareValue<T>)ms_valueComparers.get_Item(typeFromHandle);
		}
		return null;
	}

	public static ICompareValue Get(Type type)
	{
		if (ms_valueComparers.ContainsKey(type))
		{
			return ms_valueComparers.get_Item(type);
		}
		return null;
	}
}

using System;
using System.Collections.Generic;

namespace behaviac;

public class ComparerRegister
{
	private static Dictionary<Type, ICompareValue> _0024Je;

	private static void _0024Fc()
	{
		CompareValueBool value = new CompareValueBool();
		_0024Je.Add(typeof(bool), value);
		CompareValueInt value2 = new CompareValueInt();
		_0024Je.Add(typeof(int), value2);
		CompareValueLong value3 = new CompareValueLong();
		_0024Je.Add(typeof(long), value3);
		CompareValueShort value4 = new CompareValueShort();
		_0024Je.Add(typeof(short), value4);
		CompareValueByte value5 = new CompareValueByte();
		_0024Je.Add(typeof(sbyte), value5);
		CompareValueUInt value6 = new CompareValueUInt();
		_0024Je.Add(typeof(uint), value6);
		CompareValueULong value7 = new CompareValueULong();
		_0024Je.Add(typeof(ulong), value7);
		CompareValueUShort value8 = new CompareValueUShort();
		_0024Je.Add(typeof(ushort), value8);
		CompareValueUByte value9 = new CompareValueUByte();
		_0024Je.Add(typeof(byte), value9);
		CompareValueChar value10 = new CompareValueChar();
		_0024Je.Add(typeof(char), value10);
		CompareValueFloat value11 = new CompareValueFloat();
		_0024Je.Add(typeof(float), value11);
		CompareValueDouble value12 = new CompareValueDouble();
		_0024Je.Add(typeof(double), value12);
		CompareValueString value13 = new CompareValueString();
		_0024Je.Add(typeof(string), value13);
		CompareValueObject value14 = new CompareValueObject();
		_0024Je.Add(typeof(object), value14);
	}

	public static void _0024gc()
	{
		if (_0024Je == null)
		{
			_0024Je = new Dictionary<Type, ICompareValue>();
			_0024Fc();
		}
	}

	public static void _0024Gc()
	{
		_0024Je.Clear();
		_0024Je = null;
	}

	public static void _0024hc<T, TCOMPARER>() where TCOMPARER : ICompareValue, new()
	{
		TCOMPARER val = new TCOMPARER();
		_0024Je.Add(typeof(T), val);
	}

	public static ICompareValue<T> _0024Hc<T>()
	{
		Type typeFromHandle = typeof(T);
		if (_0024Je.ContainsKey(typeFromHandle))
		{
			return (ICompareValue<T>)_0024Je.get_Item(typeFromHandle);
		}
		return null;
	}

	public static ICompareValue _0024ic(Type p1)
	{
		if (_0024Je.ContainsKey(p1))
		{
			return _0024Je.get_Item(p1);
		}
		return null;
	}
}

using System;
using System.Collections.Generic;

namespace behaviac;

public class ComputerRegister
{
	private static Dictionary<Type, IComputeValue> _0024ke;

	private static void _0024Ic()
	{
		ComputeValueInt value = new ComputeValueInt();
		_0024ke.Add(typeof(int), value);
		ComputeValueLong value2 = new ComputeValueLong();
		_0024ke.Add(typeof(long), value2);
		ComputeValueShort value3 = new ComputeValueShort();
		_0024ke.Add(typeof(short), value3);
		ComputeValueByte value4 = new ComputeValueByte();
		_0024ke.Add(typeof(sbyte), value4);
		ComputeValueUInt value5 = new ComputeValueUInt();
		_0024ke.Add(typeof(uint), value5);
		ComputeValueULong value6 = new ComputeValueULong();
		_0024ke.Add(typeof(ulong), value6);
		ComputeValueUShort value7 = new ComputeValueUShort();
		_0024ke.Add(typeof(ushort), value7);
		ComputeValueUByte value8 = new ComputeValueUByte();
		_0024ke.Add(typeof(byte), value8);
		ComputeValueFloat value9 = new ComputeValueFloat();
		_0024ke.Add(typeof(float), value9);
		ComputeValueDouble value10 = new ComputeValueDouble();
		_0024ke.Add(typeof(double), value10);
	}

	public static void _0024jc()
	{
		if (_0024ke == null)
		{
			_0024ke = new Dictionary<Type, IComputeValue>();
			_0024Ic();
		}
	}

	public static void _0024Jc()
	{
		_0024ke.Clear();
		_0024ke = null;
	}

	public static IComputeValue<T> _0024kc<T>()
	{
		Type typeFromHandle = typeof(T);
		if (_0024ke.ContainsKey(typeFromHandle))
		{
			return (IComputeValue<T>)_0024ke.get_Item(typeFromHandle);
		}
		return null;
	}
}

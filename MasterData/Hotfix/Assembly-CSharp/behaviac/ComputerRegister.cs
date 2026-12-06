using System;
using System.Collections.Generic;

namespace behaviac;

public class ComputerRegister
{
	private static Dictionary<Type, IComputeValue> ms_valueComputers;

	private static void Register()
	{
		ComputeValueInt value = new ComputeValueInt();
		ms_valueComputers.Add(typeof(int), value);
		ComputeValueLong value2 = new ComputeValueLong();
		ms_valueComputers.Add(typeof(long), value2);
		ComputeValueShort value3 = new ComputeValueShort();
		ms_valueComputers.Add(typeof(short), value3);
		ComputeValueByte value4 = new ComputeValueByte();
		ms_valueComputers.Add(typeof(sbyte), value4);
		ComputeValueUInt value5 = new ComputeValueUInt();
		ms_valueComputers.Add(typeof(uint), value5);
		ComputeValueULong value6 = new ComputeValueULong();
		ms_valueComputers.Add(typeof(ulong), value6);
		ComputeValueUShort value7 = new ComputeValueUShort();
		ms_valueComputers.Add(typeof(ushort), value7);
		ComputeValueUByte value8 = new ComputeValueUByte();
		ms_valueComputers.Add(typeof(byte), value8);
		ComputeValueFloat value9 = new ComputeValueFloat();
		ms_valueComputers.Add(typeof(float), value9);
		ComputeValueDouble value10 = new ComputeValueDouble();
		ms_valueComputers.Add(typeof(double), value10);
	}

	public static void Init()
	{
		if (ms_valueComputers == null)
		{
			ms_valueComputers = new Dictionary<Type, IComputeValue>();
			Register();
		}
	}

	public static void Cleanup()
	{
		ms_valueComputers.Clear();
		ms_valueComputers = null;
	}

	public static IComputeValue<T> Get<T>()
	{
		Type typeFromHandle = typeof(T);
		if (ms_valueComputers.ContainsKey(typeFromHandle))
		{
			return (IComputeValue<T>)ms_valueComputers.get_Item(typeFromHandle);
		}
		return null;
	}
}

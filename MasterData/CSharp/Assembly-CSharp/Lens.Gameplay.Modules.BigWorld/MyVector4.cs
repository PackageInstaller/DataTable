using System;
using System.Runtime.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct MyVector4 : ISerializable
{
	public MyFloat x;

	public MyFloat y;

	public MyFloat z;

	public MyFloat w;

	public MyVector4(SerializationInfo info, StreamingContext ctxt)
	{
		SerializationInfoEnumerator enumerator = info.GetEnumerator();
		x = MyFloat.Zero;
		y = MyFloat.Zero;
		z = MyFloat.Zero;
		w = MyFloat.Zero;
		int num = 0;
		for (int i = 0; i < 10; i++)
		{
			if (!enumerator.MoveNext())
			{
				break;
			}
			if (enumerator.Name == "_x")
			{
				x = new MyFloat(isRaw: true, (long)enumerator.Value * MyFloat.One._serializedValue / 1000);
				num++;
			}
			else if (enumerator.Name == "_y")
			{
				y = new MyFloat(isRaw: true, (long)enumerator.Value * MyFloat.One._serializedValue / 1000);
				num++;
			}
			if (enumerator.Name == "_z")
			{
				z = new MyFloat(isRaw: true, (long)enumerator.Value * MyFloat.One._serializedValue / 1000);
				num++;
			}
			if (enumerator.Name == "_w")
			{
				w = new MyFloat(isRaw: true, (long)enumerator.Value * MyFloat.One._serializedValue / 1000);
				num++;
			}
			if (num >= 4)
			{
				return;
			}
		}
		x = (MyFloat)info.GetValue("x", typeof(MyFloat));
		y = (MyFloat)info.GetValue("y", typeof(MyFloat));
		z = (MyFloat)info.GetValue("z", typeof(MyFloat));
		w = (MyFloat)info.GetValue("w", typeof(MyFloat));
	}

	public MyVector4(MyFloat x, MyFloat y, MyFloat z, MyFloat w)
	{
		this.x = x;
		this.y = y;
		this.z = z;
		this.w = w;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("x", x, typeof(MyFloat));
		info.AddValue("y", y, typeof(MyFloat));
		info.AddValue("z", z, typeof(MyFloat));
		info.AddValue("w", w, typeof(MyFloat));
	}

	public static implicit operator Vector4(MyVector4 value)
	{
		return new Vector4(value.x, value.y, value.z, value.w);
	}

	public static implicit operator MyVector4(Vector4 value)
	{
		return new MyVector4(value.x, value.y, value.z, value.w);
	}
}

using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Vector3POD : IPOD
{
	public static readonly Func<Vector3POD> FACTORY = () => new Vector3POD();

	public static Func<Vector3POD> DynamicFactory = FACTORY;

	public float x;

	public float y;

	public float z;

	public Vector3POD()
	{
	}

	public Vector3POD(float x, float y, float z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_float(x);
		_out.Write_float(y);
		_out.Write_float(z);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		x = _in.Read_float();
		if (_in.HasRemaining())
		{
			y = _in.Read_float();
			if (_in.HasRemaining())
			{
				z = _in.Read_float();
			}
		}
	}

	public Vector3POD Clone()
	{
		Vector3POD vector3POD = DynamicFactory();
		vector3POD.x = x;
		vector3POD.y = y;
		vector3POD.z = z;
		return vector3POD;
	}

	public void Clear()
	{
		x = 0f;
		y = 0f;
		z = 0f;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Vector3POD [");
		stringBuilder.Append("x=");
		stringBuilder.Append(x);
		stringBuilder.Append(", y=");
		stringBuilder.Append(y);
		stringBuilder.Append(", z=");
		stringBuilder.Append(z);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

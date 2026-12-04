using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Vector2POD : IPOD
{
	public static readonly Func<Vector2POD> FACTORY = () => new Vector2POD();

	public static Func<Vector2POD> DynamicFactory = FACTORY;

	public float x;

	public float y;

	public Vector2POD()
	{
	}

	public Vector2POD(float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_float(x);
		_out.Write_float(y);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			x = _in.Read_float();
			if (_in.HasRemaining())
			{
				y = _in.Read_float();
			}
		}
	}

	public Vector2POD Clone()
	{
		Vector2POD vector2POD = DynamicFactory();
		vector2POD.x = x;
		vector2POD.y = y;
		return vector2POD;
	}

	public void Clear()
	{
		x = 0f;
		y = 0f;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Vector2POD [");
		stringBuilder.Append("x=");
		stringBuilder.Append(x);
		stringBuilder.Append(", y=");
		stringBuilder.Append(y);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

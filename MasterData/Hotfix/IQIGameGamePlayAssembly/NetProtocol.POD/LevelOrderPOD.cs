using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelOrderPOD : IPOD
{
	public static readonly Func<LevelOrderPOD> FACTORY = () => new LevelOrderPOD();

	public static Func<LevelOrderPOD> DynamicFactory = FACTORY;

	public int frame;

	public byte[] data;

	public LevelOrderPOD()
	{
	}

	public LevelOrderPOD(int frame, byte[] data)
	{
		this.frame = frame;
		this.data = data;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(frame);
		_out.Write_bytes(data);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			frame = _in.Read_int();
			if (_in.HasRemaining())
			{
				data = _in.Read_bytes();
			}
		}
	}

	public LevelOrderPOD Clone()
	{
		LevelOrderPOD levelOrderPOD = DynamicFactory();
		levelOrderPOD.frame = frame;
		if (data != null)
		{
			levelOrderPOD.data = (byte[])data.Clone();
		}
		return levelOrderPOD;
	}

	public void Clear()
	{
		frame = 0;
		data = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelOrderPOD [");
		stringBuilder.Append("frame=");
		stringBuilder.Append(frame);
		stringBuilder.Append(", data=");
		stringBuilder.Append(data);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

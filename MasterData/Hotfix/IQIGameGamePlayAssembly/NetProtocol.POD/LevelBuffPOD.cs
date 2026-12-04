using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelBuffPOD : IPOD
{
	public static readonly Func<LevelBuffPOD> FACTORY = () => new LevelBuffPOD();

	public static Func<LevelBuffPOD> DynamicFactory = FACTORY;

	public int cid;

	public int stack;

	public float leftSec;

	public LevelBuffPOD()
	{
	}

	public LevelBuffPOD(int cid, int stack, float leftSec)
	{
		this.cid = cid;
		this.stack = stack;
		this.leftSec = leftSec;
	}

	public void Serial(SOutputStream _out)
	{
		if (cid != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(cid);
		}
		if (stack != 0)
		{
			_out.WriteByte(2);
			_out.Write_int(stack);
		}
		if (leftSec != 0f)
		{
			_out.WriteByte(3);
			_out.Write_float(leftSec);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				cid = _in.Read_int();
				break;
			case 2:
				stack = _in.Read_int();
				break;
			case 3:
				leftSec = _in.Read_float();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public LevelBuffPOD Clone()
	{
		LevelBuffPOD levelBuffPOD = DynamicFactory();
		levelBuffPOD.cid = cid;
		levelBuffPOD.stack = stack;
		levelBuffPOD.leftSec = leftSec;
		return levelBuffPOD;
	}

	public void Clear()
	{
		cid = 0;
		stack = 0;
		leftSec = 0f;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelBuffPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", stack=");
		stringBuilder.Append(stack);
		stringBuilder.Append(", leftSec=");
		stringBuilder.Append(leftSec);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

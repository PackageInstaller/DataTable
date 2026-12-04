using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class GlobalBuffPOD : IPOD
{
	public static readonly Func<GlobalBuffPOD> FACTORY = () => new GlobalBuffPOD();

	public static Func<GlobalBuffPOD> DynamicFactory = FACTORY;

	public int cid;

	public int endTime;

	public GlobalBuffPOD()
	{
	}

	public GlobalBuffPOD(int cid, int endTime)
	{
		this.cid = cid;
		this.endTime = endTime;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_int(endTime);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			cid = _in.Read_int();
			if (_in.HasRemaining())
			{
				endTime = _in.Read_int();
			}
		}
	}

	public GlobalBuffPOD Clone()
	{
		GlobalBuffPOD globalBuffPOD = DynamicFactory();
		globalBuffPOD.cid = cid;
		globalBuffPOD.endTime = endTime;
		return globalBuffPOD;
	}

	public void Clear()
	{
		cid = 0;
		endTime = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GlobalBuffPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", endTime=");
		stringBuilder.Append(endTime);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

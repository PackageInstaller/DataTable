using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class HomeNPCPOD : IPOD
{
	public static readonly Func<HomeNPCPOD> FACTORY = () => new HomeNPCPOD();

	public static Func<HomeNPCPOD> DynamicFactory = FACTORY;

	public int id;

	public int cid;

	public int mood;

	public int floor;

	public HomeNPCPOD()
	{
	}

	public HomeNPCPOD(int id, int cid, int mood, int floor)
	{
		this.id = id;
		this.cid = cid;
		this.mood = mood;
		this.floor = floor;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(id);
		_out.Write_int(cid);
		_out.Write_int(mood);
		_out.Write_int(floor);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (_in.HasRemaining())
		{
			mood = _in.Read_int();
			if (_in.HasRemaining())
			{
				floor = _in.Read_int();
			}
		}
	}

	public HomeNPCPOD Clone()
	{
		HomeNPCPOD homeNPCPOD = DynamicFactory();
		homeNPCPOD.id = id;
		homeNPCPOD.cid = cid;
		homeNPCPOD.mood = mood;
		homeNPCPOD.floor = floor;
		return homeNPCPOD;
	}

	public void Clear()
	{
		id = 0;
		cid = 0;
		mood = 0;
		floor = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HomeNPCPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", mood=");
		stringBuilder.Append(mood);
		stringBuilder.Append(", floor=");
		stringBuilder.Append(floor);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelBuffChangePOD : IPOD
{
	public static readonly Func<LevelBuffChangePOD> FACTORY = () => new LevelBuffChangePOD();

	public static Func<LevelBuffChangePOD> DynamicFactory = FACTORY;

	public int hostType;

	public long hostId;

	public int opType;

	public LevelBuffPOD addOrChangePOD;

	public int removeCid;

	public LevelBuffChangePOD()
	{
	}

	public LevelBuffChangePOD(int hostType, long hostId, int opType, LevelBuffPOD addOrChangePOD, int removeCid)
	{
		this.hostType = hostType;
		this.hostId = hostId;
		this.opType = opType;
		this.addOrChangePOD = addOrChangePOD;
		this.removeCid = removeCid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(hostType);
		_out.Write_long(hostId);
		_out.Write_int(opType);
		_out.Write_pod(addOrChangePOD);
		_out.Write_int(removeCid);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		hostType = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		hostId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		opType = _in.Read_int();
		if (_in.HasRemaining())
		{
			addOrChangePOD = _in.Read_pod(LevelBuffPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				removeCid = _in.Read_int();
			}
		}
	}

	public LevelBuffChangePOD Clone()
	{
		LevelBuffChangePOD levelBuffChangePOD = DynamicFactory();
		levelBuffChangePOD.hostType = hostType;
		levelBuffChangePOD.hostId = hostId;
		levelBuffChangePOD.opType = opType;
		if (addOrChangePOD != null)
		{
			levelBuffChangePOD.addOrChangePOD = addOrChangePOD.Clone();
		}
		levelBuffChangePOD.removeCid = removeCid;
		return levelBuffChangePOD;
	}

	public void Clear()
	{
		hostType = 0;
		hostId = 0L;
		opType = 0;
		addOrChangePOD = null;
		removeCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelBuffChangePOD [");
		stringBuilder.Append("hostType=");
		stringBuilder.Append(hostType);
		stringBuilder.Append(", hostId=");
		stringBuilder.Append(hostId);
		stringBuilder.Append(", opType=");
		stringBuilder.Append(opType);
		stringBuilder.Append(", addOrChangePOD=");
		stringBuilder.Append(addOrChangePOD);
		stringBuilder.Append(", removeCid=");
		stringBuilder.Append(removeCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

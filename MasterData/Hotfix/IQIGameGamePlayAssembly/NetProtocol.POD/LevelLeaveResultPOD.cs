using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelLeaveResultPOD : IPOD
{
	public static readonly Func<LevelLeaveResultPOD> FACTORY = () => new LevelLeaveResultPOD();

	public static Func<LevelLeaveResultPOD> DynamicFactory = FACTORY;

	public long id;

	public LevelLeaveResultPOD()
	{
	}

	public LevelLeaveResultPOD(long id)
	{
		this.id = id;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			id = _in.Read_long();
		}
	}

	public LevelLeaveResultPOD Clone()
	{
		LevelLeaveResultPOD levelLeaveResultPOD = DynamicFactory();
		levelLeaveResultPOD.id = id;
		return levelLeaveResultPOD;
	}

	public void Clear()
	{
		id = 0L;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelLeaveResultPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

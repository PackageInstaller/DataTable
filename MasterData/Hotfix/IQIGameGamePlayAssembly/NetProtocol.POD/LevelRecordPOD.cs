using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelRecordPOD : IPOD
{
	public static readonly Func<LevelRecordPOD> FACTORY = () => new LevelRecordPOD();

	public static Func<LevelRecordPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public LevelRecordPOD()
	{
	}

	public LevelRecordPOD(long id, int cid)
	{
		this.id = id;
		this.cid = cid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			id = _in.Read_long();
			if (_in.HasRemaining())
			{
				cid = _in.Read_int();
			}
		}
	}

	public LevelRecordPOD Clone()
	{
		LevelRecordPOD levelRecordPOD = DynamicFactory();
		levelRecordPOD.id = id;
		levelRecordPOD.cid = cid;
		return levelRecordPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelRecordPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

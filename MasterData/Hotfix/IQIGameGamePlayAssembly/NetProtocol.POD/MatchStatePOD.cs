using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MatchStatePOD : IPOD
{
	public static readonly Func<MatchStatePOD> FACTORY = () => new MatchStatePOD();

	public static Func<MatchStatePOD> DynamicFactory = FACTORY;

	public bool matching;

	public int remainSeconds;

	public int levelCid;

	public MatchStatePOD()
	{
	}

	public MatchStatePOD(bool matching, int remainSeconds, int levelCid)
	{
		this.matching = matching;
		this.remainSeconds = remainSeconds;
		this.levelCid = levelCid;
	}

	public void Serial(SOutputStream _out)
	{
		if (matching)
		{
			_out.WriteByte(1);
			_out.Write_boolean(matching);
		}
		if (remainSeconds != 0)
		{
			_out.WriteByte(2);
			_out.Write_int(remainSeconds);
		}
		if (levelCid != 0)
		{
			_out.WriteByte(3);
			_out.Write_int(levelCid);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				matching = _in.Read_boolean();
				break;
			case 2:
				remainSeconds = _in.Read_int();
				break;
			case 3:
				levelCid = _in.Read_int();
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public MatchStatePOD Clone()
	{
		MatchStatePOD matchStatePOD = DynamicFactory();
		matchStatePOD.matching = matching;
		matchStatePOD.remainSeconds = remainSeconds;
		matchStatePOD.levelCid = levelCid;
		return matchStatePOD;
	}

	public void Clear()
	{
		matching = false;
		remainSeconds = 0;
		levelCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchStatePOD [");
		stringBuilder.Append("matching=");
		stringBuilder.Append(matching);
		stringBuilder.Append(", remainSeconds=");
		stringBuilder.Append(remainSeconds);
		stringBuilder.Append(", levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

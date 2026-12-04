using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class MatchRequestPOD : IPOD
{
	public static readonly Func<MatchRequestPOD> FACTORY = () => new MatchRequestPOD();

	public static Func<MatchRequestPOD> DynamicFactory = FACTORY;

	public int levelCid;

	public MatchRequestPOD()
	{
	}

	public MatchRequestPOD(int levelCid)
	{
		this.levelCid = levelCid;
	}

	public void Serial(SOutputStream _out)
	{
		if (levelCid != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(levelCid);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			if (_in.ReadByte() == 1)
			{
				levelCid = _in.Read_int();
			}
			else
			{
				_in.SkipBinary();
			}
		}
	}

	public MatchRequestPOD Clone()
	{
		MatchRequestPOD matchRequestPOD = DynamicFactory();
		matchRequestPOD.levelCid = levelCid;
		return matchRequestPOD;
	}

	public void Clear()
	{
		levelCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MatchRequestPOD [");
		stringBuilder.Append("levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

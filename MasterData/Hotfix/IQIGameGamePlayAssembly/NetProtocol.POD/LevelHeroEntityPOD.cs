using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelHeroEntityPOD : IPOD
{
	public static readonly Func<LevelHeroEntityPOD> FACTORY = () => new LevelHeroEntityPOD();

	public static Func<LevelHeroEntityPOD> DynamicFactory = FACTORY;

	public long playerId;

	public LevelHeroEntityPOD()
	{
	}

	public LevelHeroEntityPOD(long playerId)
	{
		this.playerId = playerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(playerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			playerId = _in.Read_long();
		}
	}

	public LevelHeroEntityPOD Clone()
	{
		LevelHeroEntityPOD levelHeroEntityPOD = DynamicFactory();
		levelHeroEntityPOD.playerId = playerId;
		return levelHeroEntityPOD;
	}

	public void Clear()
	{
		playerId = 0L;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelHeroEntityPOD [");
		stringBuilder.Append("playerId=");
		stringBuilder.Append(playerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

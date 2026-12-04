using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class WorldBossDataPOD : IPOD
{
	public static readonly Func<WorldBossDataPOD> FACTORY = () => new WorldBossDataPOD();

	public static Func<WorldBossDataPOD> DynamicFactory = FACTORY;

	public int bossCid;

	public int affix;

	public int level;

	public WorldBossDataPOD()
	{
	}

	public WorldBossDataPOD(int bossCid, int affix, int level)
	{
		this.bossCid = bossCid;
		this.affix = affix;
		this.level = level;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(bossCid);
		_out.Write_int(affix);
		_out.Write_int(level);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		bossCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			affix = _in.Read_int();
			if (_in.HasRemaining())
			{
				level = _in.Read_int();
			}
		}
	}

	public WorldBossDataPOD Clone()
	{
		WorldBossDataPOD worldBossDataPOD = DynamicFactory();
		worldBossDataPOD.bossCid = bossCid;
		worldBossDataPOD.affix = affix;
		worldBossDataPOD.level = level;
		return worldBossDataPOD;
	}

	public void Clear()
	{
		bossCid = 0;
		affix = 0;
		level = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("WorldBossDataPOD [");
		stringBuilder.Append("bossCid=");
		stringBuilder.Append(bossCid);
		stringBuilder.Append(", affix=");
		stringBuilder.Append(affix);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

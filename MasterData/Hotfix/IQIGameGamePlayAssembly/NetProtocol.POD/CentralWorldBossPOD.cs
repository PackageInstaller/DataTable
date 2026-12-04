using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class CentralWorldBossPOD : IPOD
{
	public static readonly Func<CentralWorldBossPOD> FACTORY = () => new CentralWorldBossPOD();

	public static Func<CentralWorldBossPOD> DynamicFactory = FACTORY;

	public int bossCid;

	public int bossAffix;

	public CentralWorldBossPOD()
	{
	}

	public CentralWorldBossPOD(int bossCid, int bossAffix)
	{
		this.bossCid = bossCid;
		this.bossAffix = bossAffix;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(bossCid);
		_out.Write_int(bossAffix);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			bossCid = _in.Read_int();
			if (_in.HasRemaining())
			{
				bossAffix = _in.Read_int();
			}
		}
	}

	public CentralWorldBossPOD Clone()
	{
		CentralWorldBossPOD centralWorldBossPOD = DynamicFactory();
		centralWorldBossPOD.bossCid = bossCid;
		centralWorldBossPOD.bossAffix = bossAffix;
		return centralWorldBossPOD;
	}

	public void Clear()
	{
		bossCid = 0;
		bossAffix = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CentralWorldBossPOD [");
		stringBuilder.Append("bossCid=");
		stringBuilder.Append(bossCid);
		stringBuilder.Append(", bossAffix=");
		stringBuilder.Append(bossAffix);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

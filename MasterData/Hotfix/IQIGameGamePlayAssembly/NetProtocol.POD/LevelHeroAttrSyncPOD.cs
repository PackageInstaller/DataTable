using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelHeroAttrSyncPOD : IPOD
{
	public static readonly Func<LevelHeroAttrSyncPOD> FACTORY = () => new LevelHeroAttrSyncPOD();

	public static Func<LevelHeroAttrSyncPOD> DynamicFactory = FACTORY;

	public long id;

	public int hp;

	public int sp;

	public LevelHeroAttrSyncPOD()
	{
	}

	public LevelHeroAttrSyncPOD(long id, int hp, int sp)
	{
		this.id = id;
		this.hp = hp;
		this.sp = sp;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(hp);
		_out.Write_int(sp);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
		if (_in.HasRemaining())
		{
			hp = _in.Read_int();
			if (_in.HasRemaining())
			{
				sp = _in.Read_int();
			}
		}
	}

	public LevelHeroAttrSyncPOD Clone()
	{
		LevelHeroAttrSyncPOD levelHeroAttrSyncPOD = DynamicFactory();
		levelHeroAttrSyncPOD.id = id;
		levelHeroAttrSyncPOD.hp = hp;
		levelHeroAttrSyncPOD.sp = sp;
		return levelHeroAttrSyncPOD;
	}

	public void Clear()
	{
		id = 0L;
		hp = 0;
		sp = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelHeroAttrSyncPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", hp=");
		stringBuilder.Append(hp);
		stringBuilder.Append(", sp=");
		stringBuilder.Append(sp);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

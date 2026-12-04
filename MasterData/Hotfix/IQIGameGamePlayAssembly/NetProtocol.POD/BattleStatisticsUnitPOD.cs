using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleStatisticsUnitPOD : IPOD
{
	public static readonly Func<BattleStatisticsUnitPOD> FACTORY = () => new BattleStatisticsUnitPOD();

	public static Func<BattleStatisticsUnitPOD> DynamicFactory = FACTORY;

	public int cid;

	public int skinCid;

	public int hp;

	public int sp;

	public int maxHp;

	public int maxSp;

	public int damage;

	public int cure;

	public int hurt;

	public bool isMvp;

	public BattleStatisticsUnitPOD()
	{
	}

	public BattleStatisticsUnitPOD(int cid, int skinCid, int hp, int sp, int maxHp, int maxSp, int damage, int cure, int hurt, bool isMvp)
	{
		this.cid = cid;
		this.skinCid = skinCid;
		this.hp = hp;
		this.sp = sp;
		this.maxHp = maxHp;
		this.maxSp = maxSp;
		this.damage = damage;
		this.cure = cure;
		this.hurt = hurt;
		this.isMvp = isMvp;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(cid);
		_out.Write_int(skinCid);
		_out.Write_int(hp);
		_out.Write_int(sp);
		_out.Write_int(maxHp);
		_out.Write_int(maxSp);
		_out.Write_int(damage);
		_out.Write_int(cure);
		_out.Write_int(hurt);
		_out.Write_boolean(isMvp);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		skinCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		hp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		sp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		maxHp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		maxSp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		damage = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		cure = _in.Read_int();
		if (_in.HasRemaining())
		{
			hurt = _in.Read_int();
			if (_in.HasRemaining())
			{
				isMvp = _in.Read_boolean();
			}
		}
	}

	public BattleStatisticsUnitPOD Clone()
	{
		BattleStatisticsUnitPOD battleStatisticsUnitPOD = DynamicFactory();
		battleStatisticsUnitPOD.cid = cid;
		battleStatisticsUnitPOD.skinCid = skinCid;
		battleStatisticsUnitPOD.hp = hp;
		battleStatisticsUnitPOD.sp = sp;
		battleStatisticsUnitPOD.maxHp = maxHp;
		battleStatisticsUnitPOD.maxSp = maxSp;
		battleStatisticsUnitPOD.damage = damage;
		battleStatisticsUnitPOD.cure = cure;
		battleStatisticsUnitPOD.hurt = hurt;
		battleStatisticsUnitPOD.isMvp = isMvp;
		return battleStatisticsUnitPOD;
	}

	public void Clear()
	{
		cid = 0;
		skinCid = 0;
		hp = 0;
		sp = 0;
		maxHp = 0;
		maxSp = 0;
		damage = 0;
		cure = 0;
		hurt = 0;
		isMvp = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleStatisticsUnitPOD [");
		stringBuilder.Append("cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", skinCid=");
		stringBuilder.Append(skinCid);
		stringBuilder.Append(", hp=");
		stringBuilder.Append(hp);
		stringBuilder.Append(", sp=");
		stringBuilder.Append(sp);
		stringBuilder.Append(", maxHp=");
		stringBuilder.Append(maxHp);
		stringBuilder.Append(", maxSp=");
		stringBuilder.Append(maxSp);
		stringBuilder.Append(", damage=");
		stringBuilder.Append(damage);
		stringBuilder.Append(", cure=");
		stringBuilder.Append(cure);
		stringBuilder.Append(", hurt=");
		stringBuilder.Append(hurt);
		stringBuilder.Append(", isMvp=");
		stringBuilder.Append(isMvp);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

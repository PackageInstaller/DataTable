using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class LevelHeroPOD : IPOD
{
	public static readonly Func<LevelHeroPOD> FACTORY = () => new LevelHeroPOD();

	public static Func<LevelHeroPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public int skinCid;

	public int awakenLv;

	public int level;

	public int exp;

	public int star;

	private List<LevelBuffPOD> m_buffs;

	public int hp;

	public int sp;

	public int maxHp;

	public int maxSp;

	public int fateTrajectory;

	public int isBench;

	public List<LevelBuffPOD> buffs
	{
		get
		{
			if (m_buffs == null)
			{
				m_buffs = new List<LevelBuffPOD>();
			}
			return m_buffs;
		}
		private set
		{
			m_buffs = value;
		}
	}

	public List<LevelBuffPOD> unsafe_buffs
	{
		get
		{
			return m_buffs;
		}
		set
		{
			m_buffs = value;
		}
	}

	public LevelHeroPOD()
	{
	}

	public LevelHeroPOD(long id, int cid, int skinCid, int awakenLv, int level, int exp, int star, List<LevelBuffPOD> buffs, int hp, int sp, int maxHp, int maxSp, int fateTrajectory, int isBench)
	{
		this.id = id;
		this.cid = cid;
		this.skinCid = skinCid;
		this.awakenLv = awakenLv;
		this.level = level;
		this.exp = exp;
		this.star = star;
		m_buffs = buffs;
		this.hp = hp;
		this.sp = sp;
		this.maxHp = maxHp;
		this.maxSp = maxSp;
		this.fateTrajectory = fateTrajectory;
		this.isBench = isBench;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_int(skinCid);
		_out.Write_int(awakenLv);
		_out.Write_int(level);
		_out.Write_int(exp);
		_out.Write_int(star);
		_out.Write_list_pod(m_buffs);
		_out.Write_int(hp);
		_out.Write_int(sp);
		_out.Write_int(maxHp);
		_out.Write_int(maxSp);
		_out.Write_int(fateTrajectory);
		_out.Write_int(isBench);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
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
		awakenLv = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		level = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		exp = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		star = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_buffs = _in.Read_list_pod(LevelBuffPOD.DynamicFactory);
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
		if (_in.HasRemaining())
		{
			fateTrajectory = _in.Read_int();
			if (_in.HasRemaining())
			{
				isBench = _in.Read_int();
			}
		}
	}

	public LevelHeroPOD Clone()
	{
		LevelHeroPOD levelHeroPOD = DynamicFactory();
		levelHeroPOD.id = id;
		levelHeroPOD.cid = cid;
		levelHeroPOD.skinCid = skinCid;
		levelHeroPOD.awakenLv = awakenLv;
		levelHeroPOD.level = level;
		levelHeroPOD.exp = exp;
		levelHeroPOD.star = star;
		if (m_buffs != null)
		{
			levelHeroPOD.m_buffs = m_buffs.ConvertAll((LevelBuffPOD o) => o?.Clone());
		}
		levelHeroPOD.hp = hp;
		levelHeroPOD.sp = sp;
		levelHeroPOD.maxHp = maxHp;
		levelHeroPOD.maxSp = maxSp;
		levelHeroPOD.fateTrajectory = fateTrajectory;
		levelHeroPOD.isBench = isBench;
		return levelHeroPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		skinCid = 0;
		awakenLv = 0;
		level = 0;
		exp = 0;
		star = 0;
		m_buffs = null;
		hp = 0;
		sp = 0;
		maxHp = 0;
		maxSp = 0;
		fateTrajectory = 0;
		isBench = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelHeroPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", skinCid=");
		stringBuilder.Append(skinCid);
		stringBuilder.Append(", awakenLv=");
		stringBuilder.Append(awakenLv);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", star=");
		stringBuilder.Append(star);
		stringBuilder.Append(", buffs=");
		stringBuilder.Append(ListExtensions.ToString(m_buffs));
		stringBuilder.Append(", hp=");
		stringBuilder.Append(hp);
		stringBuilder.Append(", sp=");
		stringBuilder.Append(sp);
		stringBuilder.Append(", maxHp=");
		stringBuilder.Append(maxHp);
		stringBuilder.Append(", maxSp=");
		stringBuilder.Append(maxSp);
		stringBuilder.Append(", fateTrajectory=");
		stringBuilder.Append(fateTrajectory);
		stringBuilder.Append(", isBench=");
		stringBuilder.Append(isBench);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class HeroPOD : IPOD
{
	public static readonly Func<HeroPOD> FACTORY = () => new HeroPOD();

	public static Func<HeroPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public int awakenLevel;

	public int level;

	public int exp;

	public int star;

	public int skinCid;

	private Dictionary<int, int> m_skills;

	public int[] attrs;

	private Dictionary<int, long> m_equips;

	private Dictionary<int, int> m_extraSkills;

	public long petId;

	public int fateTrajectory;

	public int fightPower;

	private List<int> m_accessory;

	public Dictionary<int, int> skills
	{
		get
		{
			if (m_skills == null)
			{
				m_skills = new Dictionary<int, int>();
			}
			return m_skills;
		}
		private set
		{
			m_skills = value;
		}
	}

	public Dictionary<int, int> unsafe_skills
	{
		get
		{
			return m_skills;
		}
		set
		{
			m_skills = value;
		}
	}

	public Dictionary<int, long> equips
	{
		get
		{
			if (m_equips == null)
			{
				m_equips = new Dictionary<int, long>();
			}
			return m_equips;
		}
		private set
		{
			m_equips = value;
		}
	}

	public Dictionary<int, long> unsafe_equips
	{
		get
		{
			return m_equips;
		}
		set
		{
			m_equips = value;
		}
	}

	public Dictionary<int, int> extraSkills
	{
		get
		{
			if (m_extraSkills == null)
			{
				m_extraSkills = new Dictionary<int, int>();
			}
			return m_extraSkills;
		}
		private set
		{
			m_extraSkills = value;
		}
	}

	public Dictionary<int, int> unsafe_extraSkills
	{
		get
		{
			return m_extraSkills;
		}
		set
		{
			m_extraSkills = value;
		}
	}

	public List<int> accessory
	{
		get
		{
			if (m_accessory == null)
			{
				m_accessory = new List<int>();
			}
			return m_accessory;
		}
		private set
		{
			m_accessory = value;
		}
	}

	public List<int> unsafe_accessory
	{
		get
		{
			return m_accessory;
		}
		set
		{
			m_accessory = value;
		}
	}

	public HeroPOD()
	{
	}

	public HeroPOD(long id, int cid, int awakenLevel, int level, int exp, int star, int skinCid, Dictionary<int, int> skills, int[] attrs, Dictionary<int, long> equips, Dictionary<int, int> extraSkills, long petId, int fateTrajectory, int fightPower, List<int> accessory)
	{
		this.id = id;
		this.cid = cid;
		this.awakenLevel = awakenLevel;
		this.level = level;
		this.exp = exp;
		this.star = star;
		this.skinCid = skinCid;
		m_skills = skills;
		this.attrs = attrs;
		m_equips = equips;
		m_extraSkills = extraSkills;
		this.petId = petId;
		this.fateTrajectory = fateTrajectory;
		this.fightPower = fightPower;
		m_accessory = accessory;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_int(awakenLevel);
		_out.Write_int(level);
		_out.Write_int(exp);
		_out.Write_int(star);
		_out.Write_int(skinCid);
		_out.Write_map_int_int(m_skills);
		_out.Write_intArr(attrs);
		_out.Write_map_int_long(m_equips);
		_out.Write_map_int_int(m_extraSkills);
		_out.Write_long(petId);
		_out.Write_int(fateTrajectory);
		_out.Write_int(fightPower);
		_out.Write_list_int(m_accessory);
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
		awakenLevel = _in.Read_int();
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
		skinCid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_skills = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		attrs = _in.Read_intArr();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_equips = _in.Read_map_int_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_extraSkills = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		petId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		fateTrajectory = _in.Read_int();
		if (_in.HasRemaining())
		{
			fightPower = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_accessory = _in.Read_list_int();
			}
		}
	}

	public HeroPOD Clone()
	{
		HeroPOD heroPOD = DynamicFactory();
		heroPOD.id = id;
		heroPOD.cid = cid;
		heroPOD.awakenLevel = awakenLevel;
		heroPOD.level = level;
		heroPOD.exp = exp;
		heroPOD.star = star;
		heroPOD.skinCid = skinCid;
		if (m_skills != null)
		{
			heroPOD.m_skills = new Dictionary<int, int>(m_skills);
		}
		if (attrs != null)
		{
			heroPOD.attrs = (int[])attrs.Clone();
		}
		if (m_equips != null)
		{
			heroPOD.m_equips = new Dictionary<int, long>(m_equips);
		}
		if (m_extraSkills != null)
		{
			heroPOD.m_extraSkills = new Dictionary<int, int>(m_extraSkills);
		}
		heroPOD.petId = petId;
		heroPOD.fateTrajectory = fateTrajectory;
		heroPOD.fightPower = fightPower;
		if (m_accessory != null)
		{
			heroPOD.m_accessory = new List<int>(m_accessory);
		}
		return heroPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		awakenLevel = 0;
		level = 0;
		exp = 0;
		star = 0;
		skinCid = 0;
		m_skills = null;
		attrs = null;
		m_equips = null;
		m_extraSkills = null;
		petId = 0L;
		fateTrajectory = 0;
		fightPower = 0;
		m_accessory = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HeroPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", awakenLevel=");
		stringBuilder.Append(awakenLevel);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", star=");
		stringBuilder.Append(star);
		stringBuilder.Append(", skinCid=");
		stringBuilder.Append(skinCid);
		stringBuilder.Append(", skills=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_skills));
		stringBuilder.Append(", attrs=");
		stringBuilder.Append(attrs);
		stringBuilder.Append(", equips=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_equips));
		stringBuilder.Append(", extraSkills=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_extraSkills));
		stringBuilder.Append(", petId=");
		stringBuilder.Append(petId);
		stringBuilder.Append(", fateTrajectory=");
		stringBuilder.Append(fateTrajectory);
		stringBuilder.Append(", fightPower=");
		stringBuilder.Append(fightPower);
		stringBuilder.Append(", accessory=");
		stringBuilder.Append(ListExtensions.ToString(m_accessory));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

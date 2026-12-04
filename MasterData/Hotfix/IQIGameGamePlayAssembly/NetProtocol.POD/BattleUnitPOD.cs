using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleUnitPOD : IPOD
{
	public static readonly Func<BattleUnitPOD> FACTORY = () => new BattleUnitPOD();

	public static Func<BattleUnitPOD> DynamicFactory = FACTORY;

	public long pid;

	public int configID;

	public int skinID;

	public int unitType;

	public int level;

	public int[] attrs;

	private Dictionary<int, int> m_skills;

	private List<int> m_initBuff;

	public int radius;

	public int formationIndex;

	public int weaknessPoint;

	public int weaknessType;

	public string ai;

	private List<int> m_flankAngle;

	private List<int> m_backAngle;

	public int pet;

	private Dictionary<int, long> m_equip;

	private List<int> m_accessory;

	public bool leader;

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

	public List<int> initBuff
	{
		get
		{
			if (m_initBuff == null)
			{
				m_initBuff = new List<int>();
			}
			return m_initBuff;
		}
		private set
		{
			m_initBuff = value;
		}
	}

	public List<int> unsafe_initBuff
	{
		get
		{
			return m_initBuff;
		}
		set
		{
			m_initBuff = value;
		}
	}

	public List<int> flankAngle
	{
		get
		{
			if (m_flankAngle == null)
			{
				m_flankAngle = new List<int>();
			}
			return m_flankAngle;
		}
		private set
		{
			m_flankAngle = value;
		}
	}

	public List<int> unsafe_flankAngle
	{
		get
		{
			return m_flankAngle;
		}
		set
		{
			m_flankAngle = value;
		}
	}

	public List<int> backAngle
	{
		get
		{
			if (m_backAngle == null)
			{
				m_backAngle = new List<int>();
			}
			return m_backAngle;
		}
		private set
		{
			m_backAngle = value;
		}
	}

	public List<int> unsafe_backAngle
	{
		get
		{
			return m_backAngle;
		}
		set
		{
			m_backAngle = value;
		}
	}

	public Dictionary<int, long> equip
	{
		get
		{
			if (m_equip == null)
			{
				m_equip = new Dictionary<int, long>();
			}
			return m_equip;
		}
		private set
		{
			m_equip = value;
		}
	}

	public Dictionary<int, long> unsafe_equip
	{
		get
		{
			return m_equip;
		}
		set
		{
			m_equip = value;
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

	public BattleUnitPOD()
	{
	}

	public BattleUnitPOD(long pid, int configID, int skinID, int unitType, int level, int[] attrs, Dictionary<int, int> skills, List<int> initBuff, int radius, int formationIndex, int weaknessPoint, int weaknessType, string ai, List<int> flankAngle, List<int> backAngle, int pet, Dictionary<int, long> equip, List<int> accessory, bool leader)
	{
		this.pid = pid;
		this.configID = configID;
		this.skinID = skinID;
		this.unitType = unitType;
		this.level = level;
		this.attrs = attrs;
		m_skills = skills;
		m_initBuff = initBuff;
		this.radius = radius;
		this.formationIndex = formationIndex;
		this.weaknessPoint = weaknessPoint;
		this.weaknessType = weaknessType;
		this.ai = ai;
		m_flankAngle = flankAngle;
		m_backAngle = backAngle;
		this.pet = pet;
		m_equip = equip;
		m_accessory = accessory;
		this.leader = leader;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(pid);
		_out.Write_int(configID);
		_out.Write_int(skinID);
		_out.Write_int(unitType);
		_out.Write_int(level);
		_out.Write_intArr(attrs);
		_out.Write_map_int_int(m_skills);
		_out.Write_list_int(m_initBuff);
		_out.Write_int(radius);
		_out.Write_int(formationIndex);
		_out.Write_int(weaknessPoint);
		_out.Write_int(weaknessType);
		_out.Write_string(ai);
		_out.Write_list_int(m_flankAngle);
		_out.Write_list_int(m_backAngle);
		_out.Write_int(pet);
		_out.Write_map_int_long(m_equip);
		_out.Write_list_int(m_accessory);
		_out.Write_boolean(leader);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		pid = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		configID = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		skinID = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		unitType = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		level = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		attrs = _in.Read_intArr();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_skills = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_initBuff = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		radius = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		formationIndex = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		weaknessPoint = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		weaknessType = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		ai = _in.Read_string();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_flankAngle = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_backAngle = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		pet = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_equip = _in.Read_map_int_long();
		if (_in.HasRemaining())
		{
			m_accessory = _in.Read_list_int();
			if (_in.HasRemaining())
			{
				leader = _in.Read_boolean();
			}
		}
	}

	public BattleUnitPOD Clone()
	{
		BattleUnitPOD battleUnitPOD = DynamicFactory();
		battleUnitPOD.pid = pid;
		battleUnitPOD.configID = configID;
		battleUnitPOD.skinID = skinID;
		battleUnitPOD.unitType = unitType;
		battleUnitPOD.level = level;
		if (attrs != null)
		{
			battleUnitPOD.attrs = (int[])attrs.Clone();
		}
		if (m_skills != null)
		{
			battleUnitPOD.m_skills = new Dictionary<int, int>(m_skills);
		}
		if (m_initBuff != null)
		{
			battleUnitPOD.m_initBuff = new List<int>(m_initBuff);
		}
		battleUnitPOD.radius = radius;
		battleUnitPOD.formationIndex = formationIndex;
		battleUnitPOD.weaknessPoint = weaknessPoint;
		battleUnitPOD.weaknessType = weaknessType;
		battleUnitPOD.ai = ai;
		if (m_flankAngle != null)
		{
			battleUnitPOD.m_flankAngle = new List<int>(m_flankAngle);
		}
		if (m_backAngle != null)
		{
			battleUnitPOD.m_backAngle = new List<int>(m_backAngle);
		}
		battleUnitPOD.pet = pet;
		if (m_equip != null)
		{
			battleUnitPOD.m_equip = new Dictionary<int, long>(m_equip);
		}
		if (m_accessory != null)
		{
			battleUnitPOD.m_accessory = new List<int>(m_accessory);
		}
		battleUnitPOD.leader = leader;
		return battleUnitPOD;
	}

	public void Clear()
	{
		pid = 0L;
		configID = 0;
		skinID = 0;
		unitType = 0;
		level = 0;
		attrs = null;
		m_skills = null;
		m_initBuff = null;
		radius = 0;
		formationIndex = 0;
		weaknessPoint = 0;
		weaknessType = 0;
		ai = null;
		m_flankAngle = null;
		m_backAngle = null;
		pet = 0;
		m_equip = null;
		m_accessory = null;
		leader = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleUnitPOD [");
		stringBuilder.Append("pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", configID=");
		stringBuilder.Append(configID);
		stringBuilder.Append(", skinID=");
		stringBuilder.Append(skinID);
		stringBuilder.Append(", unitType=");
		stringBuilder.Append(unitType);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", attrs=");
		stringBuilder.Append(attrs);
		stringBuilder.Append(", skills=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_skills));
		stringBuilder.Append(", initBuff=");
		stringBuilder.Append(ListExtensions.ToString(m_initBuff));
		stringBuilder.Append(", radius=");
		stringBuilder.Append(radius);
		stringBuilder.Append(", formationIndex=");
		stringBuilder.Append(formationIndex);
		stringBuilder.Append(", weaknessPoint=");
		stringBuilder.Append(weaknessPoint);
		stringBuilder.Append(", weaknessType=");
		stringBuilder.Append(weaknessType);
		stringBuilder.Append(", ai=");
		stringBuilder.Append(ai);
		stringBuilder.Append(", flankAngle=");
		stringBuilder.Append(ListExtensions.ToString(m_flankAngle));
		stringBuilder.Append(", backAngle=");
		stringBuilder.Append(ListExtensions.ToString(m_backAngle));
		stringBuilder.Append(", pet=");
		stringBuilder.Append(pet);
		stringBuilder.Append(", equip=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_equip));
		stringBuilder.Append(", accessory=");
		stringBuilder.Append(ListExtensions.ToString(m_accessory));
		stringBuilder.Append(", leader=");
		stringBuilder.Append(leader);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

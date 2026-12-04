using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleUnitViewPOD : IPOD
{
	public static readonly Func<BattleUnitViewPOD> FACTORY = () => new BattleUnitViewPOD();

	public static Func<BattleUnitViewPOD> DynamicFactory = FACTORY;

	public int guid;

	public long pid;

	public int configID;

	public int skinID;

	public int unitType;

	public int level;

	private List<int> m_attr;

	private Dictionary<int, int> m_skills;

	public int radius;

	public Vector2POD pos;

	public Vector2POD forward;

	public int weaknessPoint;

	public int weaknessType;

	private List<int> m_flankAngle;

	private List<int> m_backAngle;

	public int pet;

	private Dictionary<int, long> m_equip;

	private List<int> m_accessory;

	public bool leader;

	public int formationIndex;

	public List<int> attr
	{
		get
		{
			if (m_attr == null)
			{
				m_attr = new List<int>();
			}
			return m_attr;
		}
		private set
		{
			m_attr = value;
		}
	}

	public List<int> unsafe_attr
	{
		get
		{
			return m_attr;
		}
		set
		{
			m_attr = value;
		}
	}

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

	public BattleUnitViewPOD()
	{
	}

	public BattleUnitViewPOD(int guid, long pid, int configID, int skinID, int unitType, int level, List<int> attr, Dictionary<int, int> skills, int radius, Vector2POD pos, Vector2POD forward, int weaknessPoint, int weaknessType, List<int> flankAngle, List<int> backAngle, int pet, Dictionary<int, long> equip, List<int> accessory, bool leader, int formationIndex)
	{
		this.guid = guid;
		this.pid = pid;
		this.configID = configID;
		this.skinID = skinID;
		this.unitType = unitType;
		this.level = level;
		m_attr = attr;
		m_skills = skills;
		this.radius = radius;
		this.pos = pos;
		this.forward = forward;
		this.weaknessPoint = weaknessPoint;
		this.weaknessType = weaknessType;
		m_flankAngle = flankAngle;
		m_backAngle = backAngle;
		this.pet = pet;
		m_equip = equip;
		m_accessory = accessory;
		this.leader = leader;
		this.formationIndex = formationIndex;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(guid);
		_out.Write_long(pid);
		_out.Write_int(configID);
		_out.Write_int(skinID);
		_out.Write_int(unitType);
		_out.Write_int(level);
		_out.Write_list_int(m_attr);
		_out.Write_map_int_int(m_skills);
		_out.Write_int(radius);
		_out.Write_pod(pos);
		_out.Write_pod(forward);
		_out.Write_int(weaknessPoint);
		_out.Write_int(weaknessType);
		_out.Write_list_int(m_flankAngle);
		_out.Write_list_int(m_backAngle);
		_out.Write_int(pet);
		_out.Write_map_int_long(m_equip);
		_out.Write_list_int(m_accessory);
		_out.Write_boolean(leader);
		_out.Write_int(formationIndex);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		guid = _in.Read_int();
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
		m_attr = _in.Read_list_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_skills = _in.Read_map_int_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		radius = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		pos = _in.Read_pod(Vector2POD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		forward = _in.Read_pod(Vector2POD.DynamicFactory);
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
		if (!_in.HasRemaining())
		{
			return;
		}
		m_accessory = _in.Read_list_int();
		if (_in.HasRemaining())
		{
			leader = _in.Read_boolean();
			if (_in.HasRemaining())
			{
				formationIndex = _in.Read_int();
			}
		}
	}

	public BattleUnitViewPOD Clone()
	{
		BattleUnitViewPOD battleUnitViewPOD = DynamicFactory();
		battleUnitViewPOD.guid = guid;
		battleUnitViewPOD.pid = pid;
		battleUnitViewPOD.configID = configID;
		battleUnitViewPOD.skinID = skinID;
		battleUnitViewPOD.unitType = unitType;
		battleUnitViewPOD.level = level;
		if (m_attr != null)
		{
			battleUnitViewPOD.m_attr = new List<int>(m_attr);
		}
		if (m_skills != null)
		{
			battleUnitViewPOD.m_skills = new Dictionary<int, int>(m_skills);
		}
		battleUnitViewPOD.radius = radius;
		if (pos != null)
		{
			battleUnitViewPOD.pos = pos.Clone();
		}
		if (forward != null)
		{
			battleUnitViewPOD.forward = forward.Clone();
		}
		battleUnitViewPOD.weaknessPoint = weaknessPoint;
		battleUnitViewPOD.weaknessType = weaknessType;
		if (m_flankAngle != null)
		{
			battleUnitViewPOD.m_flankAngle = new List<int>(m_flankAngle);
		}
		if (m_backAngle != null)
		{
			battleUnitViewPOD.m_backAngle = new List<int>(m_backAngle);
		}
		battleUnitViewPOD.pet = pet;
		if (m_equip != null)
		{
			battleUnitViewPOD.m_equip = new Dictionary<int, long>(m_equip);
		}
		if (m_accessory != null)
		{
			battleUnitViewPOD.m_accessory = new List<int>(m_accessory);
		}
		battleUnitViewPOD.leader = leader;
		battleUnitViewPOD.formationIndex = formationIndex;
		return battleUnitViewPOD;
	}

	public void Clear()
	{
		guid = 0;
		pid = 0L;
		configID = 0;
		skinID = 0;
		unitType = 0;
		level = 0;
		m_attr = null;
		m_skills = null;
		radius = 0;
		pos = null;
		forward = null;
		weaknessPoint = 0;
		weaknessType = 0;
		m_flankAngle = null;
		m_backAngle = null;
		pet = 0;
		m_equip = null;
		m_accessory = null;
		leader = false;
		formationIndex = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleUnitViewPOD [");
		stringBuilder.Append("guid=");
		stringBuilder.Append(guid);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", configID=");
		stringBuilder.Append(configID);
		stringBuilder.Append(", skinID=");
		stringBuilder.Append(skinID);
		stringBuilder.Append(", unitType=");
		stringBuilder.Append(unitType);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", attr=");
		stringBuilder.Append(ListExtensions.ToString(m_attr));
		stringBuilder.Append(", skills=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_skills));
		stringBuilder.Append(", radius=");
		stringBuilder.Append(radius);
		stringBuilder.Append(", pos=");
		stringBuilder.Append(pos);
		stringBuilder.Append(", forward=");
		stringBuilder.Append(forward);
		stringBuilder.Append(", weaknessPoint=");
		stringBuilder.Append(weaknessPoint);
		stringBuilder.Append(", weaknessType=");
		stringBuilder.Append(weaknessType);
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
		stringBuilder.Append(", formationIndex=");
		stringBuilder.Append(formationIndex);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

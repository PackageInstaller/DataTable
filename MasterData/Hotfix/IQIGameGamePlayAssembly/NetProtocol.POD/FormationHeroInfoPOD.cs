using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class FormationHeroInfoPOD : IPOD
{
	public static readonly Func<FormationHeroInfoPOD> FACTORY = () => new FormationHeroInfoPOD();

	public static Func<FormationHeroInfoPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public int awakenLevel;

	public int level;

	public int exp;

	public int star;

	public int skinCid;

	private Dictionary<int, int> m_skills;

	public int[] attrs;

	private Dictionary<int, int> m_extraSkills;

	public long petId;

	public int fateTrajectory;

	public int fightPower;

	private List<int> m_accessory;

	private Dictionary<int, ItemPOD> m_equipments;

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

	public Dictionary<int, ItemPOD> equipments
	{
		get
		{
			if (m_equipments == null)
			{
				m_equipments = new Dictionary<int, ItemPOD>();
			}
			return m_equipments;
		}
		private set
		{
			m_equipments = value;
		}
	}

	public Dictionary<int, ItemPOD> unsafe_equipments
	{
		get
		{
			return m_equipments;
		}
		set
		{
			m_equipments = value;
		}
	}

	public FormationHeroInfoPOD()
	{
	}

	public FormationHeroInfoPOD(long id, int cid, int awakenLevel, int level, int exp, int star, int skinCid, Dictionary<int, int> skills, int[] attrs, Dictionary<int, int> extraSkills, long petId, int fateTrajectory, int fightPower, List<int> accessory, Dictionary<int, ItemPOD> equipments)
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
		m_extraSkills = extraSkills;
		this.petId = petId;
		this.fateTrajectory = fateTrajectory;
		this.fightPower = fightPower;
		m_accessory = accessory;
		m_equipments = equipments;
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
		_out.Write_map_int_int(m_extraSkills);
		_out.Write_long(petId);
		_out.Write_int(fateTrajectory);
		_out.Write_int(fightPower);
		_out.Write_list_int(m_accessory);
		_out.Write_map_int_pod(m_equipments);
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
		if (!_in.HasRemaining())
		{
			return;
		}
		fightPower = _in.Read_int();
		if (_in.HasRemaining())
		{
			m_accessory = _in.Read_list_int();
			if (_in.HasRemaining())
			{
				m_equipments = _in.Read_map_int_pod(ItemPOD.DynamicFactory);
			}
		}
	}

	public FormationHeroInfoPOD Clone()
	{
		FormationHeroInfoPOD o = DynamicFactory();
		o.id = id;
		o.cid = cid;
		o.awakenLevel = awakenLevel;
		o.level = level;
		o.exp = exp;
		o.star = star;
		o.skinCid = skinCid;
		if (m_skills != null)
		{
			o.m_skills = new Dictionary<int, int>(m_skills);
		}
		if (attrs != null)
		{
			o.attrs = (int[])attrs.Clone();
		}
		if (m_extraSkills != null)
		{
			o.m_extraSkills = new Dictionary<int, int>(m_extraSkills);
		}
		o.petId = petId;
		o.fateTrajectory = fateTrajectory;
		o.fightPower = fightPower;
		if (m_accessory != null)
		{
			o.m_accessory = new List<int>(m_accessory);
		}
		if (m_equipments != null)
		{
			o.m_equipments = new Dictionary<int, ItemPOD>();
			m_equipments.ToList().ForEach((KeyValuePair<int, ItemPOD> kv) =>
			{
				o.m_equipments.Add(kv.Key, kv.Value?.Clone());
			});
		}
		return o;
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
		m_extraSkills = null;
		petId = 0L;
		fateTrajectory = 0;
		fightPower = 0;
		m_accessory = null;
		m_equipments = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FormationHeroInfoPOD [");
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
		stringBuilder.Append(", equipments=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_equipments));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

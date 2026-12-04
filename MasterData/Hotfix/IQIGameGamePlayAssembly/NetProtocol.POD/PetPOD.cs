using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class PetPOD : IPOD
{
	public static readonly Func<PetPOD> FACTORY = () => new PetPOD();

	public static Func<PetPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public long createTime;

	public string name;

	public int level;

	public int exp;

	public bool isLock;

	private List<PetAttrPOD> m_randomAttr;

	public int skillId;

	public List<PetAttrPOD> randomAttr
	{
		get
		{
			if (m_randomAttr == null)
			{
				m_randomAttr = new List<PetAttrPOD>();
			}
			return m_randomAttr;
		}
		private set
		{
			m_randomAttr = value;
		}
	}

	public List<PetAttrPOD> unsafe_randomAttr
	{
		get
		{
			return m_randomAttr;
		}
		set
		{
			m_randomAttr = value;
		}
	}

	public PetPOD()
	{
	}

	public PetPOD(long id, int cid, long createTime, string name, int level, int exp, bool isLock, List<PetAttrPOD> randomAttr, int skillId)
	{
		this.id = id;
		this.cid = cid;
		this.createTime = createTime;
		this.name = name;
		this.level = level;
		this.exp = exp;
		this.isLock = isLock;
		m_randomAttr = randomAttr;
		this.skillId = skillId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_long(createTime);
		_out.Write_string(name);
		_out.Write_int(level);
		_out.Write_int(exp);
		_out.Write_boolean(isLock);
		_out.Write_list_pod(m_randomAttr);
		_out.Write_int(skillId);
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
		createTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		name = _in.Read_string();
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
		isLock = _in.Read_boolean();
		if (_in.HasRemaining())
		{
			m_randomAttr = _in.Read_list_pod(PetAttrPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				skillId = _in.Read_int();
			}
		}
	}

	public PetPOD Clone()
	{
		PetPOD petPOD = DynamicFactory();
		petPOD.id = id;
		petPOD.cid = cid;
		petPOD.createTime = createTime;
		petPOD.name = name;
		petPOD.level = level;
		petPOD.exp = exp;
		petPOD.isLock = isLock;
		if (m_randomAttr != null)
		{
			petPOD.m_randomAttr = m_randomAttr.ConvertAll((PetAttrPOD o) => o?.Clone());
		}
		petPOD.skillId = skillId;
		return petPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		createTime = 0L;
		name = null;
		level = 0;
		exp = 0;
		isLock = false;
		m_randomAttr = null;
		skillId = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PetPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", name=");
		stringBuilder.Append(name);
		stringBuilder.Append(", level=");
		stringBuilder.Append(level);
		stringBuilder.Append(", exp=");
		stringBuilder.Append(exp);
		stringBuilder.Append(", isLock=");
		stringBuilder.Append(isLock);
		stringBuilder.Append(", randomAttr=");
		stringBuilder.Append(ListExtensions.ToString(m_randomAttr));
		stringBuilder.Append(", skillId=");
		stringBuilder.Append(skillId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}

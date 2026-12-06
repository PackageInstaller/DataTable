using System;

namespace behaviac;

public class CMemberBase
{
	protected string m_name;

	private float m_range = 1f;

	private CStringID m_id;

	private string m_instanceName;

	public virtual Type MemberType => null;

	public string Name => m_name;

	public string InstanceName
	{
		get
		{
			return m_instanceName;
		}
		set
		{
			m_instanceName = value;
		}
	}

	public CMemberBase(string name, MemberMetaInfoAttribute a)
	{
		m_name = name;
		m_id.SetId(name);
		if (a != null)
		{
			m_range = a.Range;
		}
		else
		{
			m_range = 1f;
		}
	}

	public virtual bool ISSTATIC()
	{
		return false;
	}

	public float GetRange()
	{
		return m_range;
	}

	public CStringID GetId()
	{
		return m_id;
	}

	public virtual string GetClassNameString()
	{
		return null;
	}

	public virtual int GetTypeId()
	{
		return 0;
	}

	public virtual void Load(Agent parent, ISerializableNode node)
	{
	}

	public virtual void Save(Agent parent, ISerializableNode node)
	{
	}

	public virtual object Get(object agentFrom)
	{
		return null;
	}

	public virtual void Set(object objectFrom, object v)
	{
	}
}

using System;

namespace behaviac;

public class Property
{
	private IProperty _0024Ke;

	private bool _0024le;

	private bool _0024Le;

	private string _0024me;

	protected string m_variableName;

	protected string m_instanceName;

	protected uint m_variableId;

	protected Property m_parent;

	protected Property m_index;

	protected readonly CMemberBase m_memberBase;

	protected object m_defaultValue;

	private bool _0024Me;

	protected readonly bool m_bIsConst;

	public IProperty BindingProperty
	{
		get
		{
			return _0024Ke;
		}
		set
		{
			_0024Ke = value;
		}
	}

	public string Name
	{
		get
		{
			return m_variableName;
		}
		set
		{
			m_variableName = value;
			m_variableId = Utils._0024fC(m_variableName);
		}
	}

	public string InstanceName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_instanceName))
			{
				return m_instanceName;
			}
			if (m_memberBase == null)
			{
				return null;
			}
			return m_memberBase.InstanceName;
		}
		set
		{
			m_instanceName = value;
		}
	}

	public uint VariableId => m_variableId;

	public bool IsStatic
	{
		get
		{
			return _0024le;
		}
		set
		{
			_0024le = value;
		}
	}

	public bool IsLocal
	{
		get
		{
			return _0024Le;
		}
		set
		{
			_0024Le = value;
		}
	}

	public Type PropertyType
	{
		get
		{
			if (m_defaultValue != null)
			{
				return m_defaultValue.GetType();
			}
			if (m_memberBase != null)
			{
				return m_memberBase.MemberType;
			}
			return null;
		}
	}

	public string NativeTypeName
	{
		get
		{
			return _0024me;
		}
		set
		{
			_0024me = Utils._0024KC(value).Replace("::", ".");
		}
	}

	public Property(CMemberBase _1, bool _1)
	{
		m_memberBase = _1;
		m_variableId = 0u;
		_0024Me = false;
		m_bIsConst = _1;
	}

	protected Property(Property _1)
	{
		m_variableName = _1.m_variableName;
		m_instanceName = _1.m_instanceName;
		m_variableId = _1.m_variableId;
		m_memberBase = _1.m_memberBase;
		m_parent = _1.m_parent;
		m_index = _1.m_index;
		_0024Me = _1._0024Me;
		m_defaultValue = _1.m_defaultValue;
		m_bIsConst = _1.m_bIsConst;
		_0024le = _1._0024le;
		_0024Le = _1._0024Le;
		_0024me = _1._0024me;
	}

	public float _0024tc()
	{
		if (m_memberBase != null)
		{
			return m_memberBase._0024zc();
		}
		return 1f;
	}

	public virtual Property _0024fYc()
	{
		return new Property(this);
	}

	public static void _0024Tc()
	{
	}
}

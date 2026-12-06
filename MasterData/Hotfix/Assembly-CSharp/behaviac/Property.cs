using System;

namespace behaviac;

public class Property
{
	private IProperty m_bindingProperty;

	private bool m_bIsStatic;

	private bool m_bIsLocal;

	private string m_strNativeTypeName;

	protected string m_variableName;

	protected string m_instanceName;

	protected uint m_variableId;

	protected Property m_parent;

	protected Property m_index;

	protected readonly CMemberBase m_memberBase;

	protected object m_defaultValue;

	private bool m_bValidDefaultValue;

	protected readonly bool m_bIsConst;

	public IProperty BindingProperty
	{
		get
		{
			return m_bindingProperty;
		}
		set
		{
			m_bindingProperty = value;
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
			m_variableId = Utils.MakeVariableId(m_variableName);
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
			return m_bIsStatic;
		}
		set
		{
			m_bIsStatic = value;
		}
	}

	public bool IsLocal
	{
		get
		{
			return m_bIsLocal;
		}
		set
		{
			m_bIsLocal = value;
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
			return m_strNativeTypeName;
		}
		set
		{
			m_strNativeTypeName = Utils.GetNativeTypeName(value).Replace("::", ".");
		}
	}

	public Property(CMemberBase pMemberBase, bool bIsConst)
	{
		m_memberBase = pMemberBase;
		m_variableId = 0u;
		m_bValidDefaultValue = false;
		m_bIsConst = bIsConst;
	}

	protected Property(Property copy)
	{
		m_variableName = copy.m_variableName;
		m_instanceName = copy.m_instanceName;
		m_variableId = copy.m_variableId;
		m_memberBase = copy.m_memberBase;
		m_parent = copy.m_parent;
		m_index = copy.m_index;
		m_bValidDefaultValue = copy.m_bValidDefaultValue;
		m_defaultValue = copy.m_defaultValue;
		m_bIsConst = copy.m_bIsConst;
		m_bIsStatic = copy.m_bIsStatic;
		m_bIsLocal = copy.m_bIsLocal;
		m_strNativeTypeName = copy.m_strNativeTypeName;
	}

	public float GetRange()
	{
		if (m_memberBase != null)
		{
			return m_memberBase.GetRange();
		}
		return 1f;
	}

	public virtual Property clone()
	{
		return new Property(this);
	}

	public static void Cleanup()
	{
	}
}

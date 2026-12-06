using System.Reflection;

namespace behaviac;

public class CMethodBase
{
	private MethodMetaInfoAttribute descAttrbute_;

	private MethodBase method_;

	protected string m_variableName;

	private CStringID m_id;

	public string Name => m_variableName;

	public CMethodBase(MethodBase m, MethodMetaInfoAttribute a, string methodNameOverride)
	{
		method_ = m;
		descAttrbute_ = a;
		m_variableName = ((!string.IsNullOrEmpty(methodNameOverride)) ? methodNameOverride : method_.Name);
		m_id.SetId(m_variableName);
	}

	protected CMethodBase(CMethodBase copy)
	{
		m_variableName = copy.m_variableName;
		method_ = copy.method_;
		descAttrbute_ = copy.descAttrbute_;
		m_id = copy.m_id;
	}

	public CStringID GetId()
	{
		return m_id;
	}

	public virtual bool IsNamedEvent()
	{
		return false;
	}

	public virtual CMethodBase clone()
	{
		return new CMethodBase(this);
	}
}

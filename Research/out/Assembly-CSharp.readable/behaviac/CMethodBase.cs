using System.Reflection;

namespace behaviac;

public class CMethodBase
{
	private MethodMetaInfoAttribute _0024Oe;

	private MethodBase _0024pe;

	protected string m_variableName;

	private CStringID _0024Pe;

	public string Name => m_variableName;

	public CMethodBase(MethodBase p1, MethodMetaInfoAttribute p2, string p3)
	{
		_0024pe = p1;
		_0024Oe = p2;
		m_variableName = ((!string.IsNullOrEmpty(p3)) ? p3 : _0024pe.Name);
		_0024Pe._0024wc(m_variableName);
	}

	protected CMethodBase(CMethodBase p1)
	{
		m_variableName = p1.m_variableName;
		_0024pe = p1._0024pe;
		_0024Oe = p1._0024Oe;
		_0024Pe = p1._0024Pe;
	}

	public CStringID _0024Yc()
	{
		return _0024Pe;
	}

	public virtual bool _0024BZc()
	{
		return false;
	}

	public virtual CMethodBase _0024cZc()
	{
		return new CMethodBase(this);
	}
}

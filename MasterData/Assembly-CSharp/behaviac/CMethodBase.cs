using System.Reflection;

namespace behaviac;

public class CMethodBase
{
	private MethodMetaInfoAttribute _0024Oe;

	private MethodBase _0024pe;

	protected string m_variableName;

	private CStringID _0024Pe;

	public string Name => m_variableName;

	public CMethodBase(MethodBase _1, MethodMetaInfoAttribute _1, string _1)
	{
		_0024pe = _1;
		_0024Oe = _1;
		m_variableName = ((!string.IsNullOrEmpty(_1)) ? _1 : _0024pe.Name);
		_0024Pe._0024wc(m_variableName);
	}

	protected CMethodBase(CMethodBase _1)
	{
		m_variableName = _1.m_variableName;
		_0024pe = _1._0024pe;
		_0024Oe = _1._0024Oe;
		_0024Pe = _1._0024Pe;
	}

	public CStringID _0024Yc()
	{
		return _0024Pe;
	}

	public virtual bool _0024Kuc()
	{
		return false;
	}

	public virtual CMethodBase _0024luc()
	{
		return new CMethodBase(this);
	}
}

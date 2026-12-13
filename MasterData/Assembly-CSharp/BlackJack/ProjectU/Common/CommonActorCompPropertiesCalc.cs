using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompPropertiesCalc : CommonActorCompBase, IActorCompPropertiesCalc, ICommonActorComp, IPropertiesGet, IPropertiesCalculater, IPropertiesProvider
{
	protected PropertiesCalculater m_propertiesCalculater;

	public CommonActorCompPropertiesCalc(ICommonActorCompOwner _1)
		: base(_1)
	{
		m_propertiesCalculater = _1._0024FfC()._0024ppC() as PropertiesCalculater;
	}

	public Fix64 _0024qFC(PropertiesId _1, PropertieDependency _1 = null)
	{
		return m_propertiesCalculater._0024qFC(_1, _1);
	}

	public void _0024VoC(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024Lw(_1);
	}

	public void _0024woC(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024mw(_1);
	}

	public void _0024Xv(int _1 = 0)
	{
		m_propertiesCalculater._0024rpC(_1);
	}

	public void _0024yv(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += _1;
	}

	public bool _0024enC(int _1)
	{
		return m_propertiesCalculater._0024enC(_1);
	}

	public bool _0024EnC(PropertiesId _1)
	{
		return m_propertiesCalculater._0024EnC(_1);
	}

	public int _0024fnC()
	{
		return m_propertiesCalculater._0024fnC();
	}

	public bool _0024FnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024FnC(_1, out _1);
	}

	public bool _0024gnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024gnC(_1, out _1);
	}

	public bool _0024GnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024GnC(_1, out _1);
	}

	public bool _0024hnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024hnC(_1, out _1);
	}

	public bool _0024HnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024HnC(_1, out _1);
	}

	public void _0024inC(Action<int> _1)
	{
		m_propertiesCalculater._0024inC(_1);
	}

	public void _0024InC(Action<int> _1)
	{
		m_propertiesCalculater._0024InC(_1);
	}

	public string _0024Yv(PropertiesId _1)
	{
		return m_propertiesCalculater._0024rw(_1);
	}
}

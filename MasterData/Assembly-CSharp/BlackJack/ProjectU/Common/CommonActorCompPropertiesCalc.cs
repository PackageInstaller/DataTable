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
		m_propertiesCalculater = _1._0024JAC()._0024SKC() as PropertiesCalculater;
	}

	public Fix64 _0024ubC(PropertiesId _1, PropertieDependency _1 = null)
	{
		return m_propertiesCalculater._0024ubC(_1, _1);
	}

	public void _0024zJC(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024mw(_1);
	}

	public void _0024ZJC(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024Mw(_1);
	}

	public void _0024yv(int _1 = 0)
	{
		m_propertiesCalculater._0024UKC(_1);
	}

	public void _0024Yv(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += _1;
	}

	public bool _0024HIC(int _1)
	{
		return m_propertiesCalculater._0024HIC(_1);
	}

	public bool _0024iIC(PropertiesId _1)
	{
		return m_propertiesCalculater._0024iIC(_1);
	}

	public int _0024IIC()
	{
		return m_propertiesCalculater._0024IIC();
	}

	public bool _0024jIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024jIC(_1, out _1);
	}

	public bool _0024JIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024JIC(_1, out _1);
	}

	public bool _0024kIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024kIC(_1, out _1);
	}

	public bool _0024KIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024KIC(_1, out _1);
	}

	public bool _0024lIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024lIC(_1, out _1);
	}

	public void _0024LIC(Action<int> _1)
	{
		m_propertiesCalculater._0024LIC(_1);
	}

	public void _0024mIC(Action<int> _1)
	{
		m_propertiesCalculater._0024mIC(_1);
	}

	public string _0024zv(PropertiesId _1)
	{
		return m_propertiesCalculater._0024Rw(_1);
	}
}

using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompPropertiesCalc : CommonActorCompBase, IActorCompPropertiesCalc, ICommonActorComp, IPropertiesGet, IPropertiesCalculater, IPropertiesProvider
{
	protected PropertiesCalculater m_propertiesCalculater;

	public CommonActorCompPropertiesCalc(ICommonActorCompOwner p1)
		: base(p1)
	{
		m_propertiesCalculater = p1._0024bgC()._0024NqC() as PropertiesCalculater;
	}

	public Fix64 _0024LGC(PropertiesId p1, PropertieDependency p2 = null)
	{
		return m_propertiesCalculater._0024LGC(p1, p2);
	}

	public void _0024upC(IPropertiesProvider p1)
	{
		m_propertiesCalculater._0024nw(p1);
	}

	public void _0024UpC(IPropertiesProvider p1)
	{
		m_propertiesCalculater._0024Nw(p1);
	}

	public void _0024zv(int p1 = 0)
	{
		m_propertiesCalculater._0024PqC(p1);
	}

	public void _0024Zv(Action<int> p1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += p1;
	}

	public bool _0024CoC(int p1)
	{
		return m_propertiesCalculater._0024CoC(p1);
	}

	public bool _0024doC(PropertiesId p1)
	{
		return m_propertiesCalculater._0024doC(p1);
	}

	public int _0024DoC()
	{
		return m_propertiesCalculater._0024DoC();
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024eoC(p1, out p2);
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024EoC(p1, out p2);
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024foC(p1, out p2);
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024FoC(p1, out p2);
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024goC(p1, out p2);
	}

	public void _0024GoC(Action<int> p1)
	{
		m_propertiesCalculater._0024GoC(p1);
	}

	public void _0024hoC(Action<int> p1)
	{
		m_propertiesCalculater._0024hoC(p1);
	}

	public string _0024aV(PropertiesId p1)
	{
		return m_propertiesCalculater._0024Sw(p1);
	}
}

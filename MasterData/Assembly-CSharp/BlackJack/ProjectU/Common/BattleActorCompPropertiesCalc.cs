using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPropertiesCalc : BattleActorCompBase, IBattleActorCompPropertiesCalc, IBattleActorComp, ICommonActorComp, IActorCompPropertiesCalc, IPropertiesGet, IPropertiesCalculater, IPropertiesProvider, IBattleActorPropertiesCalc
{
	protected PropertiesCalculater m_propertiesCalculater;

	public BattleActorCompPropertiesCalc(IBattleActorCompOwner p1)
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

	public void _0024FqC(int p1 = 0)
	{
		m_propertiesCalculater._0024PqC(p1);
	}

	public void _0024gqC(Action<int> p1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += p1;
	}

	private bool _0024GqC(int p1)
	{
		return m_propertiesCalculater._0024CoC(p1);
	}

	bool IPropertiesProvider._0024CoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GqC
		return this._0024GqC(p1);
	}

	private bool _0024hqC(PropertiesId p1)
	{
		return m_propertiesCalculater._0024doC(p1);
	}

	bool IPropertiesProvider._0024doC(PropertiesId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hqC
		return this._0024hqC(p1);
	}

	private int _0024HqC()
	{
		return m_propertiesCalculater._0024DoC();
	}

	int IPropertiesProvider._0024DoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HqC
		return this._0024HqC();
	}

	private bool _0024iqC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024eoC(p1, out p2);
	}

	bool IPropertiesProvider._0024eoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iqC
		return this._0024iqC(p1, out p2);
	}

	private bool _0024IqC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024EoC(p1, out p2);
	}

	bool IPropertiesProvider._0024EoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IqC
		return this._0024IqC(p1, out p2);
	}

	private bool _0024jqC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024foC(p1, out p2);
	}

	bool IPropertiesProvider._0024foC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jqC
		return this._0024jqC(p1, out p2);
	}

	private bool _0024JqC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024FoC(p1, out p2);
	}

	bool IPropertiesProvider._0024FoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JqC
		return this._0024JqC(p1, out p2);
	}

	private bool _0024kqC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesCalculater._0024goC(p1, out p2);
	}

	bool IPropertiesProvider._0024goC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kqC
		return this._0024kqC(p1, out p2);
	}

	private void _0024KqC(Action<int> p1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += p1;
	}

	void IPropertiesProvider._0024GoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KqC
		this._0024KqC(p1);
	}

	private void _0024lqC(Action<int> p1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty -= p1;
	}

	void IPropertiesProvider._0024hoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lqC
		this._0024lqC(p1);
	}
}

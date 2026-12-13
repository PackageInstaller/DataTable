using System;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompPropertiesCalc : BattleActorCompBase, IBattleActorCompPropertiesCalc, IBattleActorComp, ICommonActorComp, IActorCompPropertiesCalc, IPropertiesGet, IPropertiesCalculater, IPropertiesProvider, IBattleActorPropertiesCalc
{
	protected PropertiesCalculater m_propertiesCalculater;

	public BattleActorCompPropertiesCalc(IBattleActorCompOwner _1)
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

	public void _0024hpC(int _1 = 0)
	{
		m_propertiesCalculater._0024rpC(_1);
	}

	public void _0024HpC(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += _1;
	}

	private bool _0024ipC(int _1)
	{
		return m_propertiesCalculater._0024enC(_1);
	}

	bool IPropertiesProvider._0024enC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ipC
		return this._0024ipC(_1);
	}

	private bool _0024IpC(PropertiesId _1)
	{
		return m_propertiesCalculater._0024EnC(_1);
	}

	bool IPropertiesProvider._0024EnC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IpC
		return this._0024IpC(_1);
	}

	private int _0024jpC()
	{
		return m_propertiesCalculater._0024fnC();
	}

	int IPropertiesProvider._0024fnC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jpC
		return this._0024jpC();
	}

	private bool _0024JpC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024FnC(_1, out _1);
	}

	bool IPropertiesProvider._0024FnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JpC
		return this._0024JpC(_1, out _1);
	}

	private bool _0024kpC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024gnC(_1, out _1);
	}

	bool IPropertiesProvider._0024gnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kpC
		return this._0024kpC(_1, out _1);
	}

	private bool _0024KpC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024GnC(_1, out _1);
	}

	bool IPropertiesProvider._0024GnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KpC
		return this._0024KpC(_1, out _1);
	}

	private bool _0024lpC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024hnC(_1, out _1);
	}

	bool IPropertiesProvider._0024hnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lpC
		return this._0024lpC(_1, out _1);
	}

	private bool _0024LpC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024HnC(_1, out _1);
	}

	bool IPropertiesProvider._0024HnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LpC
		return this._0024LpC(_1, out _1);
	}

	private void _0024mpC(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += _1;
	}

	void IPropertiesProvider._0024inC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mpC
		this._0024mpC(_1);
	}

	private void _0024MpC(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty -= _1;
	}

	void IPropertiesProvider._0024InC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MpC
		this._0024MpC(_1);
	}
}

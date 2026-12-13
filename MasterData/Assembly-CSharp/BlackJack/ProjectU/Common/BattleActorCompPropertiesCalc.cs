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

	public void _0024KKC(int _1 = 0)
	{
		m_propertiesCalculater._0024UKC(_1);
	}

	public void _0024lKC(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += _1;
	}

	private bool _0024LKC(int _1)
	{
		return m_propertiesCalculater._0024HIC(_1);
	}

	bool IPropertiesProvider._0024HIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LKC
		return this._0024LKC(_1);
	}

	private bool _0024mKC(PropertiesId _1)
	{
		return m_propertiesCalculater._0024iIC(_1);
	}

	bool IPropertiesProvider._0024iIC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mKC
		return this._0024mKC(_1);
	}

	private int _0024MKC()
	{
		return m_propertiesCalculater._0024IIC();
	}

	int IPropertiesProvider._0024IIC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MKC
		return this._0024MKC();
	}

	private bool _0024nKC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024jIC(_1, out _1);
	}

	bool IPropertiesProvider._0024jIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nKC
		return this._0024nKC(_1, out _1);
	}

	private bool _0024NKC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024JIC(_1, out _1);
	}

	bool IPropertiesProvider._0024JIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NKC
		return this._0024NKC(_1, out _1);
	}

	private bool _0024oKC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024kIC(_1, out _1);
	}

	bool IPropertiesProvider._0024kIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oKC
		return this._0024oKC(_1, out _1);
	}

	private bool _0024OKC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024KIC(_1, out _1);
	}

	bool IPropertiesProvider._0024KIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OKC
		return this._0024OKC(_1, out _1);
	}

	private bool _0024pKC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesCalculater._0024lIC(_1, out _1);
	}

	bool IPropertiesProvider._0024lIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pKC
		return this._0024pKC(_1, out _1);
	}

	private void _0024PKC(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty += _1;
	}

	void IPropertiesProvider._0024LIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PKC
		this._0024PKC(_1);
	}

	private void _0024qKC(Action<int> _1)
	{
		m_propertiesCalculater.EventOnPropertiesGroupDirty -= _1;
	}

	void IPropertiesProvider._0024mIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qKC
		this._0024qKC(_1);
	}
}

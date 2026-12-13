using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGatePropertiesProviderBufs : IPropertiesProvider
{
	private IEnumerable<ITearlessGateBuf> _0024Fqb;

	public Action<int> EventOnPropertiesGroupDirty;

	public void _0024Jnc(IEnumerable<ITearlessGateBuf> _1)
	{
		_0024Fqb = _1;
	}

	private bool _0024qpe(int _1)
	{
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			if (item._0024enC(_1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024enC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qpe
		return this._0024qpe(_1);
	}

	private bool _0024Qpe(PropertiesId _1)
	{
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			if (item._0024EnC(_1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024EnC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qpe
		return this._0024Qpe(_1);
	}

	private int _0024rpe()
	{
		int num = 0;
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			num |= item._0024fnC();
		}
		return num;
	}

	int IPropertiesProvider._0024fnC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rpe
		return this._0024rpe();
	}

	private bool _0024Rpe(PropertiesId _1, out Fix64 _1)
	{
		bool result = false;
		_1 = Fix64.Zero;
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			if (item._0024FnC(_1, out var _2))
			{
				_1 += _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024FnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Rpe
		return this._0024Rpe(_1, out _1);
	}

	private bool _0024spe(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MaxValue;
		bool flag = false;
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			if (item._0024gnC(_1, out var _2))
			{
				_1 = Formula._0024QF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024gnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $spe
		return this._0024spe(_1, out _1);
	}

	private bool _0024Spe(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MinValue;
		bool flag = false;
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			if (item._0024GnC(_1, out var _2))
			{
				_1 = Formula._0024qF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024GnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Spe
		return this._0024Spe(_1, out _1);
	}

	private bool _0024tpe(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			if (item._0024hnC(_1, out var _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024hnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tpe
		return this._0024tpe(_1, out _1);
	}

	private bool _0024Tpe(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ITearlessGateBuf item in _0024Fqb)
		{
			if (item._0024HnC(_1, out var _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024HnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Tpe
		return this._0024Tpe(_1, out _1);
	}

	private void _0024upe(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024inC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $upe
		this._0024upe(_1);
	}

	private void _0024Upe(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024InC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Upe
		this._0024Upe(_1);
	}
}

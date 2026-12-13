using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGatePropertiesProviderBufs : IPropertiesProvider
{
	private IEnumerable<ITearlessGateBuf> _0024fNb;

	public Action<int> EventOnPropertiesGroupDirty;

	public void _0024kKc(IEnumerable<ITearlessGateBuf> _1)
	{
		_0024fNb = _1;
	}

	private bool _0024eje(int _1)
	{
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			if (item._0024HIC(_1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024HIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eje
		return this._0024eje(_1);
	}

	private bool _0024Eje(PropertiesId _1)
	{
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			if (item._0024iIC(_1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024iIC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eje
		return this._0024Eje(_1);
	}

	private int _0024fje()
	{
		int num = 0;
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			num |= item._0024IIC();
		}
		return num;
	}

	int IPropertiesProvider._0024IIC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fje
		return this._0024fje();
	}

	private bool _0024Fje(PropertiesId _1, out Fix64 _1)
	{
		bool result = false;
		_1 = Fix64.Zero;
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			if (item._0024jIC(_1, out var _2))
			{
				_1 += _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024jIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fje
		return this._0024Fje(_1, out _1);
	}

	private bool _0024gje(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MaxValue;
		bool flag = false;
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			if (item._0024JIC(_1, out var _2))
			{
				_1 = Formula._0024qF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024JIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gje
		return this._0024gje(_1, out _1);
	}

	private bool _0024Gje(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MinValue;
		bool flag = false;
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			if (item._0024kIC(_1, out var _2))
			{
				_1 = Formula._0024PF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024kIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gje
		return this._0024Gje(_1, out _1);
	}

	private bool _0024hje(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			if (item._0024KIC(_1, out var _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024KIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hje
		return this._0024hje(_1, out _1);
	}

	private bool _0024Hje(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ITearlessGateBuf item in _0024fNb)
		{
			if (item._0024lIC(_1, out var _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024lIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hje
		return this._0024Hje(_1, out _1);
	}

	private void _0024ije(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024LIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ije
		this._0024ije(_1);
	}

	private void _0024Ije(Action<int> _1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, _1);
	}

	void IPropertiesProvider._0024mIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ije
		this._0024Ije(_1);
	}
}

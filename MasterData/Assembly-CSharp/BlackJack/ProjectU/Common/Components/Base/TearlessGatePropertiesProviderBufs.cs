using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGatePropertiesProviderBufs : IPropertiesProvider
{
	private IEnumerable<ITearlessGateBuf> _0024dQb;

	public Action<int> EventOnPropertiesGroupDirty;

	public void _0024XNc(IEnumerable<ITearlessGateBuf> p1)
	{
		_0024dQb = p1;
	}

	private bool _0024fQe(int p1)
	{
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			if (item._0024CoC(p1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024CoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fQe
		return this._0024fQe(p1);
	}

	private bool _0024FQe(PropertiesId p1)
	{
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			if (item._0024doC(p1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024doC(PropertiesId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FQe
		return this._0024FQe(p1);
	}

	private int _0024gQe()
	{
		int num = 0;
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			num |= item._0024DoC();
		}
		return num;
	}

	int IPropertiesProvider._0024DoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gQe
		return this._0024gQe();
	}

	private bool _0024GQe(PropertiesId p1, out Fix64 p2)
	{
		bool result = false;
		p2 = Fix64.Zero;
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			if (item._0024eoC(p1, out var p3))
			{
				p2 += p3;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024eoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GQe
		return this._0024GQe(p1, out p2);
	}

	private bool _0024hQe(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.MaxValue;
		bool flag = false;
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			if (item._0024EoC(p1, out var p3))
			{
				p2 = Formula._0024QF(p2, p3);
				flag = true;
			}
		}
		p2 = (flag ? p2 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024EoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hQe
		return this._0024hQe(p1, out p2);
	}

	private bool _0024HQe(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.MinValue;
		bool flag = false;
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			if (item._0024foC(p1, out var p3))
			{
				p2 = Formula._0024qF(p2, p3);
				flag = true;
			}
		}
		p2 = (flag ? p2 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024foC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HQe
		return this._0024HQe(p1, out p2);
	}

	private bool _0024iQe(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			if (item._0024FoC(p1, out var p3))
			{
				p2 *= p3;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024FoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iQe
		return this._0024iQe(p1, out p2);
	}

	private bool _0024IQe(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		foreach (ITearlessGateBuf item in _0024dQb)
		{
			if (item._0024goC(p1, out var p3))
			{
				p2 *= p3;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024goC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IQe
		return this._0024IQe(p1, out p2);
	}

	private void _0024jQe(Action<int> p1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Combine(EventOnPropertiesGroupDirty, p1);
	}

	void IPropertiesProvider._0024GoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jQe
		this._0024jQe(p1);
	}

	private void _0024JQe(Action<int> p1)
	{
		EventOnPropertiesGroupDirty = (Action<int>)Delegate.Remove(EventOnPropertiesGroupDirty, p1);
	}

	void IPropertiesProvider._0024hoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JQe
		this._0024JQe(p1);
	}
}

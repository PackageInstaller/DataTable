using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateBufBase : ITearlessGateBuf, IPropertiesProvider
{
	protected int m_propertiesGroupMask;

	[CompilerGenerated]
	private ConfigDataTearlessGateBufInfo _0024bNb;

	protected IGamePlayerTearlessGateEnv m_env;

	protected ITearlessGateBufOwner m_owner;

	protected bool m_isInvalid;

	public ConfigDataTearlessGateBufInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024bNb;
		}
		[CompilerGenerated]
		private set
		{
			_0024bNb = value;
		}
	}

	public TearlessGateBufBase(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
	{
		Config = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(_1);
		m_env = _1;
		m_owner = _1;
		_0024Cje();
	}

	public int _0024QIe()
	{
		return Config.ID;
	}

	protected Grid2D _0024akc()
	{
		if (m_owner == null)
		{
			return Grid2D.Null;
		}
		return m_owner._0024Kie();
	}

	public TearlessGateBufFuncType _0024rIe()
	{
		return Config.FuncType;
	}

	public TearlessGateStageType _0024RIe()
	{
		return Config.StageType;
	}

	public bool _0024Akc()
	{
		Grid2D grid2D = Grid2D.Null;
		if (m_owner is TearlessGateMonster tearlessGateMonster)
		{
			grid2D = tearlessGateMonster._0024cKc().Pos;
		}
		return m_env._0024lie(Config.ActiveCondIds, grid2D);
	}

	public virtual bool _0024sIe()
	{
		if (m_isInvalid)
		{
			return false;
		}
		if (!_0024Akc())
		{
			return false;
		}
		return true;
	}

	public void _0024SIe()
	{
		m_isInvalid = true;
	}

	protected void _0024bkc()
	{
		if (m_owner != null)
		{
			m_owner._0024Jie(this);
		}
	}

	public virtual bool _0024tIe()
	{
		return Config.PropertiesList.Count > 0;
	}

	protected virtual bool _0024TIe(PropertiesId _1, out int _1)
	{
		_1 = 0;
		foreach (CommonPropertyInfo properties in Config.PropertiesList)
		{
			if (properties.Id == _1)
			{
				_1 = properties.Value;
				return true;
			}
		}
		return false;
	}

	private bool _0024uIe(int _1)
	{
		return _0024UIe(_1);
	}

	bool IPropertiesProvider._0024HIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uIe
		return this._0024uIe(_1);
	}

	protected virtual bool _0024UIe(int _1)
	{
		return (_0024WIe() & (1 << _1)) != 0;
	}

	private bool _0024vIe(PropertiesId _1)
	{
		return _0024VIe(_1);
	}

	bool IPropertiesProvider._0024iIC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vIe
		return this._0024vIe(_1);
	}

	protected virtual bool _0024VIe(PropertiesId _1)
	{
		foreach (CommonPropertyInfo properties in Config.PropertiesList)
		{
			if (properties.Id == _1)
			{
				return true;
			}
		}
		return false;
	}

	private int _0024wIe()
	{
		return _0024WIe();
	}

	int IPropertiesProvider._0024IIC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wIe
		return this._0024wIe();
	}

	protected virtual int _0024WIe()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024xIe(PropertiesId _1, out Fix64 _1)
	{
		return _0024Bkc(_1, out _1);
	}

	bool IPropertiesProvider._0024jIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xIe
		return this._0024xIe(_1, out _1);
	}

	protected bool _0024Bkc(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024tIe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024VIe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024sIe())
		{
			Fix64 zero = Fix64.Zero;
			int _2 = 0;
			bool flag = _0024TIe(_1, out _2);
			if (flag)
			{
				zero += new Fix64(_2);
			}
			_1 = (flag ? zero : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024VIe(_1);
	}

	private bool _0024XIe(PropertiesId _1, out Fix64 _1)
	{
		return _0024yIe(_1, out _1);
	}

	bool IPropertiesProvider._0024JIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XIe
		return this._0024XIe(_1, out _1);
	}

	protected virtual bool _0024yIe(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024tIe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024VIe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024sIe())
		{
			Fix64 fix = Fix64.MaxValue;
			int _2 = 0;
			bool flag = _0024TIe(_1, out _2);
			if (flag)
			{
				fix = Formula._0024qF(new Fix64(_2), fix);
			}
			_1 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024VIe(_1);
	}

	private bool _0024YIe(PropertiesId _1, out Fix64 _1)
	{
		return _0024zIe(_1, out _1);
	}

	bool IPropertiesProvider._0024kIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YIe
		return this._0024YIe(_1, out _1);
	}

	protected virtual bool _0024zIe(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024tIe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024VIe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024sIe())
		{
			Fix64 fix = Fix64.MinValue;
			int _2 = 0;
			bool flag = _0024TIe(_1, out _2);
			if (flag)
			{
				fix = Formula._0024PF(new Fix64(_2), fix);
			}
			_1 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024VIe(_1);
	}

	private bool _0024ZIe(PropertiesId _1, out Fix64 _1)
	{
		return _0024aje(_1, out _1);
	}

	bool IPropertiesProvider._0024KIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZIe
		return this._0024ZIe(_1, out _1);
	}

	protected virtual bool _0024aje(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024tIe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024VIe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024sIe())
		{
			_1 = Fix64.One;
			int _2 = 0;
			bool flag = _0024TIe(_1, out _2);
			if (flag)
			{
				_1 *= Fix64.One + new Fix64(_2);
			}
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024VIe(_1);
	}

	private bool _0024Aje(PropertiesId _1, out Fix64 _1)
	{
		return _0024bje(_1, out _1);
	}

	bool IPropertiesProvider._0024lIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Aje
		return this._0024Aje(_1, out _1);
	}

	protected virtual bool _0024bje(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024tIe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024VIe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024sIe())
		{
			_1 = Fix64.One;
			int _2 = 0;
			bool flag = _0024TIe(_1, out _2);
			if (flag)
			{
				_1 *= Fix64.One - new Fix64(_2);
			}
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024VIe(_1);
	}

	private void _0024Bje(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024LIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bje
		this._0024Bje(_1);
	}

	private void _0024cje(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024mIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cje
		this._0024cje(_1);
	}

	protected virtual void _0024Cje()
	{
		foreach (CommonPropertyInfo properties in Config.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024qw(properties.Id);
		}
	}
}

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
	private ConfigDataTearlessGateBufInfo _0024Bqb;

	protected IGamePlayerTearlessGateEnv m_env;

	protected ITearlessGateBufOwner m_owner;

	protected bool m_isInvalid;

	public ConfigDataTearlessGateBufInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024Bqb;
		}
		[CompilerGenerated]
		private set
		{
			_0024Bqb = value;
		}
	}

	public TearlessGateBufBase(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
	{
		Config = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(_1);
		m_env = _1;
		m_owner = _1;
		_0024Ope();
	}

	public int _0024Cpe()
	{
		return Config.ID;
	}

	protected Grid2D _0024Zmc()
	{
		if (m_owner == null)
		{
			return Grid2D.Null;
		}
		return m_owner._0024Woe();
	}

	public TearlessGateBufFuncType _0024dpe()
	{
		return Config.FuncType;
	}

	public TearlessGateStageType _0024Dpe()
	{
		return Config.StageType;
	}

	public bool _0024aMc()
	{
		Grid2D grid2D = Grid2D.Null;
		if (m_owner is TearlessGateMonster tearlessGateMonster)
		{
			grid2D = tearlessGateMonster._0024Bnc().Pos;
		}
		return m_env._0024xoe(Config.ActiveCondIds, grid2D);
	}

	public virtual bool _0024epe()
	{
		if (m_isInvalid)
		{
			return false;
		}
		if (!_0024aMc())
		{
			return false;
		}
		return true;
	}

	public void _0024Epe()
	{
		m_isInvalid = true;
	}

	protected void _0024AMc()
	{
		if (m_owner != null)
		{
			m_owner._0024Voe(this);
		}
	}

	public virtual bool _0024fpe()
	{
		return Config.PropertiesList.Count > 0;
	}

	protected virtual bool _0024Fpe(PropertiesId _1, out int _1)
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

	private bool _0024gpe(int _1)
	{
		return _0024Gpe(_1);
	}

	bool IPropertiesProvider._0024enC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gpe
		return this._0024gpe(_1);
	}

	protected virtual bool _0024Gpe(int _1)
	{
		return (_0024Ipe() & (1 << _1)) != 0;
	}

	private bool _0024hpe(PropertiesId _1)
	{
		return _0024Hpe(_1);
	}

	bool IPropertiesProvider._0024EnC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hpe
		return this._0024hpe(_1);
	}

	protected virtual bool _0024Hpe(PropertiesId _1)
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

	private int _0024ipe()
	{
		return _0024Ipe();
	}

	int IPropertiesProvider._0024fnC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ipe
		return this._0024ipe();
	}

	protected virtual int _0024Ipe()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024jpe(PropertiesId _1, out Fix64 _1)
	{
		return _0024bMc(_1, out _1);
	}

	bool IPropertiesProvider._0024FnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jpe
		return this._0024jpe(_1, out _1);
	}

	protected bool _0024bMc(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024fpe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024Hpe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024epe())
		{
			Fix64 zero = Fix64.Zero;
			int _2 = 0;
			bool flag = _0024Fpe(_1, out _2);
			if (flag)
			{
				zero += new Fix64(_2);
			}
			_1 = (flag ? zero : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024Hpe(_1);
	}

	private bool _0024Jpe(PropertiesId _1, out Fix64 _1)
	{
		return _0024kpe(_1, out _1);
	}

	bool IPropertiesProvider._0024gnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jpe
		return this._0024Jpe(_1, out _1);
	}

	protected virtual bool _0024kpe(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024fpe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024Hpe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024epe())
		{
			Fix64 fix = Fix64.MaxValue;
			int _2 = 0;
			bool flag = _0024Fpe(_1, out _2);
			if (flag)
			{
				fix = Formula._0024QF(new Fix64(_2), fix);
			}
			_1 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024Hpe(_1);
	}

	private bool _0024Kpe(PropertiesId _1, out Fix64 _1)
	{
		return _0024lpe(_1, out _1);
	}

	bool IPropertiesProvider._0024GnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kpe
		return this._0024Kpe(_1, out _1);
	}

	protected virtual bool _0024lpe(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024fpe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024Hpe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024epe())
		{
			Fix64 fix = Fix64.MinValue;
			int _2 = 0;
			bool flag = _0024Fpe(_1, out _2);
			if (flag)
			{
				fix = Formula._0024qF(new Fix64(_2), fix);
			}
			_1 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024Hpe(_1);
	}

	private bool _0024Lpe(PropertiesId _1, out Fix64 _1)
	{
		return _0024mpe(_1, out _1);
	}

	bool IPropertiesProvider._0024hnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lpe
		return this._0024Lpe(_1, out _1);
	}

	protected virtual bool _0024mpe(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024fpe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024Hpe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024epe())
		{
			_1 = Fix64.One;
			int _2 = 0;
			bool flag = _0024Fpe(_1, out _2);
			if (flag)
			{
				_1 *= Fix64.One + new Fix64(_2);
			}
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024Hpe(_1);
	}

	private bool _0024Mpe(PropertiesId _1, out Fix64 _1)
	{
		return _0024npe(_1, out _1);
	}

	bool IPropertiesProvider._0024HnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mpe
		return this._0024Mpe(_1, out _1);
	}

	protected virtual bool _0024npe(PropertiesId _1, out Fix64 _1)
	{
		if (!_0024fpe())
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (!_0024Hpe(_1))
		{
			_1 = Fix64.Zero;
			return false;
		}
		if (_0024epe())
		{
			_1 = Fix64.One;
			int _2 = 0;
			bool flag = _0024Fpe(_1, out _2);
			if (flag)
			{
				_1 *= Fix64.One - new Fix64(_2);
			}
			return flag;
		}
		_1 = Fix64.Zero;
		return _0024Hpe(_1);
	}

	private void _0024Npe(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024inC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Npe
		this._0024Npe(_1);
	}

	private void _0024ope(Action<int> _1)
	{
	}

	void IPropertiesProvider._0024InC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ope
		this._0024ope(_1);
	}

	protected virtual void _0024Ope()
	{
		foreach (CommonPropertyInfo properties in Config.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024Pw(properties.Id);
		}
	}
}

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
	private ConfigDataTearlessGateBufInfo _0024zqb;

	protected IGamePlayerTearlessGateEnv m_env;

	protected ITearlessGateBufOwner m_owner;

	protected bool m_isInvalid;

	public ConfigDataTearlessGateBufInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024zqb;
		}
		[CompilerGenerated]
		private set
		{
			_0024zqb = value;
		}
	}

	public TearlessGateBufBase(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
	{
		Config = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(p1);
		m_env = p2;
		m_owner = p3;
		_0024DQe();
	}

	public int _0024Rqe()
	{
		return Config.ID;
	}

	protected Grid2D _0024Nnc()
	{
		if (m_owner == null)
		{
			return Grid2D.Null;
		}
		return m_owner._0024LPe();
	}

	public TearlessGateBufFuncType _0024sqe()
	{
		return Config.FuncType;
	}

	public TearlessGateStageType _0024Sqe()
	{
		return Config.StageType;
	}

	public bool _0024onc()
	{
		Grid2D p = Grid2D.Null;
		if (m_owner is TearlessGateMonster tearlessGateMonster)
		{
			p = tearlessGateMonster._0024PNc().Pos;
		}
		return m_env._0024mPe(Config.ActiveCondIds, p);
	}

	public virtual bool _0024tqe()
	{
		if (m_isInvalid)
		{
			return false;
		}
		if (!_0024onc())
		{
			return false;
		}
		return true;
	}

	public void _0024Tqe()
	{
		m_isInvalid = true;
	}

	protected void _0024Onc()
	{
		if (m_owner != null)
		{
			m_owner._0024KPe(this);
		}
	}

	public virtual bool _0024uqe()
	{
		return Config.PropertiesList.Count > 0;
	}

	protected virtual bool _0024Uqe(PropertiesId p1, out int p2)
	{
		p2 = 0;
		foreach (CommonPropertyInfo properties in Config.PropertiesList)
		{
			if (properties.Id == p1)
			{
				p2 = properties.Value;
				return true;
			}
		}
		return false;
	}

	private bool _0024vqe(int p1)
	{
		return _0024Vqe(p1);
	}

	bool IPropertiesProvider._0024CoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vqe
		return this._0024vqe(p1);
	}

	protected virtual bool _0024Vqe(int p1)
	{
		return (_0024Xqe() & (1 << p1)) != 0;
	}

	private bool _0024wqe(PropertiesId p1)
	{
		return _0024Wqe(p1);
	}

	bool IPropertiesProvider._0024doC(PropertiesId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wqe
		return this._0024wqe(p1);
	}

	protected virtual bool _0024Wqe(PropertiesId p1)
	{
		foreach (CommonPropertyInfo properties in Config.PropertiesList)
		{
			if (properties.Id == p1)
			{
				return true;
			}
		}
		return false;
	}

	private int _0024xqe()
	{
		return _0024Xqe();
	}

	int IPropertiesProvider._0024DoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xqe
		return this._0024xqe();
	}

	protected virtual int _0024Xqe()
	{
		return m_propertiesGroupMask;
	}

	private bool _0024yqe(PropertiesId p1, out Fix64 p2)
	{
		return _0024pnc(p1, out p2);
	}

	bool IPropertiesProvider._0024eoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yqe
		return this._0024yqe(p1, out p2);
	}

	protected bool _0024pnc(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024uqe())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024Wqe(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024tqe())
		{
			Fix64 zero = Fix64.Zero;
			int p3 = 0;
			bool flag = _0024Uqe(p1, out p3);
			if (flag)
			{
				zero += new Fix64(p3);
			}
			p2 = (flag ? zero : Fix64.Zero);
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024Wqe(p1);
	}

	private bool _0024Yqe(PropertiesId p1, out Fix64 p2)
	{
		return _0024zqe(p1, out p2);
	}

	bool IPropertiesProvider._0024EoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yqe
		return this._0024Yqe(p1, out p2);
	}

	protected virtual bool _0024zqe(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024uqe())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024Wqe(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024tqe())
		{
			Fix64 fix = Fix64.MaxValue;
			int p3 = 0;
			bool flag = _0024Uqe(p1, out p3);
			if (flag)
			{
				fix = Formula._0024QF(new Fix64(p3), fix);
			}
			p2 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024Wqe(p1);
	}

	private bool _0024Zqe(PropertiesId p1, out Fix64 p2)
	{
		return _0024aQe(p1, out p2);
	}

	bool IPropertiesProvider._0024foC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zqe
		return this._0024Zqe(p1, out p2);
	}

	protected virtual bool _0024aQe(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024uqe())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024Wqe(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024tqe())
		{
			Fix64 fix = Fix64.MinValue;
			int p3 = 0;
			bool flag = _0024Uqe(p1, out p3);
			if (flag)
			{
				fix = Formula._0024qF(new Fix64(p3), fix);
			}
			p2 = (flag ? fix : Fix64.Zero);
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024Wqe(p1);
	}

	private bool _0024AQe(PropertiesId p1, out Fix64 p2)
	{
		return _0024bQe(p1, out p2);
	}

	bool IPropertiesProvider._0024FoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AQe
		return this._0024AQe(p1, out p2);
	}

	protected virtual bool _0024bQe(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024uqe())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024Wqe(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024tqe())
		{
			p2 = Fix64.One;
			int p3 = 0;
			bool flag = _0024Uqe(p1, out p3);
			if (flag)
			{
				p2 *= Fix64.One + new Fix64(p3);
			}
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024Wqe(p1);
	}

	private bool _0024BQe(PropertiesId p1, out Fix64 p2)
	{
		return _0024cQe(p1, out p2);
	}

	bool IPropertiesProvider._0024goC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BQe
		return this._0024BQe(p1, out p2);
	}

	protected virtual bool _0024cQe(PropertiesId p1, out Fix64 p2)
	{
		if (!_0024uqe())
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (!_0024Wqe(p1))
		{
			p2 = Fix64.Zero;
			return false;
		}
		if (_0024tqe())
		{
			p2 = Fix64.One;
			int p3 = 0;
			bool flag = _0024Uqe(p1, out p3);
			if (flag)
			{
				p2 *= Fix64.One - new Fix64(p3);
			}
			return flag;
		}
		p2 = Fix64.Zero;
		return _0024Wqe(p1);
	}

	private void _0024CQe(Action<int> p1)
	{
	}

	void IPropertiesProvider._0024GoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CQe
		this._0024CQe(p1);
	}

	private void _0024dQe(Action<int> p1)
	{
	}

	void IPropertiesProvider._0024hoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dQe
		this._0024dQe(p1);
	}

	protected virtual void _0024DQe()
	{
		foreach (CommonPropertyInfo properties in Config.PropertiesList)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024rw(properties.Id);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasic : CommonActorCompBase, ICommonActorCompBasic, ICommonActorComp, ICommonActorBasic, IPropertiesProvider, IBufProvider
{
	[CompilerGenerated]
	private Action _0024Uj;

	[CompilerGenerated]
	private Action _0024vj;

	protected ICommonActorBasicDataContainer m_dc;

	protected IPropertiesProvider m_propertiesProvider;

	protected ActorCompBasePropertiesProvider m_basePropertiesProvider;

	protected ConfigDataCharacterInfo m_charConfig;

	protected ConfigDataCharacterBaseInfo m_charBaseConfig;

	private ActorSign? _0024Vj;

	private CareerType? _0024wj;

	private int _0024Wj;

	private int _0024xj;

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Uj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Uj, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Uj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Uj, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action _0024A
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024vj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024vj, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024vj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024vj, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CommonActorCompBasic(ICommonActorCompOwner p1, ICommonActorBasicDataContainer p2)
		: base(p1)
	{
		m_dc = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		int num = m_dc._0024TsC();
		m_charConfig = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		m_charBaseConfig = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
		int p = m_dc._0024usC();
		int p2 = m_dc._0024VsC();
		m_basePropertiesProvider = new ActorCompBasePropertiesProvider(m_owner, num, p, p2);
		m_propertiesProvider = m_basePropertiesProvider;
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024CgC()._0024upC(this);
		m_owner._0024tHd()._0024bOC(this);
		return true;
	}

	public bool _0024CoC(int p1)
	{
		return m_propertiesProvider._0024CoC(p1);
	}

	public bool _0024doC(PropertiesId p1)
	{
		return m_propertiesProvider._0024doC(p1);
	}

	public int _0024DoC()
	{
		return m_propertiesProvider._0024DoC();
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024eoC(p1, out p2);
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024EoC(p1, out p2);
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024foC(p1, out p2);
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024FoC(p1, out p2);
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024goC(p1, out p2);
	}

	public void _0024GoC(Action<int> p1)
	{
		m_propertiesProvider._0024GoC(p1);
	}

	public void _0024hoC(Action<int> p1)
	{
		m_propertiesProvider._0024hoC(p1);
	}

	public int _0024IJC()
	{
		return m_dc._0024TsC();
	}

	public int _0024WgC()
	{
		return m_dc._0024usC();
	}

	public int _0024xgC()
	{
		return m_dc._0024VsC();
	}

	public ActorSign _0024XgC()
	{
		if (_0024Vj.HasValue)
		{
			return _0024Vj.Value;
		}
		return m_charConfig.ActorSign;
	}

	public EthnicType _0024ygC()
	{
		return m_charConfig.Ethnic;
	}

	public List<CliqueType> _0024YgC()
	{
		return m_charConfig.Clique;
	}

	public ActorGender _0024zgC()
	{
		return m_charConfig.Gender;
	}

	public CareerType _0024ZgC()
	{
		if (_0024wj.HasValue)
		{
			return _0024wj.Value;
		}
		return m_charConfig.Career;
	}

	public Rarity _0024aGC()
	{
		return m_charConfig.GetRarity(_0024xgC());
	}

	public Rarity _0024jJC()
	{
		return m_charConfig.Rarity;
	}

	public int _0024JJC()
	{
		return m_dc._0024xsC();
	}

	public int _0024kJC()
	{
		if (_0024Wj != 0)
		{
			return _0024Wj;
		}
		return m_dc._0024XsC();
	}

	public int _0024KJC()
	{
		if (_0024xj != 0)
		{
			return _0024xj;
		}
		return m_dc._0024ysC();
	}

	public int _0024lJC()
	{
		return m_dc._0024YsC();
	}

	public ConfigDataCharacterInfo _0024yNC()
	{
		return m_charConfig;
	}

	private void _0024HoC(ActorSign? p1)
	{
		_0024Vj = p1;
	}

	void ICommonActorCompBasic._0024YNC(ActorSign? p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HoC
		this._0024HoC(p1);
	}

	private void _0024ioC(CareerType? p1)
	{
		_0024wj = p1;
	}

	void ICommonActorCompBasic._0024zNC(CareerType? p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ioC
		this._0024ioC(p1);
	}

	private void _0024IoC(List<int> p1)
	{
		if (m_basePropertiesProvider != null)
		{
			m_basePropertiesProvider._0024SV(p1);
		}
	}

	void ICommonActorCompBasic._0024ZNC(List<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IoC
		this._0024IoC(p1);
	}

	public void _0024aoC(int? p1)
	{
		m_dc._0024zsC(p1);
	}

	public void _0024AoC(int p1)
	{
		_0024Wj = p1;
	}

	public void _0024boC(int p1)
	{
		_0024xj = p1;
	}

	public int _0024TNC()
	{
		return m_dc._0024WsC();
	}

	public void _0024uNC()
	{
		m_dc._0024UsC();
		int p = m_dc._0024usC();
		m_basePropertiesProvider._0024RV(p);
		if (_0024Uj != null)
		{
			_0024Uj();
		}
	}

	public void _0024UNC(int p1)
	{
		m_dc._0024vsC(p1);
		m_basePropertiesProvider._0024RV(p1);
	}

	public void _0024vNC()
	{
		m_dc._0024wsC();
		int p = m_dc._0024VsC();
		m_basePropertiesProvider._0024sV(p);
		if (_0024vj != null)
		{
			_0024vj();
		}
	}

	public ConfigDataCharacterBaseInfo _0024XNC()
	{
		return m_charBaseConfig;
	}

	public void _0024VNC(Action p1)
	{
		_0024a += p1;
	}

	public void _0024wNC(Action p1)
	{
		_0024a -= p1;
	}

	public void _0024WNC(Action p1)
	{
		_0024A += p1;
	}

	public void _0024xNC(Action p1)
	{
		_0024A -= p1;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.Inherent;
	}

	public virtual IEnumerable<int> _0024JoC()
	{
		return m_charConfig.InherentBufIds;
	}

	public override void _0024koC()
	{
		base._0024koC();
		m_basePropertiesProvider._0024koC();
	}
}

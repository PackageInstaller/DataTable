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
	private Action _0024uj;

	[CompilerGenerated]
	private Action _0024Uj;

	protected ICommonActorBasicDataContainer m_dc;

	protected IPropertiesProvider m_propertiesProvider;

	protected ActorCompBasePropertiesProvider m_basePropertiesProvider;

	protected ConfigDataCharacterInfo m_charConfig;

	protected ConfigDataCharacterBaseInfo m_charBaseConfig;

	private ActorSign? _0024vj;

	private CareerType? _0024Vj;

	private int _0024wj;

	private int _0024Wj;

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024uj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024uj, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024uj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024uj, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action _0024A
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

	public CommonActorCompBasic(ICommonActorCompOwner _1, ICommonActorBasicDataContainer _1)
		: base(_1)
	{
		m_dc = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		int num = m_dc._0024vrC();
		m_charConfig = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		m_charBaseConfig = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
		int num2 = m_dc._0024VrC();
		int num3 = m_dc._0024xrC();
		m_basePropertiesProvider = new ActorCompBasePropertiesProvider(m_owner, num, num2, num3);
		m_propertiesProvider = m_basePropertiesProvider;
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024hfC()._0024VoC(this);
		m_owner._0024rGd()._0024CNC(this);
		return true;
	}

	public bool _0024enC(int _1)
	{
		return m_propertiesProvider._0024enC(_1);
	}

	public bool _0024EnC(PropertiesId _1)
	{
		return m_propertiesProvider._0024EnC(_1);
	}

	public int _0024fnC()
	{
		return m_propertiesProvider._0024fnC();
	}

	public bool _0024FnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024FnC(_1, out _1);
	}

	public bool _0024gnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024gnC(_1, out _1);
	}

	public bool _0024GnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024GnC(_1, out _1);
	}

	public bool _0024hnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024hnC(_1, out _1);
	}

	public bool _0024HnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024HnC(_1, out _1);
	}

	public void _0024inC(Action<int> _1)
	{
		m_propertiesProvider._0024inC(_1);
	}

	public void _0024InC(Action<int> _1)
	{
		m_propertiesProvider._0024InC(_1);
	}

	public int _0024MIC()
	{
		return m_dc._0024vrC();
	}

	public int _0024bFC()
	{
		return m_dc._0024VrC();
	}

	public int _0024BFC()
	{
		return m_dc._0024xrC();
	}

	public ActorSign _0024cFC()
	{
		if (_0024vj.HasValue)
		{
			return _0024vj.Value;
		}
		return m_charConfig.ActorSign;
	}

	public EthnicType _0024CFC()
	{
		return m_charConfig.Ethnic;
	}

	public List<CliqueType> _0024dFC()
	{
		return m_charConfig.Clique;
	}

	public ActorGender _0024DFC()
	{
		return m_charConfig.Gender;
	}

	public CareerType _0024eFC()
	{
		if (_0024Vj.HasValue)
		{
			return _0024Vj.Value;
		}
		return m_charConfig.Career;
	}

	public Rarity _0024EFC()
	{
		return m_charConfig.GetRarity(_0024BFC());
	}

	public Rarity _0024nIC()
	{
		return m_charConfig.Rarity;
	}

	public int _0024NIC()
	{
		return m_dc._0024YrC();
	}

	public int _0024oIC()
	{
		if (_0024wj != 0)
		{
			return _0024wj;
		}
		return m_dc._0024zrC();
	}

	public int _0024OIC()
	{
		if (_0024Wj != 0)
		{
			return _0024Wj;
		}
		return m_dc._0024ZrC();
	}

	public int _0024pIC()
	{
		return m_dc._0024aRC();
	}

	public ConfigDataCharacterInfo _0024ZMC()
	{
		return m_charConfig;
	}

	private void _0024jnC(ActorSign? _1)
	{
		_0024vj = _1;
	}

	void ICommonActorCompBasic._0024anC(ActorSign? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jnC
		this._0024jnC(_1);
	}

	private void _0024JnC(CareerType? _1)
	{
		_0024Vj = _1;
	}

	void ICommonActorCompBasic._0024AnC(CareerType? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JnC
		this._0024JnC(_1);
	}

	private void _0024knC(List<int> _1)
	{
		if (m_basePropertiesProvider != null)
		{
			m_basePropertiesProvider._0024rV(_1);
		}
	}

	void ICommonActorCompBasic._0024bnC(List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $knC
		this._0024knC(_1);
	}

	public void _0024BnC(int? _1)
	{
		m_dc._0024ARC(_1);
	}

	public void _0024cnC(int _1)
	{
		_0024wj = _1;
	}

	public void _0024CnC(int _1)
	{
		_0024Wj = _1;
	}

	public int _0024vMC()
	{
		return m_dc._0024yrC();
	}

	public void _0024VMC()
	{
		m_dc._0024wrC();
		int num = m_dc._0024VrC();
		m_basePropertiesProvider._0024qV(num);
		if (_0024uj != null)
		{
			_0024uj();
		}
	}

	public void _0024wMC(int _1)
	{
		m_dc._0024WrC(_1);
		m_basePropertiesProvider._0024qV(_1);
	}

	public void _0024WMC()
	{
		m_dc._0024XrC();
		int num = m_dc._0024xrC();
		m_basePropertiesProvider._0024QV(num);
		if (_0024Uj != null)
		{
			_0024Uj();
		}
	}

	public ConfigDataCharacterBaseInfo _0024zMC()
	{
		return m_charBaseConfig;
	}

	public void _0024xMC(Action _1)
	{
		_0024a += _1;
	}

	public void _0024XMC(Action _1)
	{
		_0024a -= _1;
	}

	public void _0024yMC(Action _1)
	{
		_0024A += _1;
	}

	public void _0024YMC(Action _1)
	{
		_0024A -= _1;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.Inherent;
	}

	public virtual IEnumerable<int> _0024lnC()
	{
		return m_charConfig.InherentBufIds;
	}

	public override void _0024LnC()
	{
		base._0024LnC();
		m_basePropertiesProvider._0024LnC();
	}
}

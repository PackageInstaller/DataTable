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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		int num = m_dc._0024yMC();
		m_charConfig = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		m_charBaseConfig = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
		int num2 = m_dc._0024YMC();
		int num3 = m_dc._0024anC();
		m_basePropertiesProvider = new ActorCompBasePropertiesProvider(m_owner, num, num2, num3);
		m_propertiesProvider = m_basePropertiesProvider;
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024Ocd()._0024zJC(this);
		m_owner._0024lAC()._0024zJC(this);
		m_owner._0024pcd()._0024gjC(this);
		return true;
	}

	public bool _0024HIC(int _1)
	{
		return m_propertiesProvider._0024HIC(_1);
	}

	public bool _0024iIC(PropertiesId _1)
	{
		return m_propertiesProvider._0024iIC(_1);
	}

	public int _0024IIC()
	{
		return m_propertiesProvider._0024IIC();
	}

	public bool _0024jIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024jIC(_1, out _1);
	}

	public bool _0024JIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024JIC(_1, out _1);
	}

	public bool _0024kIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024kIC(_1, out _1);
	}

	public bool _0024KIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024KIC(_1, out _1);
	}

	public bool _0024lIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024lIC(_1, out _1);
	}

	public void _0024LIC(Action<int> _1)
	{
		m_propertiesProvider._0024LIC(_1);
	}

	public void _0024mIC(Action<int> _1)
	{
		m_propertiesProvider._0024mIC(_1);
	}

	public int _0024QeC()
	{
		return m_dc._0024yMC();
	}

	public int _0024fbC()
	{
		return m_dc._0024YMC();
	}

	public int _0024FbC()
	{
		return m_dc._0024anC();
	}

	public ActorSign _0024gbC()
	{
		if (_0024vj.HasValue)
		{
			return _0024vj.Value;
		}
		return m_charConfig.ActorSign;
	}

	public EthnicType _0024GbC()
	{
		return m_charConfig.Ethnic;
	}

	public List<CliqueType> _0024hbC()
	{
		return m_charConfig.Clique;
	}

	public ActorGender _0024HbC()
	{
		return m_charConfig.Gender;
	}

	public CareerType _0024ibC()
	{
		if (_0024Vj.HasValue)
		{
			return _0024Vj.Value;
		}
		return m_charConfig.Career;
	}

	public Rarity _0024IbC()
	{
		return m_charConfig.GetRarity(_0024FbC());
	}

	public Rarity _0024reC()
	{
		return m_charConfig.Rarity;
	}

	public int _0024ReC()
	{
		return m_dc._0024BnC();
	}

	public int _0024seC()
	{
		if (_0024wj != 0)
		{
			return _0024wj;
		}
		return m_dc._0024cnC();
	}

	public int _0024SeC()
	{
		if (_0024Wj != 0)
		{
			return _0024Wj;
		}
		return m_dc._0024CnC();
	}

	public int _0024teC()
	{
		return m_dc._0024dnC();
	}

	public ConfigDataCharacterInfo _0024dIC()
	{
		return m_charConfig;
	}

	private void _0024MIC(ActorSign? _1)
	{
		_0024vj = _1;
	}

	void ICommonActorCompBasic._0024DIC(ActorSign? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MIC
		this._0024MIC(_1);
	}

	private void _0024nIC(CareerType? _1)
	{
		_0024Vj = _1;
	}

	void ICommonActorCompBasic._0024eIC(CareerType? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nIC
		this._0024nIC(_1);
	}

	private void _0024NIC(List<int> _1)
	{
		if (m_basePropertiesProvider != null)
		{
			m_basePropertiesProvider._0024RV(_1);
		}
	}

	void ICommonActorCompBasic._0024EIC(List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NIC
		this._0024NIC(_1);
	}

	public void _0024fIC(int? _1)
	{
		m_dc._0024DnC(_1);
	}

	public void _0024FIC(int _1)
	{
		_0024wj = _1;
	}

	public void _0024gIC(int _1)
	{
		_0024Wj = _1;
	}

	public int _0024YiC()
	{
		return m_dc._0024bnC();
	}

	public void _0024ziC()
	{
		m_dc._0024zMC();
		int num = m_dc._0024YMC();
		m_basePropertiesProvider._0024QV(num);
		if (_0024uj != null)
		{
			_0024uj();
		}
	}

	public void _0024ZiC(int _1)
	{
		m_dc._0024ZMC(_1);
		m_basePropertiesProvider._0024QV(_1);
	}

	public void _0024aIC()
	{
		m_dc._0024AnC();
		int num = m_dc._0024anC();
		m_basePropertiesProvider._0024rV(num);
		if (_0024Uj != null)
		{
			_0024Uj();
		}
	}

	public ConfigDataCharacterBaseInfo _0024CIC()
	{
		return m_charBaseConfig;
	}

	public void _0024AIC(Action _1)
	{
		_0024a += _1;
	}

	public void _0024bIC(Action _1)
	{
		_0024a -= _1;
	}

	public void _0024BIC(Action _1)
	{
		_0024A += _1;
	}

	public void _0024cIC(Action _1)
	{
		_0024A -= _1;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.Inherent;
	}

	public virtual IEnumerable<int> _0024OIC()
	{
		return m_charConfig.InherentBufIds;
	}

	public override void _0024pIC()
	{
		base._0024pIC();
		m_basePropertiesProvider._0024pIC();
	}
}

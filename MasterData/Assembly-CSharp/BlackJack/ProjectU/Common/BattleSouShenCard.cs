using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleSouShenCard : ISouShenBufOwner
{
	private readonly int _0024tr;

	private SouShenSimpleCardInfo _0024Tr;

	private NumericalCalculator _0024ur = new NumericalCalculator();

	private BattleActorBase _0024Ur;

	private List<SouShenTag> _0024vr = new List<SouShenTag>();

	protected int m_randomSeed;

	protected IBattleSouShenCardEnv m_env;

	public BattleSouShenCard(int _1, int _1, IBattleSouShenCardEnv _1)
	{
		_0024tr = _1;
		_0024RLA(_1);
		m_env = _1;
		_0024mLA();
	}

	public void _0024mLA()
	{
		_0024vLA();
		_0024vr.Clear();
		_0024vr.AddRange(_0024nLA().Tags);
		if (_0024ULA())
		{
			m_randomSeed = m_env._0024hRC();
		}
	}

	public int _0024MLA()
	{
		return _0024Tr._0024dmb();
	}

	public ConfigDataSouShenCardInfo _0024nLA()
	{
		return ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_0024MLA());
	}

	public int _0024NLA()
	{
		return _0024tr;
	}

	public SouShenCardType _0024oLA()
	{
		return _0024qLA()._0024Cmb();
	}

	public bool _0024OLA(SouShenTag _1)
	{
		return _0024vr.Contains(_1);
	}

	public void _0024pLA(SouShenTag _1)
	{
		if (!_0024vr.Contains(_1))
		{
			_0024vr.Add(_1);
		}
	}

	public void _0024PLA(SouShenTag _1)
	{
		_0024vr.Remove(_1);
	}

	public SouShenSimpleCardInfo _0024qLA()
	{
		return _0024Tr;
	}

	public int _0024QLA()
	{
		return _0024Tr._0024wdd();
	}

	public Fix64 _0024rLA()
	{
		return _0024wLA(NumericalId.NumericalId_CardCost);
	}

	private void _0024RLA(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		switch (configDataSouShenCardInfo.CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
			_0024Tr = new SouShenCharacterSimpleCardInfo(configDataSouShenCardInfo);
			break;
		case SouShenCardType.SouShenCardType_Monster:
			_0024Tr = new SouShenMonsterSimpleCardInfo(configDataSouShenCardInfo);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024Tr = new SouShenSpellSimpleCardInfo(configDataSouShenCardInfo);
			break;
		}
	}

	public void _0024sLA(BattleActorBase _1)
	{
		_0024Ur = _1;
	}

	public BattleActorBase _0024SLA()
	{
		return _0024Ur;
	}

	public bool _0024tLA()
	{
		if (!(_0024Tr is SouShenSpellSimpleCardInfo souShenSpellSimpleCardInfo))
		{
			return false;
		}
		return souShenSpellSimpleCardInfo._0024Emb() != null;
	}

	public int _0024TLA()
	{
		return m_randomSeed;
	}

	public bool _0024uLA(SouShenCardType _1, SouShenTag _1)
	{
		if (_1 != SouShenCardType.SouShenCardType_None && _0024oLA() != _1)
		{
			return false;
		}
		if (_1 != SouShenTag.SouShenTag_None && !_0024OLA(_1))
		{
			return false;
		}
		return true;
	}

	private bool _0024ULA()
	{
		return _0024tLA();
	}

	private void _0024vLA()
	{
		_0024ur._0024zLA();
		_0024VLA();
	}

	public void _0024VLA()
	{
		_0024ur._0024YLA(NumericalId.NumericalId_CardCost, new Fix64(_0024qLA()._0024wdd()));
	}

	public Fix64 _0024wLA(NumericalId _1)
	{
		return _0024ur._0024ZLA(_1);
	}

	public void _0024WLA(NumericalId _1, NumericalALG _1, Fix64 _1)
	{
		_0024ur._0024amA(_1, _1, _1);
	}
}

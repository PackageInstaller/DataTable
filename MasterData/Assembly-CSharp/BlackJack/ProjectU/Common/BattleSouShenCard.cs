using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleSouShenCard : ISouShenBufOwner
{
	private readonly int _0024xr;

	private SouShenSimpleCardInfo _0024Xr;

	private NumericalCalculator _0024yr = new NumericalCalculator();

	private BattleActorBase _0024Yr;

	private List<SouShenTag> _0024zr = new List<SouShenTag>();

	protected int m_randomSeed;

	protected IBattleSouShenCardEnv m_env;

	public BattleSouShenCard(int _1, int _1, IBattleSouShenCardEnv _1)
	{
		_0024xr = _1;
		_0024wLA(_1);
		m_env = _1;
		_0024QLA();
	}

	public void _0024QLA()
	{
		_0024ZLA();
		_0024zr.Clear();
		_0024zr.AddRange(_0024RLA().Tags);
		if (_0024zLA())
		{
			m_randomSeed = m_env._0024JwC();
		}
	}

	public int _0024rLA()
	{
		return _0024Xr._0024Gmb();
	}

	public ConfigDataSouShenCardInfo _0024RLA()
	{
		return ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_0024rLA());
	}

	public int _0024sLA()
	{
		return _0024xr;
	}

	public SouShenCardType _0024SLA()
	{
		return _0024ULA()._0024gmb();
	}

	public bool _0024tLA(SouShenTag _1)
	{
		return _0024zr.Contains(_1);
	}

	public void _0024TLA(SouShenTag _1)
	{
		if (!_0024zr.Contains(_1))
		{
			_0024zr.Add(_1);
		}
	}

	public void _0024uLA(SouShenTag _1)
	{
		_0024zr.Remove(_1);
	}

	public SouShenSimpleCardInfo _0024ULA()
	{
		return _0024Xr;
	}

	public int _0024vLA()
	{
		return _0024Xr._0024yHd();
	}

	public Fix64 _0024VLA()
	{
		return _0024AmA(NumericalId.NumericalId_CardCost);
	}

	private void _0024wLA(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		switch (configDataSouShenCardInfo.CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
			_0024Xr = new SouShenCharacterSimpleCardInfo(configDataSouShenCardInfo);
			break;
		case SouShenCardType.SouShenCardType_Monster:
			_0024Xr = new SouShenMonsterSimpleCardInfo(configDataSouShenCardInfo);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024Xr = new SouShenSpellSimpleCardInfo(configDataSouShenCardInfo);
			break;
		}
	}

	public void _0024WLA(BattleActorBase _1)
	{
		_0024Yr = _1;
	}

	public BattleActorBase _0024xLA()
	{
		return _0024Yr;
	}

	public bool _0024XLA()
	{
		if (!(_0024Xr is SouShenSpellSimpleCardInfo souShenSpellSimpleCardInfo))
		{
			return false;
		}
		return souShenSpellSimpleCardInfo._0024imb() != null;
	}

	public int _0024yLA()
	{
		return m_randomSeed;
	}

	public bool _0024YLA(SouShenCardType _1, SouShenTag _1)
	{
		if (_1 != SouShenCardType.SouShenCardType_None && _0024SLA() != _1)
		{
			return false;
		}
		if (_1 != SouShenTag.SouShenTag_None && !_0024tLA(_1))
		{
			return false;
		}
		return true;
	}

	private bool _0024zLA()
	{
		return _0024XLA();
	}

	private void _0024ZLA()
	{
		_0024yr._0024DmA();
		_0024amA();
	}

	public void _0024amA()
	{
		_0024yr._0024dmA(NumericalId.NumericalId_CardCost, new Fix64(_0024ULA()._0024yHd()));
	}

	public Fix64 _0024AmA(NumericalId _1)
	{
		return _0024yr._0024emA(_1);
	}

	public void _0024bmA(NumericalId _1, NumericalALG _1, Fix64 _1)
	{
		_0024yr._0024EmA(_1, _1, _1);
	}
}

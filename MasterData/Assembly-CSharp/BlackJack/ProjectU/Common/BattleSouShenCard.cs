using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleSouShenCard : ISouShenBufOwner
{
	private readonly int _0024hR;

	private SouShenSimpleCardInfo _0024HR;

	private NumericalCalculator _0024iR = new NumericalCalculator();

	private BattleActorBase _0024IR;

	private List<SouShenTag> _0024jR = new List<SouShenTag>();

	protected int m_randomSeed;

	protected IBattleSouShenCardEnv m_env;

	public BattleSouShenCard(int p1, int p2, IBattleSouShenCardEnv p3)
	{
		_0024hR = p2;
		_0024mmA(p1);
		m_env = p3;
		_0024GmA();
	}

	public void _0024GmA()
	{
		_0024PmA();
		_0024jR.Clear();
		_0024jR.AddRange(_0024HmA().Tags);
		if (_0024pmA())
		{
			m_randomSeed = m_env._0024kxC();
		}
	}

	public int _0024hmA()
	{
		return _0024HR._0024MMb();
	}

	public ConfigDataSouShenCardInfo _0024HmA()
	{
		return ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_0024hmA());
	}

	public int _0024imA()
	{
		return _0024hR;
	}

	public SouShenCardType _0024ImA()
	{
		return _0024KmA()._0024mMb();
	}

	public bool _0024jmA(SouShenTag p1)
	{
		return _0024jR.Contains(p1);
	}

	public void _0024JmA(SouShenTag p1)
	{
		if (!_0024jR.Contains(p1))
		{
			_0024jR.Add(p1);
		}
	}

	public void _0024kmA(SouShenTag p1)
	{
		_0024jR.Remove(p1);
	}

	public SouShenSimpleCardInfo _0024KmA()
	{
		return _0024HR;
	}

	public int _0024lmA()
	{
		return _0024HR._0024ajd();
	}

	public Fix64 _0024LmA()
	{
		return _0024QmA(NumericalId.NumericalId_CardCost);
	}

	private void _0024mmA(int p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		switch (configDataSouShenCardInfo.CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
			_0024HR = new SouShenCharacterSimpleCardInfo(configDataSouShenCardInfo);
			break;
		case SouShenCardType.SouShenCardType_Monster:
			_0024HR = new SouShenMonsterSimpleCardInfo(configDataSouShenCardInfo);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			_0024HR = new SouShenSpellSimpleCardInfo(configDataSouShenCardInfo);
			break;
		}
	}

	public void _0024MmA(BattleActorBase p1)
	{
		_0024IR = p1;
	}

	public BattleActorBase _0024nmA()
	{
		return _0024IR;
	}

	public bool _0024NmA()
	{
		if (!(_0024HR is SouShenSpellSimpleCardInfo souShenSpellSimpleCardInfo))
		{
			return false;
		}
		return souShenSpellSimpleCardInfo._0024oMb() != null;
	}

	public int _0024omA()
	{
		return m_randomSeed;
	}

	public bool _0024OmA(SouShenCardType p1, SouShenTag p2)
	{
		if (p1 != SouShenCardType.SouShenCardType_None && _0024ImA() != p1)
		{
			return false;
		}
		if (p2 != SouShenTag.SouShenTag_None && !_0024jmA(p2))
		{
			return false;
		}
		return true;
	}

	private bool _0024pmA()
	{
		return _0024NmA();
	}

	private void _0024PmA()
	{
		_0024iR._0024TmA();
		_0024qmA();
	}

	public void _0024qmA()
	{
		_0024iR._0024tmA(NumericalId.NumericalId_CardCost, new Fix64(_0024KmA()._0024ajd()));
	}

	public Fix64 _0024QmA(NumericalId p1)
	{
		return _0024iR._0024umA(p1);
	}

	public void _0024rmA(NumericalId p1, NumericalALG p2, Fix64 p3)
	{
		_0024iR._0024UmA(p1, p2, p3);
	}
}

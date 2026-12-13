using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorWeatherBuf : BattleActorChar
{
	[CompilerGenerated]
	private int _0024Xo;

	private ConfigDataWeatherBufInfo _0024yo;

	private BattleGrid _0024Yo;

	private List<BattleGridInfo4Move> _0024zo = new List<BattleGridInfo4Move>();

	protected int m_weatherLevel;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024Xo;
		}
		[CompilerGenerated]
		set
		{
			_0024Xo = value;
		}
	}

	public ConfigDataWeatherBufInfo Config => _0024yo;

	public int WeatherLevel
	{
		get
		{
			return m_weatherLevel;
		}
		set
		{
			m_weatherLevel = value;
		}
	}

	public int WeatherBufLevelInfoId => Config.LevelInfos.Find((LevelInfo levelInfo) => levelInfo.Level == m_weatherLevel)?.LevelConfigId ?? 0;

	public BattleActorWeatherBuf(ConfigDataWeatherBufInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024yo = _1;
	}

	protected override IBattleActorCompBasicCtx _0024SaC()
	{
		m_compBasicCtx = new BattleFacilitieCompBasicCtx(this, m_sourceType, m_actorId);
		return m_compBasicCtx;
	}

	protected override IBattleActorCompAttackableTarget _0024UaC()
	{
		return new BattleActorCompAttackableTarget4Facilite(this);
	}

	protected override IBattleActorCompFightCtx _0024vaC(int _1, int _1)
	{
		return new BattleActorCompFightCtx4Facilite(this, _1, _1);
	}

	protected override ICommonActorCompBasic _0024AAC(bool _1)
	{
		return new CommonActorCompBasicFake(this, _0024yo.CharacterID);
	}

	protected override ICommonActorCompSkill _0024raC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, new BattleActorFaciliteCharacterDataContainer());
	}

	protected override IBattleActorCompAI _0024XaC(string _1)
	{
		return null;
	}

	protected override BattleActorCompMoveable _0024LeC()
	{
		return null;
	}

	protected override IBattleActorCompAction _0024meC()
	{
		return new BattleFacilitieComAction(this);
	}

	protected override ICommonActorCompBattlePower _0024BAC()
	{
		return new CommonActorCompBattlePowerFake(this);
	}

	public override void _0024IeC()
	{
	}

	public void _0024JcA(int _1)
	{
		MasterID = _1;
		m_masterActor = m_actorEnv._0024RYC(_1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024JEC()
	{
		return _0024zo;
	}

	public override List<BattleGridInfo4Select> _0024kEC()
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}

	public override List<BattleGridInfo4Select> _0024lEC()
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}

	public override List<BattleGridInfo4Move> _0024EEC()
	{
		return EnumerableEmptyRefs.Empty4MoveGridLst;
	}

	public void _0024kcA(BattleActorBase _1, BattleGrid _1, int _1 = -1)
	{
		BattleActorWeatherBuf battleActorWeatherBuf = m_actorEnv._0024TYC();
		if (battleActorWeatherBuf != null && battleActorWeatherBuf != this)
		{
			battleActorWeatherBuf._0024SEC();
			battleActorWeatherBuf._0024oab(battleActorWeatherBuf, false);
		}
		_0024Yo = _1;
		_0024Yo._0024rH(this);
		ElapseTurn = _1;
		m_actorEnv._0024uYC(this);
		_0024zo.Clear();
		BattleGridInfo4Move item = new BattleGridInfo4Move
		{
			m_battleGrid = _0024Yo,
			m_stayable = true
		};
		_0024zo.Add(item);
	}

	public void _0024KcA()
	{
		ActionProcessWeatherBufLevelUp actionProcessWeatherBufLevelUp = ProcessFactory._0024pZA<ActionProcessWeatherBufLevelUp>(ProcessType.ProcessType_WeatherLevel);
		actionProcessWeatherBufLevelUp.m_owner = this;
		actionProcessWeatherBufLevelUp.m_level = WeatherLevel;
		actionProcessWeatherBufLevelUp.m_lifeTime = ElapseTurn;
		actionProcessWeatherBufLevelUp.m_curWeatherBuf = m_actorEnv._0024TYC();
		_0024dZc(actionProcessWeatherBufLevelUp);
	}

	public void _0024lcA(BattleActorBase _1)
	{
		if (WeatherLevel >= Config.MaxLevel)
		{
			return;
		}
		ElapseTurn = Config.ElapseTurn;
		WeatherLevel++;
		_0024KcA();
		foreach (KeyValuePair<int, ConfigDataWeatherBufLevelInfo> levelConfigInfo in Config.LevelConfigInfos)
		{
			foreach (int buff in levelConfigInfo.Value.BuffList)
			{
				_0024kcC(buff);
			}
		}
		if (!Config.LevelConfigInfos.ContainsKey(WeatherLevel))
		{
			return;
		}
		foreach (int buff2 in Config.LevelConfigInfos.get_Item(WeatherLevel).BuffList)
		{
			_0024jcC(buff2, 1, -1, BufSrcType.WeatherBuf, (BattleActorChar)_1, null, null, null);
		}
	}

	protected override void _0024kaC()
	{
		base._0024kaC();
	}

	public override void _0024SEC()
	{
		m_actorEnv._0024uYC(null);
		for (int i = 0; i < Config.BuffListWhenLeave.Count; i++)
		{
			_0024jcC(Config.BuffListWhenLeave.get_Item(i), 1, -1, BufSrcType.WeatherBuf, this, null, null, null);
		}
		base._0024SEC();
		_0024JBC(this, DamageSourceInfo.None);
		_0024McA();
	}

	public override void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024JBC(_1, _1);
		}
	}

	public override void _0024TeC()
	{
		base._0024TeC();
	}

	public override void _0024naC()
	{
		base._0024naC();
		_0024mcA();
		_0024LcA(-1, _1: false);
	}

	public void _0024LcA(int _1, bool _1)
	{
		if (ElapseTurn > 0)
		{
			ElapseTurn += _1;
		}
		if (ElapseTurn <= 0 && !_0024QbC())
		{
			_0024SEC();
			this._0024oab(this, false);
			m_actorEnv._0024iZC();
		}
		if (_1)
		{
			_0024KcA();
		}
	}

	public override void _0024qaC(BattleGrid _1)
	{
		_0024Yo._0024GH(this);
	}

	private void _0024mcA()
	{
		m_compAction._0024dMC(_1: true);
	}

	public override void _0024heC()
	{
		m_compAction._0024DMC();
		base._0024heC();
	}

	public override bool _0024hFC(FightCmdType _1, out int _1)
	{
		_1 = 1110;
		return false;
	}

	public override bool _0024HFC()
	{
		return false;
	}

	public override bool _0024BdC()
	{
		return false;
	}

	public override bool _0024OaC()
	{
		return false;
	}

	public void _0024McA()
	{
		foreach (BattleActorChar item in m_actorEnv._0024NqC())
		{
			if (item._0024vAC())
			{
				m_actorEnv._0024pab(item, item._0024dBC(), item.GetCurrHp());
			}
		}
	}
}

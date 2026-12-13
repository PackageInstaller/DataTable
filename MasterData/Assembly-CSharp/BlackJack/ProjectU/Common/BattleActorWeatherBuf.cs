using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorWeatherBuf : BattleActorChar
{
	[CompilerGenerated]
	private int _0024ro;

	private ConfigDataWeatherBufInfo _0024Ro;

	private BattleGrid _0024so;

	private List<BattleGridInfo4Move> _0024So = new List<BattleGridInfo4Move>();

	protected int m_weatherLevel;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024ro;
		}
		[CompilerGenerated]
		set
		{
			_0024ro = value;
		}
	}

	public ConfigDataWeatherBufInfo Config => _0024Ro;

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
		_0024Ro = _1;
	}

	protected override IBattleActorCompBasicCtx _0024oEC()
	{
		m_compBasicCtx = new BattleFacilitieCompBasicCtx(this, m_sourceType, m_actorId);
		return m_compBasicCtx;
	}

	protected override IBattleActorCompAttackableTarget _0024qEC()
	{
		return new BattleActorCompAttackableTarget4Facilite(this);
	}

	protected override IBattleActorCompFightCtx _0024QEC(int _1, int _1)
	{
		return new BattleActorCompFightCtx4Facilite(this, _1, _1);
	}

	protected override ICommonActorCompBasic _0024wEC(bool _1)
	{
		return new CommonActorCompBasicFake(this, _0024Ro.CharacterID);
	}

	protected override ICommonActorCompSkill _0024MEC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, new BattleActorFaciliteCharacterDataContainer());
	}

	protected override IBattleActorCompAI _0024tEC(string _1)
	{
		return null;
	}

	protected override BattleActorCompMoveable _0024hIC()
	{
		return null;
	}

	protected override IBattleActorCompAction _0024HIC()
	{
		return new BattleFacilitieComAction(this);
	}

	protected override ICommonActorCompBattlePower _0024xEC()
	{
		return new CommonActorCompBattlePowerFake(this);
	}

	public override void _0024eIC()
	{
	}

	public void _0024hcA(int _1)
	{
		MasterID = _1;
		m_masterActor = m_actorEnv._0024Tdd(_1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024FjC()
	{
		return _0024So;
	}

	public override List<BattleGridInfo4Select> _0024gjC()
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}

	public override List<BattleGridInfo4Select> _0024hjC()
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}

	public override List<BattleGridInfo4Move> _0024AjC()
	{
		return EnumerableEmptyRefs.Empty4MoveGridLst;
	}

	public void _0024HcA(BattleActorBase _1, BattleGrid _1, int _1 = -1)
	{
		BattleActorWeatherBuf battleActorWeatherBuf = m_actorEnv._0024Vdd();
		if (battleActorWeatherBuf != null && battleActorWeatherBuf != this)
		{
			battleActorWeatherBuf._0024OjC();
			battleActorWeatherBuf._0024Pab(battleActorWeatherBuf, false);
		}
		_0024so = _1;
		_0024so._0024RH(this);
		ElapseTurn = _1;
		m_actorEnv._0024wdd(this);
		_0024So.Clear();
		BattleGridInfo4Move item = new BattleGridInfo4Move
		{
			m_battleGrid = _0024so,
			m_stayable = true
		};
		_0024So.Add(item);
	}

	public void _0024icA()
	{
		ActionProcessWeatherBufLevelUp actionProcessWeatherBufLevelUp = ProcessFactory._0024QZA<ActionProcessWeatherBufLevelUp>(ProcessType.ProcessType_WeatherLevel);
		actionProcessWeatherBufLevelUp.m_owner = this;
		actionProcessWeatherBufLevelUp.m_level = WeatherLevel;
		actionProcessWeatherBufLevelUp.m_lifeTime = ElapseTurn;
		actionProcessWeatherBufLevelUp.m_curWeatherBuf = m_actorEnv._0024Vdd();
		_0024YDC(actionProcessWeatherBufLevelUp);
	}

	public void _0024IcA(BattleActorBase _1)
	{
		if (WeatherLevel >= Config.MaxLevel)
		{
			return;
		}
		ElapseTurn = Config.ElapseTurn;
		WeatherLevel++;
		_0024icA();
		foreach (KeyValuePair<int, ConfigDataWeatherBufLevelInfo> levelConfigInfo in Config.LevelConfigInfos)
		{
			foreach (int buff in levelConfigInfo.Value.BuffList)
			{
				_0024FGC(buff);
			}
		}
		if (!Config.LevelConfigInfos.ContainsKey(WeatherLevel))
		{
			return;
		}
		foreach (int buff2 in Config.LevelConfigInfos.get_Item(WeatherLevel).BuffList)
		{
			_0024EGC(buff2, 1, -1, BufSrcType.WeatherBuf, (BattleActorChar)_1, null, null, null);
		}
	}

	protected override void _0024FEC()
	{
		base._0024FEC();
	}

	public override void _0024OjC()
	{
		m_actorEnv._0024wdd(null);
		for (int i = 0; i < Config.BuffListWhenLeave.Count; i++)
		{
			_0024EGC(Config.BuffListWhenLeave.get_Item(i), 1, -1, BufSrcType.WeatherBuf, this, null, null, null);
		}
		base._0024OjC();
		_0024fgC(this, DamageSourceInfo.None);
		_0024kcA();
	}

	public override void _0024fgC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024fgC(_1, _1);
		}
	}

	public override void _0024PIC()
	{
		base._0024PIC();
	}

	public override void _0024IEC()
	{
		base._0024IEC();
		_0024JcA();
		_0024jcA(-1, _1: false);
	}

	public void _0024jcA(int _1, bool _1)
	{
		if (ElapseTurn > 0)
		{
			ElapseTurn += _1;
		}
		if (ElapseTurn <= 0 && !_0024MFC())
		{
			_0024OjC();
			this._0024Pab(this, false);
			m_actorEnv._0024ked();
		}
		if (_1)
		{
			_0024icA();
		}
	}

	public override void _0024LEC(BattleGrid _1)
	{
		_0024so._0024hH(this);
	}

	private void _0024JcA()
	{
		m_compAction._0024ZQC(_1: true);
	}

	public override void _0024CIC()
	{
		m_compAction._0024arC();
		base._0024CIC();
	}

	public override bool _0024DkC(FightCmdType _1, out int _1)
	{
		_1 = 1110;
		return false;
	}

	public override bool _0024ekC()
	{
		return false;
	}

	public override bool _0024xhC()
	{
		return false;
	}

	public override bool _0024kEC()
	{
		return false;
	}

	public void _0024kcA()
	{
		foreach (BattleActorChar item in m_actorEnv._0024qUC())
		{
			if (item._0024rfC())
			{
				m_actorEnv._0024Qab(item, item._0024zFC(), item.GetCurrHp());
			}
		}
	}
}

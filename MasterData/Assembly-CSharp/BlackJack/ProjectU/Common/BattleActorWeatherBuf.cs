using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorWeatherBuf : BattleActorChar
{
	[CompilerGenerated]
	private int _0024Yo;

	private ConfigDataWeatherBufInfo _0024zo;

	private BattleGrid _0024Zo;

	private List<BattleGridInfo4Move> _0024aO = new List<BattleGridInfo4Move>();

	protected int m_weatherLevel;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024Yo;
		}
		[CompilerGenerated]
		set
		{
			_0024Yo = value;
		}
	}

	public ConfigDataWeatherBufInfo Config => _0024zo;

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

	public int WeatherBufLevelInfoId => Config.LevelInfos.Find((LevelInfo p1) => p1.Level == m_weatherLevel)?.LevelConfigId ?? 0;

	public BattleActorWeatherBuf(ConfigDataWeatherBufInfo p1, ConfigDataCharacterInfo p2)
		: base(p2)
	{
		_0024zo = p1;
	}

	protected override IBattleActorCompBasicCtx _0024JFC()
	{
		m_compBasicCtx = new BattleFacilitieCompBasicCtx(this, m_sourceType, m_actorId);
		return m_compBasicCtx;
	}

	protected override IBattleActorCompAttackableTarget _0024LFC()
	{
		return new BattleActorCompAttackableTarget4Facilite(this);
	}

	protected override IBattleActorCompFightCtx _0024mFC(int p1, int p2)
	{
		return new BattleActorCompFightCtx4Facilite(this, p1, p2);
	}

	protected override ICommonActorCompBasic _0024RFC(bool p1)
	{
		return new CommonActorCompBasicFake(this, _0024zo.CharacterID);
	}

	protected override ICommonActorCompSkill _0024iFC()
	{
		return new CommonActorCompSkill(this, m_confInfo.InitNormalSkillId, new BattleActorFaciliteCharacterDataContainer());
	}

	protected override IBattleActorCompAI _0024OFC(string p1)
	{
		return null;
	}

	protected override BattleActorCompMoveable _0024dJC()
	{
		return null;
	}

	protected override IBattleActorCompAction _0024DJC()
	{
		return new BattleFacilitieComAction(this);
	}

	protected override ICommonActorCompBattlePower _0024SFC()
	{
		return new CommonActorCompBattlePowerFake(this);
	}

	public override void _0024aJC()
	{
	}

	public void _0024mcA(int p1)
	{
		MasterID = p1;
		m_masterActor = m_actorEnv._0024Ved(p1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024BkC()
	{
		return _0024aO;
	}

	public override List<BattleGridInfo4Select> _0024ckC()
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}

	public override List<BattleGridInfo4Select> _0024dkC()
	{
		return EnumerableEmptyRefs.Empty4SelGridLst;
	}

	public override List<BattleGridInfo4Move> _0024WJC()
	{
		return EnumerableEmptyRefs.Empty4MoveGridLst;
	}

	public void _0024McA(BattleActorBase p1, BattleGrid p2, int p3 = -1)
	{
		BattleActorWeatherBuf battleActorWeatherBuf = m_actorEnv._0024Xed();
		if (battleActorWeatherBuf != null && battleActorWeatherBuf != this)
		{
			battleActorWeatherBuf._0024KkC();
			battleActorWeatherBuf._0024uAb(battleActorWeatherBuf, p3: false);
		}
		_0024Zo = p2;
		_0024Zo._0024RH(this);
		ElapseTurn = p3;
		m_actorEnv._0024yed(this);
		_0024aO.Clear();
		BattleGridInfo4Move item = new BattleGridInfo4Move
		{
			m_battleGrid = _0024Zo,
			m_stayable = true
		};
		_0024aO.Add(item);
	}

	public void _0024ncA()
	{
		ActionProcessWeatherBufLevelUp actionProcessWeatherBufLevelUp = ProcessFactory._0024vab<ActionProcessWeatherBufLevelUp>(ProcessType.ProcessType_WeatherLevel);
		actionProcessWeatherBufLevelUp.m_owner = this;
		actionProcessWeatherBufLevelUp.m_level = WeatherLevel;
		actionProcessWeatherBufLevelUp.m_lifeTime = ElapseTurn;
		actionProcessWeatherBufLevelUp.m_curWeatherBuf = m_actorEnv._0024Xed();
		_0024uEC(actionProcessWeatherBufLevelUp);
	}

	public void _0024NcA(BattleActorBase p1)
	{
		if (WeatherLevel >= Config.MaxLevel)
		{
			return;
		}
		ElapseTurn = Config.ElapseTurn;
		WeatherLevel++;
		_0024ncA();
		foreach (KeyValuePair<int, ConfigDataWeatherBufLevelInfo> levelConfigInfo in Config.LevelConfigInfos)
		{
			foreach (int buff in levelConfigInfo.Value.BuffList)
			{
				_0024BHC(buff);
			}
		}
		if (!Config.LevelConfigInfos.ContainsKey(WeatherLevel))
		{
			return;
		}
		foreach (int buff2 in Config.LevelConfigInfos.get_Item(WeatherLevel).BuffList)
		{
			_0024AHC(buff2, 1, -1, BufSrcType.WeatherBuf, (BattleActorChar)p1, null, null, null);
		}
	}

	protected override void _0024bFC()
	{
		base._0024bFC();
	}

	public override void _0024KkC()
	{
		m_actorEnv._0024yed(null);
		for (int i = 0; i < Config.BuffListWhenLeave.Count; i++)
		{
			_0024AHC(Config.BuffListWhenLeave.get_Item(i), 1, -1, BufSrcType.WeatherBuf, this, null, null, null);
		}
		base._0024KkC();
		_0024bhC(this, DamageSourceInfo.None);
		_0024pcA();
	}

	public override void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024bhC(p1, p2);
		}
	}

	public override void _0024LJC()
	{
		base._0024LJC();
	}

	public override void _0024eFC()
	{
		base._0024eFC();
		_0024OcA();
		_0024ocA(-1, p2: false);
	}

	public void _0024ocA(int p1, bool p2)
	{
		if (ElapseTurn > 0)
		{
			ElapseTurn += p1;
		}
		if (ElapseTurn <= 0 && !_0024iGC())
		{
			_0024KkC();
			this._0024uAb(this, p3: false);
			m_actorEnv._0024mfd();
		}
		if (p2)
		{
			_0024ncA();
		}
	}

	public override void _0024hFC(BattleGrid p1)
	{
		_0024Zo._0024hH(this);
	}

	private void _0024OcA()
	{
		m_compAction._0024yRC(p1: true);
	}

	public override void _0024YjC()
	{
		m_compAction._0024YRC();
		base._0024YjC();
	}

	public override bool _0024blC(FightCmdType p1, out int p2)
	{
		p2 = 1110;
		return false;
	}

	public override bool _0024BlC()
	{
		return false;
	}

	public override bool _0024tiC()
	{
		return false;
	}

	public override bool _0024FFC()
	{
		return false;
	}

	public void _0024pcA()
	{
		foreach (BattleActorChar item in m_actorEnv._0024QVC())
		{
			if (item._0024MgC())
			{
				m_actorEnv._0024vAb(item, item._0024UGC(), item.GetCurrHp());
			}
		}
	}
}

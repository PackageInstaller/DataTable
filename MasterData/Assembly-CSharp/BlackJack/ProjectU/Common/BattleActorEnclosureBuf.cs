using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorEnclosureBuf : BattleActorChar
{
	[CompilerGenerated]
	private int _0024Eo;

	[CompilerGenerated]
	private int _0024fo;

	private readonly ConfigDataEnclosureBufInfo _0024Fo;

	private BattleGrid _0024go;

	private readonly List<BattleGridInfo4Move> _0024Go = new List<BattleGridInfo4Move>();

	private bool _0024ho;

	private bool _0024Px;

	private int _0024xP = -1;

	public ConfigDataEnclosureBufInfo Config => _0024Fo;

	public int EnclosureLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024Eo;
		}
		[CompilerGenerated]
		private set
		{
			_0024Eo = value;
		}
	}

	public int EnclosureBufLevelInfoId
	{
		get
		{
			foreach (LevelInfo levelInfo in Config.LevelInfos)
			{
				if (levelInfo.Level == EnclosureLevel)
				{
					return levelInfo.LevelConfigId;
				}
			}
			return 0;
		}
	}

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024fo;
		}
		[CompilerGenerated]
		set
		{
			_0024fo = value;
		}
	}

	public BattleActorEnclosureBuf(ConfigDataEnclosureBufInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024Fo = _1;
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
		return new CommonActorCompBasicFake(this, _0024Fo.CharacterID);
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

	public void _0024JBA(int _1)
	{
		MasterID = _1;
		m_masterActor = m_actorEnv._0024Tdd(_1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024FjC()
	{
		return _0024Go;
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

	public bool _0024kBA(BattleActorBase _1, BattleGrid _1, int _1 = -1)
	{
		if (_1 == null || _1._0024GFC() == null || _1 == null || _0024ho || _0024MFC())
		{
			return false;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf = m_actorEnv._0024Wdd();
		if (battleActorEnclosureBuf == this)
		{
			return true;
		}
		if (battleActorEnclosureBuf != null && battleActorEnclosureBuf.Config.Priority > Config.Priority)
		{
			return false;
		}
		if (battleActorEnclosureBuf != null)
		{
			battleActorEnclosureBuf._0024OjC();
			battleActorEnclosureBuf._0024Pab(battleActorEnclosureBuf, false);
			if (m_actorEnv._0024Wdd() != null)
			{
				return false;
			}
		}
		_0024JBA(_1._0024AFC());
		_0024fFC(_1._0024GFC());
		_0024go = _1;
		_0024go._0024qH(this);
		ElapseTurn = ((_1 < 0) ? Config.ElapseTurn : _1);
		m_actorEnv._0024xdd(this);
		_0024Go.Clear();
		BattleGridInfo4Move item = new BattleGridInfo4Move
		{
			m_battleGrid = _0024go,
			m_stayable = true
		};
		_0024Go.Add(item);
		return true;
	}

	protected override void _0024FEC()
	{
		foreach (int buff in Config.BuffList)
		{
			if (_0024ho)
			{
				break;
			}
			_0024EGC(buff, 1, -1, BufSrcType.EnclosureBuf, m_masterActor, null, null, null);
		}
		if (!_0024ho && EnclosureLevel == 0 && Config.MaxLevel > 0)
		{
			_0024LBA(1, m_masterActor);
		}
		if (!_0024ho)
		{
			base._0024FEC();
		}
	}

	public void _0024KBA()
	{
		ActionProcessEnclosureBufLevelUp actionProcessEnclosureBufLevelUp = ProcessFactory._0024QZA<ActionProcessEnclosureBufLevelUp>(ProcessType.ProcessType_EnclosureLevel);
		actionProcessEnclosureBufLevelUp.m_owner = this;
		actionProcessEnclosureBufLevelUp.m_level = EnclosureLevel;
		actionProcessEnclosureBufLevelUp.m_lifeTime = ElapseTurn;
		actionProcessEnclosureBufLevelUp.m_curEnclosureBuf = m_actorEnv._0024Wdd();
		_0024YDC(actionProcessEnclosureBufLevelUp);
	}

	public void _0024lBA(BattleActorBase _1)
	{
		if (!_0024ho && EnclosureLevel < Config.MaxLevel)
		{
			ElapseTurn = Config.ElapseTurn;
			_0024LBA(EnclosureLevel + 1, _1);
		}
	}

	private void _0024LBA(int _1, BattleActorBase _1)
	{
		EnclosureLevel = _1;
		_0024KBA();
		foreach (KeyValuePair<int, ConfigDataEnclosureBufLevelInfo> levelConfigInfo in Config.LevelConfigInfos)
		{
			foreach (int buff in levelConfigInfo.Value.BuffList)
			{
				_0024FGC(buff);
			}
		}
		if (!Config.LevelConfigInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		foreach (int buff2 in value.BuffList)
		{
			if (_0024ho)
			{
				break;
			}
			_0024EGC(buff2, 1, -1, BufSrcType.EnclosureBuf, _1 as BattleActorChar, null, null, null);
		}
	}

	public override void _0024OjC()
	{
		if (!_0024ho && !_0024ojC())
		{
			_0024ho = true;
			_0024Px = false;
			if (m_actorEnv._0024Wdd() == this)
			{
				m_actorEnv._0024xdd(null);
			}
			_0024mBA();
			base._0024OjC();
			_0024fgC(this, DamageSourceInfo.None);
			_0024nBA();
		}
	}

	private void _0024mBA()
	{
		foreach (AddBufInfo item in Config.BuffListWhenLeave)
		{
			if (item.BufId <= 0)
			{
				continue;
			}
			List<BattleActorBase> list = new List<BattleActorBase>();
			list.AddRange(m_actorEnv._0024qUC());
			BattleActorCollector._0024ucb(this, m_actorEnv, list, item.FilterId, item.MaxCount);
			ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ((item.FilterId != 0) ? ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(item.FilterId) : null);
			List<BattleActorBase> list2 = new List<BattleActorBase>();
			foreach (BattleActorBase item2 in list)
			{
				if ((item.FilterId == 0 || ActorBufTargetFilter._0024vT(this, item2, item.FilterId, null, _1: true, this)) && (!item2._0024MFC() || (configDataActorBufTargetFilterInfo != null && configDataActorBufTargetFilterInfo.IgnoreDead)))
				{
					list2.Add(item2);
					if (item.MaxCount > 0 && list2.Count >= item.MaxCount)
					{
						break;
					}
				}
			}
			if (list2.Count != 0)
			{
				this._0024Cab();
				ActorBufTriggerHelper._0024xu(list2, item.BufId, 1, -1, BufSrcType.BuffApply, this, null, null);
				this._0024Cab();
			}
		}
	}

	public override void _0024fgC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024fgC(_1, _1);
		}
	}

	public override void _0024HEC()
	{
	}

	public void _0024MeA()
	{
		if (!_0024ho && !_0024MFC() && m_actorEnv._0024Wdd() == this)
		{
			int num = m_actorEnv._0024izC();
			if (_0024xP != num)
			{
				_0024xP = num;
				base._0024HEC();
			}
		}
	}

	public override void _0024IEC()
	{
		if (!_0024ho)
		{
			_0024Px = true;
		}
	}

	public void _0024AFA()
	{
		if (!_0024Px)
		{
			return;
		}
		_0024Px = false;
		if (!_0024ho && !_0024MFC() && m_actorEnv._0024Wdd() == this)
		{
			base._0024IEC();
			if (!_0024ho)
			{
				m_compAction._0024ZQC(_1: true);
				_0024MBA(-1);
			}
		}
	}

	public void _0024MBA(int _1, bool _1 = false)
	{
		if (!_0024ho)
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
				_0024KBA();
			}
		}
	}

	public override void _0024CIC()
	{
		if (!_0024ho)
		{
			m_compAction._0024arC();
			base._0024CIC();
		}
	}

	public override void _0024LEC(BattleGrid _1)
	{
		if (_0024go != null)
		{
			_0024go._0024hH(this);
		}
	}

	public void _0024nBA()
	{
		foreach (BattleActorChar item in new List<BattleActorChar>(m_actorEnv._0024qUC()))
		{
			if (item._0024rfC())
			{
				m_actorEnv._0024Qab(item, item._0024zFC(), item.GetCurrHp());
			}
		}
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
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorEnclosureBuf : BattleActorChar
{
	[CompilerGenerated]
	private int _0024jo;

	[CompilerGenerated]
	private int _0024Jo;

	private readonly ConfigDataEnclosureBufInfo _0024ko;

	private BattleGrid _0024Ko;

	private readonly List<BattleGridInfo4Move> _0024lo = new List<BattleGridInfo4Move>();

	private bool _0024Lo;

	private bool _0024mo;

	private int _0024Mo = -1;

	public ConfigDataEnclosureBufInfo Config => _0024ko;

	public int EnclosureLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024jo;
		}
		[CompilerGenerated]
		private set
		{
			_0024jo = value;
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
			return _0024Jo;
		}
		[CompilerGenerated]
		set
		{
			_0024Jo = value;
		}
	}

	public BattleActorEnclosureBuf(ConfigDataEnclosureBufInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024ko = _1;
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
		return new CommonActorCompBasicFake(this, _0024ko.CharacterID);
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

	public void _0024lBA(int _1)
	{
		MasterID = _1;
		m_masterActor = m_actorEnv._0024RYC(_1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024JEC()
	{
		return _0024lo;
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

	public bool _0024LBA(BattleActorBase _1, BattleGrid _1, int _1 = -1)
	{
		if (_1 == null || _1._0024KbC() == null || _1 == null || _0024Lo || _0024QbC())
		{
			return false;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf = m_actorEnv._0024UYC();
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
			battleActorEnclosureBuf._0024SEC();
			battleActorEnclosureBuf._0024oab(battleActorEnclosureBuf, false);
			if (m_actorEnv._0024UYC() != null)
			{
				return false;
			}
		}
		_0024lBA(_1._0024EbC());
		_0024jbC(_1._0024KbC());
		_0024Ko = _1;
		_0024Ko._0024PH(this);
		ElapseTurn = ((_1 < 0) ? Config.ElapseTurn : _1);
		m_actorEnv._0024vYC(this);
		_0024lo.Clear();
		BattleGridInfo4Move item = new BattleGridInfo4Move
		{
			m_battleGrid = _0024Ko,
			m_stayable = true
		};
		_0024lo.Add(item);
		return true;
	}

	protected override void _0024kaC()
	{
		foreach (int buff in Config.BuffList)
		{
			if (_0024Lo)
			{
				break;
			}
			_0024jcC(buff, 1, -1, BufSrcType.EnclosureBuf, m_masterActor, null, null, null);
		}
		if (!_0024Lo && EnclosureLevel == 0 && Config.MaxLevel > 0)
		{
			_0024nBA(1, m_masterActor);
		}
		if (!_0024Lo)
		{
			base._0024kaC();
		}
	}

	public void _0024mBA()
	{
		ActionProcessEnclosureBufLevelUp actionProcessEnclosureBufLevelUp = ProcessFactory._0024pZA<ActionProcessEnclosureBufLevelUp>(ProcessType.ProcessType_EnclosureLevel);
		actionProcessEnclosureBufLevelUp.m_owner = this;
		actionProcessEnclosureBufLevelUp.m_level = EnclosureLevel;
		actionProcessEnclosureBufLevelUp.m_lifeTime = ElapseTurn;
		actionProcessEnclosureBufLevelUp.m_curEnclosureBuf = m_actorEnv._0024UYC();
		_0024dZc(actionProcessEnclosureBufLevelUp);
	}

	public void _0024MBA(BattleActorBase _1)
	{
		if (!_0024Lo && EnclosureLevel < Config.MaxLevel)
		{
			ElapseTurn = Config.ElapseTurn;
			_0024nBA(EnclosureLevel + 1, _1);
		}
	}

	private void _0024nBA(int _1, BattleActorBase _1)
	{
		EnclosureLevel = _1;
		_0024mBA();
		foreach (KeyValuePair<int, ConfigDataEnclosureBufLevelInfo> levelConfigInfo in Config.LevelConfigInfos)
		{
			foreach (int buff in levelConfigInfo.Value.BuffList)
			{
				_0024kcC(buff);
			}
		}
		if (!Config.LevelConfigInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		foreach (int buff2 in value.BuffList)
		{
			if (_0024Lo)
			{
				break;
			}
			_0024jcC(buff2, 1, -1, BufSrcType.EnclosureBuf, _1 as BattleActorChar, null, null, null);
		}
	}

	public override void _0024SEC()
	{
		if (!_0024Lo && !_0024sEC())
		{
			_0024Lo = true;
			_0024mo = false;
			if (m_actorEnv._0024UYC() == this)
			{
				m_actorEnv._0024vYC(null);
			}
			_0024NBA();
			base._0024SEC();
			_0024JBC(this, DamageSourceInfo.None);
			_0024PBA();
		}
	}

	private void _0024NBA()
	{
		foreach (AddBufInfo item in Config.BuffListWhenLeave)
		{
			if (item.BufId <= 0)
			{
				continue;
			}
			List<BattleActorBase> list = new List<BattleActorBase>();
			list.AddRange(m_actorEnv._0024NqC());
			BattleActorCollector._0024Scb(this, m_actorEnv, list, item.FilterId, item.MaxCount);
			ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ((item.FilterId != 0) ? ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(item.FilterId) : null);
			List<BattleActorBase> list2 = new List<BattleActorBase>();
			foreach (BattleActorBase item2 in list)
			{
				if ((item.FilterId == 0 || ActorBufTargetFilter._0024VT(this, item2, item.FilterId, null, _1: true, this)) && (!item2._0024QbC() || (configDataActorBufTargetFilterInfo != null && configDataActorBufTargetFilterInfo.IgnoreDead)))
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
				this._0024bab();
				ActorBufTriggerHelper._0024Xu(list2, item.BufId, 1, -1, BufSrcType.BuffApply, this, null, null);
				this._0024bab();
			}
		}
	}

	public override void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024JBC(_1, _1);
		}
	}

	public override void _0024maC()
	{
	}

	public void _0024oBA()
	{
		if (!_0024Lo && !_0024QbC() && m_actorEnv._0024UYC() == this)
		{
			int num = m_actorEnv._0024gUC();
			if (_0024Mo != num)
			{
				_0024Mo = num;
				base._0024maC();
			}
		}
	}

	public override void _0024naC()
	{
		if (!_0024Lo)
		{
			_0024mo = true;
		}
	}

	public void _0024OBA()
	{
		if (!_0024mo)
		{
			return;
		}
		_0024mo = false;
		if (!_0024Lo && !_0024QbC() && m_actorEnv._0024UYC() == this)
		{
			base._0024naC();
			if (!_0024Lo)
			{
				m_compAction._0024dMC(_1: true);
				_0024pBA(-1);
			}
		}
	}

	public void _0024pBA(int _1, bool _1 = false)
	{
		if (!_0024Lo)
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
				_0024mBA();
			}
		}
	}

	public override void _0024heC()
	{
		if (!_0024Lo)
		{
			m_compAction._0024DMC();
			base._0024heC();
		}
	}

	public override void _0024qaC(BattleGrid _1)
	{
		if (_0024Ko != null)
		{
			_0024Ko._0024GH(this);
		}
	}

	public void _0024PBA()
	{
		foreach (BattleActorChar item in new List<BattleActorChar>(m_actorEnv._0024NqC()))
		{
			if (item._0024vAC())
			{
				m_actorEnv._0024pab(item, item._0024dBC(), item.GetCurrHp());
			}
		}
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
}

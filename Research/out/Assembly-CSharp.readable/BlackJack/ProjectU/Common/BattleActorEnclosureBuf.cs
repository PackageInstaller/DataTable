using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorEnclosureBuf : BattleActorChar
{
	[CompilerGenerated]
	private int _0024ko;

	[CompilerGenerated]
	private int _0024Ko;

	private readonly ConfigDataEnclosureBufInfo _0024lo;

	private BattleGrid _0024Lo;

	private readonly List<BattleGridInfo4Move> _0024mo = new List<BattleGridInfo4Move>();

	private bool _0024Mo;

	private bool _0024no;

	private int _0024No = -1;

	public ConfigDataEnclosureBufInfo Config => _0024lo;

	public int EnclosureLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ko;
		}
		[CompilerGenerated]
		private set
		{
			_0024ko = value;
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
			return _0024Ko;
		}
		[CompilerGenerated]
		set
		{
			_0024Ko = value;
		}
	}

	public BattleActorEnclosureBuf(ConfigDataEnclosureBufInfo p1, ConfigDataCharacterInfo p2)
		: base(p2)
	{
		_0024lo = p1;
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
		return new CommonActorCompBasicFake(this, _0024lo.CharacterID);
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

	public void _0024NBA(int p1)
	{
		MasterID = p1;
		m_masterActor = m_actorEnv._0024Ved(p1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024BkC()
	{
		return _0024mo;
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

	public bool _0024oBA(BattleActorBase p1, BattleGrid p2, int p3 = -1)
	{
		if (p1 == null || p1._0024cGC() == null || p2 == null || _0024Mo || _0024iGC())
		{
			return false;
		}
		BattleActorEnclosureBuf battleActorEnclosureBuf = m_actorEnv._0024Yed();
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
			battleActorEnclosureBuf._0024KkC();
			battleActorEnclosureBuf._0024uAb(battleActorEnclosureBuf, p3: false);
			if (m_actorEnv._0024Yed() != null)
			{
				return false;
			}
		}
		_0024NBA(p1._0024wgC());
		_0024AGC(p1._0024cGC());
		_0024Lo = p2;
		_0024Lo._0024qH(this);
		ElapseTurn = ((p3 < 0) ? Config.ElapseTurn : p3);
		m_actorEnv._0024zed(this);
		_0024mo.Clear();
		BattleGridInfo4Move item = new BattleGridInfo4Move
		{
			m_battleGrid = _0024Lo,
			m_stayable = true
		};
		_0024mo.Add(item);
		return true;
	}

	protected override void _0024bFC()
	{
		foreach (int buff in Config.BuffList)
		{
			if (_0024Mo)
			{
				break;
			}
			_0024AHC(buff, 1, -1, BufSrcType.EnclosureBuf, m_masterActor, null, null, null);
		}
		if (!_0024Mo && EnclosureLevel == 0 && Config.MaxLevel > 0)
		{
			_0024PBA(1, m_masterActor);
		}
		if (!_0024Mo)
		{
			base._0024bFC();
		}
	}

	public void _0024OBA()
	{
		ActionProcessEnclosureBufLevelUp actionProcessEnclosureBufLevelUp = ProcessFactory._0024vab<ActionProcessEnclosureBufLevelUp>(ProcessType.ProcessType_EnclosureLevel);
		actionProcessEnclosureBufLevelUp.m_owner = this;
		actionProcessEnclosureBufLevelUp.m_level = EnclosureLevel;
		actionProcessEnclosureBufLevelUp.m_lifeTime = ElapseTurn;
		actionProcessEnclosureBufLevelUp.m_curEnclosureBuf = m_actorEnv._0024Yed();
		_0024uEC(actionProcessEnclosureBufLevelUp);
	}

	public void _0024pBA(BattleActorBase p1)
	{
		if (!_0024Mo && EnclosureLevel < Config.MaxLevel)
		{
			ElapseTurn = Config.ElapseTurn;
			_0024PBA(EnclosureLevel + 1, p1);
		}
	}

	private void _0024PBA(int p1, BattleActorBase p2)
	{
		EnclosureLevel = p1;
		_0024OBA();
		foreach (KeyValuePair<int, ConfigDataEnclosureBufLevelInfo> levelConfigInfo in Config.LevelConfigInfos)
		{
			foreach (int buff in levelConfigInfo.Value.BuffList)
			{
				_0024BHC(buff);
			}
		}
		if (!Config.LevelConfigInfos.TryGetValue(p1, out var value))
		{
			return;
		}
		foreach (int buff2 in value.BuffList)
		{
			if (_0024Mo)
			{
				break;
			}
			_0024AHC(buff2, 1, -1, BufSrcType.EnclosureBuf, p2 as BattleActorChar, null, null, null);
		}
	}

	public override void _0024KkC()
	{
		if (!_0024Mo && !_0024kkC())
		{
			_0024Mo = true;
			_0024no = false;
			if (m_actorEnv._0024Yed() == this)
			{
				m_actorEnv._0024zed(null);
			}
			_0024qBA();
			base._0024KkC();
			_0024bhC(this, DamageSourceInfo.None);
			_0024sBA();
		}
	}

	private void _0024qBA()
	{
		foreach (AddBufInfo item in Config.BuffListWhenLeave)
		{
			if (item.BufId <= 0)
			{
				continue;
			}
			List<BattleActorBase> list = new List<BattleActorBase>();
			list.AddRange(m_actorEnv._0024QVC());
			BattleActorCollector._0024zCb(this, m_actorEnv, list, item.FilterId, item.MaxCount);
			ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ((item.FilterId != 0) ? ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(item.FilterId) : null);
			List<BattleActorBase> list2 = new List<BattleActorBase>();
			foreach (BattleActorBase item2 in list)
			{
				if ((item.FilterId == 0 || ActorBufTargetFilter._0024vx(this, item2, item.FilterId, null, p5: true, this)) && (!item2._0024iGC() || (configDataActorBufTargetFilterInfo != null && configDataActorBufTargetFilterInfo.IgnoreDead)))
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
				this._0024hAb();
				ActorBufTriggerHelper._0024Yu(list2, item.BufId, 1, -1, BufSrcType.BuffApply, this, null, null);
				this._0024hAb();
			}
		}
	}

	public override void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024bhC(p1, p2);
		}
	}

	public override void _0024dFC()
	{
	}

	public void _0024QBA()
	{
		if (!_0024Mo && !_0024iGC() && m_actorEnv._0024Yed() == this)
		{
			int num = m_actorEnv._0024jad();
			if (_0024No != num)
			{
				_0024No = num;
				base._0024dFC();
			}
		}
	}

	public override void _0024eFC()
	{
		if (!_0024Mo)
		{
			_0024no = true;
		}
	}

	public void _0024rBA()
	{
		if (!_0024no)
		{
			return;
		}
		_0024no = false;
		if (!_0024Mo && !_0024iGC() && m_actorEnv._0024Yed() == this)
		{
			base._0024eFC();
			if (!_0024Mo)
			{
				m_compAction._0024yRC(p1: true);
				_0024RBA(-1);
			}
		}
	}

	public void _0024RBA(int p1, bool p2 = false)
	{
		if (!_0024Mo)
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
				_0024OBA();
			}
		}
	}

	public override void _0024YjC()
	{
		if (!_0024Mo)
		{
			m_compAction._0024YRC();
			base._0024YjC();
		}
	}

	public override void _0024hFC(BattleGrid p1)
	{
		if (_0024Lo != null)
		{
			_0024Lo._0024hH(this);
		}
	}

	public void _0024sBA()
	{
		foreach (BattleActorChar item in new List<BattleActorChar>(m_actorEnv._0024QVC()))
		{
			if (item._0024MgC())
			{
				m_actorEnv._0024vAb(item, item._0024UGC(), item.GetCurrHp());
			}
		}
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
}

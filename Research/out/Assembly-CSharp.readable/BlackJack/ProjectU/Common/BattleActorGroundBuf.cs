using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorGroundBuf : BattleActorChar, IBattleActorDeleteable
{
	[CompilerGenerated]
	private int _0024wo;

	private ConfigDataGroundBufInfo _0024Wo;

	private List<BattleGrid> _0024xo = new List<BattleGrid>();

	private List<BattleGridInfo4Move> _0024Xo = new List<BattleGridInfo4Move>();

	private bool _0024yo;

	public bool m_bOnWorking;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024wo;
		}
		[CompilerGenerated]
		private set
		{
			_0024wo = value;
		}
	}

	public ConfigDataGroundBufInfo Config => _0024Wo;

	public IEnumerable<BattleGrid> OccupyGrids => _0024xo;

	public BattleActorGroundBuf(ConfigDataGroundBufInfo p1, ConfigDataCharacterInfo p2)
		: base(p2)
	{
		_0024Wo = p1;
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
		return new CommonActorCompBasicFake(this, _0024Wo.CharacterID);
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

	public void _0024icA(int p1)
	{
		MasterID = p1;
		_0024yo = true;
		m_masterActor = m_actorEnv._0024Ved(p1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024BkC()
	{
		return _0024Xo;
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

	public bool _0024HtC(ActorBufBase p1)
	{
		if (_0024Wo.CanDeleteByBufCamp == 1)
		{
			return true;
		}
		BattleTeamBase battleTeamBase = p1._0024al()._0024cGC();
		if (battleTeamBase == null)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024ciA();
		if (_0024Wo.CanDeleteByBufCamp == 2)
		{
			return battleCamp == BattleCamp.Attack;
		}
		if (_0024Wo.CanDeleteByBufCamp == 3)
		{
			return battleCamp == BattleCamp.Defend;
		}
		return false;
	}

	public bool _0024itC(ActorBufBase p1)
	{
		return false;
	}

	public void _0024IcA(List<BattleGrid> p1, int p2 = -1)
	{
		_0024xo.AddRange(p1);
		foreach (BattleGrid item2 in _0024xo)
		{
			item2._0024rH(this);
		}
		ElapseTurn = p2;
		for (int i = 0; i < Config.BuffList.Count; i++)
		{
			_0024AHC(Config.BuffList.get_Item(i), 1, -1, BufSrcType.None, null, null, null, null);
		}
		_0024Xo.Clear();
		foreach (BattleGrid item3 in _0024xo)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024Xo.Add(item);
		}
		m_bOnWorking = false;
	}

	protected override void _0024bFC()
	{
		base._0024bFC();
	}

	public override void _0024KkC()
	{
		base._0024KkC();
		_0024bhC(this, DamageSourceInfo.None);
	}

	public override void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024bhC(p1, p2);
		}
	}

	public void _0024jcA(BattleActorChar p1, bool p2)
	{
		if (p1 == null || m_bOnWorking || p1._0024eGC() || (_0024yo && m_masterId == p1._0024wgC()))
		{
			return;
		}
		if (p2)
		{
			if ((_0024Wo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024Wo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter) && _0024KcA(p1))
			{
				_0024JcA(p1);
			}
		}
		else if (_0024Wo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter && _0024KcA(p1))
		{
			_0024JcA(p1);
		}
	}

	public override void _0024LJC()
	{
		_0024yo = false;
	}

	private void _0024JcA(BattleActorChar p1)
	{
		m_bOnWorking = true;
		_0024LcA(p1._0024GGC(), p1._0024GGC());
		m_bOnWorking = false;
	}

	public IEnumerable<BattleActorChar> _0024kcA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		for (int i = 0; i < _0024xo.Count; i++)
		{
			BattleActorChar battleActorChar = _0024xo.get_Item(i)._0024JH();
			if (battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	public override void _0024dFC()
	{
	}

	public override void _0024eFC()
	{
		base._0024eFC();
		_0024lcA();
		if (ElapseTurn > 0)
		{
			ElapseTurn--;
		}
		if (ElapseTurn == 0 && !_0024iGC())
		{
			_0024KkC();
			this._0024uAb(this, p3: false);
			m_actorEnv._0024mfd();
		}
	}

	public override void _0024hFC(BattleGrid p1)
	{
		foreach (BattleGrid item in _0024xo)
		{
			item._0024hH(this);
		}
	}

	private bool _0024KcA(BattleActorChar p1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)p1)._0024OtC())._0024WWA())
		{
			return false;
		}
		if (p1._0024iGC() || p1._0024kkC())
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)p1._0024BGC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)p1._0024XgC()))
		{
			return false;
		}
		if (Config.ValidTarget > 0 && !ActorBufTargetFilter._0024vx(this, p1, Config.ValidTarget, null))
		{
			return false;
		}
		return true;
	}

	private void _0024lcA()
	{
		m_compAction._0024yRC(p1: true);
		if (m_bOnWorking)
		{
			return;
		}
		bool flag = false;
		if (_0024Wo.TriggerFuncTp != TriggerFuncType.TriggerFuncType_Stay)
		{
			return;
		}
		foreach (BattleActorChar item in _0024kcA())
		{
			if (_0024KcA(item))
			{
				_0024JcA(item);
				flag = true;
			}
		}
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

	public override bool _0024tiC()
	{
		return false;
	}

	public override bool _0024FFC()
	{
		return false;
	}

	public bool _0024LcA(Grid2D p1, Grid2D p2)
	{
		ActorSkillBase activeSkill = _0024ghC().ActiveSkill;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024MJC();
		if (actorSkillNormalAttackBase != null)
		{
			_0024ghC().ActiveSkill = actorSkillNormalAttackBase;
			bool result = _0024TiC(_0024ghC().ActiveSkill._0024wtC(), p1, p2, out var _);
			_0024ghC().ActiveSkill = activeSkill;
			return result;
		}
		return false;
	}

	public override bool _0024FKC(List<BattleGrid> p1)
	{
		if (_0024oGC() == null)
		{
			return false;
		}
		if (p1.Contains(_0024oGC()))
		{
			return true;
		}
		foreach (BattleGrid occupyGrid in OccupyGrids)
		{
			if (p1.Contains(occupyGrid))
			{
				return true;
			}
		}
		return false;
	}
}

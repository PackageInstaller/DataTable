using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorGroundBuf : BattleActorChar, IBattleActorDeleteable
{
	[CompilerGenerated]
	private int _0024vo;

	private ConfigDataGroundBufInfo _0024Vo;

	private List<BattleGrid> _0024wo = new List<BattleGrid>();

	private List<BattleGridInfo4Move> _0024Wo = new List<BattleGridInfo4Move>();

	private bool _0024xo;

	public bool m_bOnWorking;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024vo;
		}
		[CompilerGenerated]
		private set
		{
			_0024vo = value;
		}
	}

	public ConfigDataGroundBufInfo Config => _0024Vo;

	public IEnumerable<BattleGrid> OccupyGrids => _0024wo;

	public BattleActorGroundBuf(ConfigDataGroundBufInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024Vo = _1;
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
		return new CommonActorCompBasicFake(this, _0024Vo.CharacterID);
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

	public void _0024FcA(int _1)
	{
		MasterID = _1;
		_0024xo = true;
		m_masterActor = m_actorEnv._0024RYC(_1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024JEC()
	{
		return _0024Wo;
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

	public bool _0024mNC(ActorBufBase _1)
	{
		if (_0024Vo.CanDeleteByBufCamp == 1)
		{
			return true;
		}
		BattleTeamBase battleTeamBase = _1._0024al()._0024KbC();
		if (battleTeamBase == null)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024QHA();
		if (_0024Vo.CanDeleteByBufCamp == 2)
		{
			return battleCamp == BattleCamp.Attack;
		}
		if (_0024Vo.CanDeleteByBufCamp == 3)
		{
			return battleCamp == BattleCamp.Defend;
		}
		return false;
	}

	public bool _0024MNC(ActorBufBase _1)
	{
		return false;
	}

	public void _0024gcA(List<BattleGrid> _1, int _1 = -1)
	{
		_0024wo.AddRange(_1);
		foreach (BattleGrid item2 in _0024wo)
		{
			item2._0024QH(this);
		}
		ElapseTurn = _1;
		for (int i = 0; i < Config.BuffList.Count; i++)
		{
			_0024jcC(Config.BuffList.get_Item(i), 1, -1, BufSrcType.None, null, null, null, null);
		}
		_0024Wo.Clear();
		foreach (BattleGrid item3 in _0024wo)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024Wo.Add(item);
		}
		m_bOnWorking = false;
	}

	protected override void _0024kaC()
	{
		base._0024kaC();
	}

	public override void _0024SEC()
	{
		base._0024SEC();
		_0024JBC(this, DamageSourceInfo.None);
	}

	public override void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024JBC(_1, _1);
		}
	}

	public void _0024GcA(BattleActorChar _1, bool _1)
	{
		if (_1 == null || m_bOnWorking || _1._0024MbC() || (_0024xo && m_masterId == _1._0024EbC()))
		{
			return;
		}
		if (_1)
		{
			if ((_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter) && _0024icA(_1))
			{
				_0024hcA(_1);
			}
		}
		else if (_0024Vo.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter && _0024icA(_1))
		{
			_0024hcA(_1);
		}
	}

	public override void _0024TeC()
	{
		_0024xo = false;
	}

	private void _0024hcA(BattleActorChar _1)
	{
		m_bOnWorking = true;
		_0024jcA(_1._0024pbC(), _1._0024pbC());
		m_bOnWorking = false;
	}

	public IEnumerable<BattleActorChar> _0024HcA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		for (int i = 0; i < _0024wo.Count; i++)
		{
			BattleActorChar battleActorChar = _0024wo.get_Item(i)._0024jH();
			if (battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	public override void _0024maC()
	{
	}

	public override void _0024naC()
	{
		base._0024naC();
		_0024IcA();
		if (ElapseTurn > 0)
		{
			ElapseTurn--;
		}
		if (ElapseTurn == 0 && !_0024QbC())
		{
			_0024SEC();
			this._0024oab(this, false);
			m_actorEnv._0024iZC();
		}
	}

	public override void _0024qaC(BattleGrid _1)
	{
		foreach (BattleGrid item in _0024wo)
		{
			item._0024GH(this);
		}
	}

	private bool _0024icA(BattleActorChar _1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)_1)._0024tNC())._0024bWA())
		{
			return false;
		}
		if (_1._0024QbC() || _1._0024sEC())
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)_1._0024kbC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)_1._0024gbC()))
		{
			return false;
		}
		if (Config.ValidTarget > 0 && !ActorBufTargetFilter._0024VT(this, _1, Config.ValidTarget, null))
		{
			return false;
		}
		return true;
	}

	private void _0024IcA()
	{
		m_compAction._0024dMC(_1: true);
		if (m_bOnWorking)
		{
			return;
		}
		bool flag = false;
		if (_0024Vo.TriggerFuncTp != TriggerFuncType.TriggerFuncType_Stay)
		{
			return;
		}
		foreach (BattleActorChar item in _0024HcA())
		{
			if (_0024icA(item))
			{
				_0024hcA(item);
				flag = true;
			}
		}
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

	public override bool _0024BdC()
	{
		return false;
	}

	public override bool _0024OaC()
	{
		return false;
	}

	public bool _0024jcA(Grid2D _1, Grid2D _1)
	{
		ActorSkillBase activeSkill = _0024OBC().ActiveSkill;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024UeC();
		if (actorSkillNormalAttackBase != null)
		{
			_0024OBC().ActiveSkill = actorSkillNormalAttackBase;
			bool result = _0024cdC(_0024OBC().ActiveSkill._0024AoC(), _1, _1, out var _);
			_0024OBC().ActiveSkill = activeSkill;
			return result;
		}
		return false;
	}

	public override bool _0024LfC(List<BattleGrid> _1)
	{
		if (_0024WbC() == null)
		{
			return false;
		}
		if (_1.Contains(_0024WbC()))
		{
			return true;
		}
		foreach (BattleGrid occupyGrid in OccupyGrids)
		{
			if (_1.Contains(occupyGrid))
			{
				return true;
			}
		}
		return false;
	}
}

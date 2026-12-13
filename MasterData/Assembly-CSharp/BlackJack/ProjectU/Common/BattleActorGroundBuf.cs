using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;

namespace BlackJack.ProjectU.Common;

public class BattleActorGroundBuf : BattleActorChar, IBattleActorDeleteable
{
	[CompilerGenerated]
	private int _0024Oo;

	private ConfigDataGroundBufInfo _0024po;

	private List<BattleGrid> _0024Po = new List<BattleGrid>();

	private List<BattleGridInfo4Move> _0024qo = new List<BattleGridInfo4Move>();

	private bool _0024Qo;

	public bool m_bOnWorking;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024Oo;
		}
		[CompilerGenerated]
		private set
		{
			_0024Oo = value;
		}
	}

	public ConfigDataGroundBufInfo Config => _0024po;

	public IEnumerable<BattleGrid> OccupyGrids => _0024Po;

	public BattleActorGroundBuf(ConfigDataGroundBufInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024po = _1;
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
		return new CommonActorCompBasicFake(this, _0024po.CharacterID);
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

	public void _0024dcA(int _1)
	{
		MasterID = _1;
		_0024Qo = true;
		m_masterActor = m_actorEnv._0024Tdd(_1) as BattleActorChar;
	}

	public override List<BattleGridInfo4Move> _0024FjC()
	{
		return _0024qo;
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

	public bool _0024jsC(ActorBufBase _1)
	{
		if (_0024po.CanDeleteByBufCamp == 1)
		{
			return true;
		}
		BattleTeamBase battleTeamBase = _1._0024al()._0024GFC();
		if (battleTeamBase == null)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024NHA();
		if (_0024po.CanDeleteByBufCamp == 2)
		{
			return battleCamp == BattleCamp.Attack;
		}
		if (_0024po.CanDeleteByBufCamp == 3)
		{
			return battleCamp == BattleCamp.Defend;
		}
		return false;
	}

	public bool _0024JsC(ActorBufBase _1)
	{
		return false;
	}

	public void _0024DcA(List<BattleGrid> _1, int _1 = -1)
	{
		_0024Po.AddRange(_1);
		foreach (BattleGrid item2 in _0024Po)
		{
			item2._0024rH(this);
		}
		ElapseTurn = _1;
		for (int i = 0; i < Config.BuffList.Count; i++)
		{
			_0024EGC(Config.BuffList.get_Item(i), 1, -1, BufSrcType.None, null, null, null, null);
		}
		_0024qo.Clear();
		foreach (BattleGrid item3 in _0024Po)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024qo.Add(item);
		}
		m_bOnWorking = false;
	}

	protected override void _0024FEC()
	{
		base._0024FEC();
	}

	public override void _0024OjC()
	{
		base._0024OjC();
		_0024fgC(this, DamageSourceInfo.None);
	}

	public override void _0024fgC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			m_compFightCtx._0024fgC(_1, _1);
		}
	}

	public void _0024ecA(BattleActorChar _1, bool _1)
	{
		if (_1 == null || m_bOnWorking || _1._0024IFC() || (_0024Qo && m_masterId == _1._0024AFC()))
		{
			return;
		}
		if (_1)
		{
			if ((_0024po.TriggerFuncTp == TriggerFuncType.TriggerFuncType_StayImm || _0024po.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter) && _0024FcA(_1))
			{
				_0024EcA(_1);
			}
		}
		else if (_0024po.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Enter && _0024FcA(_1))
		{
			_0024EcA(_1);
		}
	}

	public override void _0024PIC()
	{
		_0024Qo = false;
	}

	private void _0024EcA(BattleActorChar _1)
	{
		m_bOnWorking = true;
		_0024GcA(_1._0024lFC(), _1._0024lFC());
		m_bOnWorking = false;
	}

	public IEnumerable<BattleActorChar> _0024fcA()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		for (int i = 0; i < _0024Po.Count; i++)
		{
			BattleActorChar battleActorChar = _0024Po.get_Item(i)._0024JH();
			if (battleActorChar != null && !list.Contains(battleActorChar))
			{
				list.Add(battleActorChar);
			}
		}
		return list;
	}

	public override void _0024HEC()
	{
	}

	public override void _0024IEC()
	{
		base._0024IEC();
		_0024gcA();
		if (ElapseTurn > 0)
		{
			ElapseTurn--;
		}
		if (ElapseTurn == 0 && !_0024MFC())
		{
			_0024OjC();
			this._0024Pab(this, false);
			m_actorEnv._0024ked();
		}
	}

	public override void _0024LEC(BattleGrid _1)
	{
		foreach (BattleGrid item in _0024Po)
		{
			item._0024hH(this);
		}
	}

	private bool _0024FcA(BattleActorChar _1)
	{
		if (!((BattleBase)((IBattleActorCompOwner)_1)._0024qsC())._0024CWA())
		{
			return false;
		}
		if (_1._0024MFC() || _1._0024ojC())
		{
			return false;
		}
		if (Config.ValidCamp.Count > 0 && !Config.ValidCamp.Contains((int)_1._0024gFC()))
		{
			return false;
		}
		if (Config.ValidSign.Count > 0 && !Config.ValidSign.Contains((int)_1._0024cFC()))
		{
			return false;
		}
		if (Config.ValidTarget > 0 && !ActorBufTargetFilter._0024vT(this, _1, Config.ValidTarget, null))
		{
			return false;
		}
		return true;
	}

	private void _0024gcA()
	{
		m_compAction._0024ZQC(_1: true);
		if (m_bOnWorking)
		{
			return;
		}
		bool flag = false;
		if (_0024po.TriggerFuncTp != TriggerFuncType.TriggerFuncType_Stay)
		{
			return;
		}
		foreach (BattleActorChar item in _0024fcA())
		{
			if (_0024FcA(item))
			{
				_0024EcA(item);
				flag = true;
			}
		}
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

	public override bool _0024xhC()
	{
		return false;
	}

	public override bool _0024kEC()
	{
		return false;
	}

	public bool _0024GcA(Grid2D _1, Grid2D _1)
	{
		ActorSkillBase activeSkill = _0024kgC().ActiveSkill;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024QIC();
		if (actorSkillNormalAttackBase != null)
		{
			_0024kgC().ActiveSkill = actorSkillNormalAttackBase;
			bool result = _0024XhC(_0024kgC().ActiveSkill._0024XsC(), _1, _1, out var _);
			_0024kgC().ActiveSkill = activeSkill;
			return result;
		}
		return false;
	}

	public override bool _0024iJC(List<BattleGrid> _1)
	{
		if (_0024SFC() == null)
		{
			return false;
		}
		if (_1.Contains(_0024SFC()))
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

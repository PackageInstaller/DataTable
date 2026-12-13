using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorFacilitie : BattleActorChar, IBattleActorDeleteable
{
	[CompilerGenerated]
	private int _0024no;

	private ConfigDataFacilitieInfo _0024No;

	private Dictionary<int, BattleFacilitieState> _0024oo = new Dictionary<int, BattleFacilitieState>();

	private List<BattleGrid> _0024Oo = new List<BattleGrid>();

	private BattleFacilitieState _0024po;

	private bool _0024Po;

	private BattleEventOnActorLeaveBattle _0024qo;

	private int _0024Qo = -1;

	private List<BattleGridInfo4Move> _0024ro = new List<BattleGridInfo4Move>();

	private List<BattleGrid> _0024Ro = new List<BattleGrid>(12);

	private List<BattleActorChar> _0024so = new List<BattleActorChar>();

	private bool _0024So;

	private bool _0024to;

	[CompilerGenerated]
	private BattleActorChar _0024To;

	private Grid2D? _0024uo;

	[CompilerGenerated]
	private Action _0024Uo;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024no;
		}
		[CompilerGenerated]
		private set
		{
			_0024no = value;
		}
	}

	public bool IsUnitFacilitie
	{
		get
		{
			if (_0024No.SizeX == 1)
			{
				return _0024No.SizeY == 1;
			}
			return false;
		}
	}

	public ConfigDataFacilitieInfo Config => _0024No;

	public BattleFacilitieState CurrentState => _0024po;

	public IEnumerable<BattleGrid> OccupyGrids => _0024Oo;

	public bool InVisible
	{
		get
		{
			if (_0024to)
			{
				return true;
			}
			if (CurrentState != null)
			{
				return CurrentState.Config.InVisible;
			}
			BattleFacilitieState value = null;
			if (!_0024oo.TryGetValue(_0024Qo, out value))
			{
				return false;
			}
			return value.Config.InVisible;
		}
	}

	public List<BattleGrid> FluenceGrids => _0024Ro;

	public int FacilitieId => _0024No.ID;

	public BattleActorChar StashedActor
	{
		[CompilerGenerated]
		get
		{
			return _0024To;
		}
		[CompilerGenerated]
		set
		{
			_0024To = value;
		}
	}

	public event Action EventOnChangePos
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Uo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Uo, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Uo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Uo, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleActorFacilitie(ConfigDataFacilitieInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024No = _1;
		_0024to = _0024No.InVisible;
		_0024wBA();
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
		if (_1)
		{
			return new CommonActorCompBasicFakePreset(this, _0024No.CharacterID, m_propertiesPreset);
		}
		return new CommonActorCompBasicFake(this, _0024No.CharacterID);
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

	public override bool _0024paC()
	{
		return true;
	}

	public override List<BattleGridInfo4Move> _0024JEC()
	{
		return _0024ro;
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

	public override void _0024IeC()
	{
	}

	public bool _0024mNC(ActorBufBase _1)
	{
		if (_0024No.CanDeleteByBufCamp == 1)
		{
			return true;
		}
		BattleTeamBase battleTeamBase = _1._0024al()._0024KbC();
		if (battleTeamBase == null)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024QHA();
		if (_0024No.CanDeleteByBufCamp == 2)
		{
			return battleCamp == BattleCamp.Attack;
		}
		if (_0024No.CanDeleteByBufCamp == 3)
		{
			return battleCamp == BattleCamp.Defend;
		}
		return false;
	}

	public bool _0024MNC(ActorBufBase _1)
	{
		if (m_masterActor == null)
		{
			return false;
		}
		foreach (ActorBufPreventDeleteFacilitie item in m_masterActor._0024wBC<ActorBufPreventDeleteFacilitie>(BufFuncType.BufFuncType_PreventDeleteFacilitie))
		{
			if (item._0024wq(this))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024qBA(List<BattleGrid> _1, int _1 = 0)
	{
		_0024Oo.AddRange(_1);
		foreach (BattleGrid item2 in _0024Oo)
		{
			item2._0024qH(this);
		}
		if (_1 > 0)
		{
			ElapseTurn = _1;
		}
		else
		{
			ElapseTurn = Config.ElapseTurn;
		}
		_0024ro.Clear();
		foreach (BattleGrid item3 in _0024Oo)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024ro.Add(item);
		}
	}

	public void _0024QBA(BattleGrid _1)
	{
		for (int i = 0; i < _0024Ro.Count; i++)
		{
			_0024Ro.get_Item(i)._0024hH(this);
		}
		_0024Ro.Clear();
		_0024Oo.Clear();
		_0024Oo.Add(_1);
		foreach (BattleGrid item2 in _0024Oo)
		{
			item2._0024qH(this);
		}
		if (_0024po != null)
		{
			_0024po._0024vcA(_1);
		}
		_0024XBA();
		_0024ro.Clear();
		foreach (BattleGrid item3 in _0024Oo)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024ro.Add(item);
		}
		if (_0024Uo != null)
		{
			_0024Uo();
		}
	}

	protected override void _0024kaC()
	{
		base._0024kaC();
		if (_0024po == null)
		{
			_0024TBA(_0024Qo, _1: false);
		}
	}

	public void _0024rBA(BattleActorChar _1, bool _1 = true, bool _1 = false)
	{
		MasterID = _1._0024EbC();
		m_masterActor = _1;
		_0024So = _1;
		if (_1)
		{
			_0024DI(m_masterActor);
		}
	}

	public override void _0024SEC()
	{
		_0024RBA();
		base._0024SEC();
		_0024JBC(this, DamageSourceInfo.None);
	}

	protected override void _0024laC()
	{
		if (!_0024Po)
		{
			base._0024laC();
			return;
		}
		BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle = (_0024qo = new BattleEventOnActorLeaveBattle(this));
		m_actorEnv._0024pAd(battleEventOnActorLeaveBattle);
		base._0024PaC(battleEventOnActorLeaveBattle);
	}

	public override void _0024PaC(BattleEvent _1)
	{
		if (_1 == _0024qo)
		{
			_0024qo = null;
		}
		else
		{
			base._0024PaC(_1);
		}
	}

	private void _0024RBA()
	{
		for (int i = 0; i < _0024Ro.Count; i++)
		{
			_0024Ro.get_Item(i)._0024hH(this);
		}
		if (_0024po != null)
		{
			_0024po._0024PcA();
		}
	}

	public override void _0024JBC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			_0024sBA();
			m_compFightCtx._0024JBC(_1, _1);
		}
	}

	public void _0024sBA()
	{
		if (!_0024bcA())
		{
			return;
		}
		List<BattleActorChar>  = new List<BattleActorChar>();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024CcA());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (_0024dcA())
		{
			list = m_actorEnv._0024gAd();
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in m_actorEnv._0024NqC())
			{
				_0024SBA(item, ref );
			}
			if (list.Count > 0)
			{
				foreach (BattleActorBase item2 in list)
				{
					_0024SBA(item2, ref );
				}
			}
		}
		else
		{
			ListUsePool<BattleGrid> listUsePool = m_compSkillEnv._0024EPC(_0024WbC(), configDataBufRangeToForm.FormType, null);
			foreach (BattleGrid grid in listUsePool)
			{
				if (grid == null)
				{
					continue;
				}
				BattleActorBase battleActorBase = grid._0024jH();
				_0024SBA(battleActorBase, ref );
				if (list.Count > 0)
				{
					battleActorBase = list.FirstOrDefault((BattleActorBase battleActorBase2) => Grid2D._0024ZEb(battleActorBase2._0024pbC(), grid._0024dH()));
					_0024SBA(battleActorBase, ref );
				}
			}
			listUsePool._0024Hf();
		}
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item3 in )
		{
			if (ActorBufTargetFilter._0024VT(this, item3, _0024BcA(), null))
			{
				list2.Add(item3);
			}
		}
		foreach (BattleActorChar item4 in list2)
		{
			item4._0024jcC(_0024ccA(), 1, -1, BufSrcType.FacilityApply, this, null, null, null);
		}
	}

	private void _0024SBA(BattleActorBase _1, ref List<BattleActorChar> _1)
	{
		if (_1 is BattleActorChar item && !_1.Contains(item))
		{
			_1.Add(item);
		}
	}

	public void _0024tBA(int _1)
	{
		((IBattleCompOwner)(BattleBase)m_actorEnv)._0024QyC()._0024MTC(_1);
	}

	public void _0024TBA(int _1, bool _1 = true)
	{
		BattleFacilitieState value = null;
		if (!_0024oo.TryGetValue(_1, out value))
		{
			return;
		}
		m_compBufContainer._0024XcC(value.Config.KeepBuffListWhenChangeState);
		if (_0024po != null)
		{
			_0024po._0024PcA();
		}
		_0024po = value;
		_0024po._0024pcA();
		_0024XBA();
		_0024uBA();
		if (!_0024sEC())
		{
			ActionProcessFacilitieChangeState actionProcessFacilitieChangeState = ProcessFactory._0024pZA<ActionProcessFacilitieChangeState>(ProcessType.ProcessType_FacilitieChangeState);
			actionProcessFacilitieChangeState.m_owner = this;
			_0024dZc(actionProcessFacilitieChangeState);
			m_actorEnv._0024bab();
			m_actorEnv._0024iZC();
			if (_1)
			{
				BattleEventFacilitieTrigger battleEventFacilitieTrigger = new BattleEventFacilitieTrigger(_0024QeC(), _0024EbC(), _1);
				m_actorEnv._0024pAd(battleEventFacilitieTrigger);
			}
		}
	}

	private void _0024uBA()
	{
		bool flag = false;
		foreach (BattleGrid occupyGrid in OccupyGrids)
		{
			BattleActorChar battleActorChar = occupyGrid._0024jH();
			if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC() && !battleActorChar._0024oEC(occupyGrid))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			this._0024oab(this, false);
			_0024Po = true;
			try
			{
				_0024SEC();
			}
			finally
			{
				_0024Po = false;
			}
			m_actorEnv._0024iZC();
		}
	}

	public void _0024UBA(BattleActorChar _1, bool _1)
	{
		if (_1 != null && !_1._0024QbC() && !_1._0024MbC() && (!_0024So || m_masterId != _1._0024EbC()) && _0024po != null)
		{
			_0024po._0024rcA(_1, _1);
		}
	}

	public void _0024vBA(BattleActorChar _1, bool _1)
	{
		if (_1 != null && !_1._0024QbC() && !_1._0024MbC() && (!_0024So || m_masterId != _1._0024EbC()) && _0024po != null)
		{
			_0024po._0024RcA(_1, _1);
		}
	}

	public override void _0024TeC()
	{
		_0024So = false;
		if (_0024po == null || _0024po.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			return;
		}
		for (int i = 0; i < _0024Oo.Count; i++)
		{
			if (_0024Oo.get_Item(i)._0024jH() != null)
			{
				return;
			}
		}
		_0024po._0024scA();
	}

	public void _0024VBA()
	{
		if (_0024po == null || _0024po.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			return;
		}
		for (int i = 0; i < _0024Oo.Count; i++)
		{
			if (_0024Oo.get_Item(i)._0024jH() != null)
			{
				return;
			}
		}
		_0024po._0024scA();
	}

	private void _0024wBA()
	{
		for (int i = 0; i < _0024No.States.Count; i++)
		{
			int num = _0024No.States.get_Item(i);
			ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(num);
			if (configDataFacilitieStateInfo != null)
			{
				if (_0024Qo <= 0)
				{
					_0024Qo = num;
				}
				BattleFacilitieState value = new BattleFacilitieState(configDataFacilitieStateInfo, this);
				_0024oo.Add(num, value);
			}
		}
	}

	public IEnumerable<BattleActorChar> _0024WBA()
	{
		_0024so.Clear();
		for (int i = 0; i < _0024Oo.Count; i++)
		{
			BattleActorChar battleActorChar = _0024Oo.get_Item(i)._0024jH();
			if (battleActorChar != null && !_0024so.Contains(battleActorChar))
			{
				_0024so.Add(battleActorChar);
			}
		}
		return _0024so;
	}

	public IEnumerable<BattleActorChar> _0024xBA()
	{
		_0024so.Clear();
		for (int i = 0; i < _0024Ro.Count; i++)
		{
			BattleActorChar battleActorChar = _0024Ro.get_Item(i)._0024jH();
			if (battleActorChar != null && !_0024so.Contains(battleActorChar))
			{
				_0024so.Add(battleActorChar);
			}
		}
		return _0024so;
	}

	public override void _0024naC()
	{
		m_compAction._0024dMC(_1: true);
		base._0024naC();
		if (_0024po != null)
		{
			_0024po._0024ScA();
		}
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

	public override bool _0024CCC()
	{
		if (base._0024CCC())
		{
			return true;
		}
		if (CurrentState == null)
		{
			return false;
		}
		return CurrentState.AuraBufId > 0;
	}

	public override void _0024eCC()
	{
		base._0024eCC();
		if (_0024po != null && _0024po.AuraBufId != 0)
		{
			_0024po._0024VcA(_0024Ro);
		}
	}

	private void _0024XBA()
	{
		BattleGrid[,] array = ((IBattleCompOwner)m_actorEnv)._0024OyC()._0024GZc();
		_0024Ro.Clear();
		if (_0024po.RangeScopeExtendByBufRangeToForm != 0)
		{
			_0024Ro = SkillFormHelper._0024Ay(m_actorEnv, _0024WbC(), null, _0024po.RangeScopeExtendByBufRangeToForm) as List<BattleGrid>;
		}
		else
		{
			GridUtility._0024Ef(array, _0024Oo, _0024po.RangeScopeExtend, _0024Ro);
		}
		for (int i = 0; i < _0024Ro.Count; i++)
		{
			_0024Ro.get_Item(i)._0024HH(this);
		}
	}

	public override bool _0024OaC()
	{
		return false;
	}

	public override bool _0024BdC()
	{
		if (_0024po == null)
		{
			return false;
		}
		return _0024po.Config.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Operator;
	}

	public override void _0024qaC(BattleGrid _1)
	{
		foreach (BattleGrid item in _0024Oo)
		{
			item._0024GH(this);
		}
	}

	public override bool _0024KfC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024lfC(Grid2D? _1 = null)
	{
		if (!_0024KfC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		return m_compBufContainer._0024SLC();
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

	public bool _0024yBA()
	{
		return Config.Priority >= 4;
	}

	public bool _0024YBA(ConfigDataFacilitieInfo _1)
	{
		if (!IsUnitFacilitie)
		{
			return false;
		}
		if (Config.CanNotOverrite == 1)
		{
			return false;
		}
		if (_0024dFC() && _0024po.Config.InVisible)
		{
			return true;
		}
		if (!_0024yBA())
		{
			return _1.Priority > Config.Priority;
		}
		return _1.Priority >= Config.Priority;
	}

	private void _0024zBA()
	{
		ActionProcessFacilitieChangeVisible actionProcessFacilitieChangeVisible = ProcessFactory._0024pZA<ActionProcessFacilitieChangeVisible>(ProcessType.ProcessType_FacilitieChangeVisible);
		actionProcessFacilitieChangeVisible.IsVisible = !InVisible;
		actionProcessFacilitieChangeVisible.m_owner = this;
		_0024dZc(actionProcessFacilitieChangeVisible);
	}

	public void _0024ZBA(ActionProcessFacilitieVanish.VanishType _1)
	{
		ActionProcessFacilitieVanish actionProcessFacilitieVanish = ProcessFactory._0024pZA<ActionProcessFacilitieVanish>(ProcessType.ProcessType_FacilitieVanish);
		actionProcessFacilitieVanish.m_owner = this;
		actionProcessFacilitieVanish.m_vanishType = _1;
		_0024dZc(actionProcessFacilitieVanish);
	}

	public bool _0024acA(Grid2D _1)
	{
		if (_0024No.SouShenSpellEffects.Count > 0)
		{
			IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = m_actorEnv._0024qAd();
			if (battlePlayerCardGroupEnv != null)
			{
				ControllerId controllerId = _0024yfC();
				if (Master != null)
				{
					controllerId = Master._0024yfC();
				}
				battlePlayerCardGroupEnv._0024jRC(_0024No.SouShenSpellEffects, controllerId, null, null);
			}
		}
		ActorSkillBase activeSkill = _0024OBC().ActiveSkill;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024UeC();
		if (actorSkillNormalAttackBase != null)
		{
			_0024AcA();
			_0024OBC().ActiveSkill = actorSkillNormalAttackBase;
			_0024OBC().ActiveSkill._0024fCA();
			Grid2D grid2D = ((_0024OBC().ActiveSkill._0024fEA() == SkillFormType.SkillFormType_None) ? _0024pbC() : _1);
			bool result = _0024cdC(_0024OBC().ActiveSkill._0024AoC(), grid2D, _1, out var _, null, true);
			_0024OBC().ActiveSkill = activeSkill;
			return result;
		}
		return false;
	}

	private void _0024AcA()
	{
		if (_0024to)
		{
			_0024to = false;
			_0024zBA();
			_0024ZBA(ActionProcessFacilitieVanish.VanishType.Visible);
		}
	}

	private bool _0024bcA()
	{
		return _0024No.DeadEffect.Count > 0;
	}

	private int _0024BcA()
	{
		return _0024No.DeadEffect.get_Item(0);
	}

	private int _0024ccA()
	{
		return _0024No.DeadEffect.get_Item(1);
	}

	private int _0024CcA()
	{
		return _0024No.DeadEffect.get_Item(2);
	}

	private bool _0024dcA()
	{
		if (_0024No.DeadEffect.Count > 3)
		{
			return _0024No.DeadEffect.get_Item(3) > 0;
		}
		return false;
	}

	public void _0024DcA(int _1)
	{
		m_level = _1;
		m_dc._0024xMC().m_level = _1;
	}

	public Grid2D? _0024ecA()
	{
		return _0024uo;
	}

	public void _0024EcA(Grid2D? _1)
	{
		_0024uo = _1;
	}
}

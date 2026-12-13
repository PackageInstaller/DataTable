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
	private int _0024Ho;

	private ConfigDataFacilitieInfo _0024io;

	private Dictionary<int, BattleFacilitieState> _0024Io = new Dictionary<int, BattleFacilitieState>();

	private List<BattleGrid> _0024jo = new List<BattleGrid>();

	private BattleFacilitieState _0024Jo;

	private bool _0024JO;

	private BattleEventOnActorLeaveBattle _0024kO;

	private int _0024ko = -1;

	private List<BattleGridInfo4Move> _0024Ko = new List<BattleGridInfo4Move>();

	private List<BattleGrid> _0024lo = new List<BattleGrid>(12);

	private List<BattleActorChar> _0024Lo = new List<BattleActorChar>();

	private bool _0024mo;

	private bool _0024Mo;

	[CompilerGenerated]
	private BattleActorChar _0024no;

	private Grid2D? _0024No;

	[CompilerGenerated]
	private Action _0024oo;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024Ho;
		}
		[CompilerGenerated]
		private set
		{
			_0024Ho = value;
		}
	}

	public bool IsUnitFacilitie
	{
		get
		{
			if (_0024io.SizeX == 1)
			{
				return _0024io.SizeY == 1;
			}
			return false;
		}
	}

	public ConfigDataFacilitieInfo Config => _0024io;

	public BattleFacilitieState CurrentState => _0024Jo;

	public IEnumerable<BattleGrid> OccupyGrids => _0024jo;

	public bool InVisible
	{
		get
		{
			if (_0024Mo)
			{
				return true;
			}
			if (CurrentState != null)
			{
				return CurrentState.Config.InVisible;
			}
			BattleFacilitieState value = null;
			if (!_0024Io.TryGetValue(_0024ko, out value))
			{
				return false;
			}
			return value.Config.InVisible;
		}
	}

	public List<BattleGrid> FluenceGrids => _0024lo;

	public int FacilitieId => _0024io.ID;

	public BattleActorChar StashedActor
	{
		[CompilerGenerated]
		get
		{
			return _0024no;
		}
		[CompilerGenerated]
		set
		{
			_0024no = value;
		}
	}

	public event Action EventOnChangePos
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024oo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oo, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024oo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oo, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleActorFacilitie(ConfigDataFacilitieInfo _1, ConfigDataCharacterInfo _1)
		: base(_1)
	{
		_0024io = _1;
		_0024Mo = _0024io.InVisible;
		_0024TBA();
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
		if (_1)
		{
			return new CommonActorCompBasicFakePreset(this, _0024io.CharacterID, m_propertiesPreset);
		}
		return new CommonActorCompBasicFake(this, _0024io.CharacterID);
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

	public override bool _0024KEC()
	{
		return true;
	}

	public override List<BattleGridInfo4Move> _0024FjC()
	{
		return _0024Ko;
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

	public override void _0024eIC()
	{
	}

	public bool _0024jsC(ActorBufBase _1)
	{
		if (_0024io.CanDeleteByBufCamp == 1)
		{
			return true;
		}
		BattleTeamBase battleTeamBase = _1._0024al()._0024GFC();
		if (battleTeamBase == null)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024NHA();
		if (_0024io.CanDeleteByBufCamp == 2)
		{
			return battleCamp == BattleCamp.Attack;
		}
		if (_0024io.CanDeleteByBufCamp == 3)
		{
			return battleCamp == BattleCamp.Defend;
		}
		return false;
	}

	public bool _0024JsC(ActorBufBase _1)
	{
		if (m_masterActor == null)
		{
			return false;
		}
		foreach (ActorBufPreventDeleteFacilitie item in m_masterActor._0024RgC<ActorBufPreventDeleteFacilitie>(BufFuncType.BufFuncType_PreventDeleteFacilitie))
		{
			if (item._0024wq(this))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024NBA(List<BattleGrid> _1, int _1 = 0)
	{
		_0024jo.AddRange(_1);
		foreach (BattleGrid item2 in _0024jo)
		{
			item2._0024QH(this);
		}
		if (_1 > 0)
		{
			ElapseTurn = _1;
		}
		else
		{
			ElapseTurn = Config.ElapseTurn;
		}
		_0024Ko.Clear();
		foreach (BattleGrid item3 in _0024jo)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024Ko.Add(item);
		}
	}

	public void _0024oBA(BattleGrid _1)
	{
		for (int i = 0; i < _0024lo.Count; i++)
		{
			_0024lo.get_Item(i)._0024HH(this);
		}
		_0024lo.Clear();
		_0024jo.Clear();
		_0024jo.Add(_1);
		foreach (BattleGrid item2 in _0024jo)
		{
			item2._0024QH(this);
		}
		if (_0024Jo != null)
		{
			_0024Jo._0024ScA(_1);
		}
		_0024vBA();
		_0024Ko.Clear();
		foreach (BattleGrid item3 in _0024jo)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024Ko.Add(item);
		}
		if (_0024oo != null)
		{
			_0024oo();
		}
	}

	protected override void _0024FEC()
	{
		base._0024FEC();
		if (_0024Jo == null)
		{
			_0024rBA(_0024ko, _1: false);
		}
	}

	public void _0024OBA(BattleActorChar _1, bool _1 = true, bool _1 = false)
	{
		MasterID = _1._0024AFC();
		m_masterActor = _1;
		_0024mo = _1;
		if (_1)
		{
			_0024DI(m_masterActor);
		}
	}

	public override void _0024OjC()
	{
		_0024pBA();
		base._0024OjC();
		_0024fgC(this, DamageSourceInfo.None);
	}

	protected override void _0024GEC()
	{
		if (!_0024JO)
		{
			base._0024GEC();
			return;
		}
		BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle = (_0024kO = new BattleEventOnActorLeaveBattle(this));
		m_actorEnv._0024rfd(battleEventOnActorLeaveBattle);
		base._0024lEC(battleEventOnActorLeaveBattle);
	}

	public override void _0024lEC(BattleEvent _1)
	{
		if (_1 == _0024kO)
		{
			_0024kO = null;
		}
		else
		{
			base._0024lEC(_1);
		}
	}

	private void _0024pBA()
	{
		for (int i = 0; i < _0024lo.Count; i++)
		{
			_0024lo.get_Item(i)._0024HH(this);
		}
		if (_0024Jo != null)
		{
			_0024Jo._0024ncA();
		}
	}

	public override void _0024fgC(BattleActorBase _1, DamageSourceInfo _1)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			_0024PBA();
			m_compFightCtx._0024fgC(_1, _1);
		}
	}

	public void _0024PBA()
	{
		if (!_0024YBA())
		{
			return;
		}
		List<BattleActorChar>  = new List<BattleActorChar>();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024acA());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (_0024AcA())
		{
			list = m_actorEnv._0024ifd();
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in m_actorEnv._0024qUC())
			{
				_0024qBA(item, ref );
			}
			if (list.Count > 0)
			{
				foreach (BattleActorBase item2 in list)
				{
					_0024qBA(item2, ref );
				}
			}
		}
		else
		{
			ListUsePool<BattleGrid> listUsePool = m_compSkillEnv._0024buC(_0024SFC(), configDataBufRangeToForm.FormType, null);
			foreach (BattleGrid grid in listUsePool)
			{
				if (grid == null)
				{
					continue;
				}
				BattleActorBase battleActorBase = grid._0024JH();
				_0024qBA(battleActorBase, ref );
				if (list.Count > 0)
				{
					battleActorBase = list.FirstOrDefault((BattleActorBase battleActorBase2) => Grid2D._0024bfb(battleActorBase2._0024lFC(), grid._0024DH()));
					_0024qBA(battleActorBase, ref );
				}
			}
			listUsePool._0024if();
		}
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item3 in )
		{
			if (ActorBufTargetFilter._0024vT(this, item3, _0024zBA(), null))
			{
				list2.Add(item3);
			}
		}
		foreach (BattleActorChar item4 in list2)
		{
			item4._0024EGC(_0024ZBA(), 1, -1, BufSrcType.FacilityApply, this, null, null, null);
		}
	}

	private void _0024qBA(BattleActorBase _1, ref List<BattleActorChar> _1)
	{
		if (_1 is BattleActorChar item && !_1.Contains(item))
		{
			_1.Add(item);
		}
	}

	public void _0024QBA(int _1)
	{
		((IBattleCompOwner)(BattleBase)m_actorEnv)._0024SCd()._0024pyC(_1);
	}

	public void _0024rBA(int _1, bool _1 = true)
	{
		BattleFacilitieState value = null;
		if (!_0024Io.TryGetValue(_1, out value))
		{
			return;
		}
		m_compBufContainer._0024tGC(value.Config.KeepBuffListWhenChangeState);
		if (_0024Jo != null)
		{
			_0024Jo._0024ncA();
		}
		_0024Jo = value;
		_0024Jo._0024McA();
		_0024vBA();
		_0024RBA();
		if (!_0024ojC())
		{
			ActionProcessFacilitieChangeState actionProcessFacilitieChangeState = ProcessFactory._0024QZA<ActionProcessFacilitieChangeState>(ProcessType.ProcessType_FacilitieChangeState);
			actionProcessFacilitieChangeState.m_owner = this;
			_0024YDC(actionProcessFacilitieChangeState);
			m_actorEnv._0024Cab();
			m_actorEnv._0024ked();
			if (_1)
			{
				BattleEventFacilitieTrigger battleEventFacilitieTrigger = new BattleEventFacilitieTrigger(_0024MIC(), _0024AFC(), _1);
				m_actorEnv._0024rfd(battleEventFacilitieTrigger);
			}
		}
	}

	private void _0024RBA()
	{
		bool flag = false;
		foreach (BattleGrid occupyGrid in OccupyGrids)
		{
			BattleActorChar battleActorChar = occupyGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC() && !battleActorChar._0024kjC(occupyGrid))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			this._0024Pab(this, false);
			_0024JO = true;
			try
			{
				_0024OjC();
			}
			finally
			{
				_0024JO = false;
			}
			m_actorEnv._0024ked();
		}
	}

	public void _0024sBA(BattleActorChar _1, bool _1)
	{
		if (_1 != null && !_1._0024MFC() && !_1._0024IFC() && (!_0024mo || m_masterId != _1._0024AFC()) && _0024Jo != null)
		{
			_0024Jo._0024OcA(_1, _1);
		}
	}

	public void _0024SBA(BattleActorChar _1, bool _1)
	{
		if (_1 != null && !_1._0024MFC() && !_1._0024IFC() && (!_0024mo || m_masterId != _1._0024AFC()) && _0024Jo != null)
		{
			_0024Jo._0024pcA(_1, _1);
		}
	}

	public override void _0024PIC()
	{
		_0024mo = false;
		if (_0024Jo == null || _0024Jo.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			return;
		}
		for (int i = 0; i < _0024jo.Count; i++)
		{
			if (_0024jo.get_Item(i)._0024JH() != null)
			{
				return;
			}
		}
		_0024Jo._0024PcA();
	}

	public void _0024tBA()
	{
		if (_0024Jo == null || _0024Jo.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			return;
		}
		for (int i = 0; i < _0024jo.Count; i++)
		{
			if (_0024jo.get_Item(i)._0024JH() != null)
			{
				return;
			}
		}
		_0024Jo._0024PcA();
	}

	private void _0024TBA()
	{
		for (int i = 0; i < _0024io.States.Count; i++)
		{
			int num = _0024io.States.get_Item(i);
			ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(num);
			if (configDataFacilitieStateInfo != null)
			{
				if (_0024ko <= 0)
				{
					_0024ko = num;
				}
				BattleFacilitieState value = new BattleFacilitieState(configDataFacilitieStateInfo, this);
				_0024Io.Add(num, value);
			}
		}
	}

	public IEnumerable<BattleActorChar> _0024uBA()
	{
		_0024Lo.Clear();
		for (int i = 0; i < _0024jo.Count; i++)
		{
			BattleActorChar battleActorChar = _0024jo.get_Item(i)._0024JH();
			if (battleActorChar != null && !_0024Lo.Contains(battleActorChar))
			{
				_0024Lo.Add(battleActorChar);
			}
		}
		return _0024Lo;
	}

	public IEnumerable<BattleActorChar> _0024UBA()
	{
		_0024Lo.Clear();
		for (int i = 0; i < _0024lo.Count; i++)
		{
			BattleActorChar battleActorChar = _0024lo.get_Item(i)._0024JH();
			if (battleActorChar != null && !_0024Lo.Contains(battleActorChar))
			{
				_0024Lo.Add(battleActorChar);
			}
		}
		return _0024Lo;
	}

	public override void _0024IEC()
	{
		m_compAction._0024ZQC(_1: true);
		base._0024IEC();
		if (_0024Jo != null)
		{
			_0024Jo._0024qcA();
		}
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

	public override bool _0024yGC()
	{
		if (base._0024yGC())
		{
			return true;
		}
		if (CurrentState == null)
		{
			return false;
		}
		return CurrentState.AuraBufId > 0;
	}

	public override void _0024ZGC()
	{
		base._0024ZGC();
		if (_0024Jo != null && _0024Jo.AuraBufId != 0)
		{
			_0024Jo._0024tcA(_0024lo);
		}
	}

	private void _0024vBA()
	{
		BattleGrid[,] array = ((IBattleCompOwner)m_actorEnv)._0024QCd()._0024ceC();
		_0024lo.Clear();
		if (_0024Jo.RangeScopeExtendByBufRangeToForm != 0)
		{
			_0024lo = SkillFormHelper._0024ay(m_actorEnv, _0024SFC(), null, _0024Jo.RangeScopeExtendByBufRangeToForm) as List<BattleGrid>;
		}
		else
		{
			GridUtility._0024ff(array, _0024jo, _0024Jo.RangeScopeExtend, _0024lo);
		}
		for (int i = 0; i < _0024lo.Count; i++)
		{
			_0024lo.get_Item(i)._0024iH(this);
		}
	}

	public override bool _0024kEC()
	{
		return false;
	}

	public override bool _0024xhC()
	{
		if (_0024Jo == null)
		{
			return false;
		}
		return _0024Jo.Config.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Operator;
	}

	public override void _0024LEC(BattleGrid _1)
	{
		foreach (BattleGrid item in _0024jo)
		{
			item._0024hH(this);
		}
	}

	public override bool _0024hJC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024HJC(Grid2D? _1 = null)
	{
		if (!_0024hJC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		return m_compBufContainer._0024pqC();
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

	public bool _0024VBA()
	{
		return Config.Priority >= 4;
	}

	public bool _0024wBA(ConfigDataFacilitieInfo _1)
	{
		if (!IsUnitFacilitie)
		{
			return false;
		}
		if (Config.CanNotOverrite == 1)
		{
			return false;
		}
		if (_0024ZJC() && _0024Jo.Config.InVisible)
		{
			return true;
		}
		if (!_0024VBA())
		{
			return _1.Priority > Config.Priority;
		}
		return _1.Priority >= Config.Priority;
	}

	private void _0024WBA()
	{
		ActionProcessFacilitieChangeVisible actionProcessFacilitieChangeVisible = ProcessFactory._0024QZA<ActionProcessFacilitieChangeVisible>(ProcessType.ProcessType_FacilitieChangeVisible);
		actionProcessFacilitieChangeVisible.IsVisible = !InVisible;
		actionProcessFacilitieChangeVisible.m_owner = this;
		_0024YDC(actionProcessFacilitieChangeVisible);
	}

	public void _0024xBA(ActionProcessFacilitieVanish.VanishType _1)
	{
		ActionProcessFacilitieVanish actionProcessFacilitieVanish = ProcessFactory._0024QZA<ActionProcessFacilitieVanish>(ProcessType.ProcessType_FacilitieVanish);
		actionProcessFacilitieVanish.m_owner = this;
		actionProcessFacilitieVanish.m_vanishType = _1;
		_0024YDC(actionProcessFacilitieVanish);
	}

	public bool _0024XBA(Grid2D _1)
	{
		if (_0024io.SouShenSpellEffects.Count > 0)
		{
			IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = m_actorEnv._0024sfd();
			if (battlePlayerCardGroupEnv != null)
			{
				ControllerId controllerId = _0024UJC();
				if (Master != null)
				{
					controllerId = Master._0024UJC();
				}
				battlePlayerCardGroupEnv._0024LwC(_0024io.SouShenSpellEffects, controllerId, null, null);
			}
		}
		ActorSkillBase activeSkill = _0024kgC().ActiveSkill;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024QIC();
		if (actorSkillNormalAttackBase != null)
		{
			_0024yBA();
			_0024kgC().ActiveSkill = actorSkillNormalAttackBase;
			_0024kgC().ActiveSkill._0024CCA();
			Grid2D grid2D = ((_0024kgC().ActiveSkill._0024dEA() == SkillFormType.SkillFormType_None) ? _0024lFC() : _1);
			bool result = _0024XhC(_0024kgC().ActiveSkill._0024XsC(), grid2D, _1, out var _, null, true);
			_0024kgC().ActiveSkill = activeSkill;
			return result;
		}
		return false;
	}

	private void _0024yBA()
	{
		if (_0024Mo)
		{
			_0024Mo = false;
			_0024WBA();
			_0024xBA(ActionProcessFacilitieVanish.VanishType.Visible);
		}
	}

	private bool _0024YBA()
	{
		return _0024io.DeadEffect.Count > 0;
	}

	private int _0024zBA()
	{
		return _0024io.DeadEffect.get_Item(0);
	}

	private int _0024ZBA()
	{
		return _0024io.DeadEffect.get_Item(1);
	}

	private int _0024acA()
	{
		return _0024io.DeadEffect.get_Item(2);
	}

	private bool _0024AcA()
	{
		if (_0024io.DeadEffect.Count > 3)
		{
			return _0024io.DeadEffect.get_Item(3) > 0;
		}
		return false;
	}

	public void _0024bcA(int _1)
	{
		m_level = _1;
		m_dc._0024TrC().m_level = _1;
	}

	public Grid2D? _0024BcA()
	{
		return _0024No;
	}

	public void _0024ccA(Grid2D? _1)
	{
		_0024No = _1;
	}
}

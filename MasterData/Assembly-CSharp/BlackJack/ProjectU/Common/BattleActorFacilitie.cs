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
	private int _0024oo;

	private ConfigDataFacilitieInfo _0024Oo;

	private Dictionary<int, BattleFacilitieState> _0024po = new Dictionary<int, BattleFacilitieState>();

	private List<BattleGrid> _0024Po = new List<BattleGrid>();

	private BattleFacilitieState _0024qo;

	private bool _0024Qo;

	private BattleEventOnActorLeaveBattle _0024ro;

	private int _0024Ro = -1;

	private List<BattleGridInfo4Move> _0024so = new List<BattleGridInfo4Move>();

	private List<BattleGrid> _0024So = new List<BattleGrid>(12);

	private List<BattleActorChar> _0024to = new List<BattleActorChar>();

	private bool _0024To;

	private bool _0024uo;

	[CompilerGenerated]
	private BattleActorChar _0024Uo;

	private Grid2D? _0024vo;

	[CompilerGenerated]
	private Action _0024Vo;

	public int ElapseTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024oo;
		}
		[CompilerGenerated]
		private set
		{
			_0024oo = value;
		}
	}

	public bool IsUnitFacilitie
	{
		get
		{
			if (_0024Oo.SizeX == 1)
			{
				return _0024Oo.SizeY == 1;
			}
			return false;
		}
	}

	public ConfigDataFacilitieInfo Config => _0024Oo;

	public BattleFacilitieState CurrentState => _0024qo;

	public IEnumerable<BattleGrid> OccupyGrids => _0024Po;

	public bool InVisible
	{
		get
		{
			if (_0024uo)
			{
				return true;
			}
			if (CurrentState != null)
			{
				return CurrentState.Config.InVisible;
			}
			BattleFacilitieState value = null;
			if (!_0024po.TryGetValue(_0024Ro, out value))
			{
				return false;
			}
			return value.Config.InVisible;
		}
	}

	public List<BattleGrid> FluenceGrids => _0024So;

	public int FacilitieId => _0024Oo.ID;

	public BattleActorChar StashedActor
	{
		[CompilerGenerated]
		get
		{
			return _0024Uo;
		}
		[CompilerGenerated]
		set
		{
			_0024Uo = value;
		}
	}

	public event Action EventOnChangePos
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Vo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Vo, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Vo;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Vo, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleActorFacilitie(ConfigDataFacilitieInfo p1, ConfigDataCharacterInfo p2)
		: base(p2)
	{
		_0024Oo = p1;
		_0024uo = _0024Oo.InVisible;
		_0024YBA();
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
		if (p1)
		{
			return new CommonActorCompBasicFakePreset(this, _0024Oo.CharacterID, m_propertiesPreset);
		}
		return new CommonActorCompBasicFake(this, _0024Oo.CharacterID);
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

	public override bool _0024gFC()
	{
		return true;
	}

	public override List<BattleGridInfo4Move> _0024BkC()
	{
		return _0024so;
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

	public override void _0024aJC()
	{
	}

	public bool _0024HtC(ActorBufBase p1)
	{
		if (_0024Oo.CanDeleteByBufCamp == 1)
		{
			return true;
		}
		BattleTeamBase battleTeamBase = p1._0024al()._0024cGC();
		if (battleTeamBase == null)
		{
			return false;
		}
		BattleCamp battleCamp = battleTeamBase._0024ciA();
		if (_0024Oo.CanDeleteByBufCamp == 2)
		{
			return battleCamp == BattleCamp.Attack;
		}
		if (_0024Oo.CanDeleteByBufCamp == 3)
		{
			return battleCamp == BattleCamp.Defend;
		}
		return false;
	}

	public bool _0024itC(ActorBufBase p1)
	{
		if (m_masterActor == null)
		{
			return false;
		}
		foreach (ActorBufPreventDeleteFacilitie item in m_masterActor._0024NhC<ActorBufPreventDeleteFacilitie>(BufFuncType.BufFuncType_PreventDeleteFacilitie))
		{
			if (item._0024Wq(this))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024SBA(List<BattleGrid> p1, int p2 = 0)
	{
		_0024Po.AddRange(p1);
		foreach (BattleGrid item2 in _0024Po)
		{
			item2._0024QH(this);
		}
		if (p2 > 0)
		{
			ElapseTurn = p2;
		}
		else
		{
			ElapseTurn = Config.ElapseTurn;
		}
		_0024so.Clear();
		foreach (BattleGrid item3 in _0024Po)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024so.Add(item);
		}
	}

	public void _0024tBA(BattleGrid p1)
	{
		for (int i = 0; i < _0024So.Count; i++)
		{
			_0024So.get_Item(i)._0024HH(this);
		}
		_0024So.Clear();
		_0024Po.Clear();
		_0024Po.Add(p1);
		foreach (BattleGrid item2 in _0024Po)
		{
			item2._0024QH(this);
		}
		if (_0024qo != null)
		{
			_0024qo._0024XcA(p1);
		}
		_0024acA();
		_0024so.Clear();
		foreach (BattleGrid item3 in _0024Po)
		{
			BattleGridInfo4Move item = new BattleGridInfo4Move
			{
				m_battleGrid = item3,
				m_stayable = true
			};
			_0024so.Add(item);
		}
		if (_0024Vo != null)
		{
			_0024Vo();
		}
	}

	protected override void _0024bFC()
	{
		base._0024bFC();
		if (_0024qo == null)
		{
			_0024wBA(_0024Ro, p2: false);
		}
	}

	public void _0024TBA(BattleActorChar p1, bool p2 = true, bool p3 = false)
	{
		MasterID = p1._0024wgC();
		m_masterActor = p1;
		_0024To = p2;
		if (p3)
		{
			_0024DI(m_masterActor);
		}
	}

	public override void _0024KkC()
	{
		_0024uBA();
		base._0024KkC();
		_0024bhC(this, DamageSourceInfo.None);
	}

	protected override void _0024cFC()
	{
		if (!_0024Qo)
		{
			base._0024cFC();
			return;
		}
		BattleEventOnActorLeaveBattle p = (_0024ro = new BattleEventOnActorLeaveBattle(this));
		m_actorEnv._0024tgd(p);
		base._0024GFC(p);
	}

	public override void _0024GFC(BattleEvent p1)
	{
		if (p1 == _0024ro)
		{
			_0024ro = null;
		}
		else
		{
			base._0024GFC(p1);
		}
	}

	private void _0024uBA()
	{
		for (int i = 0; i < _0024So.Count; i++)
		{
			_0024So.get_Item(i)._0024HH(this);
		}
		if (_0024qo != null)
		{
			_0024qo._0024scA();
		}
	}

	public override void _0024bhC(BattleActorBase p1, DamageSourceInfo p2)
	{
		if (!m_isProcessedDead)
		{
			m_isProcessedDead = true;
			_0024UBA();
			m_compFightCtx._0024bhC(p1, p2);
		}
	}

	public void _0024UBA()
	{
		if (!_0024DcA())
		{
			return;
		}
		List<BattleActorChar> p = new List<BattleActorChar>();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024fcA());
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (_0024FcA())
		{
			list = m_actorEnv._0024kgd();
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in m_actorEnv._0024QVC())
			{
				_0024vBA(item, ref p);
			}
			if (list.Count > 0)
			{
				foreach (BattleActorBase item2 in list)
				{
					_0024vBA(item2, ref p);
				}
			}
		}
		else
		{
			ListUsePool<BattleGrid> listUsePool = m_compSkillEnv._0024BvC(_0024oGC(), configDataBufRangeToForm.FormType, null);
			foreach (BattleGrid grid in listUsePool)
			{
				if (grid == null)
				{
					continue;
				}
				BattleActorBase p2 = grid._0024JH();
				_0024vBA(p2, ref p);
				if (list.Count > 0)
				{
					p2 = list.FirstOrDefault((BattleActorBase battleActorBase) => Grid2D._0024hFb(battleActorBase._0024GGC(), grid._0024DH()));
					_0024vBA(p2, ref p);
				}
			}
			listUsePool._0024if();
		}
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item3 in p)
		{
			if (ActorBufTargetFilter._0024vx(this, item3, _0024ecA(), null))
			{
				list2.Add(item3);
			}
		}
		foreach (BattleActorChar item4 in list2)
		{
			item4._0024AHC(_0024EcA(), 1, -1, BufSrcType.FacilityApply, this, null, null, null);
		}
	}

	private void _0024vBA(BattleActorBase p1, ref List<BattleActorChar> p2)
	{
		if (p1 is BattleActorChar item && !p2.Contains(item))
		{
			p2.Add(item);
		}
	}

	public void _0024VBA(int p1)
	{
		((IBattleCompOwner)(BattleBase)m_actorEnv)._0024UDd()._0024PzC(p1);
	}

	public void _0024wBA(int p1, bool p2 = true)
	{
		BattleFacilitieState value = null;
		if (!_0024po.TryGetValue(p1, out value))
		{
			return;
		}
		m_compBufContainer._0024pHC(value.Config.KeepBuffListWhenChangeState);
		if (_0024qo != null)
		{
			_0024qo._0024scA();
		}
		_0024qo = value;
		_0024qo._0024RcA();
		_0024acA();
		_0024WBA();
		if (!_0024kkC())
		{
			ActionProcessFacilitieChangeState actionProcessFacilitieChangeState = ProcessFactory._0024vab<ActionProcessFacilitieChangeState>(ProcessType.ProcessType_FacilitieChangeState);
			actionProcessFacilitieChangeState.m_owner = this;
			_0024uEC(actionProcessFacilitieChangeState);
			m_actorEnv._0024hAb();
			m_actorEnv._0024mfd();
			if (p2)
			{
				BattleEventFacilitieTrigger p3 = new BattleEventFacilitieTrigger(_0024IJC(), _0024wgC(), p1);
				m_actorEnv._0024tgd(p3);
			}
		}
	}

	private void _0024WBA()
	{
		bool flag = false;
		foreach (BattleGrid occupyGrid in OccupyGrids)
		{
			BattleActorChar battleActorChar = occupyGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC() && !battleActorChar._0024gkC(occupyGrid))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			this._0024uAb(this, p3: false);
			_0024Qo = true;
			try
			{
				_0024KkC();
			}
			finally
			{
				_0024Qo = false;
			}
			m_actorEnv._0024mfd();
		}
	}

	public void _0024xBA(BattleActorChar p1, bool p2)
	{
		if (p1 != null && !p1._0024iGC() && !p1._0024eGC() && (!_0024To || m_masterId != p1._0024wgC()) && _0024qo != null)
		{
			_0024qo._0024TcA(p1, p2);
		}
	}

	public void _0024XBA(BattleActorChar p1, bool p2)
	{
		if (p1 != null && !p1._0024iGC() && !p1._0024eGC() && (!_0024To || m_masterId != p1._0024wgC()) && _0024qo != null)
		{
			_0024qo._0024ucA(p1, p2);
		}
	}

	public override void _0024LJC()
	{
		_0024To = false;
		if (_0024qo == null || _0024qo.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			return;
		}
		for (int i = 0; i < _0024Po.Count; i++)
		{
			if (_0024Po.get_Item(i)._0024JH() != null)
			{
				return;
			}
		}
		_0024qo._0024UcA();
	}

	public void _0024yBA()
	{
		if (_0024qo == null || _0024qo.Config.TriggerFuncTp != TriggerFuncType.TriggerFuncType_UnoccupyImm)
		{
			return;
		}
		for (int i = 0; i < _0024Po.Count; i++)
		{
			if (_0024Po.get_Item(i)._0024JH() != null)
			{
				return;
			}
		}
		_0024qo._0024UcA();
	}

	private void _0024YBA()
	{
		for (int i = 0; i < _0024Oo.States.Count; i++)
		{
			int num = _0024Oo.States.get_Item(i);
			ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(num);
			if (configDataFacilitieStateInfo != null)
			{
				if (_0024Ro <= 0)
				{
					_0024Ro = num;
				}
				BattleFacilitieState value = new BattleFacilitieState(configDataFacilitieStateInfo, this);
				_0024po.Add(num, value);
			}
		}
	}

	public IEnumerable<BattleActorChar> _0024zBA()
	{
		_0024to.Clear();
		for (int i = 0; i < _0024Po.Count; i++)
		{
			BattleActorChar battleActorChar = _0024Po.get_Item(i)._0024JH();
			if (battleActorChar != null && !_0024to.Contains(battleActorChar))
			{
				_0024to.Add(battleActorChar);
			}
		}
		return _0024to;
	}

	public IEnumerable<BattleActorChar> _0024ZBA()
	{
		_0024to.Clear();
		for (int i = 0; i < _0024So.Count; i++)
		{
			BattleActorChar battleActorChar = _0024So.get_Item(i)._0024JH();
			if (battleActorChar != null && !_0024to.Contains(battleActorChar))
			{
				_0024to.Add(battleActorChar);
			}
		}
		return _0024to;
	}

	public override void _0024eFC()
	{
		m_compAction._0024yRC(p1: true);
		base._0024eFC();
		if (_0024qo != null)
		{
			_0024qo._0024vcA();
		}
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

	public override bool _0024uHC()
	{
		if (base._0024uHC())
		{
			return true;
		}
		if (CurrentState == null)
		{
			return false;
		}
		return CurrentState.AuraBufId > 0;
	}

	public override void _0024VHC()
	{
		base._0024VHC();
		if (_0024qo != null && _0024qo.AuraBufId != 0)
		{
			_0024qo._0024ycA(_0024So);
		}
	}

	private void _0024acA()
	{
		BattleGrid[,] p = ((IBattleCompOwner)m_actorEnv)._0024SDd()._0024XEC();
		_0024So.Clear();
		if (_0024qo.RangeScopeExtendByBufRangeToForm != 0)
		{
			_0024So = SkillFormHelper._0024Cy(m_actorEnv, _0024oGC(), null, _0024qo.RangeScopeExtendByBufRangeToForm) as List<BattleGrid>;
		}
		else
		{
			GridUtility._0024ff(p, _0024Po, _0024qo.RangeScopeExtend, _0024So);
		}
		for (int i = 0; i < _0024So.Count; i++)
		{
			_0024So.get_Item(i)._0024iH(this);
		}
	}

	public override bool _0024FFC()
	{
		return false;
	}

	public override bool _0024tiC()
	{
		if (_0024qo == null)
		{
			return false;
		}
		return _0024qo.Config.TriggerFuncTp == TriggerFuncType.TriggerFuncType_Operator;
	}

	public override void _0024hFC(BattleGrid p1)
	{
		foreach (BattleGrid item in _0024Po)
		{
			item._0024hH(this);
		}
	}

	public override bool _0024EKC()
	{
		return _0024UI();
	}

	public override IEnumerable<BattleGrid> _0024fKC(Grid2D? p1 = null)
	{
		if (!_0024EKC())
		{
			return EnumerableEmptyRefs.EmptyGrids;
		}
		return m_compBufContainer._0024NrC();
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

	public bool _0024AcA()
	{
		return Config.Priority >= 4;
	}

	public bool _0024bcA(ConfigDataFacilitieInfo p1)
	{
		if (!IsUnitFacilitie)
		{
			return false;
		}
		if (Config.CanNotOverrite == 1)
		{
			return false;
		}
		if (_0024xKC() && _0024qo.Config.InVisible)
		{
			return true;
		}
		if (!_0024AcA())
		{
			return p1.Priority > Config.Priority;
		}
		return p1.Priority >= Config.Priority;
	}

	private void _0024BcA()
	{
		ActionProcessFacilitieChangeVisible actionProcessFacilitieChangeVisible = ProcessFactory._0024vab<ActionProcessFacilitieChangeVisible>(ProcessType.ProcessType_FacilitieChangeVisible);
		actionProcessFacilitieChangeVisible.IsVisible = !InVisible;
		actionProcessFacilitieChangeVisible.m_owner = this;
		_0024uEC(actionProcessFacilitieChangeVisible);
	}

	public void _0024ccA(ActionProcessFacilitieVanish.VanishType p1)
	{
		ActionProcessFacilitieVanish actionProcessFacilitieVanish = ProcessFactory._0024vab<ActionProcessFacilitieVanish>(ProcessType.ProcessType_FacilitieVanish);
		actionProcessFacilitieVanish.m_owner = this;
		actionProcessFacilitieVanish.m_vanishType = p1;
		_0024uEC(actionProcessFacilitieVanish);
	}

	public bool _0024CcA(Grid2D p1)
	{
		if (_0024Oo.SouShenSpellEffects.Count > 0)
		{
			IBattlePlayerCardGroupEnv battlePlayerCardGroupEnv = m_actorEnv._0024ugd();
			if (battlePlayerCardGroupEnv != null)
			{
				ControllerId p2 = _0024sKC();
				if (Master != null)
				{
					p2 = Master._0024sKC();
				}
				battlePlayerCardGroupEnv._0024mxC(_0024Oo.SouShenSpellEffects, p2, null, null);
			}
		}
		ActorSkillBase activeSkill = _0024ghC().ActiveSkill;
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = _0024MJC();
		if (actorSkillNormalAttackBase != null)
		{
			_0024dcA();
			_0024ghC().ActiveSkill = actorSkillNormalAttackBase;
			_0024ghC().ActiveSkill._0024HCA();
			Grid2D p3 = ((_0024ghC().ActiveSkill._0024HEA() == SkillFormType.SkillFormType_None) ? _0024GGC() : p1);
			bool result = _0024TiC(_0024ghC().ActiveSkill._0024wtC(), p3, p1, out var _, null, p6: true);
			_0024ghC().ActiveSkill = activeSkill;
			return result;
		}
		return false;
	}

	private void _0024dcA()
	{
		if (_0024uo)
		{
			_0024uo = false;
			_0024BcA();
			_0024ccA(ActionProcessFacilitieVanish.VanishType.Visible);
		}
	}

	private bool _0024DcA()
	{
		return _0024Oo.DeadEffect.Count > 0;
	}

	private int _0024ecA()
	{
		return _0024Oo.DeadEffect.get_Item(0);
	}

	private int _0024EcA()
	{
		return _0024Oo.DeadEffect.get_Item(1);
	}

	private int _0024fcA()
	{
		return _0024Oo.DeadEffect.get_Item(2);
	}

	private bool _0024FcA()
	{
		if (_0024Oo.DeadEffect.Count > 3)
		{
			return _0024Oo.DeadEffect.get_Item(3) > 0;
		}
		return false;
	}

	public void _0024gcA(int p1)
	{
		m_level = p1;
		m_dc._0024ssC().m_level = p1;
	}

	public Grid2D? _0024GcA()
	{
		return _0024vo;
	}

	public void _0024hcA(Grid2D? p1)
	{
		_0024vo = p1;
	}
}

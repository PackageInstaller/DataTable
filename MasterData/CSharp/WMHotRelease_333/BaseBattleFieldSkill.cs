using System.Collections.Generic;

public abstract class BaseBattleFieldSkill : BaseSkillCtrl
{
	private List<ITargetFilter> _targetFilters = new List<ITargetFilter>();

	private List<BaseBattleFieldSkillSetStatus> _setStatusActions = new List<BaseBattleFieldSkillSetStatus>();

	private List<BaseBattleFieldSkillclearStatus> _clearStatusActions = new List<BaseBattleFieldSkillclearStatus>();

	private bool _disable;

	public virtual void Start(SkillInfo skillInfo)
	{
		_skillInfo = skillInfo;
		BattleEventSystem.Inst.AddEventListener(8, OnUnitEntry, this);
		BattleEventSystem.Inst.AddEventListener(0, OnNextRound, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
	}

	public override void End(PerformData performData)
	{
		BattleEventSystem.Inst.RemoveEventListener(8, OnUnitEntry, this);
		BattleEventSystem.Inst.RemoveEventListener(0, OnNextRound, this);
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
		DisableOnEnd(performData);
	}

	protected void AddTargetFilter(ITargetFilter filter, BaseBattleFieldSkillSetStatus setStatus, BaseBattleFieldSkillclearStatus clearStatus)
	{
		_targetFilters.Add(filter);
		if (setStatus != null)
		{
			_setStatusActions.Add(setStatus);
		}
		if (clearStatus != null)
		{
			_clearStatusActions.Add(clearStatus);
		}
	}

	private void AffectOnStartBattle(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: false, exceptTemp: true);
		for (int i = 0; i < allAliveUnitCtrls.Count; i++)
		{
			for (int j = 0; j < _targetFilters.Count; j++)
			{
				if (_targetFilters.get_Item(j).IsValid(allAliveUnitCtrls.get_Item(i)))
				{
					_setStatusActions.get_Item(j)(performData, allAliveUnitCtrls.get_Item(i));
				}
			}
		}
	}

	public void ForceStart(PerformData performData)
	{
		AffectOnStartBattle(performData);
	}

	private void DisableOnEnd(PerformData performData)
	{
		_disable = true;
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: false, exceptTemp: true);
		for (int i = 0; i < allAliveUnitCtrls.Count; i++)
		{
			for (int j = 0; j < _targetFilters.Count; j++)
			{
				if (_targetFilters.get_Item(j).IsValid(allAliveUnitCtrls.get_Item(i)))
				{
					_clearStatusActions.get_Item(j)(performData, allAliveUnitCtrls.get_Item(i), dead: false);
				}
			}
		}
	}

	private void OnNextRound(int eventId, IParam param)
	{
		if (!_disable)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			int currentRound = battleRoundEvtParam.currentRound;
			AffectOnStartBattle(battleRoundEvtParam.PerformData);
		}
	}

	private void OnUnitEntry(int eventId, IParam param)
	{
		if (RoundManager.inst.CurRound == 0)
		{
			return;
		}
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		int dynamicId = battleRoleEnterEvtParam.DynamicId;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		for (int i = 0; i < _targetFilters.Count; i++)
		{
			if (_targetFilters.get_Item(i).IsValid(unitCtrl))
			{
				_setStatusActions.get_Item(i)(battleRoleEnterEvtParam.PerformData, unitCtrl);
			}
		}
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		int victimDynamicId = battleUnitDeadEvtParam.victimDynamicId;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(victimDynamicId);
		for (int i = 0; i < _targetFilters.Count; i++)
		{
			if (_targetFilters.get_Item(i).IsValid(unitCtrl))
			{
				_clearStatusActions.get_Item(i)(battleUnitDeadEvtParam.PerformData, unitCtrl, dead: true);
			}
		}
	}
}

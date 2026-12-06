using System.Collections.Generic;

public class Skill40094Buff : PassiveSkillCtrl
{
	private int _sidePercent;

	private int _behindPercent;

	private SkillEventListener _skillEventListener;

	private SkillFlag _skillFlag;

	private SkillCounter _skillCounter;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_sidePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_behindPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		int times = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillCounter.SetTimes(times);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId)
		{
			int num = 0;
			switch (FaceHelper.GetVirtualFaceTo(beforeDamageParam.Target, _unit))
			{
			case Face.Side:
				num = _sidePercent;
				break;
			case Face.Behind:
				num = _behindPercent;
				break;
			}
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += num;
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		if (_skillCounter.GetCounterTimes() == 0 || _skillFlag.GetFlag())
		{
			return;
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && (battleUnitActEndAddBuff.Type == PerformProcessType.Idle || battleUnitActEndAddBuff.Type == PerformProcessType.Move) && GetEnemyAttackRange(battleUnitActEndAddBuff.ProcessAttacker.model.pos))
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = _unit;
			bool flag = battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
			BaseSkillStatus status = _unit.BuffContainer.GetStatus(430);
			if (status != null)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, status.statusInfo.AppendStatus.get_Item(0));
			}
			if (flag)
			{
				_skillCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: false, -1);
				_skillFlag.RawSetFlag(battleUnitActEndAddBuff.PerformData, value: true);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_skillFlag.SetFlag(flag: false);
	}

	private bool GetEnemyAttackRange(GridVector targetPos)
	{
		Dictionary<int, GridVector> dictionary = new Dictionary<int, GridVector>();
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitModel model = allAliveUnitByType.get_Item(i).model;
			model.RefreshAllWalkAndAttackPos();
			List<GridVector> list = new List<GridVector>();
			list.AddRange(model.curAllAttackablePosOffset);
			GridVector pos = allAliveUnitByType.get_Item(i).model.pos;
			for (int j = 0; j < list.Count; j++)
			{
				GridVector gridVector = list.get_Item(j) + pos;
				dictionary.set_Item(gridVector.ToInt(), gridVector);
			}
		}
		foreach (KeyValuePair<int, GridVector> item in dictionary)
		{
			if (item.Value.ManhattanDistanceTo(targetPos) <= 0)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_skillCounter.Clear();
		_skillFlag.Clear();
	}
}

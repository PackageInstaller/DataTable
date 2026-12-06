using System.Collections.Generic;

public class SkillDX73_AddBuffToUnits : BaseSkillStatus, ITrigger
{
	private enum EnemyOrFriend
	{
		Eny = -1,
		Enemy,
		Friend
	}

	private BaseUnitCtrl _triggerTarget;

	private UnitForces _triggerTargetUnitForces;

	private int _unitBuffId;

	private int _unitBuffDuration;

	private int _unitBuffLayer;

	private List<int> _corps = new List<int>();

	private EnemyOrFriend _enemyOrFriend;

	private bool _isOccupy;

	public SkillDX73_AddBuffToUnits(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10073;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		int num = 0;
		_enemyOrFriend = (EnemyOrFriend)int.Parse(array[num++]);
		string text = array[num++];
		if (text != "-1")
		{
			string[] array2 = text.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				_corps.Add(int.Parse(array2[i]));
			}
		}
		_unitBuffId = int.Parse(array[num++]);
		_unitBuffDuration = int.Parse(array[num++]);
		_unitBuffLayer = int.Parse(array[num++]);
		InitEventListenerInfo(4, OnUnitDead, this);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(8, OnRoleEnter, this);
		InitEventListenerInfo(22, OnUnitLeave, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
		AddEventListener(performData, 85);
		AddEventListener(performData, 8);
		AddEventListener(performData, 22);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
		RemoveEventListener(performData, 85);
		RemoveEventListener(performData, 8);
		RemoveEventListener(performData, 22);
	}

	private void OnUnitDead(int id, IParam param)
	{
		if (_isOccupy)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (!(unitCtrl != _triggerTarget))
			{
				RemoveBuff(battleUnitDeadEvtParam.PerformData);
				RawTriggerCommand.CreateAndExcuteForGrid(battleUnitDeadEvtParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void OnUnitLeave(int eventId, IParam param)
	{
		if (_isOccupy && !(_triggerTarget == null))
		{
			BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
			if (battleUnitLeaveEvtParam.dynamicId == _triggerTarget.model.dynamicId && battleUnitLeaveEvtParam.toPos != GridTarget.gridPos)
			{
				RemoveBuff(battleUnitLeaveEvtParam.PerformData);
				RawTriggerCommand.CreateAndExcuteForGrid(battleUnitLeaveEvtParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		if (_isOccupy)
		{
			return;
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		BaseUnitCtrl processAttacker = battleUnitActEndAddBuff.ProcessAttacker;
		GridVector pos = processAttacker.model.pos;
		if (!(pos != GridTarget.gridPos))
		{
			OnTrapTrigger(processAttacker);
			List<BaseUnitCtrl> validTargets = GetValidTargets();
			for (int i = 0; i < validTargets.Count; i++)
			{
				BaseUnitCtrl target = validTargets.get_Item(i);
				AddBuff(target, battleUnitActEndAddBuff.PerformData);
			}
			_isOccupy = true;
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		if (!_isOccupy)
		{
			return;
		}
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		int corpsIndex = unitCtrl.model.unitForcesData.corpsIndex;
		if (_corps.Count <= 0 || _corps.Contains(corpsIndex))
		{
			UnitForces unitForce = unitCtrl.model.unitForce;
			if ((_enemyOrFriend != EnemyOrFriend.Friend || !UnitForcesManager.Inst.IsEnemy(unitForce, _triggerTargetUnitForces)) && (_enemyOrFriend != EnemyOrFriend.Enemy || !UnitForcesManager.Inst.IsFriend(unitForce, _triggerTargetUnitForces)))
			{
				StatusData statusData = StatusData.CreateDefault();
				statusData.Id = _unitBuffId;
				statusData.Duration = _unitBuffDuration;
				statusData.Layer = _unitBuffLayer;
				RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, unitCtrl, unitCtrl, statusData);
			}
		}
	}

	private List<BaseUnitCtrl> GetValidTargets()
	{
		if (_triggerTarget == null)
		{
			return null;
		}
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		if (_enemyOrFriend != EnemyOrFriend.Eny)
		{
			list = ((_enemyOrFriend != EnemyOrFriend.Friend) ? UnitManager.Inst.GetAllAliveEnemy(_triggerTargetUnitForces) : UnitManager.Inst.GetAllAliveUnitByType(_triggerTargetUnitForces, exceptBlock: true));
		}
		else if (_corps.Count > 0)
		{
			for (int i = 0; i < _corps.Count; i++)
			{
				list.AddRange(UnitManager.Inst.GetAllAliveUnitInCorps(UnitForcesManager.Inst.GetForcesDataByCorpsIndex(_corps.get_Item(i))));
			}
		}
		return list;
	}

	private void AddBuff(BaseUnitCtrl target, PerformData performData)
	{
		if (_unitBuffId != 0)
		{
			StatusData statusData = StatusData.CreateDefault();
			statusData.Id = _unitBuffId;
			statusData.Duration = _unitBuffDuration;
			statusData.Layer = _unitBuffLayer;
			RawAddBuffCommand.CreateAndExcute(performData, null, target, statusData);
		}
	}

	private void RemoveBuff(PerformData performData)
	{
		List<BaseUnitCtrl> validTargets = GetValidTargets();
		for (int i = 0; i < validTargets.Count; i++)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, validTargets.get_Item(i), null, _unitBuffId);
		}
	}

	private void OnTrapTrigger(BaseUnitCtrl triggerTarget)
	{
		_triggerTarget = triggerTarget;
		_triggerTargetUnitForces = triggerTarget.model.unitForce;
	}

	private void OnTrapActive()
	{
		_triggerTarget = null;
		_isOccupy = false;
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		OnTrapActive();
	}
}

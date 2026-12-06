using UnityEngine;

public class RawRemoveBuffCommand : RawPerformCommand
{
	private BaseUnitCtrl _statusTarget;

	private MapGridItemCtrl _statusGridTarget;

	private int _statusID = -1;

	private bool _isUndo;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl target, MapGridItemCtrl gridTarget, int statusID, bool isUndo = false)
	{
		RawRemoveBuffCommand battleData = BattleDataPool.Inst.GetBattleData<RawRemoveBuffCommand>();
		battleData.Init(target, gridTarget, statusID, isUndo);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl target, MapGridItemCtrl gridTarget, int statusId, bool isUndo)
	{
		_statusTarget = target;
		_statusGridTarget = gridTarget;
		_statusID = statusId;
		_isUndo = isUndo;
	}

	public override void Clear()
	{
		base.Clear();
		_statusID = -1;
		_statusTarget = null;
		_statusGridTarget = null;
		_isUndo = false;
	}

	public override void PreExcute(PerformData performData)
	{
		if (_statusID == -1)
		{
			Debug.LogError("在移除不存在的buff");
			return;
		}
		BaseSkillStatus status;
		if (_statusTarget != null && _statusGridTarget == null)
		{
			status = _statusTarget.BuffContainer.GetStatus(_statusID);
		}
		else
		{
			if (!(_statusTarget == null) || _statusGridTarget == null)
			{
				Debug.LogError("_statusTarget或者_statusGridTarget赋值错误");
				return;
			}
			status = _statusGridTarget.BuffContainer.GetStatus(_statusID);
		}
		if (status == null)
		{
			return;
		}
		OnStatusEndParam eventParamData = BattleDataPool.Inst.GetEventParamData<OnStatusEndParam>();
		eventParamData.Target = _statusTarget;
		eventParamData.GridTarget = _statusGridTarget;
		eventParamData.StatusId = _statusID;
		eventParamData.IsUndo = _isUndo;
		eventParamData.StatusAttackerId = status.CasterId;
		eventParamData.PerformData = performData;
		if (_statusGridTarget != null)
		{
			BattleEventSystem.Inst.DispatchEvent(131, eventParamData);
		}
		else
		{
			BattleEventSystem.Inst.DispatchEvent(122, eventParamData);
		}
		if (!eventParamData.InterruptRemove)
		{
			status.OnDisable(performData);
			RemoveBuffData battleData = BattleDataPool.Inst.GetBattleData<RemoveBuffData>();
			battleData.StatusID = _statusID;
			battleData.StatusTarget = _statusTarget;
			battleData.StatusGridTarget = _statusGridTarget;
			battleData.PreExcute();
			performData.AppendPerform(battleData);
			if (_statusGridTarget != null)
			{
				BattleEventSystem.Inst.DispatchEvent(132, eventParamData);
			}
			else
			{
				BattleEventSystem.Inst.DispatchEvent(68, eventParamData);
			}
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
		}
	}
}

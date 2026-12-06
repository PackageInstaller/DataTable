using System;
using UnityEngine;

public class AddBuffData : BattlePerformData
{
	public StatusData AddStatus;

	public BaseUnitCtrl StatusTarget;

	public BaseUnitCtrl StatusAttacker;

	public MapGridItemCtrl StatusGridTarget;

	private BaseSkillStatus _addBuff;

	public AddBuffData()
	{
		HadDuration = true;
	}

	public override void PreExcute()
	{
		if (StatusTarget != null)
		{
			_addBuff = AddUnitStatus(StatusAttacker, StatusTarget, AddStatus);
		}
		else if (StatusGridTarget != null)
		{
			_addBuff = AddGridBuff(StatusAttacker, StatusGridTarget, AddStatus);
		}
		else
		{
			Debug.LogError("没有传入buff目标，添加buff失败");
		}
	}

	public override void Undo()
	{
		base.Undo();
		if (_addBuff != null)
		{
			int buffUniqueId = _addBuff.GetBuffUniqueId();
			if (StatusTarget != null)
			{
				StatusTarget.BuffContainer.RemoveBuffByDynamicId(buffUniqueId, isPreviewCancel: true);
			}
			else if (StatusGridTarget != null)
			{
				StatusGridTarget.BuffContainer.RemoveBuffByDynamicId(buffUniqueId, isPreviewCancel: true);
			}
		}
	}

	public override void OnPerform()
	{
		if (StatusTarget != null)
		{
			if (StatusTarget.model.IsDead)
			{
				HadDuration = false;
				return;
			}
			if (_addBuff == null)
			{
				HadDuration = false;
				return;
			}
			StatusTarget.view.bottomBar?.AddOrDelStatusCount(_addBuff.GetStatusInfo().IsPositive, 1, UnitBottomBarCtrl.StatusCountType.Add);
			_addBuff.ShowUnitAddBuffEffect();
			_addBuff.ShowSkin();
			UnitGetOrLossBuffParam eventParamData = BattleDataPool.Inst.GetEventParamData<UnitGetOrLossBuffParam>();
			eventParamData.buffId = _addBuff.StatusId;
			eventParamData.unit = StatusTarget;
			BattleEventSystem.Inst.DispatchEvent(113, eventParamData);
			BattleEventTrigger.inst.TriggerEvent(113, null, () =>
			{
				HadDuration = false;
			});
		}
		else if (StatusGridTarget != null)
		{
			if (_addBuff == null)
			{
				HadDuration = false;
				return;
			}
			_addBuff.ShowGridBuffEffect();
			HadDuration = false;
		}
		else
		{
			HadDuration = false;
		}
	}

	public override void Clear()
	{
		base.Clear();
		AddStatus = null;
		StatusTarget = null;
		StatusAttacker = null;
		StatusGridTarget = null;
		_addBuff = null;
		HadDuration = true;
	}

	private BaseSkillStatus AddUnitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, StatusData statusData)
	{
		BaseSkillStatus status = target.BuffContainer.GetStatus(statusData.Id);
		if (status == null)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(statusData.Id);
			string scriptName = skillStatusInfo.ScriptName;
			Type type = Type.GetType(scriptName);
			if (type == null)
			{
				Debug.LogError("没有对应的buff，buff name:" + scriptName + ";Id:" + statusData.Id);
				return null;
			}
			BaseSkillStatus baseSkillStatus = Activator.CreateInstance(type) as BaseSkillStatus;
			if (statusData.IsTargetGrid)
			{
				MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(target.model.pos);
				byPos.BuffContainer.OnlyAddBuff(baseSkillStatus);
			}
			else
			{
				target.BuffContainer.OnlyAddBuff(baseSkillStatus);
			}
			baseSkillStatus.InitStatus(attacker, target, null, statusData, skillStatusInfo);
			return baseSkillStatus;
		}
		return null;
	}

	private BaseSkillStatus AddGridBuff(BaseUnitCtrl attacker, MapGridItemCtrl target, StatusData statusData)
	{
		BaseSkillStatus status = target.BuffContainer.GetStatus(statusData.Id);
		if (status == null)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(statusData.Id);
			string scriptName = skillStatusInfo.ScriptName;
			Type type = Type.GetType(scriptName);
			if (type == null)
			{
				Debug.LogError("没有对应的buff，buff name:" + scriptName);
				return null;
			}
			BaseSkillStatus baseSkillStatus = Activator.CreateInstance(type) as BaseSkillStatus;
			baseSkillStatus.InitStatus(attacker, null, target, statusData, skillStatusInfo);
			target.BuffContainer.OnlyAddBuff(baseSkillStatus);
			return baseSkillStatus;
		}
		return null;
	}
}

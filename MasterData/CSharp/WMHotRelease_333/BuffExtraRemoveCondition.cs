using System;

public class BuffExtraRemoveCondition : IBattleDataClear
{
	protected int _buffCasterId = -1;

	protected int _statusId = -1;

	protected int _targetDynamicId = -1;

	protected MapGridItemCtrl _gridTarget;

	protected string _conditionParam;

	private SkillEventListener _skillEventListener;

	public virtual void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		_buffCasterId = buffCasterId;
		_statusId = statusId;
		_targetDynamicId = targetDynamicId;
		_gridTarget = gridTarget;
		_conditionParam = param;
	}

	public virtual void Active(PerformData data)
	{
	}

	public virtual void InActive(PerformData data)
	{
	}

	public virtual void Clear()
	{
		if (_skillEventListener != null)
		{
			SkillComponentManager.Inst.ClearComponent(_skillEventListener);
			_skillEventListener = null;
		}
		_statusId = -1;
		_targetDynamicId = -1;
		_gridTarget = null;
		_conditionParam = string.Empty;
	}

	protected void InitEventListenerInfo(int id, Action<int, IParam> func, object obj)
	{
		if (_skillEventListener == null)
		{
			_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		}
		_skillEventListener.AddEventInfo(id, func, obj);
	}

	protected void AddEventListener(PerformData data, int eventId)
	{
		SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
		battleData.Init(_skillEventListener.Id, eventId, add: true);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}

	protected void RemoveEventListener(PerformData data, int eventId)
	{
		SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
		battleData.Init(_skillEventListener.Id, eventId, add: false);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}

	protected void RemoveBuff(PerformData data)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_targetDynamicId);
		RawRemoveBuffCommand.CreateAndExcute(data, unitCtrl, _gridTarget, _statusId);
	}
}

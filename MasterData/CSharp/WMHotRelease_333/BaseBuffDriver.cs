using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseBuffDriver : BaseSkillStatus
{
	protected Dictionary<string, BaseSkillLogic> _activeLogicDic = new Dictionary<string, BaseSkillLogic>();

	protected Dictionary<string, BaseSkillLogic> _disableLogicDic = new Dictionary<string, BaseSkillLogic>();

	protected Dictionary<string, BaseSkillLogic> _addLayerLogicDic = new Dictionary<string, BaseSkillLogic>();

	protected Dictionary<string, BaseSkillLogic> _reduceLayerLogicDic = new Dictionary<string, BaseSkillLogic>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public UnitForces AttackerForce { get; private set; }

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		if (attacker != null)
		{
			AttackerForce = _attacker.model.unitForce;
		}
		InitLogic(statusInfo.ActivePerformData, _activeLogicDic);
		InitLogic(statusInfo.DisablePerformData, _disableLogicDic);
		InitLogic(statusInfo.AddLayerPerformData, _addLayerLogicDic);
		InitLogic(statusInfo.ReduceLayerPerformData, _reduceLayerLogicDic);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		OnBuffExcute(performData);
	}

	private void OnBuffExcute(PerformData performData)
	{
		ExcuteLogic(performData, _activeLogicDic);
	}

	public Dictionary<string, BaseSkillLogic> GetSkillLogicDic()
	{
		return _activeLogicDic;
	}

	public override void OnDisable(PerformData performData)
	{
		ExcuteLogic(performData, _disableLogicDic);
		DisableLogic(performData);
		base.OnDisable(performData);
	}

	public override void Destroy()
	{
		base.Destroy();
		ClearLogic();
	}

	private void ClearLogic()
	{
		foreach (KeyValuePair<string, BaseSkillLogic> item in _activeLogicDic)
		{
			item.Value.Clear();
		}
		_activeLogicDic.Clear();
		foreach (KeyValuePair<string, BaseSkillLogic> item2 in _disableLogicDic)
		{
			item2.Value.Clear();
		}
		_disableLogicDic.Clear();
		foreach (KeyValuePair<string, BaseSkillLogic> item3 in _addLayerLogicDic)
		{
			item3.Value.Clear();
		}
		_addLayerLogicDic.Clear();
		foreach (KeyValuePair<string, BaseSkillLogic> item4 in _reduceLayerLogicDic)
		{
			item4.Value.Clear();
		}
		_reduceLayerLogicDic.Clear();
	}

	private void DisableLogic(PerformData performData)
	{
		foreach (KeyValuePair<string, BaseSkillLogic> item in _activeLogicDic)
		{
			item.Value.Disable(performData);
		}
		foreach (KeyValuePair<string, BaseSkillLogic> item2 in _disableLogicDic)
		{
			item2.Value.Disable(performData);
		}
		foreach (KeyValuePair<string, BaseSkillLogic> item3 in _addLayerLogicDic)
		{
			item3.Value.Disable(performData);
		}
		foreach (KeyValuePair<string, BaseSkillLogic> item4 in _reduceLayerLogicDic)
		{
			item4.Value.Disable(performData);
		}
	}

	protected override void UpdateLayer(PerformData performData, int change)
	{
		if (change > 0)
		{
			for (int i = 0; i < change; i++)
			{
				ExcuteLogic(performData, _addLayerLogicDic);
			}
		}
		else if (change < 0)
		{
			int num = Mathf.Abs(change);
			for (int j = 0; j < num; j++)
			{
				ExcuteLogic(performData, _reduceLayerLogicDic);
			}
		}
	}

	private void InitLogic(List<SkillPerformData> performData, Dictionary<string, BaseSkillLogic> logicDic)
	{
		for (int i = 0; i < performData.Count; i++)
		{
			SkillPerformData skillPerformData = performData.get_Item(i);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, Target, GridTarget);
			logicDic.Add(skillPerformData.Id, baseSkillLogic);
		}
	}

	private void ExcuteLogic(PerformData performData, Dictionary<string, BaseSkillLogic> logicDic)
	{
		if (logicDic.Count != 0)
		{
			BaseUnitCtrl target = Target;
			if (GridTarget != null)
			{
				target = ((!GridTarget.hasUnit) ? null : UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId));
			}
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = Target;
			battleData.GridAttacker = GridTarget;
			battleData.Target = target;
			string text = "0";
			do
			{
				text = logicDic.get_Item(text).Excute(performData, battleData);
			}
			while (!(text == "-1") && CheckNextPerformId(logicDic, text));
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	protected bool CheckNextPerformId(Dictionary<string, BaseSkillLogic> skillLogicDic, string performId)
	{
		if (!skillLogicDic.ContainsKey(performId))
		{
			Debug.LogError("严重错误：Buff" + StatusId + "的perform_info配置错误，nextperform id " + performId + " 不存在");
			return false;
		}
		string[] nextPerform = skillLogicDic.get_Item(performId).PerformData.NextPerform;
		for (int i = 0; i < nextPerform.Length; i++)
		{
			if (nextPerform[i] == performId)
			{
				Debug.LogError("严重错误：buff" + StatusId + "配置错误，next_node id不能配置和当前一样");
				return false;
			}
		}
		return true;
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		_activeLogicDic = new Dictionary<string, BaseSkillLogic>(dictionary.get_Item("activeLogicDic") as Dictionary<string, BaseSkillLogic>);
		_disableLogicDic = new Dictionary<string, BaseSkillLogic>(dictionary.get_Item("disableLogicDic") as Dictionary<string, BaseSkillLogic>);
		_addLayerLogicDic = new Dictionary<string, BaseSkillLogic>(dictionary.get_Item("addLayerLogicDic") as Dictionary<string, BaseSkillLogic>);
		_reduceLayerLogicDic = new Dictionary<string, BaseSkillLogic>(dictionary.get_Item("reduceLayerLogicDic") as Dictionary<string, BaseSkillLogic>);
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, BaseSkillLogic> value = new Dictionary<string, BaseSkillLogic>(_activeLogicDic);
		Dictionary<string, BaseSkillLogic> value2 = new Dictionary<string, BaseSkillLogic>(_disableLogicDic);
		Dictionary<string, BaseSkillLogic> value3 = new Dictionary<string, BaseSkillLogic>(_addLayerLogicDic);
		Dictionary<string, BaseSkillLogic> value4 = new Dictionary<string, BaseSkillLogic>(_reduceLayerLogicDic);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("activeLogicDic", value);
		dictionary.Add("disableLogicDic", value2);
		dictionary.Add("addLayerLogicDic", value3);
		dictionary.Add("reduceLayerLogicDic", value4);
		Dictionary<string, object> data = dictionary;
		_selfRecord.Record(data);
	}
}

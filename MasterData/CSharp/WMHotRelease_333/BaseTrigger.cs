using System;
using System.Collections.Generic;
using UnityEngine;

public class BaseTrigger : BaseSkillLogic
{
	protected BasePassiveSkillDriver _skillDriver;

	protected Dictionary<string, BaseSkillLogic> _skillLogicDic = new Dictionary<string, BaseSkillLogic>();

	protected SkillEventListener _skillEventListener;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (_skillDriver == null)
		{
			if (PerformData.SkillParamDic.ContainsKey("skill_driver"))
			{
				Dictionary<string, object> dictionary = PerformData.SkillParamDic.get_Item("skill_driver") as Dictionary<string, object>;
				Dictionary<string, object> nodeInfo = PerformData.SkillParamDic.get_Item("node_arr") as Dictionary<string, object>;
				string typeName = dictionary.get_Item("name").ToString();
				_skillDriver = Activator.CreateInstance(Type.GetType(typeName)) as BasePassiveSkillDriver;
				_skillDriver.DriverStart(_unit, _grid, PerformData.SkillId, PerformData.SkillLv, PerformData.SkillType, dictionary, nodeInfo);
			}
			else
			{
				Debug.LogError("严重错误：技能" + PerformData.SkillId + "的AfterDefeatEnemyTrigger没配skill_driver");
			}
		}
		return "-1";
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
	}

	public override void Pause(PerformData performData)
	{
		base.Pause(performData);
		_skillEventListener.Pause(performData);
	}

	public override void Continue(PerformData performData)
	{
		base.Continue(performData);
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		SkillComponentManager.Inst.ClearComponent(_skillEventListener);
		_skillEventListener = null;
		if (_skillDriver != null)
		{
			_skillDriver.Clear();
		}
		_skillDriver = null;
	}

	public void InitEventListenerInfo(int id, Action<int, IParam> func, object obj)
	{
		_skillEventListener.AddEventInfo(id, func, obj);
	}

	public void AddEventListener(PerformData data, int eventId)
	{
		SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
		battleData.Init(_skillEventListener.Id, eventId, add: true);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}

	public void RemoveEventListener(PerformData data, int eventId)
	{
		SkillEventListenerData battleData = BattleDataPool.Inst.GetBattleData<SkillEventListenerData>();
		battleData.Init(_skillEventListener.Id, eventId, add: false);
		battleData.PreExcute();
		data.AppendPerform(battleData);
	}
}

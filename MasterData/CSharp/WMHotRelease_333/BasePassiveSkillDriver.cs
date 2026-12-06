using System;
using System.Collections.Generic;
using UnityEngine;

public class BasePassiveSkillDriver : PassiveSkillCtrl
{
	protected int _skillId = -1;

	private bool _targetIsGrid;

	private bool _useDefeatTarget = true;

	private bool _isFieldSkill;

	private int _targetCount;

	private List<GridVector> _ranges;

	private Dictionary<SkillTargets, string> _skillTargets;

	private MapGridType _indicatorType = MapGridType.Skill;

	private GridRangeType _gridRangeType;

	private Dictionary<GridFilterType, List<string>> _rangeGridsFilter = new Dictionary<GridFilterType, List<string>>();

	protected List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	protected List<MapGridItemCtrl> _gridTargets = new List<MapGridItemCtrl>();

	protected Dictionary<string, BaseSkillLogic> _skillLogicDic = new Dictionary<string, BaseSkillLogic>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_unit = unit;
		_skill = skill;
		_skillId = skill.ID;
		_dynamicId = _unit.model.dynamicId;
		for (int i = 0; i < _skill.skBase.PerformData.Count; i++)
		{
			SkillPerformData skillPerformData = _skill.skBase.PerformData.get_Item(i);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, _unit, null);
			_skillLogicDic.Add(skillPerformData.Id, baseSkillLogic);
		}
	}

	public override void Start(PerformData performData)
	{
		InitSearchTargetParam(_skill.skBase.DriverInfo);
		NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
		battleData.Attacker = _unit;
		battleData.Target = _unit;
		DriverExcute(performData, battleData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public override void OnPause(PerformData performData)
	{
		foreach (KeyValuePair<string, BaseSkillLogic> item in _skillLogicDic)
		{
			item.Value.Pause(performData);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		foreach (KeyValuePair<string, BaseSkillLogic> item in _skillLogicDic)
		{
			item.Value.Continue(performData);
		}
	}

	public override void Disable(PerformData performData)
	{
		foreach (KeyValuePair<string, BaseSkillLogic> item in _skillLogicDic)
		{
			item.Value.Disable(performData);
		}
	}

	public override void Clear()
	{
		base.Clear();
		foreach (KeyValuePair<string, BaseSkillLogic> item in _skillLogicDic)
		{
			item.Value.Clear();
		}
		_skillLogicDic.Clear();
		_gridTargets.Clear();
		_targets.Clear();
	}

	public virtual void DriverStart(BaseUnitCtrl unit, MapGridItemCtrl grid, int skillId, int skillLv, SkillType skillType, Dictionary<string, object> driverInfo, Dictionary<string, object> nodeInfo)
	{
		_unit = unit;
		_skillId = skillId;
		InitSearchTargetParam(driverInfo);
		foreach (KeyValuePair<string, object> item in nodeInfo)
		{
			SkillPerformData skillPerformData = new SkillPerformData(item.Value, skillId, skillLv, skillType);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, unit, grid);
			_skillLogicDic.Add(skillPerformData.Id, baseSkillLogic);
		}
	}

	public virtual void DriverExcute(PerformData data, NodeInputData inputData)
	{
		SearchTargets(data, inputData);
		if (_targetIsGrid)
		{
			ExcuteGridLogic(data, inputData);
		}
		else
		{
			ExcuteLogic(data, inputData);
		}
	}

	private void ExcuteLogic(PerformData data, NodeInputData inputData)
	{
		if (_skillLogicDic.Count > 0)
		{
			if (_isFieldSkill)
			{
				if (_unit != null)
				{
					PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
				}
				inputData.Targets.Clear();
				inputData.Targets.AddRange(_targets);
				string text = "0";
				do
				{
					text = _skillLogicDic.get_Item(text).Excute(data, inputData);
				}
				while (!(text == "-1") && CheckNextPerformId(text));
			}
			else
			{
				if (_unit != null)
				{
					PreviewUnit previewUnit2 = data.TryAddPreviewUnit(_unit);
				}
				for (int i = 0; i < _targets.Count; i++)
				{
					inputData.Target = _targets.get_Item(i);
					string text2 = "0";
					do
					{
						text2 = _skillLogicDic.get_Item(text2).Excute(data, inputData);
					}
					while (!(text2 == "-1") && CheckNextPerformId(text2));
				}
			}
		}
		_targets.Clear();
	}

	private void ExcuteGridLogic(PerformData data, NodeInputData inputData)
	{
		NodeInputData nodeInputData = inputData.Clone();
		nodeInputData.Target = null;
		nodeInputData.Targets.Clear();
		if (_skillLogicDic.Count > 0)
		{
			if (_isFieldSkill)
			{
				nodeInputData.GridTargets.Clear();
				nodeInputData.GridTargets.AddRange(_gridTargets);
				PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
				previewUnit.RefreshAttribute(_unit);
				string text = "0";
				do
				{
					text = _skillLogicDic.get_Item(text).Excute(data, nodeInputData);
				}
				while (!(text == "-1") && CheckNextPerformId(text));
			}
			else
			{
				PreviewUnit previewUnit2 = data.TryAddPreviewUnit(_unit);
				for (int i = 0; i < _gridTargets.Count; i++)
				{
					nodeInputData.GridTarget = _gridTargets.get_Item(i);
					previewUnit2.RefreshAttribute(_unit);
					string text2 = "0";
					do
					{
						text2 = _skillLogicDic.get_Item(text2).Excute(data, nodeInputData);
					}
					while (!(text2 == "-1") && CheckNextPerformId(text2));
				}
			}
		}
		_gridTargets.Clear();
		BattleDataPool.Inst.ClearBattleData(nodeInputData);
	}

	private void SearchTargets(PerformData data, NodeInputData inputData)
	{
		if (_targetIsGrid)
		{
			if (_useDefeatTarget)
			{
				MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(inputData.Target.model.pos);
				_gridTargets.Add(byPos);
			}
			else
			{
				List<MapGridItemCtrl> skillGridTargets = SkillTargetsHelper.GetSkillGridTargets(_unit.model, _unit.model.pos, _ranges, _skillTargets, SkillType.None, _indicatorType, _gridRangeType, _rangeGridsFilter);
				GetRandomGridTargets(data, skillGridTargets);
			}
		}
		else if (_useDefeatTarget)
		{
			_targets.Add(inputData.Target);
		}
		else
		{
			List<BaseUnitCtrl> targets = SkillTargetsHelper.PassiveGetSkillTargets(_unit.model, _unit.model.pos, _ranges, _skillTargets, SkillType.None, _indicatorType, _gridRangeType, _rangeGridsFilter);
			GetRandomTargets(data, targets);
		}
	}

	private void GetRandomTargets(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (_targetCount > 0 && _targetCount < targets.Count)
		{
			for (int i = 0; i < _targetCount; i++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, targets.Count);
				_targets.Add(targets.get_Item(randomInt));
				targets.RemoveAt(randomInt);
			}
		}
		else
		{
			_targets.AddRange(targets);
		}
	}

	private void GetRandomGridTargets(PerformData data, List<MapGridItemCtrl> targets)
	{
		if (_targetCount > 0 && _targetCount < targets.Count)
		{
			for (int i = 0; i < _targetCount; i++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, targets.Count);
				_gridTargets.Add(targets.get_Item(randomInt));
				targets.RemoveAt(randomInt);
			}
		}
		else
		{
			_gridTargets.AddRange(targets);
		}
	}

	private void InitSearchTargetParam(Dictionary<string, object> driverInfo)
	{
		if (driverInfo == null || !driverInfo.ContainsKey("skill_targets"))
		{
			return;
		}
		if (driverInfo.ContainsKey("target_is_grid"))
		{
			_targetIsGrid = driverInfo.get_Item("target_is_grid").ToString() == "1";
		}
		if (driverInfo.ContainsKey("is_field_skill"))
		{
			_isFieldSkill = driverInfo.get_Item("is_field_skill").ToString() == "1";
		}
		if (driverInfo.ContainsKey("target_cout"))
		{
			_targetCount = int.Parse(driverInfo.get_Item("target_cout").ToString());
		}
		string text = driverInfo.get_Item("skill_targets").ToString();
		if (text == "-1")
		{
			_useDefeatTarget = true;
			return;
		}
		_useDefeatTarget = false;
		string text2 = driverInfo.get_Item("targets_params").ToString();
		string[] array = Common.ExplodeRemoveEmpty(text, ";");
		string[] array2 = Common.ExplodeRemoveEmpty(text2, ";");
		if (array.Length != array2.Length)
		{
			Debug.LogError("技能目标Or参数配置错误，ID:" + _skillId + " " + text + "/   " + text2);
			_useDefeatTarget = true;
			return;
		}
		_skillTargets = new Dictionary<SkillTargets, string>();
		for (int i = 0; i < array.Length; i++)
		{
			SkillTargets key = (SkillTargets)int.Parse(array[i]);
			string value = array2[i];
			_skillTargets.Add(key, value);
		}
		string text3 = driverInfo.get_Item("range_grids").ToString();
		string[] array3 = text3.Split(';');
		try
		{
			_gridRangeType = (GridRangeType)int.Parse(array3[0]);
		}
		catch
		{
			_gridRangeType = GridRangeType.Manhattan;
		}
		if (_gridRangeType != GridRangeType.AttackRange && _gridRangeType != GridRangeType.WalkRange)
		{
			_ranges = MapGridRange.CalcRange(text3);
			if (_skillTargets.ContainsKey(SkillTargets.FriendsOrEnmies) && _skillTargets.get_Item(SkillTargets.FriendsOrEnmies) == "0")
			{
				_ranges.Add(GridVector.zero);
			}
		}
		string text4 = driverInfo.get_Item("grid_filter").ToString();
		if (text4 != "-1")
		{
			_rangeGridsFilter.Clear();
			string[] array4 = text4.Split(';');
			for (int j = 0; j < array4.Length; j++)
			{
				string[] array5 = array4[j].Split('#');
				GridFilterType key2 = (GridFilterType)int.Parse(array5[0]);
				string[] collection = array5[1].Split('_');
				List<string> list = new List<string>();
				list.AddRange(collection);
				_rangeGridsFilter.Add(key2, list);
			}
		}
	}

	private bool CheckNextPerformId(string performId)
	{
		if (!_skillLogicDic.ContainsKey(performId))
		{
			Debug.LogError("严重错误：技能" + _skillId + "的perform_info配置错误，nextperform id " + performId + " 不存在");
			return false;
		}
		string[] nextPerform = _skillLogicDic.get_Item(performId).PerformData.NextPerform;
		for (int i = 0; i < nextPerform.Length; i++)
		{
			if (nextPerform[i] == performId)
			{
				Debug.LogError("严重错误：技能" + _skillId + "的BasePassiveSkillDriver配置错误，nextperform id不能配置和当前一样");
				return false;
			}
		}
		return true;
	}

	public Dictionary<string, BaseSkillLogic> GetSkillLogicDic()
	{
		return _skillLogicDic;
	}
}

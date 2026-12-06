using System.Collections.Generic;

public class SplashLogic : BaseSkillLogic
{
	private bool _needSplashEvent = true;

	private bool _targetsIsEnemy = true;

	private int _range = 1;

	private int _forcePercent = 100;

	private int _targetCount;

	private Dictionary<ArmyType, int> _targetArmyType = new Dictionary<ArmyType, int>();

	private string _rangeType = "0";

	private string _splashHitEffect = string.Empty;

	private StatusData _statusData;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _realTargets = new List<BaseUnitCtrl>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("need_splash_event"))
		{
			_needSplashEvent = data.SkillParamDic.get_Item("need_splash_event").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("splash_hit_effect"))
		{
			_splashHitEffect = data.SkillParamDic.get_Item("splash_hit_effect").ToString();
		}
		if (data.SkillParamDic.ContainsKey("targets_is_enemy"))
		{
			_targetsIsEnemy = data.SkillParamDic.get_Item("targets_is_enemy").ToString() == "1";
		}
		_rangeType = data.SkillParamDic.get_Item("range_type").ToString();
		_range = int.Parse(data.SkillParamDic.get_Item("range").ToString());
		_targetCount = int.Parse(data.SkillParamDic.get_Item("target_count").ToString());
		_forcePercent = int.Parse(data.SkillParamDic.get_Item("force_percent").ToString());
		if (data.SkillParamDic.ContainsKey("target_army_type"))
		{
			string[] array = data.SkillParamDic.get_Item("target_army_type").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_targetArmyType.Add((ArmyType)int.Parse(array[i]), 1);
			}
		}
		else
		{
			_targetArmyType.Add(ArmyType.Land, 1);
		}
		if (data.SkillParamDic.ContainsKey("buff_info"))
		{
			_statusData = new StatusData(data.SkillParamDic.get_Item("buff_info"));
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		GetTargets(inputData);
		if (_targetCount <= 0)
		{
			SplashTarget(data);
		}
		else
		{
			SplashRandomTarget(data);
		}
		_targets.Clear();
		return PerformData.NextPerform[0];
	}

	private void GetTargets(NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		_targets.Clear();
		if (_rangeType == "0" || _rangeType == "1")
		{
			GridVector gridVector = inputData.HitPos;
			if (gridVector == null)
			{
				gridVector = target.model.pos;
			}
			GridRangeType gridRangeType = ((_rangeType == "1") ? GridRangeType.Manhattan : GridRangeType.Sudoku);
			_targets = FindTargetHelper.GetSplashTargets(_unit, target, gridVector, _range, target.model.ArmyTypes.get_Item(0), gridRangeType);
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
		{
			BaseUnitCtrl value = item.Value;
			if (value.model.dynamicId != target.model.dynamicId && (!_targetsIsEnemy || _unit.model.IsEnemyForce(value.model)) && CheckTargetArmyType(value))
			{
				_targets.Add(value);
			}
		}
	}

	private bool CheckTargetArmyType(BaseUnitCtrl target)
	{
		for (int i = 0; i < target.model.ArmyTypes.Count; i++)
		{
			ArmyType key = target.model.ArmyTypes.get_Item(i);
			if (_targetArmyType.ContainsKey(key))
			{
				return true;
			}
		}
		return false;
	}

	private void SplashTarget(PerformData data)
	{
		string splashHitEffect = _splashHitEffect;
		_realTargets.AddRange(_targets);
		_targets.Clear();
		if (_needSplashEvent)
		{
			HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData.Init(_unit, _realTargets, "hitSplash", isRepair: false);
			data.AppendPerform(battleData);
			splashHitEffect = string.Empty;
		}
		RawSplashAttack(data, splashHitEffect);
		_realTargets.Clear();
	}

	private void SplashRandomTarget(PerformData data)
	{
		if (_targetCount >= _targets.Count)
		{
			_realTargets.AddRange(_targets);
		}
		else
		{
			for (int i = 0; i < _targetCount; i++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _targets.Count);
				_realTargets.Add(_targets.get_Item(randomInt));
				_targets.RemoveAt(randomInt);
			}
		}
		_targets.Clear();
		string splashHitEffect = _splashHitEffect;
		if (_needSplashEvent)
		{
			HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData.Init(_unit, _realTargets, "hitSplash", isRepair: false);
			data.AppendPerform(battleData);
			splashHitEffect = string.Empty;
		}
		RawSplashAttack(data, splashHitEffect);
		_realTargets.Clear();
	}

	private void RawSplashAttack(PerformData data, string splashHitEffect)
	{
		bool needTimelineEvent = _needSplashEvent;
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < _realTargets.Count; i++)
		{
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			if (_statusData != null)
			{
				previewUnit.DamageAppendBuff.Add(_statusData);
			}
			RawSplashAttackCommand.CreateAndExcute(data, _unit, _realTargets.get_Item(i), needTimelineEvent, splashHitEffect);
			needTimelineEvent = false;
		}
	}

	public override void Clear()
	{
		base.Clear();
		_rangeType = "0";
		_needSplashEvent = true;
		_range = 1;
		_forcePercent = 100;
		_statusData = null;
		_targetArmyType.Clear();
		_targets.Clear();
	}
}

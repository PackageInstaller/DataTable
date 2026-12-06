using System;
using System.Collections.Generic;

public class AttackFieldTargetsLogic : BaseSkillLogic
{
	protected Dictionary<string, BaseSkillLogic> _skillLogicDic = new Dictionary<string, BaseSkillLogic>();

	protected Dictionary<string, BaseSkillLogic> _replaceLogicDic = new Dictionary<string, BaseSkillLogic>();

	private bool _needHit = true;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		Dictionary<string, object> dictionary = PerformData.SkillParamDic.get_Item("first_node_arr") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			SkillPerformData skillPerformData = new SkillPerformData(item.Value, data.SkillId, data.SkillLv, data.SkillType);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, unit, grid);
			_skillLogicDic.Add(skillPerformData.Id, baseSkillLogic);
		}
		if (PerformData.SkillParamDic.ContainsKey("other_replace_node"))
		{
			Dictionary<string, object> dictionary2 = PerformData.SkillParamDic.get_Item("other_replace_node") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item2 in dictionary2)
			{
				SkillPerformData skillPerformData2 = new SkillPerformData(item2.Value, data.SkillId, data.SkillLv, data.SkillType);
				BaseSkillLogic baseSkillLogic2 = Activator.CreateInstance(Type.GetType(skillPerformData2.SkillPerformName)) as BaseSkillLogic;
				baseSkillLogic2.Init(skillPerformData2, unit, grid);
				_replaceLogicDic.Add(skillPerformData2.Id, baseSkillLogic2);
			}
		}
		if (PerformData.SkillParamDic.ContainsKey("need_hit"))
		{
			_needHit = PerformData.SkillParamDic.get_Item("need_hit").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (inputData.Targets.Count > 0)
		{
			ExcuteLogic(data, inputData.Targets);
		}
		else
		{
			ExcuteGridLogic(data, inputData.GridTargets);
		}
		return PerformData.NextPerform[0];
	}

	private void ExcuteLogic(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (_skillLogicDic.Count == 0)
		{
			return;
		}
		if (_needHit)
		{
			HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData.Init(_unit, targets, "hit", isRepair: false);
			data.AppendPerform(battleData);
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			NodeInputData battleData2 = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData2.Attacker = _unit;
			battleData2.Target = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			string text = "0";
			do
			{
				text = ((i <= 0 || !_replaceLogicDic.ContainsKey(text)) ? _skillLogicDic.get_Item(text).Excute(data, battleData2) : _replaceLogicDic.get_Item(text).Excute(data, battleData2));
			}
			while (!(text == "-1") && CheckNextPerformId(_skillLogicDic, text));
			BattleDataPool.Inst.ClearBattleData(battleData2);
		}
	}

	private void ExcuteGridLogic(PerformData data, List<MapGridItemCtrl> targets)
	{
		if (_skillLogicDic.Count == 0)
		{
			return;
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.GridTarget = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			string text = "0";
			do
			{
				text = _skillLogicDic.get_Item(text).Excute(data, battleData);
			}
			while (!(text == "-1") && CheckNextPerformId(_skillLogicDic, text));
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}

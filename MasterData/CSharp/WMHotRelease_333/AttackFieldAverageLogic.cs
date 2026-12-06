using System.Collections.Generic;
using UnityEngine;

public class AttackFieldAverageLogic : AttackFieldTargetsLogic
{
	private int _forcePercent = 100;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_forcePercent = int.Parse(PerformData.SkillParamDic.get_Item("total_force_percent").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		ExcuteLogic(data, inputData.Targets);
		return PerformData.NextPerform[0];
	}

	private void ExcuteLogic(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (_skillLogicDic.Count == 0 || targets.Count == 0)
		{
			return;
		}
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		int num = Mathf.FloorToInt(_forcePercent / targets.Count);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			NodeInputData battleData2 = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData2.Attacker = _unit;
			battleData2.Target = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)num);
			string text = "0";
			do
			{
				text = ((i <= 0 || !_replaceLogicDic.ContainsKey(text)) ? _skillLogicDic.get_Item(text).Excute(data, battleData2) : _replaceLogicDic.get_Item(text).Excute(data, battleData2));
			}
			while (!(text == "-1") && CheckNextPerformId(_skillLogicDic, text));
			BattleDataPool.Inst.ClearBattleData(battleData2);
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}

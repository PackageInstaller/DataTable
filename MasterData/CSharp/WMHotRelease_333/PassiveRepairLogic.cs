using UnityEngine;

public class PassiveRepairLogic : BaseSkillLogic
{
	private int _repairValue = -1;

	private AttributeType _baseAttribute;

	private int _repairPercent = 10;

	private bool _onlyArmor;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("repair_value"))
		{
			_repairValue = int.Parse(data.SkillParamDic.get_Item("repair_value").ToString());
		}
		if (data.SkillParamDic.ContainsKey("base_attribute"))
		{
			_baseAttribute = (AttributeType)int.Parse(data.SkillParamDic.get_Item("base_attribute").ToString());
			_repairPercent = int.Parse(data.SkillParamDic.get_Item("repair_percent").ToString());
		}
		_onlyArmor = data.SkillParamDic.get_Item("only_repair_armor").ToString() == "1";
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		int num = 0;
		if (_repairValue > 0)
		{
			num = _repairValue;
		}
		if (_baseAttribute != AttributeType.None)
		{
			num = Mathf.FloorToInt((float)(target.model.GetOrigin(_baseAttribute) * _repairPercent) * 0.01f);
		}
		if (num == 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("PassiveRepairLogic配置错误，没有配置维修值");
			}
			return PerformData.NextPerform[0];
		}
		RawPassiveRepairCommand.CreateAndExcute(data, target, target, num, _onlyArmor);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}

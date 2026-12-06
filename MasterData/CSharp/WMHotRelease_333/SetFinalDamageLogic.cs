using UnityEngine;

public class SetFinalDamageLogic : BaseSkillLogic
{
	private bool _isBaseArmor;

	private bool _useMax;

	private int _value;

	private int _percent;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_value = int.Parse(data.SkillParamDic.get_Item("value").ToString());
		if (data.SkillParamDic.ContainsKey("is_base_armor"))
		{
			_isBaseArmor = data.SkillParamDic.get_Item("is_base_armor").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("_useMax"))
		{
			_useMax = data.SkillParamDic.get_Item("_useMax").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("percent"))
		{
			_percent = int.Parse(data.SkillParamDic.get_Item("percent").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = inputData.EventParam as AfterCalculateDamageParam;
		if (_value <= 0)
		{
			afterCalculateDamageParam.DamageValue = CalclateDamage(afterCalculateDamageParam.Target);
		}
		else
		{
			afterCalculateDamageParam.DamageValue = _value;
		}
		return PerformData.NextPerform[0];
	}

	private int CalclateDamage(BaseUnitCtrl target)
	{
		if (_isBaseArmor)
		{
			WMInt wMInt = ((!_useMax) ? target.model.Armor : target.model.MaxArmor);
			return Mathf.FloorToInt((float)((int)wMInt * _percent) * 0.01f);
		}
		WMInt wMInt2 = ((!_useMax) ? target.model.Hp : target.model.MaxHp);
		return Mathf.FloorToInt((float)((int)wMInt2 * _percent) * 0.01f);
	}

	public override void Clear()
	{
		base.Clear();
		_isBaseArmor = false;
		_useMax = false;
		_value = 0;
		_percent = 0;
	}
}

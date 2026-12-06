public class CheckUnitArmorAndHpLogic : BaseSkillLogic
{
	private bool _checkArmor = true;

	private int _checkvalue;

	private int _checkPercent;

	private string _compareType = "-1";

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_checkArmor = data.SkillParamDic.get_Item("check_armor").ToString() == "1";
		if (data.SkillParamDic.ContainsKey("check_value"))
		{
			_checkvalue = int.Parse(data.SkillParamDic.get_Item("check_value").ToString());
		}
		if (data.SkillParamDic.ContainsKey("check_percent"))
		{
			_checkPercent = int.Parse(data.SkillParamDic.get_Item("check_percent").ToString());
		}
		_compareType = data.SkillParamDic.get_Item("compare_type").ToString();
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		WMInt baseValue = ((!_checkArmor) ? inputData.Target.model.Hp : inputData.Target.model.Armor);
		float checkValue = _checkvalue;
		if (_checkPercent != 0)
		{
			WMInt wMInt = ((!_checkArmor) ? inputData.Target.model.MaxHp : inputData.Target.model.MaxArmor);
			checkValue = (float)((int)wMInt * _checkPercent) * 0.01f;
		}
		if (Compare(baseValue, checkValue))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}

	private bool Compare(WMInt baseValue, float checkValue)
	{
		if (_compareType == "-1")
		{
			return (float)(int)baseValue < checkValue;
		}
		if (_compareType == "-10")
		{
			return (float)(int)baseValue <= checkValue;
		}
		if (_compareType == "1")
		{
			return (float)(int)baseValue > checkValue;
		}
		if (_compareType == "10")
		{
			return (float)(int)baseValue >= checkValue;
		}
		return (float)(int)baseValue == checkValue;
	}
}

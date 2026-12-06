using System.Collections.Generic;

public class Skill10010 : ActiveSkillCtrl
{
	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (SkillInfo.Lv == 4)
		{
			List<StatusData> buffData = SkillInfo.skBase.BuffData;
			StatusData buff = buffData.get_Item(0);
			AddBuffCommand(data, _unit, _unit, buff);
			return;
		}
		int dynamicId = targets.get_Item(0).model.dynamicId;
		if (data.PreviewUnits.get_Item(dynamicId).ArmorAndHp <= 0)
		{
			List<StatusData> buffData2 = SkillInfo.skBase.BuffData;
			StatusData buff2 = buffData2.get_Item(0);
			AddBuffCommand(data, _unit, _unit, buff2);
		}
	}
}

using System;
using System.Reflection;

public class VideoDataZuoBi_ActiveUnit : VideoEventData
{
	private int _dynamicId;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		_dynamicId = int.Parse(strArr[3]);
	}

	public override void Excute()
	{
		base.Excute();
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_dynamicId);
		Type type = BattleUI.inst.battleDebugUI.GetType();
		MethodInfo method = type.GetMethod("VideoActiveUnit");
		method.Invoke(parameters: new object[1] { unitCtrl }, obj: BattleUI.inst.battleDebugUI);
	}
}

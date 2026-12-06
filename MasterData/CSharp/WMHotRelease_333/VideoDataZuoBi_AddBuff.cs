using System;
using System.Reflection;

public class VideoDataZuoBi_AddBuff : VideoEventData
{
	private int _dynamicId;

	private string _buffId = string.Empty;

	private string _duration = string.Empty;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		_dynamicId = int.Parse(strArr[3]);
		_buffId = strArr[4];
		_duration = strArr[5];
	}

	public override void Excute()
	{
		base.Excute();
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_dynamicId);
		Type type = BattleUI.inst.battleDebugUI.GetType();
		MethodInfo method = type.GetMethod("VideoAddBuff");
		method.Invoke(parameters: new object[3] { unitCtrl, _buffId, _duration }, obj: BattleUI.inst.battleDebugUI);
	}
}

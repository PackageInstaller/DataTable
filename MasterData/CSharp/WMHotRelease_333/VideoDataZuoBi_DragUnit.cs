using System;
using System.Reflection;

public class VideoDataZuoBi_DragUnit : VideoEventData
{
	private int _dynamicId;

	private GridVector _pos;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		_dynamicId = int.Parse(strArr[3]);
		_pos = GridVector.FromString(strArr[4]);
	}

	public override void Excute()
	{
		base.Excute();
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_dynamicId);
		Type type = BattleUI.inst.battleDebugUI.GetType();
		MethodInfo method = type.GetMethod("VideoDragUnit");
		method.Invoke(parameters: new object[2] { unitCtrl, _pos }, obj: BattleUI.inst.battleDebugUI);
	}
}

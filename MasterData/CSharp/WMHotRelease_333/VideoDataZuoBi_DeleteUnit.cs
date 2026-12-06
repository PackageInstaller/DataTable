using System;
using System.Reflection;

public class VideoDataZuoBi_DeleteUnit : VideoEventData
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
		Type type = BattleUI.inst.battleDebugUI.GetType();
		MethodInfo method = type.GetMethod("VideoDeleteUnit");
		method.Invoke(parameters: new object[1] { _dynamicId }, obj: BattleUI.inst.battleDebugUI);
	}
}

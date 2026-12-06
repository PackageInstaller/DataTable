using System;
using System.Reflection;

public class VideoDataZuoBi_AddUnit : VideoEventData
{
	private int _cardId;

	private bool _isMonster;

	private GridVector _pos;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		_cardId = int.Parse(strArr[3]);
		_pos = GridVector.FromString(strArr[4]);
		_isMonster = bool.Parse(strArr[5]);
	}

	public override void Excute()
	{
		base.Excute();
		Type type = BattleUI.inst.battleDebugUI.GetType();
		MethodInfo method = type.GetMethod("VideoAddUnit");
		method.Invoke(parameters: new object[3] { _cardId, _pos, _isMonster }, obj: BattleUI.inst.battleDebugUI);
	}
}

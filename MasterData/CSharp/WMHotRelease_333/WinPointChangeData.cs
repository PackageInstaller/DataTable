public class WinPointChangeData : BattlePerformData
{
	private int _winPoint;

	private GridVector _curPos;

	public void Init(int winPoint, GridVector curPos)
	{
		_winPoint = winPoint;
		_curPos = curPos;
	}

	public override void OnPerform()
	{
		BattleEventParam.OnlyIntNumberEvtParam.param = _winPoint;
		BattleEventSystem.Inst.DispatchEvent(120, BattleEventParam.OnlyIntNumberEvtParam);
		SkillDX79EnableCtrl.inst.EnableNext(_curPos);
	}

	public override void Undo()
	{
		base.Undo();
	}

	public override void Clear()
	{
		base.Clear();
		_winPoint = 0;
		_curPos = GridVector.INVALID;
	}
}

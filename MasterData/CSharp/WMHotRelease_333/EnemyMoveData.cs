public class EnemyMoveData : BattlePerformData
{
	public BaseUnitCtrl Unit;

	public GridVector MoveStart;

	public GridVector MoveEnd;

	private CallbackVoid _performFinish;

	public EnemyMoveData()
	{
		HadDuration = true;
	}

	public override void OnPerform()
	{
		Unit.MoveToPos(MoveStart, MoveEnd, OnMoveEnd);
	}

	private void OnMoveEnd()
	{
		Unit.UnitAI.SetAIStateEvent(AIStateEventType.VirtualMoveEnd, null);
		GameAudioManger.Inst.StopBattleMoveSoundEffect();
		HadDuration = false;
	}

	public override void Clear()
	{
		base.Clear();
		Unit = null;
		MoveStart = null;
		MoveEnd = null;
		HadDuration = true;
	}
}

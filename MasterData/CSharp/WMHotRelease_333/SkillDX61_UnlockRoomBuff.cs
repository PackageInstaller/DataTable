public class SkillDX61_UnlockRoomBuff : BaseSkillStatus
{
	private int _roomId;

	public SkillDX61_UnlockRoomBuff(string param, MapGridItemCtrl gridTarget)
	{
		GridTarget = gridTarget;
		_roomId = int.Parse(param);
		StatusId = 10061;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public override void Destroy()
	{
		base.Destroy();
		_roomId = -1;
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!(battleReachGridEvtParam.toPos != GridTarget.gridPos))
		{
			RoguelikeRoomCtrl.inst.OpenRoom(battleReachGridEvtParam.PerformData, _roomId);
			WaitPerformData battleData = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
			battleData.wait = 1f;
			battleReachGridEvtParam.PerformData.AppendPerform(battleData);
			RawUnitDeadCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
			RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, null, GridTarget, StatusId);
		}
	}
}

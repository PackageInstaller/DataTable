using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_UniPosChange : BaseBattleCommandView<BattleCommand_PosChange>
{
	public Dictionary<UnitView, BattleCommand_PosChange> posChanges = new Dictionary<UnitView, BattleCommand_PosChange>();

	public long uniGuid;

	protected override EBattleUpdateType commandType => EBattleUpdateType.PosChange;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		List<UniTask> rTasks = ListPool<UniTask>.Get();
		foreach (KeyValuePair<UnitView, BattleCommand_PosChange> posChange in posChanges)
		{
			rTasks.Add(Move(posChange.Value, posChange.Key));
		}
		await UniTask.WhenAll(rTasks);
		ListPool<UniTask>.Put(rTasks);
	}

	private async UniTask Move(BattleCommand_PosChange cmd, UnitView unit)
	{
		unit.pos = cmd.pos.ToLVector();
		unit.forward = cmd.forward.ToLVector();
		if (cmd.path.Count <= 0 || await unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).AIMove(cmd.path))
		{
			await unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).SyncPos();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		posChanges.Clear();
		uniGuid = 0L;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}

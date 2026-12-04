using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Dispel : BaseBattleCommandView<BattleCommand_Dispel>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Dispel;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit != null)
		{
			await base.OnPlayUpdate(unit);
			MsgDispatcher.Broadcast(MsgEventType.BattleView_Dispel, unit);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}

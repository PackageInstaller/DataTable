using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_BuffChange : BaseBattleCommandView<BattleCommand_BuffChange>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.BuffChange;

	public override uint MaxStore => 20u;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		CancellationToken cancellationToken = cancel.Token;
		await base.OnPlayUpdate(unit);
		cancellationToken.ThrowIfCancellationRequested();
		if (unit == null || unit.disposed)
		{
			return;
		}
		BuffViewComponent component = unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (component != null)
		{
			switch (command.triggerType)
			{
			case 0:
				component.OnBuffAdd(command.buff);
				break;
			case 1:
				component.OnBuffRemove(command.buff);
				break;
			case 2:
				component.OnBuffRefresh(command.buff);
				break;
			case 3:
				component.OnDestroy(command.buff);
				break;
			}
			MsgDispatcher.Broadcast(MsgEventType.BattleView_Buff, unit);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}

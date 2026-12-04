using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class SendBattleNotifyReliableSystem : ExecuteSystemBase<Game>
{
	public static int totalKillNotifyCount;

	public SendBattleNotifyReliableSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public SendBattleNotifyReliableSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		int index = ReliableEventIndex<SendBattleKeyInfoNotifyReliable>.Index;
		if (!(ReliableMsgManager.Alloc(index) is SendBattleKeyInfoNotifyReliable sendBattleKeyInfoNotifyReliable))
		{
			return;
		}
		sendBattleKeyInfoNotifyReliable.RequestFrame = CommandFrame;
		BattleKeyInfoSingletonComponent singletonComponent = GetWorld().GetSingletonComponent<BattleKeyInfoSingletonComponent>();
		if (singletonComponent != null && singletonComponent.CurServerFrameBattleKeyNotifyInfos.Count != 0)
		{
			sendBattleKeyInfoNotifyReliable.BattleKeyInfoBases.Clear();
			sendBattleKeyInfoNotifyReliable.BattleKeyInfoBases.AddRange(singletonComponent.CurServerFrameBattleKeyNotifyInfos);
			singletonComponent.CurServerFrameBattleKeyNotifyInfos.Clear();
			if (CheckNeedSend(sendBattleKeyInfoNotifyReliable))
			{
				singletonComponent.PkgNumber++;
				sendBattleKeyInfoNotifyReliable.PkgNumber = singletonComponent.PkgNumber;
				ReliableEventUtil.ServerSendReliableEvent(GetWorld(), sendBattleKeyInfoNotifyReliable);
			}
			else
			{
				ReliableMsgManager.Release(index, sendBattleKeyInfoNotifyReliable);
			}
		}
	}

	private bool CheckNeedSend(SendBattleKeyInfoNotifyReliable keyInfo)
	{
		if (keyInfo.BattleKeyInfoBases.Count > 0)
		{
			return true;
		}
		return false;
	}
}

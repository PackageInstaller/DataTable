using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ChainLightningManagerSystem : ExecuteSystemBase<Game>
{
	private List<ChainLightning> ToRemoveList = new List<ChainLightning>();

	private List<FNotifyChainJumpInfo> NotifyChainJumpInfoList = new List<FNotifyChainJumpInfo>();

	public ChainLightningManagerSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public ChainLightningManagerSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		ChainLightningComponent singletonComponent = GetWorld().GetSingletonComponent<ChainLightningComponent>();
		for (int i = 0; i < singletonComponent.ChainLightnings.Count; i++)
		{
			ChainLightning chainLightning = singletonComponent.ChainLightnings[i];
			HandleChainLightning(chainLightning);
			if (chainLightning.bIsNeedForceDestroy)
			{
				ToRemoveList.Add(chainLightning);
			}
		}
		for (int j = 0; j < ToRemoveList.Count; j++)
		{
			ChainLightning obj = ToRemoveList[j];
			singletonComponent.ChainLightnings.Remove(obj);
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		if (NotifyChainJumpInfoList.Count > 0 && ReliableMsgManager.Alloc(ReliableEventIndex<NotifyChainLightningJumpInfo>.Index) is NotifyChainLightningJumpInfo notifyChainLightningJumpInfo)
		{
			for (int k = 0; k < NotifyChainJumpInfoList.Count; k++)
			{
				notifyChainLightningJumpInfo.NotifyChainJumpInfoList.Add(NotifyChainJumpInfoList[k]);
			}
			ReliableEventUtil.ServerSendReliableEvent(GetWorld(), notifyChainLightningJumpInfo);
		}
		ToRemoveList.Clear();
		NotifyChainJumpInfoList.Clear();
	}

	private void HandleChainLightning(ChainLightning chainLightning)
	{
		chainLightning.JumpDelayTimeHandle += GetWorld().CurrentFrameCommandFrameInterval;
		if (!(chainLightning.JumpDelayTimeHandle < chainLightning.JumpDelayTime))
		{
			chainLightning.JumpDelayTimeHandle -= chainLightning.JumpDelayTime;
			chainLightning.ResidueJumpTimes--;
			if (chainLightning.SearchNextTarget != null)
			{
				chainLightning.SearchNextTarget(chainLightning);
			}
			if (chainLightning.ApplyEffectToCurrentEntity != null)
			{
				chainLightning.ApplyEffectToCurrentEntity(chainLightning);
			}
			if (chainLightning.CheckNeedRecycle != null)
			{
				chainLightning.bIsNeedForceDestroy = chainLightning.CheckNeedRecycle(chainLightning);
			}
			else
			{
				chainLightning.bIsNeedForceDestroy = true;
			}
			FNotifyChainJumpInfo item = new FNotifyChainJumpInfo
			{
				ChainLightningId = chainLightning.ChainLightningModel.ChainLightningId,
				CurrentStayEntityId = chainLightning.CurrentStayEntityId,
				LastStayEntityId = chainLightning.LastStayEntityId
			};
			NotifyChainJumpInfoList.Add(item);
		}
	}
}

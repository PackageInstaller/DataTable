using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessDamageNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<SendDamageInfoNotifyReliable>
{
	public override bool ExecuteInOBMode => false;

	protected override bool ProcessSingleReliableMsg(SendDamageInfoNotifyReliable notify)
	{
		(long?, bool?) tuple = CalTotalDamage(notify);
		if (tuple.Item1.HasValue && tuple.Item2.HasValue)
		{
			Signals.Get<RefreshTotalDamageSignal>().Dispatch(tuple.Item1.Value, tuple.Item2.Value);
		}
		World world = GetWorld();
		if (world != null && notify.TakeDamageNotify != null)
		{
			world.GetService<IMessageSystem>("MessageService").DoBroadCast(9016u, notify.TakeDamageNotify.takeDamageNotifyStruct.DamagedFromEntityId, notify.TakeDamageNotify.takeDamageNotifyStruct);
		}
		return true;
	}

	private (long?, bool?) CalTotalDamage(SendDamageInfoNotifyReliable msg)
	{
		long num = 0L;
		bool flag = false;
		TakeDamageNotify takeDamageNotify = msg.TakeDamageNotify;
		if (takeDamageNotify == null)
		{
			return (null, null);
		}
		Entity entity = GetWorld().GetEntity(takeDamageNotify.takeDamageNotifyStruct.DamagedToEntityId);
		if (entity == null)
		{
			return (null, null);
		}
		MergeDamage(takeDamageNotify);
		Entity entity2 = PawnUtil.LocalPlayerEntity(GetWorld());
		if (entity2 != null)
		{
			uint iD = entity2.ID;
			List<uint> list = entity2.GetComponent<PlayerRoleComponent>()?.RoleEntityIds;
			uint damagedFromEntityId = takeDamageNotify.takeDamageNotifyStruct.DamagedFromEntityId;
			if (damagedFromEntityId == iD || (list != null && list.Contains(damagedFromEntityId)))
			{
				num += (long)takeDamageNotify.takeDamageNotifyStruct.DamageHpNet.TotalDamageNum;
				flag |= takeDamageNotify.takeDamageNotifyStruct.IsKillEntity;
				if (takeDamageNotify.takeDamageNotifyStruct.IsKillEntity && entity != null && PawnUtil.IsMonster(entity))
				{
					MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent>();
					if (component != null && component.InstanceInfo != null)
					{
						Signals.Get<PVEKillFeedBackSignal>().Dispatch(component.InstanceInfo.LevelType);
					}
				}
			}
		}
		return (num, flag);
	}

	private void MergeDamage(TakeDamageNotify damageNotify)
	{
		ClientMergeDamageNotifySingletonComponent singletonComponent = GetWorld().GetSingletonComponent<ClientMergeDamageNotifySingletonComponent>();
		if (singletonComponent != null)
		{
			uint damagedToEntityId = damageNotify.takeDamageNotifyStruct.DamagedToEntityId;
			Dictionary<uint, TakeDamageNotify> mergeDamageMap = singletonComponent.MergeDamageMap;
			if (!mergeDamageMap.TryGetValue(damagedToEntityId, out var value))
			{
				value = CommonObjectPool.Instance().GetOneObject<TakeDamageNotify>();
				mergeDamageMap.Add(damagedToEntityId, value);
			}
			TakeDamageNotify.ClientMerge(damageNotify, value);
		}
	}
}

using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class EnergyProgressUtil
{
	public static void AccumulateEnergy(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, float accumulateNum, bool refreshDecreasePreTime, bool forceNetSync = false, bool syncChangeValue = false)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			AccumulateEnergy_Server(world, targetEntityId, senderEntityId, energyProgressId, accumulateNum, refreshDecreasePreTime, forceNetSync, syncChangeValue);
		}
		else
		{
			AccumulateEnergy_Client(world, targetEntityId, senderEntityId, energyProgressId, accumulateNum, refreshDecreasePreTime);
		}
	}

	public static void AccumulateEnergyDirect(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, float accumulateNum, bool refreshDecreasePreTime)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
		if (component == null)
		{
			return;
		}
		EnergyProgressConfig energyProgressConfigById = GetEnergyProgressConfigById(world, energyProgressId);
		if (energyProgressConfigById == null)
		{
			return;
		}
		EnergyProgressType energyProgressType = (EnergyProgressType)energyProgressConfigById.EnergyType;
		EnergyProgressBase energyProgressBase = null;
		for (int i = 0; i < component.EnergyProgressInstanceList.Count; i++)
		{
			if (component.EnergyProgressInstanceList[i].EnergyProgressType == energyProgressType)
			{
				energyProgressBase = component.EnergyProgressInstanceList[i];
			}
		}
		if (energyProgressBase == null)
		{
			energyProgressBase = EnergyProgressManagerSystem.EnergyTypeToClass[energyProgressType].SpawnNew(world, targetEntityId, senderEntityId, energyProgressConfigById);
			component.EnergyProgressInstanceList.Add(energyProgressBase);
		}
		energyProgressBase.AccumulateEnergy(world, energyProgressId, accumulateNum, refreshDecreasePreTime, forceNetSync: false, syncChangeValue: false);
	}

	public static EnergyProgressConfig? GetEnergyProgressConfigById(World world, int energyProgressId)
	{
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBEnergyProgress.DataMap.ContainsKey(energyProgressId))
		{
			return null;
		}
		return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBEnergyProgress.Get(energyProgressId);
	}

	public static void ServerReceiveEnergyProgressNetData(World world, uint targetEntityId, VersionList<FEnergyProgressNetRepInfo> repInfos)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < repInfos.Count; i++)
		{
			FEnergyProgressNetRepInfo fEnergyProgressNetRepInfo = repInfos.get_Item(i);
			for (int j = 0; j < component.EnergyProgressInstanceList.Count; j++)
			{
				EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList[j];
				if (energyProgressBase.EnergyProgressType == fEnergyProgressNetRepInfo.ProgressType && energyProgressBase.UpwardSnap && !energyProgressBase.GetForceDownSnap())
				{
					energyProgressBase.SetMaxValue(fEnergyProgressNetRepInfo.MaxValue);
					energyProgressBase.SetTriggerValue(fEnergyProgressNetRepInfo.TriggerValue);
					energyProgressBase.SetMinValue(fEnergyProgressNetRepInfo.MinValue);
					energyProgressBase.SetCurrentValue(fEnergyProgressNetRepInfo.CurrentValue);
					_ = fEnergyProgressNetRepInfo.ProgressStateType;
					_ = 1;
					energyProgressBase.SetProgressStateType(fEnergyProgressNetRepInfo.ProgressStateType);
				}
			}
		}
	}

	public static void ClientReceiveEnergyProgressNetData(World world, uint targetEntityId, VersionList<FEnergyProgressNetRepInfo> repInfos)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
		if (component == null)
		{
			return;
		}
		for (int i = 0; i < repInfos.Count; i++)
		{
			FEnergyProgressNetRepInfo fEnergyProgressNetRepInfo = repInfos.get_Item(i);
			bool flag = false;
			for (int j = 0; j < component.EnergyProgressInstanceList.Count; j++)
			{
				EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList[j];
				if (energyProgressBase.EnergyProgressType != fEnergyProgressNetRepInfo.ProgressType)
				{
					continue;
				}
				if (energyProgressBase.DownSnap || fEnergyProgressNetRepInfo.ForceDownSnapNetSync || !entity.IsLocalRoleEntity())
				{
					if (!energyProgressBase.DownSnap)
					{
						_ = fEnergyProgressNetRepInfo.ForceDownSnapNetSync;
					}
					energyProgressBase.SetMaxValue(fEnergyProgressNetRepInfo.MaxValue);
					energyProgressBase.SetTriggerValue(fEnergyProgressNetRepInfo.TriggerValue);
					energyProgressBase.SetMinValue(fEnergyProgressNetRepInfo.MinValue);
					energyProgressBase.SetCurrentValue(fEnergyProgressNetRepInfo.CurrentValue);
					_ = fEnergyProgressNetRepInfo.ProgressStateType;
					_ = 1;
					energyProgressBase.SetProgressStateType(fEnergyProgressNetRepInfo.ProgressStateType);
				}
				else
				{
					energyProgressBase.SetSyncMaxValue(fEnergyProgressNetRepInfo.MaxValue);
					energyProgressBase.SetSyncTriggerValue(fEnergyProgressNetRepInfo.TriggerValue);
					energyProgressBase.SetSyncMinValue(fEnergyProgressNetRepInfo.MinValue);
					energyProgressBase.SetSyncCurrentValue(fEnergyProgressNetRepInfo.CurrentValue);
					energyProgressBase.SetSyncProgressStateType(fEnergyProgressNetRepInfo.ProgressStateType);
				}
				flag = true;
			}
			if (!flag)
			{
				EnergyProgressBase energyProgressBase2 = EnergyProgressManagerSystem.EnergyTypeToClass[fEnergyProgressNetRepInfo.ProgressType].SpawnNew(world, targetEntityId, targetEntityId, GetEnergyProgressConfigById(world, fEnergyProgressNetRepInfo.DataID));
				energyProgressBase2.SetMaxValue(fEnergyProgressNetRepInfo.MaxValue);
				energyProgressBase2.SetTriggerValue(fEnergyProgressNetRepInfo.TriggerValue);
				energyProgressBase2.SetMinValue(fEnergyProgressNetRepInfo.MinValue);
				energyProgressBase2.SetCurrentValue(fEnergyProgressNetRepInfo.CurrentValue);
				energyProgressBase2.SetProgressStateType(fEnergyProgressNetRepInfo.ProgressStateType);
				component.EnergyProgressInstanceList.Add(energyProgressBase2);
			}
		}
	}

	private static void AccumulateEnergy_Client(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, float accumulateNum, bool refreshDecreasePreTime)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendAccumulateEnergyInfoReliable>.Index) is SendAccumulateEnergyInfoReliable sendAccumulateEnergyInfoReliable)
		{
			sendAccumulateEnergyInfoReliable.targetEntityId = targetEntityId;
			sendAccumulateEnergyInfoReliable.senderEntityId = senderEntityId;
			sendAccumulateEnergyInfoReliable.energyProgressId = energyProgressId;
			sendAccumulateEnergyInfoReliable.accumulateNum = accumulateNum;
			sendAccumulateEnergyInfoReliable.refreshDecreasePreTime = refreshDecreasePreTime;
			ReliableEventUtil.ClientSendReliableEvent(world, sendAccumulateEnergyInfoReliable);
		}
	}

	public static void TryInitProgress(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, EnergyProgressComponent energyProgressComp, EnergyProgressType energyProgressType)
	{
		EnergyProgressBase energyProgressBase = null;
		for (int i = 0; i < energyProgressComp.EnergyProgressInstanceList.Count; i++)
		{
			if (energyProgressComp.EnergyProgressInstanceList[i].EnergyProgressType == energyProgressType)
			{
				energyProgressBase = energyProgressComp.EnergyProgressInstanceList[i];
			}
		}
		if (energyProgressBase == null)
		{
			EnergyProgressConfig energyProgressConfigById = GetEnergyProgressConfigById(world, energyProgressId);
			energyProgressBase = EnergyProgressManagerSystem.EnergyTypeToClass[energyProgressType].SpawnNew(world, targetEntityId, senderEntityId, energyProgressConfigById);
			energyProgressComp.EnergyProgressInstanceList.Add(energyProgressBase);
		}
	}

	private static void AccumulateEnergy_Server(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, float accumulateNum, bool refreshDecreasePreTime, bool forceNetSync, bool syncChangeVal)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
		if (component == null)
		{
			return;
		}
		EnergyProgressConfig energyProgressConfigById = GetEnergyProgressConfigById(world, energyProgressId);
		if (energyProgressConfigById == null)
		{
			return;
		}
		EnergyProgressType energyProgressType = (EnergyProgressType)energyProgressConfigById.EnergyType;
		EnergyProgressBase energyProgressBase = null;
		for (int i = 0; i < component.EnergyProgressInstanceList.Count; i++)
		{
			if (component.EnergyProgressInstanceList[i].EnergyProgressType == energyProgressType)
			{
				energyProgressBase = component.EnergyProgressInstanceList[i];
			}
		}
		if (energyProgressBase == null)
		{
			energyProgressBase = EnergyProgressManagerSystem.EnergyTypeToClass[energyProgressType].SpawnNew(world, targetEntityId, senderEntityId, energyProgressConfigById);
			component.EnergyProgressInstanceList.Add(energyProgressBase);
		}
		energyProgressBase.AccumulateEnergy(world, energyProgressId, accumulateNum, refreshDecreasePreTime, forceNetSync, syncChangeVal);
	}
}

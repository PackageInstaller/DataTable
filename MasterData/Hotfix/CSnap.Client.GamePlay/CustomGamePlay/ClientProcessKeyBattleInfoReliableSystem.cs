#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessKeyBattleInfoReliableSystem : ClientProcessReliableMsgBaseSystem<SendBattleKeyInfoNotifyReliable>
{
	private List<uint> _cachedHealedEntityIdList = new List<uint>();

	public static int totalKillNotifyCount;

	protected override bool CanConsumeRequest(uint requestFrame)
	{
		base.CanConsumeRequest(requestFrame);
		return true;
	}

	protected override bool ProcessSingleReliableMsg(SendBattleKeyInfoNotifyReliable msg)
	{
		_cachedHealedEntityIdList.Clear();
		ClientSkillRebuildMonitorSingletonComponent singletonComponent = GetWorld().GetSingletonComponent<ClientSkillRebuildMonitorSingletonComponent>();
		if (singletonComponent != null)
		{
			uint lastKeyBattleInfoPkgNumber = singletonComponent.LastKeyBattleInfoPkgNumber;
			if (lastKeyBattleInfoPkgNumber != 0 && msg.PkgNumber - lastKeyBattleInfoPkgNumber != 1)
			{
				Log.Warning($"[ClientProcessKeyBattleInfoReliableSystem] Pkg Loss, jump:{(int)(msg.PkgNumber - lastKeyBattleInfoPkgNumber)} ??? LastPkgNumber:{lastKeyBattleInfoPkgNumber} msg.PkgNumber:{msg.PkgNumber}");
				SkillRebuildUtil.ClientAskSkillRebuild(GetWorld());
			}
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < msg.BattleKeyInfoBases.Count; i++)
		{
			BattleKeyInfoBase battleKeyInfoBase = msg.BattleKeyInfoBases.get_Item(i);
			if (battleKeyInfoBase is BattleGamePlayTagNotifyKeyMsg msg2)
			{
				ProcessGamePlayTagNotify(msg2);
			}
			else if (battleKeyInfoBase is BattleRepPropertyNetNotifyKeyMsg msg3)
			{
				num++;
				if (ProcessPropertyNotify(msg3))
				{
					num2++;
				}
			}
			else if (battleKeyInfoBase is BattlePassiveSkillAddNetNotifyKeyMsg msg4)
			{
				ProcessAddPassiveNotify(msg4);
			}
			else if (battleKeyInfoBase is BattlePassiveSkillTriggerNetNotifyKeyMsg msg5)
			{
				ProcessTriggerPassiveNotify(msg5);
			}
			else if (battleKeyInfoBase is BattlePassiveSkillRemoveNetNotifyKeyMsg msg6)
			{
				ProcessRemovePassiveNotify(msg6);
			}
			else if (battleKeyInfoBase is BattleBuffRemoveNetNotifyKeyMsg msg7)
			{
				ProcessBuffNotify(msg7);
			}
			else if (battleKeyInfoBase is BattleKillNotifyKeyMsg msg8)
			{
				ProcessKillNotify(msg8);
			}
			else if (battleKeyInfoBase is BattleBulletCreateNetNotifyKeyMsg msg9)
			{
				ProcessBulletNotify(msg9);
			}
			else if (battleKeyInfoBase is BattleEnergyProgressNotifyKeyMsg msg10)
			{
				ProcessProgressNotify(msg10);
			}
			else if (battleKeyInfoBase is BattleHealedEntityNotifyKeyMsg battleHealedEntityNotifyKeyMsg)
			{
				_cachedHealedEntityIdList.Add(battleHealedEntityNotifyKeyMsg.HealedEntityId);
			}
			else if (battleKeyInfoBase is BattleRepAbilityNotifyKeyMsg battleRepAbilityNotifyKeyMsg)
			{
				AbilityUtils.RebuildSingleAbilityByForceRepInfo(GetWorld(), battleRepAbilityNotifyKeyMsg.RepInfo);
			}
		}
		if (_cachedHealedEntityIdList.Count > 0)
		{
			Signals.Get<OnHealEntityList>().Dispatch(_cachedHealedEntityIdList);
			_cachedHealedEntityIdList.Clear();
		}
		if (singletonComponent != null)
		{
			singletonComponent.LastKeyBattleInfoPkgNumber = msg.PkgNumber;
		}
		return true;
	}

	private void ProcessGamePlayTagNotify(BattleGamePlayTagNotifyKeyMsg msg)
	{
		FGamePlayTagNotifyInfo gamePlayTagNotifyInfo = msg.GamePlayTagNotifyInfo;
		uint targetEntityId = gamePlayTagNotifyInfo.TargetEntityId;
		if (targetEntityId == 0)
		{
			return;
		}
		int tagID = gamePlayTagNotifyInfo.TagID;
		Entity entity = GetWorld().GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		GamePlayTagComponent component = entity.GetComponent<GamePlayTagComponent, Game>();
		if (component != null)
		{
			if (gamePlayTagNotifyInfo.ControlType == 0)
			{
				component.m_GamePlayTagContainer.AddTag(GetWorld(), tagID);
			}
			else if (gamePlayTagNotifyInfo.ControlType == 1)
			{
				component.m_GamePlayTagContainer.RemoveTag(GetWorld(), tagID);
			}
		}
	}

	private void ProcessKillNotify(BattleKillNotifyKeyMsg msg)
	{
		FKillNotifyInfo killNotifyInfo = msg.KillNotifyInfo;
		totalKillNotifyCount++;
		Entity entity = GetWorld().GetEntity(killNotifyInfo.TargetEntityID);
		if (entity != null && !PawnUtil.IsDead(entity))
		{
			entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor.Killed_Client(msg);
		}
	}

	private void PlayKillerAudio(uint entityId)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service != null)
		{
			Entity entity = world.GetEntity(entityId);
			if (entity != null)
			{
				service.PostVoiceEx(world, entity.ID, VoiceType.Dead3P);
			}
		}
	}

	private void ProcessAddPassiveNotify(BattlePassiveSkillAddNetNotifyKeyMsg msg)
	{
		if (msg.Info.CarrierEntityID != 0 && GetWorld().GetEntity(msg.Info.CarrierEntityID) != null)
		{
			PassiveSkillUtils.AddPassiveSkill_ClientNotify(GetWorld(), msg.Info);
		}
	}

	private void ProcessRemovePassiveNotify(BattlePassiveSkillRemoveNetNotifyKeyMsg msg)
	{
		if (msg.Info.CarrierEntityID != 0 && GetWorld().GetEntity(msg.Info.CarrierEntityID) != null)
		{
			PassiveSkillUtils.RemovePassiveSkill_ClientNotify(GetWorld(), msg.Info);
		}
	}

	private void ProcessTriggerPassiveNotify(BattlePassiveSkillTriggerNetNotifyKeyMsg msg)
	{
		if (msg.Info.CarrierEntityID != 0 && GetWorld().GetEntity(msg.Info.CarrierEntityID) != null)
		{
			PassiveSkillUtils.TriggerPassiveSkill_ClientNotify(GetWorld(), msg.Info);
		}
	}

	private bool ProcessPropertyNotify(BattleRepPropertyNetNotifyKeyMsg msg)
	{
		FRepPropertyInfo fRepPropertyInfo = msg.RepPropertyInfo;
		if (fRepPropertyInfo.OwnerEntityId == 0)
		{
			return false;
		}
		Entity entity = GetWorld().GetEntity(fRepPropertyInfo.OwnerEntityId);
		if (entity == null)
		{
			return false;
		}
		PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			return false;
		}
		component.Client_OverridePropertyOriginValue(GetWorld(), ref fRepPropertyInfo);
		return true;
	}

	private void ProcessBuffNotify(BattleBuffRemoveNetNotifyKeyMsg msg)
	{
		if (msg.BuffRemoveNetInfo.TargetEntity != 0 && GetWorld().GetEntity(msg.BuffRemoveNetInfo.TargetEntity) != null)
		{
			BuffRemoveNetInfo buffRemoveNetInfo = msg.BuffRemoveNetInfo;
			BuffUtils.RemoveBuffFromEntity(GetWorld(), buffRemoveNetInfo.BuffId, GetWorld().GetEntity(buffRemoveNetInfo.TargetEntity));
		}
	}

	private void ProcessBulletNotify(BattleBulletCreateNetNotifyKeyMsg msg)
	{
		BulletSpawnParameterStruct bulletSpawnParameterStruct = msg.BulletSpawnParameterStruct;
		if (bulletSpawnParameterStruct.OwnerEntityId != 0)
		{
			Entity entity = GetWorld().GetEntity(bulletSpawnParameterStruct.OwnerEntityId);
			if (entity != null && (entity == null || !entity.IsAutonomousEntity(GetWorld())))
			{
				BulletFromParams bulletFromParams = new BulletFromParams
				{
					spawnPosition = bulletSpawnParameterStruct.SpawnPosition,
					spawnRotation = bulletSpawnParameterStruct.SpawnRotation,
					forwardVector = bulletSpawnParameterStruct.ForwardVector,
					casterId = bulletSpawnParameterStruct.CasterEntityId,
					ownerId = bulletSpawnParameterStruct.OwnerEntityId,
					bulletId = bulletSpawnParameterStruct.BulletId,
					dynamicParam = bulletSpawnParameterStruct.DynamicParam,
					bIsClientEntity = true
				};
				BulletUtil.SpawnBulletOnReceiveNotify(GetWorld(), bulletFromParams, bulletSpawnParameterStruct.NetOwnerId);
			}
		}
	}

	private void ProcessProgressNotify(BattleEnergyProgressNotifyKeyMsg msg)
	{
		Entity entity = GetWorld().GetEntity(msg.FEnergyProgressNetRepInfo.targetId);
		if (entity == null)
		{
			return;
		}
		EnergyProgressComponent component = entity.GetComponent<EnergyProgressComponent, Game>();
		if (component == null)
		{
			return;
		}
		FEnergyProgressInfo fEnergyProgressNetRepInfo = msg.FEnergyProgressNetRepInfo;
		for (int i = 0; i < component.EnergyProgressInstanceList.Count; i++)
		{
			EnergyProgressBase energyProgressBase = component.EnergyProgressInstanceList.get_Item(i);
			if (energyProgressBase.EnergyProgressType == fEnergyProgressNetRepInfo.ProgressType && fEnergyProgressNetRepInfo.SyncChangeVal != 0f)
			{
				energyProgressBase.RefreshMaxValue(default);
				energyProgressBase.SetCurrentValue(energyProgressBase.CurrentValue.Value + fEnergyProgressNetRepInfo.SyncChangeVal);
				energyProgressBase.SetCurrentValue(energyProgressBase.CurrentValue.Value + fEnergyProgressNetRepInfo.SyncChangeVal2);
				energyProgressBase.SetCurrentValue(energyProgressBase.CurrentValue.Value + fEnergyProgressNetRepInfo.SyncChangeVal3);
			}
		}
	}

	private void ProcessHealNotify(BattleHealNotifyKeyMsg msg)
	{
	}
}

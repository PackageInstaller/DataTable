using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[LockOnExecute(ELockOnExecuteType.CooldownLockOn)]
public class LockOnCooldown : LockOnBase
{
	public override void OnExecute(World world, Entity entity, LockOnData lockOnData)
	{
		LockOnConfig lockOnConfig = lockOnData.LockOnConfig;
		LockOnContext context = lockOnData.Context;
		if (world.IsRunningClient() && !world.IsStandalone && !entity.IsAutonomousEntity(world))
		{
			return;
		}
		bool flag = true;
		if (world.IsRunningDedicatedServer())
		{
			flag = entity.HasTag(35);
		}
		bool flag2 = world.IsRunningClient() && !entity.HasTag(35);
		if (!(context is LockOnCooldownContext lockOnCooldownContext))
		{
			return;
		}
		int byIndex = lockOnConfig.ParamB.GetByIndex(0);
		if (!CheckCoolDownStateChange(world, entity, byIndex, lockOnCooldownContext))
		{
			if (flag)
			{
				DoTargetFilter(world, entity, lockOnConfig, context);
			}
			else
			{
				context.InRangeList.Clear();
				context.AddList.Clear();
				context.RemoveList.Clear();
			}
			if (flag2)
			{
				UpdateVfx(world, entity, lockOnConfig, lockOnCooldownContext);
				if (context.AddList.Count > 0)
				{
					PlayAudio(world, entity, lockOnData, lockOnCooldownContext);
				}
			}
			if (!lockOnCooldownContext.IsCooldownState)
			{
				UpdateLockOnDuration(world, entity, flag, lockOnConfig, lockOnData, lockOnCooldownContext);
			}
			return;
		}
		lockOnCooldownContext.LockOnTargetRecordList.Clear();
		if (flag)
		{
			foreach (uint inRange in context.InRangeList)
			{
				lockOnCooldownContext.LockOnTargetRecordList.Add(new LockOnCooldownEntityRecord
				{
					EntityId = inRange,
					IsActioned = false,
					LockOnTime = 0f
				});
			}
		}
		if (flag2)
		{
			ReplaceAllVfx(world, entity, lockOnConfig, lockOnCooldownContext);
			if (lockOnCooldownContext.EntityVfxIndexList.Count > 0)
			{
				PlayAudio(world, entity, lockOnData, lockOnCooldownContext);
			}
		}
	}

	private void UpdateLockOnDuration(World world, Entity entity, bool isDoTargetFilter, LockOnConfig lockOnConfig, LockOnData lockOnData, LockOnCooldownContext lockOnCooldownContext)
	{
		float num = (float)lockOnConfig.ParamC.GetByIndex(0) * 0.001f;
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		if (isDoTargetFilter)
		{
			foreach (uint remove in lockOnCooldownContext.RemoveList)
			{
				int num2 = FindEntityRecordIndex(lockOnCooldownContext.LockOnTargetRecordList, remove);
				if (num2 >= 0 && num2 < lockOnCooldownContext.LockOnTargetRecordList.Count)
				{
					lockOnCooldownContext.LockOnTargetRecordList.RemoveAt(num2);
				}
			}
			foreach (uint add in lockOnCooldownContext.AddList)
			{
				if (FindEntityRecordIndex(lockOnCooldownContext.LockOnTargetRecordList, add) < 0)
				{
					lockOnCooldownContext.LockOnTargetRecordList.Add(new LockOnCooldownEntityRecord
					{
						EntityId = add,
						LockOnTime = 0f,
						IsActioned = false
					});
				}
			}
		}
		for (int i = 0; i < lockOnCooldownContext.LockOnTargetRecordList.Count; i++)
		{
			LockOnCooldownEntityRecord value = lockOnCooldownContext.LockOnTargetRecordList[i];
			value.LockOnTime += world.CurrentFrameCommandFrameInterval;
			if (num > 0.01f && value.LockOnTime >= num && !value.IsActioned)
			{
				list.Add(value.EntityId);
				value.IsActioned = true;
			}
			lockOnCooldownContext.LockOnTargetRecordList[i] = value;
		}
		if (world.IsRunningClient() && !world.IsStandalone)
		{
			if (list.Count > 0)
			{
				ReportToServer(world, entity, list, lockOnConfig.Id);
			}
		}
		else
		{
			foreach (uint item in list)
			{
				DoSkillAction(world, entity, item, lockOnConfig, lockOnData.BDSource, lockOnData.RankFactor);
			}
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	private bool CheckCoolDownStateChange(World world, Entity entity, int checkCooldownPassiveId, LockOnCooldownContext context)
	{
		if (checkCooldownPassiveId == 0)
		{
			return false;
		}
		if (context.IsCooldownState)
		{
			if (!PassiveSkillUtils.IsPassiveSkillExist(world, entity.ID, checkCooldownPassiveId))
			{
				context.IsCooldownState = false;
				return true;
			}
		}
		else if (PassiveSkillUtils.IsPassiveSkillExist(world, entity.ID, checkCooldownPassiveId))
		{
			context.IsCooldownState = true;
			return true;
		}
		return false;
	}

	private void ReplaceAllVfx(World world, Entity entity, LockOnConfig lockOnConfig, LockOnCooldownContext context)
	{
		int num = 0;
		float3 zero = float3.zero;
		string byIndex = lockOnConfig.ParamE.GetByIndex(0);
		if (context.IsCooldownState)
		{
			num = lockOnConfig.ParamB.GetByIndex(1);
			zero.x = (float)lockOnConfig.ParamB.GetByIndex(2) * 0.001f;
			zero.y = (float)lockOnConfig.ParamB.GetByIndex(3) * 0.001f;
			zero.z = (float)lockOnConfig.ParamB.GetByIndex(4) * 0.001f;
		}
		else
		{
			num = lockOnConfig.ParamA.GetByIndex(0);
			zero.x = (float)lockOnConfig.ParamA.GetByIndex(1) * 0.001f;
			zero.y = (float)lockOnConfig.ParamA.GetByIndex(2) * 0.001f;
			zero.z = (float)lockOnConfig.ParamA.GetByIndex(3) * 0.001f;
		}
		for (int i = 0; i < context.EntityVfxIndexList.Count; i++)
		{
			(uint, long) tuple = context.EntityVfxIndexList[i];
			long item = tuple.Item2;
			if (item != 0L)
			{
				VFXUtils.DeSpawnVFX(world, item);
			}
			uint item2 = tuple.Item1;
			long item3 = 0L;
			if (num != 0)
			{
				Entity entity2 = world.GetEntity(item2);
				if (entity2 != null)
				{
					item3 = SpawnVfx(world, entity2, entity.ID, num, byIndex, zero, lockOnConfig.Id);
				}
			}
			context.EntityVfxIndexList[i] = (item2, item3);
		}
		for (int num2 = context.EntityVfxIndexList.Count - 1; num2 >= 0; num2--)
		{
			if (context.EntityVfxIndexList[num2].Item2 == 0L)
			{
				context.EntityVfxIndexList.RemoveAt(num2);
			}
		}
	}

	private static int FindEntityRecordIndex(List<LockOnCooldownEntityRecord> recordList, uint entityId)
	{
		for (int i = 0; i < recordList.Count; i++)
		{
			if (recordList[i].EntityId == entityId)
			{
				return i;
			}
		}
		return -1;
	}

	private void UpdateVfx(World world, Entity entity, LockOnConfig lockOnConfig, LockOnCooldownContext context)
	{
		int num = 0;
		float3 zero = float3.zero;
		string byIndex = lockOnConfig.ParamE.GetByIndex(0);
		if (context.IsCooldownState)
		{
			num = lockOnConfig.ParamB.GetByIndex(1);
			zero.x = (float)lockOnConfig.ParamB.GetByIndex(2) * 0.001f;
			zero.y = (float)lockOnConfig.ParamB.GetByIndex(3) * 0.001f;
			zero.z = (float)lockOnConfig.ParamB.GetByIndex(4) * 0.001f;
		}
		else
		{
			num = lockOnConfig.ParamA.GetByIndex(0);
			zero.x = (float)lockOnConfig.ParamA.GetByIndex(1) * 0.001f;
			zero.y = (float)lockOnConfig.ParamA.GetByIndex(2) * 0.001f;
			zero.z = (float)lockOnConfig.ParamA.GetByIndex(3) * 0.001f;
		}
		if (num == 0)
		{
			return;
		}
		foreach (uint remove in context.RemoveList)
		{
			long num2 = 0L;
			for (int i = 0; i < context.EntityVfxIndexList.Count; i++)
			{
				(uint, long) tuple = context.EntityVfxIndexList[i];
				if (tuple.Item1 == remove)
				{
					num2 = tuple.Item2;
					context.EntityVfxIndexList.RemoveAt(i);
					break;
				}
			}
			if (num2 != 0L)
			{
				VFXUtils.DeSpawnVFX(world, num2);
			}
		}
		foreach (uint add in context.AddList)
		{
			Entity entity2 = world.GetEntity(add);
			if (entity2 != null)
			{
				long num3 = SpawnVfx(world, entity2, entity.ID, num, byIndex, zero, lockOnConfig.Id);
				if (num3 != 0L)
				{
					context.EntityVfxIndexList.Add((add, num3));
				}
			}
		}
	}

	private void DoSkillAction(World world, Entity entity, uint targetEntityId, LockOnConfig lockOnConfig, BDSource BDSource, RankFactor RankFactor)
	{
		if (world.IsRunningClient() && !world.IsStandalone)
		{
			return;
		}
		List<int> paramD = lockOnConfig.ParamD;
		if (paramD.Count <= 0)
		{
			return;
		}
		FSkillActionExecuteParam executeParam = new FSkillActionExecuteParam
		{
			SkillActionExecuteWay = ESkillActionExecuteWay.LockOn,
			BDSource = BDSource,
			RankFactor = RankFactor
		};
		TbSkillActionConfig tbSkillActionConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillActionConfig;
		for (int i = 0; i < paramD.Count; i++)
		{
			if (tbSkillActionConfig.DataMap.TryGetValue(paramD[i], out var value))
			{
				PassiveSkillUtils.ExcuteSkillAction(world, entity.ID, targetEntityId, entity.ID, value, executeParam);
			}
		}
	}

	private void ReportToServer(World world, Entity entity, List<uint> lockOnTargetEntityIdList, int configId)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<C2SLockOnTargetReportReliableMsg>.Index) is C2SLockOnTargetReportReliableMsg c2SLockOnTargetReportReliableMsg)
		{
			c2SLockOnTargetReportReliableMsg.EntityId = entity.ID;
			c2SLockOnTargetReportReliableMsg.LockOnId = configId;
			c2SLockOnTargetReportReliableMsg.LockOnTargetEntityIds.AddRange(lockOnTargetEntityIdList);
			ReliableEventUtil.ClientSendReliableEvent(world, c2SLockOnTargetReportReliableMsg);
		}
	}

	public static void MergeClientReport(World world, Entity entity, C2SLockOnTargetReportReliableMsg msg, LockOnData lockOnData)
	{
		if (!(lockOnData.Context is LockOnCooldownContext { IsCooldownState: false } lockOnCooldownContext))
		{
			return;
		}
		float lockOnTime = (float)lockOnData.LockOnConfig.ParamC.GetByIndex(0) * 0.001f;
		foreach (uint lockOnTargetEntityId in msg.LockOnTargetEntityIds)
		{
			if (lockOnCooldownContext.LockOnTargetEntityIdList.Count >= lockOnData.LockOnConfig.MaxNum)
			{
				break;
			}
			if (FindEntityRecordIndex(lockOnCooldownContext.LockOnTargetRecordList, lockOnTargetEntityId) < 0)
			{
				LockOnCooldownEntityRecord item = new LockOnCooldownEntityRecord
				{
					EntityId = lockOnTargetEntityId,
					LockOnTime = lockOnTime,
					IsActioned = false
				};
				lockOnCooldownContext.LockOnTargetRecordList.Add(item);
			}
		}
	}

	public override LockOnContext GetLockOnContext()
	{
		return CommonObjectPool.Instance().GetOneObject<LockOnCooldownContext>();
	}

	public override void OnRemove(World world, Entity entity, LockOnData lockOnData)
	{
		if (!(lockOnData.Context is LockOnCooldownContext lockOnCooldownContext))
		{
			return;
		}
		foreach (var entityVfxIndex in lockOnCooldownContext.EntityVfxIndexList)
		{
			if (entityVfxIndex.Item2 > 0)
			{
				VFXUtils.DeSpawnVFX(world, entityVfxIndex.Item2);
			}
		}
		lockOnCooldownContext.EntityVfxIndexList.Clear();
		if (lockOnCooldownContext.AudioId != 0)
		{
			AudioUtil.StopPlayingID(world, lockOnCooldownContext.AudioId);
			lockOnCooldownContext.AudioId = 0u;
		}
	}

	public override void OnOwnerDead(World world, Entity entity, LockOnData lockOnData)
	{
		if (!(lockOnData.Context is LockOnCooldownContext lockOnCooldownContext))
		{
			return;
		}
		for (int i = 0; i < lockOnCooldownContext.LockOnTargetRecordList.Count; i++)
		{
			LockOnCooldownEntityRecord value = lockOnCooldownContext.LockOnTargetRecordList[i];
			value.LockOnTime = 0f;
			lockOnCooldownContext.LockOnTargetRecordList[i] = value;
		}
		if (lockOnCooldownContext.EntityVfxIndexList.Count > 0)
		{
			foreach (var entityVfxIndex in lockOnCooldownContext.EntityVfxIndexList)
			{
				if (entityVfxIndex.Item2 > 0)
				{
					VFXUtils.GetVFX(world, entityVfxIndex.Item2)?.StopVFX();
				}
			}
		}
		if (lockOnCooldownContext.AudioId != 0)
		{
			AudioUtil.StopPlayingID(world, lockOnCooldownContext.AudioId);
			lockOnCooldownContext.AudioId = 0u;
		}
	}

	public override void OnOwnerRespawn(World world, Entity entity, LockOnData lockOnData)
	{
		if (!(lockOnData.Context is LockOnCooldownContext lockOnCooldownContext) || lockOnCooldownContext.EntityVfxIndexList.Count <= 0)
		{
			return;
		}
		foreach (var entityVfxIndex in lockOnCooldownContext.EntityVfxIndexList)
		{
			if (entityVfxIndex.Item2 > 0)
			{
				VFXUtils.GetVFX(world, entityVfxIndex.Item2)?.ReplayVFX();
			}
		}
	}

	private void PlayAudio(World world, Entity entity, LockOnData data, LockOnCooldownContext context)
	{
		if (context.AudioId != 0)
		{
			AudioUtil.StopPlayingID(world, context.AudioId);
			context.AudioId = 0u;
		}
		string empty = string.Empty;
		empty = ((!context.IsCooldownState) ? data.LockOnConfig.ParamE.GetByIndex(1) : data.LockOnConfig.ParamE.GetByIndex(2));
		if (!string.IsNullOrEmpty(empty))
		{
			context.AudioId = AudioUtil.PostEvent_u(world, entity.ID, empty);
		}
	}
}

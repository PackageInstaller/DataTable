using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Cinemachine.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("扣除选择奇波的cost值,在确定的召唤位置召唤奇波")]
[Name("召唤奇波", 0)]
public class SummonKibo : ActionTask
{
	[Name("奇波索引", 0)]
	[BlackboardOnly]
	public BBParameter<int> cardIdx;

	[Name("奇波Id", 0)]
	[BlackboardOnly]
	public BBParameter<int> petId = -1;

	[Name("奇波等级", 0)]
	[BlackboardOnly]
	public BBParameter<int> level = -1;

	[Name("召唤位置", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> summonPos;

	[Name("是否替换", 0)]
	public BBParameter<bool> isReplace;

	[Name("被替换单位", 0)]
	[ShowIf("isNeedReplace", 1, false)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> replacedEntity;

	private List<Vector3> linePosList;

	private bool isSummonNestKiBoing;

	private float summonNestKiBoTime;

	private double autoBattleWaitUICallBackTime;

	private double autoBattleWaitUIPauseStartTime;

	private bool isAutoBattleWaitUIPaused;

	private readonly double WaitUITimeOut = 5.0;

	private int heroAutoBattleSummonState;

	protected override void OnExecute()
	{
		base.OnExecute();
		heroAutoBattleSummonState = 0;
		autoBattleWaitUICallBackTime = 0.0;
		autoBattleWaitUIPauseStartTime = 0.0;
		isAutoBattleWaitUIPaused = false;
		EventAdapter<EWorldEvent>.instance?.Listen(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance?.Listen(EWorldEvent.EResumeWorld, OnResumeWorld);
	}

	protected override void OnStop(bool interrupted)
	{
		base.OnStop(interrupted);
		EventAdapter<EKiboDuelAutoEvent>.instance?.Cancel(EKiboDuelAutoEvent.SummonResult, OnSummonResult);
		EventAdapter<EWorldEvent>.instance?.Cancel(EWorldEvent.EPauseWorld, OnPauseWorld);
		EventAdapter<EWorldEvent>.instance?.Cancel(EWorldEvent.EResumeWorld, OnResumeWorld);
		autoBattleWaitUIPauseStartTime = 0.0;
		isAutoBattleWaitUIPaused = false;
	}

	protected override void OnUpdate()
	{
		if (cardIdx.value < 0 || petId.value <= 0 || level.value < 0 || summonPos.value == Vector3.positiveInfinity || summonPos.value.IsInfinityOrNaN())
		{
			EndAction(success: false);
			return;
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE)
		{
			if (BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<AliveEntity>().data.aliveProperty.RequestKiBoCost(cardIdx.value, isCost: true))
			{
				CalculatePos(out var resultPos, out var resultQua);
				int value = level.value;
				KiboVersusAIUtility.CreateRobotKiBoEntity(resultPos, petId.value, resultQua, ECampType.Red, value, OnKiBoShowEnd, cardIdx.value, Macro.IsKiboDuelSimulator);
				EndAction(success: true);
			}
			else
			{
				EndAction(success: false);
			}
		}
		else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE)
		{
			if (isSummonNestKiBoing)
			{
				if (Time.realtimeSinceStartup - summonNestKiBoTime > 3f)
				{
					isSummonNestKiBoing = false;
					summonNestKiBoTime = Time.realtimeSinceStartup;
					AliveData data = entity.GetEntity<AliveEntity>().data;
					if (data.aiProperty.isPlayingCommondAction)
					{
						data.aiProperty.isPlayingCommondAction = false;
						data.animator.CrossFadeInFixedTime("Idle", 0.25f);
					}
					EndAction(success: false);
				}
				return;
			}
			bool flag = entity.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.CheckCostIsEnough(cardIdx.value);
			if (flag && !isSummonNestKiBoing)
			{
				if (isReplace.value)
				{
					if (replacedEntity.value.entity != null && replacedEntity.value.entity.IsValid())
					{
						KiBoData data2 = replacedEntity.value.entity.GetEntity<KiBoEntity>().data;
						CalculatePos(out var resultPos2, out var resultQua2);
						entity.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.SummonNestKiBo(cardIdx.value, resultPos2, resultQua2, data2, SummonNestKiboCB);
						isSummonNestKiBoing = true;
						summonNestKiBoTime = Time.realtimeSinceStartup;
					}
					else
					{
						EndAction(success: false);
					}
				}
				else
				{
					CalculatePos(out var resultPos3, out var resultQua3);
					entity.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.SummonNestKiBo(cardIdx.value, resultPos3, resultQua3, null, SummonNestKiboCB);
					isSummonNestKiBoing = true;
					summonNestKiBoTime = Time.realtimeSinceStartup;
				}
			}
			else if (!flag)
			{
				EndAction(success: false);
			}
		}
		if (KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE)
		{
			return;
		}
		if (entity.entity.data.entityType == EEntityType.Hero)
		{
			if (heroAutoBattleSummonState == 0)
			{
				AliveProperty.KiBoInfo card = KiboDuelAPI.GetPlayerCardGroup().GetCard(cardIdx.value);
				EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(card.cardUid);
				if (kiBoBySourcePetUid == null || kiBoBySourcePetUid.GetEntity<KiBoEntity>() == null)
				{
					EndAction(success: false);
					return;
				}
				if (!kiBoBySourcePetUid.GetEntity<KiBoEntity>().data.kiBoCardProperty.canEnterBattle)
				{
					EndAction(success: false);
					return;
				}
				heroAutoBattleSummonState = 1;
				if (isReplace != null && isReplace.value)
				{
					if (replacedEntity.value.entity != null && replacedEntity.value.entity.IsValid())
					{
						CalculatePos(out var resultPos4, out var resultQua4);
						KiBoEntity kiBoEntity = replacedEntity.value.entity.GetEntity<KiBoEntity>();
						EventAdapter<EKiboDuelAutoEvent>.instance?.Listen(EKiboDuelAutoEvent.SummonResult, OnSummonResult);
						autoBattleWaitUICallBackTime = TimeUtility.Now;
						EventAdapter<EKiboDuelAutoEvent>.instance?.Dispatch(EKiboDuelAutoEvent.Summon, VarList.Get() < resultPos4 < resultQua4 < card.cardUid < kiBoEntity.data.source_pet_guid);
					}
					else
					{
						heroAutoBattleSummonState = 3;
					}
				}
				else
				{
					CalculatePos(out var resultPos5, out var resultQua5);
					EventAdapter<EKiboDuelAutoEvent>.instance?.Listen(EKiboDuelAutoEvent.SummonResult, OnSummonResult);
					autoBattleWaitUICallBackTime = TimeUtility.Now;
					EventAdapter<EKiboDuelAutoEvent>.instance?.Dispatch(EKiboDuelAutoEvent.Summon, VarList.Get() < resultPos5 < resultQua5 < card.cardUid);
				}
			}
			else if (heroAutoBattleSummonState != 1)
			{
				EventAdapter<EKiboDuelAutoEvent>.instance?.Cancel(EKiboDuelAutoEvent.SummonResult, OnSummonResult);
				autoBattleWaitUICallBackTime = 0.0;
				EndAction(heroAutoBattleSummonState == 2);
			}
			else if (heroAutoBattleSummonState == 1 && autoBattleWaitUICallBackTime > 0.0 && !isAutoBattleWaitUIPaused && TimeUtility.Now - autoBattleWaitUICallBackTime > WaitUITimeOut)
			{
				EventAdapter<EKiboDuelAutoEvent>.instance?.Cancel(EKiboDuelAutoEvent.SummonResult, OnSummonResult);
				autoBattleWaitUICallBackTime = 0.0;
				heroAutoBattleSummonState = 3;
				EndAction(success: false);
			}
			return;
		}
		KiBoRingSimulatorCardGroup redKiBoRingSimulatorCardGroup = AzurWorld.kiboRingSimulatorSceneMgr.redKiBoRingSimulatorCardGroup;
		EntityHandle kiBoBySourcePetUid2 = EntityManager.GetKiBoBySourcePetUid(KiboDuelAPI.GetPlayerCardGroup().GetCard(cardIdx.value).cardUid);
		if (kiBoBySourcePetUid2 == null)
		{
			EndAction(success: false);
		}
		else if (!kiBoBySourcePetUid2.GetEntity<KiBoEntity>().data.kiBoCardProperty.canEnterBattle)
		{
			EndAction(success: false);
		}
		else if (redKiBoRingSimulatorCardGroup.CheckCostIsEnough(cardIdx.value))
		{
			BBParameter<bool> bBParameter = isReplace;
			if (bBParameter != null && bBParameter.value)
			{
				if (replacedEntity.value.entity != null && replacedEntity.value.entity.IsValid())
				{
					CalculatePos(out var resultPos6, out var resultQua6);
					KiBoEntity replaceKiBo = replacedEntity.value.entity.GetEntity<KiBoEntity>();
					redKiBoRingSimulatorCardGroup.SummonKiBo(cardIdx.value, resultPos6, resultQua6, replaceKiBo);
				}
				else
				{
					EndAction(success: false);
				}
			}
			else
			{
				CalculatePos(out var resultPos7, out var resultQua7);
				redKiBoRingSimulatorCardGroup.SummonKiBo(cardIdx.value, resultPos7, resultQua7, null);
			}
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}

	private void OnKiBoShowEnd(EntityHandle obj)
	{
		obj.GetEntity<AliveEntity>().ai.StartGraph();
	}

	private void SummonNestKiboCB(bool succ, EntityHandle entityHandle)
	{
		if (isSummonNestKiBoing)
		{
			isSummonNestKiBoing = false;
			AliveData data = entity.GetEntity<AliveEntity>().data;
			if (data.aiProperty.isPlayingCommondAction)
			{
				data.aiProperty.isPlayingCommondAction = false;
				data.animator.CrossFadeInFixedTime("Idle", 0.25f);
			}
			EndAction(succ);
		}
	}

	private void OnPauseWorld(EWorldEvent eventId, VarList args)
	{
		if (heroAutoBattleSummonState == 1 && !(autoBattleWaitUICallBackTime <= 0.0) && !isAutoBattleWaitUIPaused)
		{
			autoBattleWaitUIPauseStartTime = TimeUtility.Now;
			isAutoBattleWaitUIPaused = true;
		}
	}

	private void OnResumeWorld(EWorldEvent eventId, VarList args)
	{
		if (isAutoBattleWaitUIPaused)
		{
			autoBattleWaitUICallBackTime += TimeUtility.Now - autoBattleWaitUIPauseStartTime;
			autoBattleWaitUIPauseStartTime = 0.0;
			isAutoBattleWaitUIPaused = false;
		}
	}

	private void CalculatePos(out Vector3 resultPos, out Quaternion resultQua)
	{
		if (linePosList == null)
		{
			linePosList = new List<Vector3>();
		}
		else
		{
			linePosList.Clear();
		}
		ECampType camType = ECampType.Red;
		ECampType camType2 = ECampType.Blue;
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVE)
		{
			KiboDuelAPI.GetSummonAreaLinePosList(ECampType.Red, linePosList);
		}
		else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE)
		{
			AzurWorld.NestCoopKiboDuelMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
			if (entity.entity.data.campType == ECampType.Blue)
			{
				camType = ECampType.Blue;
				camType2 = ECampType.Red;
			}
			else
			{
				camType = ECampType.Red;
				camType2 = ECampType.Blue;
			}
		}
		else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			if (entity.entity.data.entityType == EEntityType.Hero)
			{
				if (Macro.IsKiboRingSimulator)
				{
					AzurWorld.kiboRingSimulatorSceneMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
				}
				else
				{
					AzurWorld.KiboDuelArenaMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
				}
			}
			else
			{
				AzurWorld.kiboRingSimulatorSceneMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
			}
			if (entity.entity.data.campType == ECampType.Blue)
			{
				camType = ECampType.Blue;
				camType2 = ECampType.Red;
			}
			else
			{
				camType = ECampType.Red;
				camType2 = ECampType.Blue;
			}
		}
		Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(camType2);
		Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(camType);
		Vector3 vector = endPos - endPos2;
		Vector3 value = summonPos.value;
		float t = summonPos.value.toXZ().ClosestPointOnSegment(linePosList.get_Item(0).toXZ(), linePosList.get_Item(1).toXZ());
		float num = Vector3.Distance(Vector3.Lerp(linePosList.get_Item(0).toXZ(), linePosList.get_Item(1).toXZ(), t), summonPos.value.toXZ());
		float colliderParm = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDPetTable, TDPet, int>.GetData(petId.value).unitId).colliderParm;
		if (num < colliderParm)
		{
			value -= vector.toXZ().normalized * colliderParm;
		}
		resultPos = value;
		Quaternion quaternion = Quaternion.LookRotation(vector);
		resultQua = quaternion;
	}

	private void OnSummonResult(EKiboDuelAutoEvent id, VarList args)
	{
		bool flag = args.GetBool(0);
		heroAutoBattleSummonState = (flag ? 2 : 3);
	}

	private Quaternion CalculateQuat()
	{
		return Quaternion.identity;
	}
}

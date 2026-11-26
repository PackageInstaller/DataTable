using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class KiBoVersusBaseEntity : AliveEntity
{
	public struct KiBoToBattleInfo
	{
		public Vector3 position;

		public Quaternion rotation;
	}

	private bool m_bindResult;

	public override string className => "KiBoVersusBaseEntity";

	public virtual TDPet config => default;

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		if (AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel())
		{
			m_bindResult = true;
			AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.Result, OnResult);
		}
	}

	private void OnResult(ENestCoopEvent id, VarList args)
	{
		if (id == ENestCoopEvent.Result && data.isMainControl)
		{
			ai.StopGraph();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_bindResult)
		{
			AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.Result, OnResult);
		}
	}

	public bool BackToKiBoCard()
	{
		if (!data.kiBoCardProperty.canBackCard || data.kiBoCardProperty.state != KiBoCardProperty.State.Battle)
		{
			return false;
		}
		if (data.entityType == EEntityType.KiBo)
		{
			SkillUtility.InvokeTriggerElementHandle(BindHandle, BindHandle, null, EElementTriggerEventType.OnKiboExit);
		}
		data.kiBoCardProperty.SetState(KiBoCardProperty.State.Card);
		data.banishProperty.SetCanBeCollided("KiBoRingReplace", MixBool.ETriState.False);
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		RemoveSystem<FloatingBarSystem>();
		Transmit(ETransmitType.SkillStop, args);
		Transmit(ETransmitType.BackToKiBoCard, null);
		using (KiboCardStateChangePrarams kiboCardStateChangePrarams = ClassManager.Get<KiboCardStateChangePrarams>())
		{
			kiboCardStateChangePrarams.source_pet_guid = data.source_pet_guid;
			kiboCardStateChangePrarams.guid = data.UUID;
			SmartTriggerManager.Trigger(ETriggerType.KiBoBackToCard, kiboCardStateChangePrarams);
		}
		return true;
	}

	public void ForceBackToKiBoCard()
	{
		if (data.kiBoCardProperty.state != KiBoCardProperty.State.Battle)
		{
			return;
		}
		if (data.entityType == EEntityType.KiBo)
		{
			SkillUtility.InvokeTriggerElementHandle(BindHandle, BindHandle, null, EElementTriggerEventType.OnKiboExit);
		}
		data.kiBoCardProperty.SetState(KiBoCardProperty.State.Card);
		data.banishProperty.SetCanBeCollided("KiBoRingReplace", MixBool.ETriState.False);
		using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
		RemoveSystem<FloatingBarSystem>();
		Transmit(ETransmitType.SkillStop, args);
		Transmit(ETransmitType.BackToKiBoCard, null);
		if (data is KiBoData kiBoData)
		{
			AzurWorld.KiboDuelArenaMgr.Dispatch(EKiboDuelArenaEvent.KiBoBackToCard, VarList.Get() < data.campType < kiBoData.source_pet_guid);
			using KiboCardStateChangePrarams kiboCardStateChangePrarams = ClassManager.Get<KiboCardStateChangePrarams>();
			kiboCardStateChangePrarams.source_pet_guid = data.source_pet_guid;
			kiboCardStateChangePrarams.guid = data.UUID;
			SmartTriggerManager.Trigger(ETriggerType.KiBoBackToCard, kiboCardStateChangePrarams);
			return;
		}
	}

	public bool KiBoCardToBattle(KiBoToBattleInfo kiBoToBattleInfo)
	{
		if (!data.kiBoCardProperty.canEnterBattle || data.kiBoCardProperty.state != KiBoCardProperty.State.Card)
		{
			return false;
		}
		AddSystem(ClassManager.Get<FloatingBarSystem>());
		data.kiBoCardProperty.SetState(KiBoCardProperty.State.Battle);
		data.banishProperty.SetCanBeCollided("KiBoRingReplace", MixBool.ETriState.None);
		data.SetPosition(kiBoToBattleInfo.position);
		data.SetRotation(kiBoToBattleInfo.rotation);
		FallbackExitEntryState();
		if (data is KiBoData kiBoData)
		{
			kiBoData.KiboBornPosition = kiBoToBattleInfo.position;
			kiBoData.KiboBornRotation = kiBoToBattleInfo.rotation;
			using KiboCardStateChangePrarams kiboCardStateChangePrarams = ClassManager.Get<KiboCardStateChangePrarams>();
			kiboCardStateChangePrarams.source_pet_guid = data.source_pet_guid;
			kiboCardStateChangePrarams.guid = data.UUID;
			SmartTriggerManager.Trigger(ETriggerType.KiBoCardToBattle, kiboCardStateChangePrarams);
		}
		Transmit(ETransmitType.KiBoCardToBattle, null);
		if (data.entityType == EEntityType.KiBo)
		{
			SkillUtility.InvokeTriggerElementHandle(BindHandle, BindHandle, null, EElementTriggerEventType.OnKiboEnter);
		}
		return true;
	}

	public void FallbackExitEntryState()
	{
		if (state == null)
		{
			return;
		}
		EFsmStateType eFsmStateType = state.GetCurrentStateType();
		if (eFsmStateType != EFsmStateType.Entry && eFsmStateType != EFsmStateType.Idle)
		{
			return;
		}
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			if (data.animator != null)
			{
				data.animator.CrossFadeInFixedTime("Engage_Idle", 0.25f);
			}
			state.ForceChangeState(EFsmStateType.EngageIdle);
		}
		else
		{
			state.ForceChangeState(EFsmStateType.Idle);
		}
	}

	protected void UpdateNetworkState()
	{
		if (AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel())
		{
			data.SetPlayerNetworkState(AzurWorld.NestCoopKiboDuelMgr.GetNetWorkState(data.UUID));
		}
		else if (AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel())
		{
			data.SetPlayerNetworkState(AzurWorld.KiboDuelArenaMgr.GetNetWorkState(data.UUID));
		}
	}

	public override void OnDead()
	{
		base.OnDead();
		if (data.entityType != EEntityType.BaseTower && data.entityType != EEntityType.DefenseTower)
		{
			EntityManager.RemoveEntityWithEntityId(data.entityId);
		}
		else
		{
			Transmit(ETransmitType.FreeAllElement, null);
		}
	}
}

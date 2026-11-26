using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class ChestEnemyAction : WorldInteractActionBase
{
	private bool m_WaitEvent;

	private int m_InteractSid;

	private const string PARTICLE_CLOSE_CHILD_NAME = "particle/close";

	private const string PARTICLE_OPEN_CHILD_NAME = "particle/open";

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_WaitEvent = false;
		m_InteractSid = interact.GetSID();
		SetChildActive("particle/close", isActive: true);
		SetChildActive("particle/open", isActive: false);
	}

	protected override void OnDestroy()
	{
		if (m_WaitEvent)
		{
			m_WaitEvent = false;
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChest, OnOpenChest);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExperienceBar, OnExperienceBar);
		}
		m_InteractSid = 0;
		base.OnDestroy();
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u || reason == WorldInteractActionInvoker.InteractReason.AutoFight)
		{
			AzurWorld.InteractMgr.SetWorldInteractEnabled(m_InteractSid, enabled: false);
			if (!m_WaitEvent)
			{
				m_WaitEvent = true;
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnOpenChest, OnOpenChest);
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExperienceBar, OnExperienceBar);
			}
			OnChestRewardReceived();
		}
	}

	private void OnChestRewardReceived()
	{
		if (Host.GetWorldEntity() != null && EntityManager.ControllingEntity?.entity is HeroEntity heroEntity)
		{
			OpenChestArgs openChestArgs = ClassManager.Get<OpenChestArgs>();
			openChestArgs.isSkipDispatchSettleEvents = true;
			heroEntity.state.ChangeState(EFsmStateType.OpenChest, openChestArgs);
			ClassManager.Free(openChestArgs);
		}
	}

	private void OnOpenChest(EWorldEvent id, VarList args)
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			MediaPackUtility.MediaPackPlay("pre_world_active_chest_silver", worldEntity.BindHandle, 1f, EEffectBindType.Local);
			Animator componentInChildren = worldEntity.data.transform.gameObject.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.Play("open");
				SetChildActive("particle/close", isActive: false);
				SetChildActive("particle/open", isActive: true);
			}
			if (worldEntity.worldData != null && AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId) is WorldChestEnemy worldChestEnemy)
			{
				worldChestEnemy.OnChestTriggered();
			}
		}
	}

	private void OnExperienceBar(EWorldEvent id, VarList args)
	{
		m_WaitEvent = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChest, OnOpenChest);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExperienceBar, OnExperienceBar);
	}

	private void SetChildActive(string childName, bool isActive)
	{
		if (string.IsNullOrEmpty(childName) || string.IsNullOrWhiteSpace(childName))
		{
			return;
		}
		AliveEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		IModel model = worldEntity.model;
		if (model != null)
		{
			Transform transform = model.Get(childName);
			if (!(transform == null))
			{
				transform.gameObject.SetActive(isActive);
			}
		}
	}
}

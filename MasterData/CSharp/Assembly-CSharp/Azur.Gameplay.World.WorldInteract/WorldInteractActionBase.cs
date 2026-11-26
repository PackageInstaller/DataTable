using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldInteractActionBase : IClass
{
	private readonly struct EventRegistration(int eventId, EntityHandle handle, IEventDispatcher<EWorldEvent>.Listener listener)
	{
		public readonly EntityHandle Handle = handle;

		public readonly IEventDispatcher<EWorldEvent>.Listener Listener = listener;

		public readonly int EventId = eventId;
	}

	private List<EventRegistration> m_EventRegistrations;

	private ParamReader m_ParamReader;

	private Action m_InteractionAction;

	protected EntityHandle m_TarHandle;

	private int m_InteractionActionVersion;

	private int m_LifecycleVersion;

	private int m_InteractAnimProcessID = -1;

	protected WorldInteractObject Owner { get; private set; }

	protected WorldInteractData Data => Owner?.Data;

	protected WorldInteractHost Host => Owner?.Host;

	internal bool HasInteractionAction => m_InteractionAction != null;

	protected ParamReader ParamReader => m_ParamReader ?? (m_ParamReader = new ParamReader());

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected int CaptureLifecycleVersion()
	{
		return m_LifecycleVersion;
	}

	protected bool IsLifecycleCurrent(int expectedVersion)
	{
		if (expectedVersion == m_LifecycleVersion)
		{
			return Owner != null;
		}
		return false;
	}

	public void OnReset()
	{
		m_LifecycleVersion++;
		ClearInteractionAction();
		OnDestroy();
		m_TarHandle = null;
		m_ParamReader = null;
		Owner = null;
	}

	public void Init(WorldInteractObject interact)
	{
		Owner = interact;
		m_TarHandle = null;
		m_ParamReader = null;
		InitAction(interact);
	}

	public virtual void InitAction(WorldInteractObject interact)
	{
	}

	public virtual bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return inRange;
	}

	public virtual bool OnDeactive()
	{
		return false;
	}

	public virtual void OnInteractEnabledChanged(bool enabled)
	{
	}

	protected virtual void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
	}

	protected virtual void OnDestroy()
	{
		ClearWorldEventRegistrations();
	}

	public virtual void OnUIBtnShow(bool canTrigger, WorldInteractData data)
	{
	}

	public virtual void OnUIBtnSelected()
	{
	}

	public virtual void OnStatusChanged(PlayerInteractStatus newStatus, PlayerInteractStatus oldStatus)
	{
	}

	internal void SetInteractionAction(Action action)
	{
		m_InteractionAction = action;
		m_InteractionActionVersion++;
	}

	internal void ClearInteractionAction()
	{
		m_InteractionAction = null;
		m_InteractionActionVersion++;
	}

	public void TriggerInteractEvt(WorldInteractActionInvoker.InteractReason reason)
	{
		PlayerInteractStatus playerStatus = WorldInteractActionInvoker.GetPlayerStatus();
		TriggerInteractEvt(reason, playerStatus);
	}

	public void TriggerInteractEvt(WorldInteractActionInvoker.InteractReason reason, PlayerInteractStatus status)
	{
		WorldInteractData data = Data;
		if (!WorldInteractActionInvoker.CheckInteractInvokable(reason, data, status))
		{
			return;
		}
		if (data != null && data.playAnimation && EntityManager.ControllingEntity?.entity is HeroEntity heroEntity)
		{
			int lifecycleVersion = m_LifecycleVersion;
			heroEntity.data.interactProperty.SetInteractStateInfo(() =>
			{
				if (lifecycleVersion == m_LifecycleVersion && Owner != null)
				{
					InternalTriggerInteractEvt(reason);
				}
			});
			heroEntity.state.ChangeState(EFsmStateType.CommonInteract);
		}
		else
		{
			InternalTriggerInteractEvt(reason);
		}
	}

	protected void InternalTriggerInteractEvt(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractManager interactMgr = AzurWorld.InteractMgr;
		interactMgr?.BeginInteractionDispatch();
		try
		{
			InternalTriggerInteractEvtCore(reason);
		}
		finally
		{
			interactMgr?.EndInteractionDispatch();
		}
	}

	private void InternalTriggerInteractEvtCore(WorldInteractActionInvoker.InteractReason reason)
	{
		OnTriggerInteract(reason);
		WorldInteractData data = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.BtnClick:
			InteractActionInvoke();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnInteractBtnClick, VarList.Get() < data.sId);
			break;
		case WorldInteractActionInvoker.InteractReason.Enter:
			InteractActionInvoke();
			if (data.Config.interactLeaveRange != 0f)
			{
				AzurWorld.InteractMgr.GetWorldInteract(data.sId)?.UpdateCheckRange(data.Config.interactLeaveRange);
			}
			break;
		case WorldInteractActionInvoker.InteractReason.Leave:
			if (data.Config.interactLeaveRange != 0f)
			{
				AzurWorld.InteractMgr.GetWorldInteract(data.sId)?.UpdateCheckRange(data.Config.interactRange);
			}
			break;
		}
	}

	private void InteractActionInvoke()
	{
		if (m_InteractAnimProcessID != -1)
		{
			return;
		}
		TDWorldInteract config = Data.Config;
		int interactionActionVersion = m_InteractionActionVersion;
		if (config.animName.Length != 0)
		{
			Entity mainEntity = EntityManager.ControllingEntity?.entity;
			if (mainEntity == null)
			{
				InvokeInteractionAction(interactionActionVersion);
				return;
			}
			if (AzurWorld.playerMgr.myPlayerData.isMountMainControl)
			{
				InvokeInteractionAction(interactionActionVersion);
				return;
			}
			EntityHandle hostHandle = Host?.GetEntityHandle();
			string[] array = config.animName.Split(new char[2] { '|', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = array[i].Trim();
			}
			SerialProcess process = SerialProcess.GetProcess(null);
			process.AddProcess(FuncProcess.GetProcess(() =>
			{
				SetInteractInputForbidden(forbid: true);
				if (mainEntity != null && mainEntity.data != null)
				{
					EntityHandle entity = EntityManager.GetEntity(mainEntity.data.entityId);
					if (entity.IsValid() && hostHandle.IsValid())
					{
						AliveEntity entity2 = entity.GetEntity<AliveEntity>();
						Entity entity3 = hostHandle.entity;
						if (entity2 != null && entity3 != null && entity3.transform != null)
						{
							using (CommonArgs commonArgs = ClassManager.Get<CommonArgs>())
							{
								Vector3 value = entity3.transform.worldPosition - entity2.transform.worldPosition;
								commonArgs.SetValue("TargetDirection", value);
								entity2.Transmit(ETransmitType.Turn, commonArgs);
								return;
							}
						}
						SetInteractInputForbidden(forbid: false);
					}
					else
					{
						SetInteractInputForbidden(forbid: false);
					}
				}
				else
				{
					SetInteractInputForbidden(forbid: false);
				}
			}));
			for (int num = 0; num < array2.Length; num++)
			{
				if (num == array2.Length - 1)
				{
					process.AddProcess(PlayAnimationProcess.GetProcess(mainEntity.data.entityId, array2[num], () =>
					{
						EntityHandle entity = EntityManager.GetEntity(mainEntity.data.entityId);
						if (entity != null && entity.entity != null)
						{
							entity.GetEntity<AliveEntity>().CrossFade(WorldConst.AnimationStateName.GetIdleStateName(entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType));
						}
					}));
				}
				else
				{
					process.AddProcess(PlayAnimationProcess.GetProcess(mainEntity.data.entityId, array2[num]));
				}
			}
			process.AddProcess(FuncProcess.GetProcess(() =>
			{
				SetInteractInputForbidden(forbid: false);
				InvokeInteractionAction(interactionActionVersion);
				m_InteractAnimProcessID = -1;
			}));
			m_InteractAnimProcessID = AzurWorld.processMgr.StartProcess(process);
		}
		else
		{
			InvokeInteractionAction(interactionActionVersion);
		}
	}

	private static void SetInteractInputForbidden(bool forbid)
	{
		InputManager.ForbidInput(forbid, InputManager.EForbidInputReason.WorldInteractAnimation);
		InputManager.SetUIActionEnabled(!forbid);
	}

	private void InvokeInteractionAction(int expectedVersion)
	{
		if (expectedVersion == m_InteractionActionVersion)
		{
			m_InteractionAction?.Invoke();
		}
	}

	protected EntityHandle GetHostEntityHandle()
	{
		if (Data == null || Host == null)
		{
			return null;
		}
		return Host.GetEntityHandle();
	}

	protected virtual void RegisterWorldEvent(EntityHandle handle, EWorldEvent ev, IEventDispatcher<EWorldEvent>.Listener listener)
	{
		if (handle?.entity == null || listener == null || Data == null)
		{
			return;
		}
		if (m_EventRegistrations == null)
		{
			m_EventRegistrations = new List<EventRegistration>(1);
		}
		for (int num = m_EventRegistrations.Count - 1; num >= 0; num--)
		{
			EventRegistration eventRegistration = m_EventRegistrations.get_Item(num);
			if (eventRegistration.EventId == (int)ev)
			{
				if (eventRegistration.Handle == handle && eventRegistration.Listener == listener)
				{
					return;
				}
				RemoveWorldEventRegistrationAt(num);
				break;
			}
		}
		if (!HasWorldEventRegistration(handle))
		{
			TagAbilityManager.AddTagAbilityToEntity(handle, Data.ConfigId);
		}
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (m_EventRegistrations.Count == 0 && mainPlayer?.entity != null && mainPlayer.entity != handle.entity)
		{
			TagAbilityManager.AddTagAbilityToEntity(mainPlayer, Data.ConfigId);
		}
		m_EventRegistrations.Add(new EventRegistration((int)ev, handle, listener));
		EventAdapter<EWorldEvent>.instance.Listen(ev, listener);
	}

	protected virtual void UnregisterWorldEvent(EWorldEvent ev)
	{
		if (m_EventRegistrations == null)
		{
			return;
		}
		for (int num = m_EventRegistrations.Count - 1; num >= 0; num--)
		{
			if (m_EventRegistrations.get_Item(num).EventId == (int)ev)
			{
				RemoveWorldEventRegistrationAt(num);
				break;
			}
		}
	}

	private void ClearWorldEventRegistrations()
	{
		if (m_EventRegistrations != null)
		{
			for (int num = m_EventRegistrations.Count - 1; num >= 0; num--)
			{
				RemoveWorldEventRegistrationAt(num);
			}
			m_EventRegistrations.Clear();
			m_EventRegistrations = null;
		}
	}

	private void RemoveWorldEventRegistrationAt(int index)
	{
		EventRegistration eventRegistration = m_EventRegistrations.get_Item(index);
		m_EventRegistrations.RemoveAt(index);
		EventAdapter<EWorldEvent>.instance.Cancel((EWorldEvent)eventRegistration.EventId, eventRegistration.Listener);
		RemoveEventTagAbilities(eventRegistration.Handle);
	}

	private void RemoveEventTagAbilities(EntityHandle handle)
	{
		if (Data != null)
		{
			EntityHandle mainPlayer = EntityManager.MainPlayer;
			bool flag = handle?.entity != null && mainPlayer?.entity == handle.entity;
			if (handle?.entity != null && !HasWorldEventRegistration(handle) && (!flag || m_EventRegistrations.Count == 0))
			{
				TagAbilityManager.RemoveTagAbilityFromEntity(handle, Data.ConfigId);
			}
			if (m_EventRegistrations.Count == 0 && mainPlayer?.entity != null && !flag)
			{
				TagAbilityManager.RemoveTagAbilityFromEntity(mainPlayer, Data.ConfigId);
			}
		}
	}

	private bool HasWorldEventRegistration(EntityHandle handle)
	{
		for (int i = 0; i < m_EventRegistrations.Count; i++)
		{
			if (m_EventRegistrations.get_Item(i).Handle == handle)
			{
				return true;
			}
		}
		return false;
	}

	protected void OnCommonUnregister(EWorldEvent ev, VarList args = null)
	{
		UnregisterWorldEvent(ev);
	}
}

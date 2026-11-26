using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public sealed class WorldInteractObject : IClass
{
	private WorldInteractData m_Data;

	private WorldInteractActionBase m_Action;

	private WorldInteractHost m_Host;

	private IWorldInteractOwner m_Owner;

	private IWorldInteractField m_WorldInteractField;

	private WorldInteractPresentationField m_PresentationField;

	private WorldInteractOutlineField m_OutlineField;

	private float m_HostStartAngle;

	private float m_HostAngleRange;

	private float m_TarStartAngle;

	private float m_TarAngleRange;

	private WorldInteractCustomData m_OwnedCustomData;

	private bool m_IsEnabled = true;

	private bool m_CanTrigger;

	private bool m_LastPresentationVisible;

	private bool m_IsPresentationAvailable = true;

	private bool m_needUpdateHard = true;

	public WorldInteractData Data => m_Data;

	public WorldInteractHost Host => m_Host;

	public bool IsEnabled => m_IsEnabled;

	public bool CanTrigger => m_CanTrigger;

	public bool IsPresentationVisible
	{
		get
		{
			if (m_IsEnabled)
			{
				return IsInPresentationRange();
			}
			return false;
		}
	}

	public bool IsPresentationAvailable => m_IsPresentationAvailable;

	internal bool HasUIButton => HasUIBtn();

	public bool HasInteractionAction => m_Action?.HasInteractionAction ?? false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int GetSID()
	{
		return m_Data?.sId ?? 0;
	}

	public WorldInteractData GetData()
	{
		return m_Data;
	}

	public WorldInteractActionBase GetAction()
	{
		return m_Action;
	}

	public int GetConfigId()
	{
		return m_Data.ConfigId;
	}

	public InteractType GetInteractType()
	{
		return m_Data.InteractType;
	}

	public Vector3 GetWorldPosition()
	{
		if (m_Host == null)
		{
			return Vector3.zero;
		}
		return m_Host.GetWorldPosition();
	}

	public EHostType GetHostType()
	{
		return m_Host.GetHostType();
	}

	public void SetCheckHostValidFunc(Func<bool> func)
	{
		if (m_Host != null)
		{
			m_Host.SetCheckValidFunc(func);
		}
	}

	public void AbortInteract()
	{
		m_CanTrigger = false;
	}

	internal void BindOwner(IWorldInteractOwner owner)
	{
		m_Owner = owner;
	}

	internal void DetachFromOwner()
	{
		IWorldInteractOwner owner = m_Owner;
		m_Owner = null;
		owner?.OnWorldInteractRemoved(GetSID());
	}

	public void SetInteractionAction(Action action)
	{
		m_Action?.SetInteractionAction(action);
	}

	public void ClearInteractionAction()
	{
		m_Action?.ClearInteractionAction();
	}

	public bool TrySetEnterAction(Action action)
	{
		if (action == null || !(m_Action is CommonInOutAction commonInOutAction))
		{
			return false;
		}
		commonInOutAction.SetEnterAction(action);
		return true;
	}

	public bool TrySetLeaveAction(Action action)
	{
		if (action == null || !(m_Action is CommonInOutAction commonInOutAction))
		{
			return false;
		}
		commonInOutAction.SetLeaveAction(action);
		return true;
	}

	public bool TryClearEnterAction()
	{
		if (!(m_Action is CommonInOutAction commonInOutAction))
		{
			return false;
		}
		commonInOutAction.ClearEnterAction();
		return true;
	}

	public bool TryClearLeaveAction()
	{
		if (!(m_Action is CommonInOutAction commonInOutAction))
		{
			return false;
		}
		commonInOutAction.ClearLeaveAction();
		return true;
	}

	public void TriggerInteractEvt(WorldInteractActionInvoker.InteractReason reason)
	{
		m_Action?.TriggerInteractEvt(reason);
	}

	internal bool NotifyButtonSelected()
	{
		if (m_Action == null)
		{
			return false;
		}
		m_Action.OnUIBtnSelected();
		return true;
	}

	internal void NotifyInteractEnabledChanged(bool enabled)
	{
		m_Action?.OnInteractEnabledChanged(enabled);
	}

	public void OnReset()
	{
		m_CanTrigger = false;
		if (HasUIBtn())
		{
			AzurWorld.InteractMgr.SetWorldInteractUI(m_Data, bForceRefreshUI: false);
		}
		m_WorldInteractField?.Disable();
		m_PresentationField?.Disable();
		m_OutlineField?.Disable();
		MainPlayerInteractProbe mainPlayerInteractProbe = AzurWorld.playerMgr.myPlayerUnit?.Probe;
		if (mainPlayerInteractProbe != null)
		{
			if (m_WorldInteractField != null)
			{
				mainPlayerInteractProbe.m_Interactions.Remove(m_WorldInteractField);
			}
			if (m_PresentationField != null)
			{
				mainPlayerInteractProbe.m_Interactions.Remove(m_PresentationField);
			}
			if (m_OutlineField != null)
			{
				mainPlayerInteractProbe.m_Interactions.Remove(m_OutlineField);
			}
		}
		m_WorldInteractField?.UnRegister();
		m_PresentationField?.UnRegister();
		m_OutlineField?.UnRegister();
		m_WorldInteractField = null;
		m_PresentationField = null;
		m_OutlineField = null;
		WorldInteractVirtualPoint worldInteractVirtualPoint = m_Host?.GetVirtualPoint();
		ClassManager.Free(m_Action);
		m_Action = null;
		ClassManager.Free(m_Host);
		m_Host = null;
		if (m_OwnedCustomData != null)
		{
			ClassManager.Free(m_OwnedCustomData);
			m_OwnedCustomData = null;
		}
		if (worldInteractVirtualPoint != null)
		{
			WorldInteractFactory.ReleaseVirtualPoint(worldInteractVirtualPoint);
		}
		m_needUpdateHard = true;
		m_IsEnabled = true;
		m_IsPresentationAvailable = true;
		m_LastPresentationVisible = false;
		WorldInteractFactory.FreeData(m_Data);
		m_Data = null;
		m_Owner = null;
	}

	public void Init(int sid, int componentSID, TDWorldInteract td, WorldInteractHost host, string param)
	{
		m_Host = host;
		m_Data = WorldInteractFactory.CreateData(sid, componentSID, td, param);
		ParseInteractAngle(td);
		m_Action = WorldInteractFactory.CreateAction(this);
		m_Action.Init(this);
		if (m_HostAngleRange > 0.1f)
		{
			m_WorldInteractField = new WorldInteractSectorField(m_Data, m_Host, td.interactRange, m_HostStartAngle, m_HostAngleRange);
		}
		else
		{
			m_WorldInteractField = new WorldInteractField(m_Data, m_Host, td.interactRange);
		}
		WorldInteractHost host2 = m_Host;
		float interactRange = td.interactRange;
		InteractType interactType = m_Data.InteractType;
		m_PresentationField = new WorldInteractPresentationField(host2, interactRange, interactType == InteractType.HitCollection || interactType == InteractType.SimpleCollection);
		m_WorldInteractField?.Register();
		m_PresentationField.Register();
	}

	public void InitCustomData(WorldInteractCustomData data)
	{
		if (data != null && !data.isOwnershipTaken)
		{
			data.isOwnershipTaken = true;
			m_OwnedCustomData = data;
			data.sId = m_Data.sId;
			if (!string.IsNullOrEmpty(data.btnIcon))
			{
				m_Data.OverrideBtnIcon = data.btnIcon;
			}
			if (!string.IsNullOrEmpty(data.btnName))
			{
				m_Data.SetCustomBtnName(data.btnName);
			}
			m_Data.playAnimation = data.playAnimation;
			m_Data.allowBattleInteract = data.allowBattleInteract;
			if (data.actionCb != null)
			{
				SetInteractionAction(data.actionCb);
			}
			if (data.range > 0.1f)
			{
				UpdateCheckRange(data.range);
			}
		}
	}

	internal bool SetEnabled(bool enabled)
	{
		if (m_IsEnabled == enabled)
		{
			return false;
		}
		m_IsEnabled = enabled;
		m_needUpdateHard = true;
		if (!enabled)
		{
			m_CanTrigger = false;
		}
		return true;
	}

	public void RefreshInteract()
	{
		if (HasUIBtn())
		{
			AzurWorld.InteractMgr.SetWorldInteractUI(m_Data, bForceRefreshUI: false);
		}
	}

	public bool IsInPresentationRange()
	{
		if (m_PresentationField != null)
		{
			return (AzurWorld.playerMgr.myPlayerUnit?.Probe)?.m_Interactions.Contains(m_PresentationField) ?? false;
		}
		return true;
	}

	internal bool UpdatePresentationVisibility()
	{
		bool isPresentationVisible = IsPresentationVisible;
		if (m_LastPresentationVisible == isPresentationVisible)
		{
			return false;
		}
		m_LastPresentationVisible = isPresentationVisible;
		return true;
	}

	internal void SetPresentationAvailable(bool available)
	{
		if (m_IsPresentationAvailable != available)
		{
			m_IsPresentationAvailable = available;
			AzurWorld.InteractMgr?.NotifyPresentationChanged(this);
		}
	}

	internal WorldInteractPresentationSnapshot CreatePresentationSnapshot()
	{
		ulong worldUnitId = (m_Host?.GetWorldEntity())?.worldData.worldUnitId ?? 0;
		return new WorldInteractPresentationSnapshot(m_Data?.overrideParam, GetSID(), m_Data?.ConfigId ?? 0, worldUnitId, IsPresentationVisible, m_IsPresentationAvailable);
	}

	public void TriggerInteract(PlayerInteractStatus status)
	{
		if (HasUIBtn())
		{
			m_Action.OnUIBtnShow(m_CanTrigger, m_Data);
			AzurWorld.InteractMgr.SetWorldInteractUI(m_Data, bForceRefreshUI: false);
		}
		else if (m_CanTrigger)
		{
			m_Action.TriggerInteractEvt(WorldInteractActionInvoker.InteractReason.Enter, status);
		}
		else
		{
			m_Action.TriggerInteractEvt(WorldInteractActionInvoker.InteractReason.Leave, status);
		}
	}

	public void UpdateHostAngle(float hostStartAngle = 0f, float hostAngleRange = 0f)
	{
		m_HostStartAngle = hostStartAngle;
		m_HostAngleRange = hostAngleRange;
		if (m_WorldInteractField is WorldInteractSectorField worldInteractSectorField)
		{
			worldInteractSectorField.UpdateAngle(hostStartAngle, hostAngleRange);
		}
	}

	public void UpdateTargetAngle(float tarStartAngle = 0f, float tarAngleRange = 0f)
	{
		m_TarStartAngle = tarStartAngle;
		m_TarAngleRange = tarAngleRange;
	}

	public void UpdateCheckRange(float range, Transform transform = null)
	{
		m_Data.OverrideRange = range;
		m_WorldInteractField?.UpdateRange(range);
		m_PresentationField?.UpdateRange(range);
		if (transform != null)
		{
			m_WorldInteractField?.RebindHostTransform(transform);
			m_PresentationField?.RebindHostTransform(transform);
		}
	}

	public void EnableOutlineField(float range)
	{
		if (m_Data != null)
		{
			if (m_OutlineField != null)
			{
				m_OutlineField.UpdateRange(range);
				return;
			}
			m_OutlineField = new WorldInteractOutlineField(m_Data, m_Host, range);
			m_OutlineField.Register();
		}
	}

	public void DisableOutlineField()
	{
		if (m_OutlineField != null)
		{
			m_OutlineField.Disable();
			(AzurWorld.playerMgr.myPlayerUnit?.Probe)?.m_Interactions.Remove(m_OutlineField);
			m_OutlineField.UnRegister();
			m_OutlineField = null;
		}
	}

	public bool IsInOutlineFieldRange()
	{
		if (m_OutlineField == null)
		{
			return false;
		}
		return (AzurWorld.playerMgr.myPlayerUnit?.Probe)?.m_Interactions.Contains(m_OutlineField) ?? false;
	}

	public void OnActive()
	{
		m_CanTrigger = false;
		m_needUpdateHard = true;
	}

	public void OnDeactive()
	{
		m_CanTrigger = false;
		m_Action.OnDeactive();
		m_needUpdateHard = true;
	}

	public void OnStatusChanged(PlayerInteractStatus newStatus, PlayerInteractStatus oldStatus)
	{
		m_Action.OnStatusChanged(newStatus, oldStatus);
	}

	public bool UpdateInteract(PlayerInteractStatus status, bool isInBattle)
	{
		bool flag = false;
		if (m_WorldInteractField != null)
		{
			flag = (AzurWorld.playerMgr?.myPlayerUnit?.Probe)?.GetInteractions().Contains(m_WorldInteractField) ?? false;
		}
		bool inRange = flag && isAngleValid();
		ECameraType tacticsType = CameraManager.GetTacticsType();
		bool flag2 = m_IsEnabled && m_Host.IsHostValid() && m_Action.CanTrigger(inRange, m_Data) && IsBattleStatusValid(isInBattle) && IsActionInvokerInvokable(status) && tacticsType != ECameraType.PetCommon && tacticsType != ECameraType.SkillTimeline;
		if (AzurWorld.InteractMgr.ForceWhiteList.Count > 0 && m_Data.ConfigId != 0)
		{
			flag2 &= AzurWorld.InteractMgr.ForceWhiteList.Contains(m_Data.ConfigId);
		}
		if (flag2 != m_CanTrigger || m_needUpdateHard)
		{
			m_CanTrigger = flag2;
			m_needUpdateHard = false;
			return true;
		}
		return false;
	}

	public bool isAngleValid()
	{
		if (m_TarAngleRange < 0.1f)
		{
			return true;
		}
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity == null)
		{
			return true;
		}
		Transform transform = entity.transform?.GetRawTransform();
		if (transform == null)
		{
			return true;
		}
		Vector3 worldPosition = m_Host.GetWorldPosition();
		return WorldHelper.IsInAngle(transform.forward, transform.position, worldPosition, m_TarStartAngle, m_TarAngleRange);
	}

	public bool IsBattleStatusValid(bool isInBattle)
	{
		if (m_Data.allowBattleInteract || m_Data.Config.battleInteract != 0)
		{
			return true;
		}
		return !isInBattle;
	}

	public bool IsActionInvokerInvokable(PlayerInteractStatus status)
	{
		return WorldInteractActionInvoker.CheckInteractInvokable(WorldInteractActionInvoker.InteractReason.Enter, m_Data, status);
	}

	private bool HasUIBtn()
	{
		if (m_Data == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(m_Data.customBtnName))
		{
			return true;
		}
		if (m_Data.btnName == null || string.IsNullOrEmpty(m_Data.btnName.Value))
		{
			return false;
		}
		return true;
	}

	private void ParseInteractAngle(TDWorldInteract td)
	{
		m_HostStartAngle = 0f;
		m_HostAngleRange = 0f;
		m_TarStartAngle = 0f;
		m_TarAngleRange = 0f;
		if (td.interactAngle.Count > 0)
		{
			List<int> list = td.interactAngle.SafeGetDataSlient(0);
			if (list.Count > 1)
			{
				m_HostStartAngle = list.SafeGetDataSlient(0, 0);
				m_HostAngleRange = list.SafeGetDataSlient(1, 0);
			}
		}
		if (td.interactHeroAngle.Count > 0)
		{
			List<int> list2 = td.interactHeroAngle.SafeGetDataSlient(0);
			if (list2.Count > 1)
			{
				m_TarStartAngle = list2.SafeGetDataSlient(0, 0);
				m_TarAngleRange = list2.SafeGetDataSlient(1, 0);
			}
		}
	}
}

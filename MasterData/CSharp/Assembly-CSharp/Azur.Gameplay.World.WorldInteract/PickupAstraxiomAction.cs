using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldGraph;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class PickupAstraxiomAction : WorldInteractActionBase
{
	private int m_CallbackKey;

	private bool m_IsPhotoMode;

	private bool m_WaitForLeaveAfterPhoto;

	private const string C_RESET_STATE_NAME = "Active";

	private WorldUnit m_PendingUnit;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		EUIStatus pageStatus = UIManager.GetPageStatus(UIPageName.pagePhoto);
		m_IsPhotoMode = pageStatus != EUIStatus.None && pageStatus != EUIStatus.Closed;
		m_WaitForLeaveAfterPhoto = m_IsPhotoMode;
		UIManager.RegisterEvent(EUIStatus.ReqOpen, OnPhotoPageStatusChanged);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPhotoPageStatusChanged);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (m_IsPhotoMode)
		{
			return false;
		}
		if (m_WaitForLeaveAfterPhoto)
		{
			if (!inRange)
			{
				m_WaitForLeaveAfterPhoto = false;
			}
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	private void OnPhotoPageStatusChanged(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) != UIPageName.pagePhoto))
		{
			m_IsPhotoMode = status == EUIStatus.ReqOpen;
			m_WaitForLeaveAfterPhoto = true;
		}
	}

	protected override void OnDestroy()
	{
		UIManager.UnregisterEvent(EUIStatus.ReqOpen, OnPhotoPageStatusChanged);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPhotoPageStatusChanged);
		WorldUnitVirtualStateComponent pendingVirtualStateComponent = GetPendingVirtualStateComponent();
		if (m_CallbackKey != 0)
		{
			pendingVirtualStateComponent?.DeregisterCallbacks(m_CallbackKey);
			m_CallbackKey = 0;
		}
		pendingVirtualStateComponent?.SetVirtualStateDirectly2End("Active", forcePlay: true);
		m_PendingUnit = null;
		m_IsPhotoMode = false;
		m_WaitForLeaveAfterPhoto = false;
		base.OnDestroy();
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		if ((uint)(reason - 1) <= 1u && !m_IsPhotoMode && !m_WaitForLeaveAfterPhoto)
		{
			Pickup();
		}
	}

	private WorldUnitVirtualStateComponent GetVirtualStateComponent()
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return null;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		return AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId)?.GetComponent<WorldUnitVirtualStateComponent>();
	}

	private WorldUnitVirtualStateComponent GetPendingVirtualStateComponent()
	{
		if (m_PendingUnit == null || m_PendingUnit.IsDispose())
		{
			return null;
		}
		return m_PendingUnit.GetComponent<WorldUnitVirtualStateComponent>();
	}

	private void Pickup()
	{
		WorldUnitVirtualStateComponent virtualStateComponent = GetVirtualStateComponent();
		if (virtualStateComponent != null)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldEntity.worldData.worldMapId);
			if (m_CallbackKey != 0)
			{
				virtualStateComponent.DeregisterCallbacks(m_CallbackKey);
			}
			if (worldEntity.worldData.CurrentBlueprintRID != 0)
			{
				AzurWorld.GraphOwnerMgr.GraphDispatch(worldEntity.worldData.CurrentBlueprintRID, EGraphSendEventType.OnPause);
			}
			m_PendingUnit = worldMapUnit;
			m_CallbackKey = virtualStateComponent.RegisterCallbacks(OnStateComplete);
			virtualStateComponent.SetVirtualState("On", forcePlay: true);
		}
	}

	private void OnStateComplete(string controllerName, string stateName)
	{
		if (!(stateName != "On"))
		{
			GetVirtualStateComponent()?.DeregisterCallbacks(m_CallbackKey);
			m_CallbackKey = 0;
			PlayPlayerEffect();
			DoPickupComplete();
		}
	}

	private void DoPickupComplete()
	{
		int worldMapId = Host.GetWorldEntity().worldData.worldMapId;
		AzurWorld.service.map.TryInteractObject(Data.InteractType, Data.ConfigId, worldMapId, 0, isAddList: false, WorldObjInteractType.InteractNormal, isCache: false, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				m_PendingUnit = null;
				VarList varList = VarList.Get() < worldMapId;
				EventAdapter<EAstraxiomEvent>.GetInstance().DispatchEvent(EAstraxiomEvent.Pickup, varList);
				PlayRewardFlymsg();
			}
		});
	}

	private void PlayPlayerEffect()
	{
		string overrideParam = Data.overrideParam;
		if (string.IsNullOrEmpty(overrideParam))
		{
			return;
		}
		Transform playerTransform = (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.model?.transform;
		if (playerTransform == null)
		{
			return;
		}
		EffectManager.GetEffectHandleRef(overrideParam, isAsync: true, (IEffect effect, EffectPool.EffectHandleRef handleRef) =>
		{
			if (!(effect?.transform == null))
			{
				effect.transform.SetParent(playerTransform, worldPositionStays: false);
				effect.transform.localPosition = Vector3.zero;
				effect.transform.localRotation = Quaternion.identity;
				effect.Play();
				int freeTime = ((effect.freeTime > 0) ? effect.freeTime : 1000);
				EffectManager.FreeEffectHandleRef(handleRef, freeTime);
			}
		});
	}

	private void PlayRewardFlymsg()
	{
		int mapSceneId = AzurWorld.areaManager.GetMapSceneId();
		var (num, num2) = StoreManager.GetStore<AstraxiomStore>().GetAstraxiomItem(mapSceneId);
		if (num != 0 && num2 != 0)
		{
			Protocal.Cs.CommonItem data = new Protocal.Cs.CommonItem
			{
				itemtype = (uint)num,
				itemid = (uint)num2,
				itemnum = 1u
			};
			AzurWorld.FlymsgManager.Enqueue("pageLeftMiddleReward", data, isChangeSceneClear: true);
		}
	}
}

using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BeScannedPanelController : APanelController
{
	public float HeightOffset;

	private MonoBeScannedPanelController monoData;

	private uint curWatchRoleEntityId;

	private PropertyRegisterHandler? _registerHandler;

	private Transform socketTransform;

	private RectTransform PanelRectTrans;

	private bool m_IsShow;

	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	protected override void OnLateUpdate()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(world);
		if (curWatchRoleEntityId != cameraOwnerEntityID)
		{
			ReleaseRegister();
			Entity entity = world.GetEntity(cameraOwnerEntityID);
			if (entity != null)
			{
				socketTransform = GetHeadTransform(entity);
				PropertyComponent component = entity.GetComponent<PropertyComponent>();
				if ((bool)socketTransform && component != null)
				{
					curWatchRoleEntityId = cameraOwnerEntityID;
					_registerHandler = component.RegisterOnValueChangeEvent(EPropertyEnum.WallhackMark, OnWallhackMarkChange);
					float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, cameraOwnerEntityID, EPropertyEnum.WallhackMark);
					OnWallhackMarkChange(new PropertyChangeInfo
					{
						newValue = finalPropertyValue
					});
				}
				else
				{
					OnWallhackMarkChange(default);
				}
			}
			else
			{
				curWatchRoleEntityId = cameraOwnerEntityID;
				socketTransform = null;
				OnWallhackMarkChange(default);
			}
		}
		FreshPos();
	}

	private void OnWallhackMarkChange(PropertyChangeInfo propertyChangeInfo)
	{
		float newValue = propertyChangeInfo.newValue;
		m_IsShow = newValue > 0f;
		monoData?.transInfo?.gameObject.SetActive(m_IsShow);
	}

	private void FreshPos()
	{
		if (m_IsShow)
		{
			Vector3 worldPosScreenPosWithMainCamera = GetWorldPosScreenPosWithMainCamera(socketTransform.position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(PanelRectTrans, worldPosScreenPosWithMainCamera, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
			monoData.transInfo.localPosition = localPoint;
		}
	}

	public Vector3 GetWorldPosScreenPosWithMainCamera(Vector3 worldPos)
	{
		worldPos.y += HeightOffset;
		if (!Camera.main)
		{
			return Vector3.zero;
		}
		return Camera.main.WorldToScreenPoint(worldPos);
	}

	public static Transform GetHeadTransform(Entity ownerEntity)
	{
		EntityActor entityActor = ownerEntity.GetEntityActor<IEntityActor>() as EntityActor;
		if (entityActor != null)
		{
			if (entityActor.OwnerEntity.HasTag(1003))
			{
				return entityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh("Bip001 Pelvis", 1);
			}
			if (entityActor.OwnerEntity.HasTag(1001))
			{
				return entityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh("Bip001");
			}
		}
		return null;
	}

	private void ReleaseRegister()
	{
		if (_registerHandler.HasValue)
		{
			Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(curWatchRoleEntityId);
			if (entity != null)
			{
				(entity?.GetComponent<PropertyComponent, Game>())?.UnRegisterOnValueChangeEvent(_registerHandler);
			}
			_registerHandler = null;
		}
		curWatchRoleEntityId = 0u;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<ReconnectBattleSignal>().AddListener(_onConnectionSuccess);
		PanelRectTrans = transform.GetComponent<RectTransform>();
		ReleaseRegister();
		AddLateUpdate(2);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		Signals.Get<ReconnectBattleSignal>().RemoveListener(_onConnectionSuccess);
		base.OnClose();
		ReleaseRegister();
		RemoveLateUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	private void _onConnectionSuccess(bool success)
	{
		ReleaseRegister();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBeScannedPanelController>();
		}
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudComponent : MonoBehaviour, ICacheAble
{
	public Canvas canvas;

	public CanvasGroup canvasGroup;

	public CustomVerticalLayout m_Layout;

	private Transform m_bindTransform;

	private Vector4 m_offset;

	private EntityHandle m_unitEntity;

	public int BatchIdx;

	private const float HUD_ALPHA_CHANGE_SPEED = 0.08f;

	public const float HUD_DEFAULT_DELTA_Y = 1.65f;

	public const string HUD_DEFAULT_BIND_NODE_NAME = "TopHud";

	private List<int> m_ChildHuds = new List<int>();

	private HashSet<WorldHudDefine.EHudHideReason> m_HideReason = new HashSet<WorldHudDefine.EHudHideReason>();

	private float m_CameraCullingAlpha = 1f;

	private float m_LogicAlpha = 1f;

	private bool isChildAllHide;

	private const int CULLING_TASK_FRAME_INTERVAL = 10;

	private int frameTaskRandomSeed;

	private bool erroHasLog;

	public Action<bool, int> onActiveChange;

	private List<int> m_StaticChildHuds = new List<int>();

	public float CachedScale { get; private set; }

	public int Uuid { get; private set; }

	public EntityHandle Owner => m_unitEntity;

	public bool ScaleDirty { get; private set; }

	public bool IsDisableAlphaHide { get; set; }

	public bool IsCameraCulled => m_CameraCullingAlpha <= 0f;

	public bool cacheFlag { get; set; }

	public void Reset2Cache()
	{
		isChildAllHide = false;
		BatchIdx = 0;
		onActiveChange = null;
		m_unitEntity = null;
		m_bindTransform = null;
		m_offset = Vector4.zero;
		canvasGroup.alpha = 0f;
		m_Layout.Reset2Cache();
		m_ChildHuds.Clear();
		m_StaticChildHuds.Clear();
		canvas.enabled = false;
		canvas.worldCamera = null;
		m_HideReason.Clear();
		m_CameraCullingAlpha = 0f;
		m_LogicAlpha = 0f;
		CachedScale = 1f;
		erroHasLog = false;
		IsDisableAlphaHide = false;
		ScaleDirty = false;
		Uuid = 0;
	}

	public void Initialize(EntityHandle entityHandle, int uuid)
	{
		Uuid = uuid;
		m_unitEntity = entityHandle;
		Entity entity = entityHandle.entity;
		int unitId = IdUtility.GetUnitId(entity.data);
		TDUnit value = ((unitId > 0) ? TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId) : default(TDUnit));
		AliveEntity aliveEntity = entity as AliveEntity;
		if (aliveEntity != null && value != null)
		{
			m_offset = new Vector4(value.GetBloodBarPos().get_Item(0), (value.GetBloodBarPos().get_Item(1) > 0f) ? value.GetBloodBarPos().get_Item(1) : 1.65f, value.GetBloodBarPos().get_Item(2), (value.GetBloodBarPos().Count > 3) ? value.GetBloodBarPos().get_Item(3) : 0f);
			Transform bindTransform = aliveEntity.model.GetTransform(value.bloodBarNode);
			m_bindTransform = bindTransform;
		}
		else if (aliveEntity is HomeObjectEntity)
		{
			TDHomeObject homeObjectConfig = (aliveEntity as HomeObjectEntity).homeObjectData.homeObjectConfig;
			if (homeObjectConfig != null)
			{
				m_offset = homeObjectConfig.nameHudPos;
				m_bindTransform = aliveEntity.model.transform;
			}
		}
		if (!m_bindTransform && aliveEntity is WorldEntity worldEntity)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntity.worldData.spawnerId);
			if (data != null && data.objHeight != 0f)
			{
				m_offset.y = data.objHeight;
				m_bindTransform = entity.transform.GetRawTransform();
			}
		}
		if (!m_bindTransform && aliveEntity != null)
		{
			m_bindTransform = aliveEntity.model.GetTransform("TopHud");
			if (m_bindTransform != null)
			{
				m_offset = Vector4.zero;
			}
		}
		if (!m_bindTransform)
		{
			if (m_offset == Vector4.zero)
			{
				m_offset = new Vector4(0f, 1.65f, 0f, 0f);
			}
			m_bindTransform = entity.transform.GetRawTransform();
		}
		canvas.enabled = true;
		canvas.worldCamera = CameraManager.mainCamera;
		frameTaskRandomSeed = UnityEngine.Random.Range(0, 10);
		CalculateTransform(force: true);
	}

	public void SetAttachInfo(Transform transform, Vector2 offset)
	{
		m_bindTransform = transform;
		m_offset = new Vector4(offset.x, offset.y, 0f, 0f);
	}

	public void OnAddRemoveSubHud(int hudUid, bool add = true, int siblingIdx = int.MaxValue)
	{
		if (add)
		{
			m_ChildHuds.Add(hudUid);
			AzurWorld.HUDMgr.AttachToHudComponent(hudUid, this, siblingIdx);
			AzurWorld.HUDMgr.SetVisible(hudUid, canvas.enabled, WorldHudDefine.EHudHideReason.OutOfAOI);
		}
		else
		{
			m_ChildHuds.Remove(hudUid);
			AzurWorld.HUDMgr.DetachFromHudComponent(hudUid, this);
		}
		RefreshChildAllHide();
		CalculateTransform(force: true);
		DoCulling();
		canvasGroup.alpha = GetDestAlpha();
		RefreshActive();
	}

	private void RefreshChildAllHide()
	{
		if (m_ChildHuds.Count == 0)
		{
			isChildAllHide = false;
			return;
		}
		isChildAllHide = true;
		foreach (int childHud in m_ChildHuds)
		{
			if (AzurWorld.HUDMgr.IsVisible(childHud, exceptAoi: true))
			{
				isChildAllHide = false;
				break;
			}
		}
	}

	public void OnAddRemoveStaticSubHud(int hudUid, bool add = true)
	{
		if (add)
		{
			m_StaticChildHuds.Add(hudUid);
		}
		else
		{
			m_StaticChildHuds.Remove(hudUid);
		}
	}

	public void SetVisible(bool visble, WorldHudDefine.EHudHideReason reason, bool immediately)
	{
		if (visble)
		{
			m_HideReason.Remove(reason);
		}
		else
		{
			m_HideReason.Add(reason);
		}
		if (immediately)
		{
			DoCulling();
			canvasGroup.alpha = GetDestAlpha();
			RefreshActive();
		}
	}

	private void AlphaChangeTask(float destAlpha)
	{
		float alpha = canvasGroup.alpha;
		if (alpha < destAlpha)
		{
			alpha += 0.08f;
			if (alpha > destAlpha)
			{
				alpha = destAlpha;
			}
		}
		else
		{
			alpha -= 0.08f;
			if (alpha < destAlpha)
			{
				alpha = destAlpha;
			}
		}
		if (alpha <= 0.01f)
		{
			alpha = 0.01f;
		}
		canvasGroup.alpha = alpha;
		if (m_StaticChildHuds.Count <= 0)
		{
			return;
		}
		foreach (int staticChildHud in m_StaticChildHuds)
		{
			AzurWorld.HUDMgr.SetStaticHUDAlpha(staticChildHud, alpha);
		}
	}

	private void RefreshActive()
	{
		float destAlpha = GetDestAlpha(excptLogic: true);
		float alpha = canvasGroup.alpha;
		if (destAlpha > 0f || alpha > 0.01f)
		{
			if (canvas.enabled)
			{
				return;
			}
			canvas.enabled = true;
			gameObject.layer = 16;
			foreach (int childHud in m_ChildHuds)
			{
				AzurWorld.HUDMgr.SetVisible(childHud, isShow: true, WorldHudDefine.EHudHideReason.OutOfAOI);
			}
			foreach (int staticChildHud in m_StaticChildHuds)
			{
				AzurWorld.HUDMgr.SetVisible(staticChildHud, isShow: true, WorldHudDefine.EHudHideReason.OutOfAOI);
			}
			onActiveChange?.Invoke(arg1: true, Uuid);
		}
		else
		{
			if (!canvas.enabled)
			{
				return;
			}
			canvas.enabled = false;
			foreach (int childHud2 in m_ChildHuds)
			{
				AzurWorld.HUDMgr.SetVisible(childHud2, isShow: false, WorldHudDefine.EHudHideReason.OutOfAOI);
			}
			foreach (int staticChildHud2 in m_StaticChildHuds)
			{
				AzurWorld.HUDMgr.SetVisible(staticChildHud2, isShow: false, WorldHudDefine.EHudHideReason.OutOfAOI);
			}
			onActiveChange?.Invoke(arg1: false, Uuid);
		}
	}

	private float GetDestAlpha(bool excptLogic = false)
	{
		if (IsDisableAlphaHide)
		{
			if (m_HideReason.Count != 0)
			{
				return 0f;
			}
			return 1f;
		}
		return ((m_HideReason.Count == 0) ? 1f : 0f) * (float)((!isChildAllHide) ? 1 : 0) * m_CameraCullingAlpha * (excptLogic ? 1f : m_LogicAlpha);
	}

	private float ViewPortCulling(float sqrDis, Vector3 camera2Hud)
	{
		Vector3 forward = CameraManager.mainCamera.transform.forward;
		float num = m_CameraCullingAlpha;
		if (sqrDis < 324f)
		{
			num = 1f;
		}
		else if (sqrDis > 400f)
		{
			num = 0f;
		}
		if (num > 0f)
		{
			float num2 = Vector3.Dot(forward, camera2Hud);
			float num3 = num2 * num2 / camera2Hud.sqrMagnitude;
			if (num2 < 0f || num3 < GetFrustumBoundingCosSqr())
			{
				num = 0f;
			}
		}
		return num;
	}

	private float GetFrustumBoundingCosSqr(bool useCache = false)
	{
		Camera mainCamera = CameraManager.mainCamera;
		Vector3 vector = new Vector3(0f, 0f, mainCamera.nearClipPlane);
		Vector3 vector2 = new Vector3(mainCamera.rect.xMax, mainCamera.rect.yMax, mainCamera.nearClipPlane);
		return vector.sqrMagnitude / vector2.sqrMagnitude;
	}

	public void RecalculateLayout()
	{
		m_Layout.SetSpacingScale(CachedScale);
		m_Layout.CalculateLayout();
	}

	public void ResetScaleDirty()
	{
		ScaleDirty = false;
	}

	public void DoCulling(bool force = false)
	{
		if (m_unitEntity == null || !m_unitEntity.IsValid())
		{
			return;
		}
		Vector3 position = CameraManager.mainCamera.transform.position;
		Vector3 camera2Hud = CalculatePosition() - position;
		float sqrMagnitude = camera2Hud.sqrMagnitude;
		if (m_HideReason.Count == 0)
		{
			if (!IsDisableAlphaHide)
			{
				m_CameraCullingAlpha = ViewPortCulling(sqrMagnitude, camera2Hud);
			}
			if (m_CameraCullingAlpha > 0f)
			{
				RefreshChildAllHide();
			}
		}
		RefreshActive();
	}

	public void CalculateTransform(bool force = false)
	{
		if (m_unitEntity != null && m_unitEntity.IsValid() && !(canvasGroup == null) && !(gameObject == null))
		{
			Vector3 position = CameraManager.mainCamera.transform.position;
			Vector3 vector = CalculatePosition();
			float sqrMagnitude = (vector - position).sqrMagnitude;
			if (m_CameraCullingAlpha > 0f)
			{
				m_LogicAlpha = CalculateAlpha(sqrMagnitude);
			}
			AlphaChangeTask(GetDestAlpha());
			transform.SetPosition(vector.x, vector.y, vector.z);
			if (canvasGroup.alpha != 0f || force)
			{
				DefaultCalculateTransform(sqrMagnitude, force);
			}
		}
	}

	private void DefaultCalculateTransform(float sqrDis, bool force)
	{
		Transform target = CameraManager.mainCamera.transform;
		transform.LookAtInHorizontal(target);
		float num = CalculateScale(sqrDis);
		float num2 = 0f;
		num2 = ((!(sqrDis < 25f)) ? 0.05f : 0.008f);
		bool flag = false;
		flag = ((!(CachedScale <= 0f)) ? (math.abs(num - CachedScale) / CachedScale > num2) : (num >= 0f));
		if (flag | force)
		{
			CachedScale = num;
			ScaleDirty = true;
			m_Layout.SetSpacingScale(CachedScale);
			m_Layout.CalculateLayout();
		}
	}

	private Vector3 CalculatePosition()
	{
		Vector3 vector = (m_bindTransform ? m_bindTransform.position : m_unitEntity.entity.transform.position);
		Quaternion identity = Quaternion.identity;
		Vector3 zero = Vector3.zero;
		zero.y = m_offset.y;
		Vector4 offset = m_offset;
		offset.y = 0f;
		return vector + zero + identity * offset;
	}

	private float CalculateScale(float sqrDis)
	{
		float zoomInDis = AzurWorld.HUDMgr.zoomInDis;
		float zoomOutDis = AzurWorld.HUDMgr.zoomOutDis;
		float zoomInScale = AzurWorld.HUDMgr.zoomInScale;
		float zoomOutScale = AzurWorld.HUDMgr.zoomOutScale;
		float num = 1f;
		if (sqrDis < zoomInDis)
		{
			num -= (zoomInDis - sqrDis) / zoomInDis * zoomInScale * 0.75f;
		}
		else if (sqrDis > zoomOutDis)
		{
			num += (sqrDis - zoomOutDis) / zoomOutDis * zoomOutScale * 0.25f;
		}
		return num * AzurWorld.HUDMgr.platformScale * AzurWorld.HUDMgr.GetFovCompensation();
	}

	private float CalculateAlpha(float cameraDistance)
	{
		if (cameraDistance < 4.6225004f)
		{
			if (cameraDistance > 0.5625f)
			{
				return (cameraDistance - 0.5625f) / 4.0600004f;
			}
			return 0f;
		}
		return 1f;
	}
}

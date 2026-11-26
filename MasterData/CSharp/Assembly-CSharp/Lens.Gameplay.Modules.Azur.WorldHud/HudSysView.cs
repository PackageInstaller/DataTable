using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HudSysView : HudViewHandler
{
	private const float HUD_ZOOM_IN_DISTANCE = 2.15f;

	private const float HUD_ZOOM_OUT_DISTANCE = 8f;

	protected HudComponent parent;

	protected HudSubBaseComponent subHudComp;

	private bool FirstCalculateHasDone;

	public WorldHudDefine.IUserTokenData userToken => m_DataHandler.UserToken;

	public bool IsCulled
	{
		get
		{
			if (parent != null)
			{
				return parent.IsCameraCulled;
			}
			return false;
		}
	}

	public override void OnReset()
	{
		subHudComp?.Reset2Cache();
		base.OnReset();
		subHudComp = null;
		parent = null;
		FirstCalculateHasDone = false;
	}

	public EntityHandle GetEntityOwner()
	{
		return parent?.Owner;
	}

	public void SetParent(HudComponent hudComponent)
	{
		parent = hudComponent;
	}

	public void OnAttachToParent(GameObject parentObj)
	{
		subHudComp?.OnAttachToParent(parentObj);
	}

	public void UpdateOffscreenState()
	{
		HudSubBaseComponent hudSubBaseComponent = subHudComp;
		if ((object)hudSubBaseComponent != null && hudSubBaseComponent.UpdateOffscreenState() && !(parent == null))
		{
			parent.CalculateTransform(force: true);
			CaculateTransform();
		}
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		subHudComp = gameObject.GetComponentInChildren<HudSubBaseComponent>();
		subHudComp?.Init(this);
		if (parent != null)
		{
			gameObject.transform.Reset(parent.transform);
			OnAttachToParent(parent.gameObject);
		}
	}

	public override void RefreshView()
	{
		base.RefreshView();
		subHudComp?.Refresh();
	}

	public void SetVisible(bool visible, WorldHudDefine.EHudHideReason resson = WorldHudDefine.EHudHideReason.Common)
	{
		m_DataHandler.SetVisible(visible, resson);
	}

	protected override void SetActive(bool active)
	{
		base.SetActive(active);
		parent?.RecalculateLayout();
	}

	public override void CaculateTransform()
	{
		if (!(m_gameObject == null) && !(parent == null))
		{
			float sqrMagnitude = (CameraManager.mainCamera.transform.position - parent.transform.position).sqrMagnitude;
			float scale = CalculateScale(sqrMagnitude);
			InternalCalculateTransform(scale);
		}
	}

	private void InternalCalculateTransform(float scale)
	{
		SetScale(scale, scale);
		bool flag = false;
		float num = 0.005f;
		float x = m_gameObject.transform.localScale.x;
		flag = ((!(x <= 0f)) ? (math.abs(scale - x) / x > num) : (scale >= 0f));
		if (flag || !FirstCalculateHasDone)
		{
			FirstCalculateHasDone = true;
			m_gameObject.transform.SetScale(m_Scale.x, m_Scale.y, m_Scale.y);
			parent.RecalculateLayout();
		}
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
		if (m_DataHandler.HudConfig != null)
		{
			float minScale = m_DataHandler.HudConfig.GetMinScale(num);
			num = math.max(num, minScale);
			float maxScale = m_DataHandler.HudConfig.GetMaxScale(num);
			num = math.min(num, maxScale);
		}
		num = math.min(num, 3f);
		num = math.max(num, 0f);
		return num * AzurWorld.HUDMgr.platformScale * AzurWorld.HUDMgr.GetFovCompensation();
	}
}

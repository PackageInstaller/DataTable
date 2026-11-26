using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class RogueTransferView : HudSysView
{
	private bool m_firstCalculateHasDone;

	public override void OnReset()
	{
		base.OnReset();
		m_firstCalculateHasDone = false;
	}

	public override void CaculateTransform()
	{
		if (!(m_gameObject == null))
		{
			float sqrMagnitude = (CameraManager.mainCamera.transform.position - m_gameObject.transform.position).sqrMagnitude;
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
		if (flag || !m_firstCalculateHasDone)
		{
			m_firstCalculateHasDone = true;
			m_gameObject.transform.SetScale(m_Scale.x, m_Scale.y, 1f);
			if (m_RectTransform != null && m_NativeSize != Vector2.zero)
			{
				m_RectTransform.sizeDelta = m_NativeSize * m_Scale;
			}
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
		float num2 = AzurWorld.HUDMgr.platformScale;
		float num3 = 0f;
		if (sqrDis < zoomInDis)
		{
			num -= (zoomInDis - sqrDis) / zoomInDis * zoomInScale * 0.75f;
		}
		if (sqrDis > zoomOutDis)
		{
			num += (sqrDis - zoomOutDis) / zoomOutDis * zoomOutScale * 0.25f;
		}
		else
		{
			float t = Mathf.Clamp01((sqrDis - num3) / (zoomOutDis - num3));
			num2 = Mathf.Lerp(0.5f, 0.8f, t);
		}
		if (m_DataHandler.HudConfig != null)
		{
			float minScale = m_DataHandler.HudConfig.GetMinScale(num);
			num = math.max(num, minScale);
			float maxScale = m_DataHandler.HudConfig.GetMaxScale(num);
			num = math.min(num, maxScale);
		}
		num = math.min(num, 10000f);
		num = math.max(num, 0f);
		return num * num2;
	}
}

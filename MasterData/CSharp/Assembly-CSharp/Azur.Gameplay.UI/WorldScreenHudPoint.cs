using System;
using Azur.Gameplay.WorldScreenHud;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class WorldScreenHudPoint : MonoBehaviour
{
	[SerializeField]
	private RectTransform m_DirectTrans;

	[SerializeField]
	private TextMeshProUGUI m_Text;

	private float m_JudgeWidth;

	private float m_JudgeHeight;

	private float m_ShowHeight;

	private int m_Distance = -1;

	private bool autoUpdate;

	private RectTransform canvasTrans;

	private ScreenHudEntityBase m_HudEntity;

	private CanvasGroup _canvasGroup;

	public void Init()
	{
		m_JudgeWidth = (float)Screen.width * 0.65f / 2f;
		m_JudgeHeight = (float)Screen.height * 0.8f / 2f;
		float num = math.min((float)Screen.width / 1920f, (float)Screen.height / 1080f);
		float num2 = (float)Screen.height / num;
		m_ShowHeight = num2 * 0.8f / 2f;
		m_Distance = -1;
	}

	public void Init(RectTransform trans, ScreenHudEntityBase hudEntity, bool isAutoUpdate = false)
	{
		m_JudgeWidth = (float)Screen.width * 0.65f / 2f;
		m_JudgeHeight = (float)Screen.height * 0.8f / 2f;
		float num = math.min((float)Screen.width / 1920f, (float)Screen.height / 1080f);
		float num2 = (float)Screen.height / num;
		m_ShowHeight = num2 * 0.8f / 2f;
		m_Distance = -1;
		autoUpdate = isAutoUpdate;
		canvasTrans = trans;
		m_HudEntity = hudEntity;
		_canvasGroup = transform.GetComponent<CanvasGroup>();
	}

	public void RefreshTargetPos(float x, float y, float z, RectTransform canvasTrans, float minDistance)
	{
		Vector3 targetPos = new Vector3(x, y, z);
		RefreshDistance(targetPos, minDistance);
		if (gameObject.activeSelf)
		{
			RefreshSelfPos(targetPos, canvasTrans);
		}
	}

	public void RefreshTargetPos(ScreenHudEntityBase hudEntity, RectTransform canvasTrans)
	{
		Vector3 trackPosition = hudEntity.GetTrackPosition();
		RefreshDistance(trackPosition, 0f);
		if (gameObject.activeSelf)
		{
			RefreshSelfPos(trackPosition, canvasTrans);
		}
	}

	private void LateUpdate()
	{
		if (autoUpdate && canvasTrans != null && m_HudEntity.isVisible && gameObject.activeSelf)
		{
			RefreshTargetPos(m_HudEntity, canvasTrans);
			if ((bool)_canvasGroup && _canvasGroup.alpha < 1f)
			{
				_canvasGroup.alpha = 1f;
			}
		}
	}

	private void RefreshSelfPos(Vector3 targetPos, RectTransform canvasTrans)
	{
		Transform transform = CameraManager.mainCamera.transform;
		Vector3 up = Vector3.up;
		Vector3 vector = targetPos - transform.position;
		Vector3 normalized = Vector3.ProjectOnPlane(targetPos - transform.position, up).normalized;
		Vector3 forward = transform.forward;
		Vector3 normalized2 = Vector3.ProjectOnPlane(forward, up).normalized;
		if (math.clamp(Vector3.Dot(normalized, normalized2), -1f, 1f) > 0f)
		{
			Vector3 vector2 = CameraManager.mainCamera.WorldToScreenPoint(targetPos);
			if (!JudgeIsOutScreen(vector2, m_JudgeWidth, m_JudgeHeight))
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTrans, vector2, CameraManager.uiCamera, out var localPoint);
				base.transform.localPosition = localPoint;
				if (m_DirectTrans.gameObject.activeSelf)
				{
					m_DirectTrans.gameObject.SetActive(value: false);
				}
				return;
			}
		}
		Vector3 up2 = transform.up;
		float x = transform.eulerAngles.x;
		Vector3 vector3;
		if (x > 89f && x <= 90f)
		{
			Vector3 normalized3 = Vector3.ProjectOnPlane(up2, up).normalized;
			vector3 = Vector3.Cross(normalized, normalized3);
		}
		else
		{
			vector3 = Vector3.Cross(normalized, normalized2);
		}
		Vector3 normalized4 = Vector3.ProjectOnPlane(vector - forward, forward).normalized;
		float num = math.acos(math.clamp(Vector3.Dot(up2, normalized4), -1f, 1f)) * (180f / MathF.PI);
		float x2 = math.tan(num * (MathF.PI / 180f));
		x2 = math.abs(x2);
		float num2 = m_JudgeWidth * m_JudgeHeight * math.sqrt(1f / (m_JudgeWidth * m_JudgeWidth + m_JudgeHeight * m_JudgeHeight * x2 * x2));
		float num3 = num2 * x2;
		if (num == 0f)
		{
			num2 = m_ShowHeight;
		}
		else if (num > 90f)
		{
			num2 = 0f - num2;
		}
		if (vector3.y > 0f)
		{
			num3 = 0f - num3;
		}
		num3 += (float)(Screen.width / 2);
		num2 += (float)(Screen.height / 2);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTrans, new Vector2(num3, num2), CameraManager.uiCamera, out var localPoint2);
		base.transform.localPosition = localPoint2;
		if (!m_DirectTrans.gameObject.activeSelf)
		{
			m_DirectTrans.gameObject.SetActive(value: true);
		}
		Vector3 localEulerAngles = new Vector3(180f, 0f, num);
		if (vector3.y > 0f)
		{
			localEulerAngles.z = 0f - localEulerAngles.z;
		}
		m_DirectTrans.localEulerAngles = localEulerAngles;
	}

	private void RefreshDistance(Vector3 targetPos, float minDistance)
	{
		if (EntityManager.ControllingEntity == null)
		{
			return;
		}
		float num = Vector3.Distance(EntityManager.ControllingEntity.entity.data.GetPosition(), targetPos);
		if (minDistance > 0f && num < minDistance)
		{
			gameObject.SetActive(value: false);
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		int num2 = (int)math.floor(num);
		if (m_Distance != num2)
		{
			m_Distance = num2;
			if ((bool)m_Text)
			{
				m_Text.text = num2.ToString();
			}
		}
	}

	private bool JudgeIsOutScreen(Vector3 screenPoint, float judgeWidth, float judgeHeight)
	{
		int width = Screen.width;
		int height = Screen.height;
		if (screenPoint.x > (float)width || screenPoint.x < 0f || screenPoint.y > (float)height || screenPoint.y < 0f)
		{
			return true;
		}
		float num = screenPoint.x - (float)(width / 2);
		float num2 = screenPoint.y - (float)(height / 2);
		return num * num / (judgeWidth * judgeWidth) + num2 * num2 / (judgeHeight * judgeHeight) > 1f;
	}
}

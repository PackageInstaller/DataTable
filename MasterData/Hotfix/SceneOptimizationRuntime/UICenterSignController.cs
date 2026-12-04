using System;
using UnityEngine;
using UnityEngine.UI;

public class UICenterSignController : MonoBehaviour
{
	private RectTransform m_ThisTrans;

	private float m_TargetRotateAngle;

	public bool m_EnableSetAngle;

	[SerializeField]
	private float m_CurrentSectorAngle;

	private Vector2 m_CurrentCenter;

	private Material m_Material;

	public CanvasGroup CanvasGroup;

	public bool Sleep;

	private readonly int m_SectorAngleID = Shader.PropertyToID("_Angle");

	private readonly int m_CenterAndRotationID = Shader.PropertyToID("_CenterAndRotation");

	private Vector4 m_CenterAndRotation;

	public void SetDirection(Vector3 playerForward, Vector3 targetDirection)
	{
		Vector2 vector = new Vector2(playerForward.x, playerForward.z);
		Vector2 to = new Vector2(targetDirection.x, targetDirection.z);
		m_TargetRotateAngle = Vector2.SignedAngle(vector, to);
		m_ThisTrans.localEulerAngles = new Vector3(0f, 0f, m_TargetRotateAngle);
		float x = Mathf.Cos((90f + m_TargetRotateAngle) * (MathF.PI / 180f));
		Vector2 vector2 = new Vector2(x, Mathf.Sin((90f + m_TargetRotateAngle) * (MathF.PI / 180f)));
		m_CenterAndRotation.z = vector2.x;
		m_CenterAndRotation.w = vector2.y;
		m_Material.SetVector(m_CenterAndRotationID, m_CenterAndRotation);
	}

	private void Awake()
	{
		Sleep = false;
		m_ThisTrans = (RectTransform)transform;
		m_Material = GetComponentInChildren<Image>().material;
		RectTransform rectTransform = (RectTransform)transform;
		m_CurrentCenter = (rectTransform.anchorMin + rectTransform.anchorMax) * 0.5f;
		m_CurrentCenter += rectTransform.anchoredPosition / new Vector2(Screen.width, Screen.height);
		m_CenterAndRotation = new Vector4(m_CurrentCenter.x, m_CurrentCenter.y, 0f, 1f);
		m_Material.SetVector(m_CenterAndRotationID, m_CenterAndRotation);
	}

	private void Update()
	{
		if (!Sleep)
		{
			if (m_EnableSetAngle)
			{
				m_Material.SetFloat(m_SectorAngleID, m_CurrentSectorAngle);
			}
			RectTransform rectTransform = (RectTransform)transform;
			Vector2 vector = (rectTransform.anchorMin + rectTransform.anchorMax) * 0.5f;
			vector += rectTransform.anchoredPosition / new Vector2(Screen.width, Screen.height);
			if (m_CurrentCenter != vector)
			{
				m_CurrentCenter = vector;
				m_CenterAndRotation.x = m_CurrentCenter.x;
				m_CenterAndRotation.y = m_CurrentCenter.y;
				m_Material.SetVector(m_CenterAndRotationID, m_CenterAndRotation);
			}
		}
	}

	public void ToggleSleep(bool value)
	{
		Sleep = value;
	}
}

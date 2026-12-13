using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCTagItemUIController : UIControllerBase
{
	private Transform m_sceneCameraTrans;

	private Vector3 m_sceneCameraWorldPos;

	private Quaternion m_sceneCameraRotation;

	private UnRealSea3DBLZCSceneItemController m_sceneItem;

	private RectTransform m_parentRect;

	private RectTransform m_rectTransform;

	public void SetBindSceneItem(UnRealSea3DBLZCSceneItemController _1)
	{
		m_sceneItem = _1;
		m_sceneCameraTrans = m_sceneItem.LayerCamera.transform;
		m_parentRect = transform.parent.GetComponent<RectTransform>();
		m_rectTransform = GetComponent<RectTransform>();
	}

	public void UpdatePosition()
	{
		Vector3 vector = m_sceneItem.LayerCamera.WorldToScreenPoint(m_sceneItem.TagRootPosition);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		Vector2 localPoint = Vector2.zero;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentRect, vector, uiSceneGroup1Camera, out localPoint);
		m_rectTransform.anchoredPosition = localPoint;
		m_sceneCameraWorldPos = m_sceneCameraTrans.position;
		m_sceneCameraRotation = m_sceneCameraTrans.rotation;
	}

	public bool IsCameraChanged()
	{
		float num = Mathf.Abs(m_sceneCameraWorldPos.x - m_sceneCameraTrans.position.x) + Mathf.Abs(m_sceneCameraWorldPos.y - m_sceneCameraTrans.position.y) + Mathf.Abs(m_sceneCameraWorldPos.z - m_sceneCameraTrans.position.z);
		float num2 = Quaternion.Dot(m_sceneCameraRotation, m_sceneCameraTrans.rotation);
		if (!(num > 0.025f))
		{
			return num2 < 0.99f;
		}
		return true;
	}
}

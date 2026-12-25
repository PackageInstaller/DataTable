using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

public class CampCameraSetting : MonoBehaviour
{
	[Header("最远位置相机转动参数")]
	[Range(0f, 3f)]
	public float m_offsetUp = 0.6f;

	[Range(0f, 3f)]
	public float m_offsetDown = 0.6f;

	[Range(0f, 3f)]
	public float m_offsetLeft = 1f;

	[Range(0f, 3f)]
	public float m_offsetRight = 1f;

	[Range(0f, 1f)]
	public float m_zoomAffectOffsetPercent = 0.5f;

	[Header("")]
	[Range(0f, 0.6f)]
	public float m_manualMoveSpeedFactor = 0.15f;

	[Range(1f, 10f)]
	public float m_manualZoomSpeedFactor = 1f;

	[Header("拖动屏幕归位总时间")]
	[Range(0f, 3f)]
	public float m_resetPositionTotalTime = 1.5f;

	[Header("默认相机Zoom百分比")]
	[Range(0f, 1f)]
	public float m_defaultZoomPercent = 0.32f;

	[Header("Zoom动画总时间（归位时使用）")]
	[Range(0f, 5f)]
	public float m_smoothZoomTotalTime = 2f;

	[Header("虚拟相机看向的点")]
	public Transform m_virtualCameraLookAt;

	[Header("虚拟相机运动的轨迹")]
	public CinemachineSmoothPath m_cinemachineSmoothPath;

	[Header("下面是测试数据")]
	public bool m_forceUpdate;

	public float m_curManualMoveSpeedFactor;

	public void Awake()
	{
		if (m_virtualCameraLookAt == null)
		{
			GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "Aim");
			if (gameObject != null)
			{
				m_virtualCameraLookAt = gameObject.transform;
			}
		}
		if (m_cinemachineSmoothPath == null)
		{
			m_cinemachineSmoothPath = transform.GetComponentInChildren<CinemachineSmoothPath>();
		}
	}
}

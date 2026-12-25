using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

public class HomeCampCameraSetting : MonoBehaviour
{
	[Header("背景宽度")]
	public float BackgroundWidth = 180f;

	[Header("背景高度")]
	public float BackgroundHeight = 180f;

	[Header("背景x的偏移")]
	public float BackgroundOffsetX;

	[Header("背景Y的偏移")]
	public float BackgroundOffsetY;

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

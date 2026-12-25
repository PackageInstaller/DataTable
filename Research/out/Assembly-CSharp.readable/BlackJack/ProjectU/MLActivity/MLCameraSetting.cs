using UnityEngine;

namespace BlackJack.ProjectU.MLActivity;

public class MLCameraSetting : MonoBehaviour
{
	[Header("")]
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

	public float m_minX = -50f;

	public float m_maxX = 50f;

	public float m_moveSpeedFactor = 0.25f;

	public float MaxMarginSpace = 10f;

	public float MinMarginSpace = 5f;

	public void Awake()
	{
	}
}

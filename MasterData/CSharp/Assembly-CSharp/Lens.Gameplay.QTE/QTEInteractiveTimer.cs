using UnityEngine;

namespace Lens.Gameplay.QTE;

internal sealed class QTEInteractiveTimer
{
	private const int ProtectedVisibleFrames = 2;

	private const float MinVisibleGraceTime = 0.15f;

	private const float MaxChargedFrameDelta = 0.05f;

	private float m_VisibleRealTime;

	private int m_VisibleFrameCount;

	private Canvas m_VisibleCanvas;

	public float ElapsedTime { get; private set; }

	public float VisualElapsedTime { get; private set; }

	public void Reset()
	{
		ElapsedTime = 0f;
		VisualElapsedTime = 0f;
		m_VisibleRealTime = 0f;
		m_VisibleFrameCount = 0;
		m_VisibleCanvas = null;
	}

	public float Tick(float realDelta, RectTransform qteRoot)
	{
		float num = CalculateCountdownDelta(realDelta, qteRoot);
		float num2 = ((num > 0f) ? Mathf.Min(num, 0.05f) : 0f);
		ElapsedTime += num;
		VisualElapsedTime += num2;
		return num2;
	}

	private float CalculateCountdownDelta(float realDelta, RectTransform qteRoot)
	{
		if (!IsQteInteractableVisible(qteRoot))
		{
			return 0f;
		}
		m_VisibleFrameCount++;
		m_VisibleRealTime += realDelta;
		if (m_VisibleFrameCount <= 2)
		{
			return 0f;
		}
		if (m_VisibleRealTime < 0.15f)
		{
			return 0f;
		}
		return realDelta;
	}

	private bool IsQteInteractableVisible(RectTransform qteRoot)
	{
		if (qteRoot == null || !qteRoot.gameObject.activeInHierarchy)
		{
			return false;
		}
		Rect rect = qteRoot.rect;
		if (rect.width <= 1f || rect.height <= 1f)
		{
			return false;
		}
		Canvas visibleCanvas = GetVisibleCanvas(qteRoot);
		if (visibleCanvas == null || !visibleCanvas.enabled)
		{
			return false;
		}
		if (visibleCanvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Camera worldCamera = visibleCanvas.worldCamera;
			if (worldCamera == null || !worldCamera.isActiveAndEnabled)
			{
				return false;
			}
			int num = 1 << qteRoot.gameObject.layer;
			if ((worldCamera.cullingMask & num) == 0)
			{
				return false;
			}
		}
		return true;
	}

	private Canvas GetVisibleCanvas(RectTransform qteRoot)
	{
		if (m_VisibleCanvas == null)
		{
			m_VisibleCanvas = qteRoot.GetComponentInParent<Canvas>();
		}
		return m_VisibleCanvas;
	}
}

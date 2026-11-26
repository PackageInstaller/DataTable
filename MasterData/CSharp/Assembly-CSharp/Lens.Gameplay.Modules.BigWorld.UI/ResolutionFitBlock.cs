using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class ResolutionFitBlock : MonoBehaviour, IBlock
{
	private static RectTransform m_pageRootRect;

	private static float m_resolutionWidth = 1920f;

	private static float m_resolutionHeight = 1080f;

	private static ResolutionFitBlock m_ins;

	public RectTransform re;

	private static void InitParentCanvas()
	{
		if (m_ins.GetComponentInParent<Canvas>() != null)
		{
			m_pageRootRect = m_ins.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			m_resolutionWidth = m_pageRootRect.sizeDelta.x;
			m_resolutionHeight = m_pageRootRect.sizeDelta.y;
		}
	}

	public static float GetResolutionWidth()
	{
		if (m_pageRootRect == null)
		{
			InitParentCanvas();
		}
		return m_resolutionWidth;
	}

	public static float GetResolutionHeight()
	{
		if (m_pageRootRect == null)
		{
			InitParentCanvas();
		}
		return m_resolutionHeight;
	}

	public void Initialize()
	{
		m_ins = this;
	}

	public void OnStart()
	{
		m_ins = this;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		m_pageRootRect = null;
	}

	public void Dispose()
	{
	}
}

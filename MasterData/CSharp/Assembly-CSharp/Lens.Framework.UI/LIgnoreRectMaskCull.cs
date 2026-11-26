using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(Graphic))]
public class LIgnoreRectMaskCull : MonoBehaviour
{
	private Graphic m_graphic;

	private void Awake()
	{
		m_graphic = GetComponent<Graphic>();
	}

	private void OnEnable()
	{
		Canvas.willRenderCanvases += OnWillRenderCanvases;
	}

	private void OnDisable()
	{
		Canvas.willRenderCanvases -= OnWillRenderCanvases;
	}

	private void OnWillRenderCanvases()
	{
		if (m_graphic != null && m_graphic.canvasRenderer != null && m_graphic.canvasRenderer.cull)
		{
			m_graphic.canvasRenderer.cull = false;
		}
	}
}

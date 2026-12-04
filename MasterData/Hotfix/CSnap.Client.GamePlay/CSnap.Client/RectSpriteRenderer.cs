using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(SpriteRenderer))]
[DisallowMultipleComponent]
public class RectSpriteRenderer : MonoBehaviour
{
	private RectTransform m_rectTransform;

	private SpriteRenderer m_spriteRenderer;

	private void Reset()
	{
		Init();
		m_rectTransform.sizeDelta = m_spriteRenderer.size;
	}

	private void Awake()
	{
		Init();
	}

	private void OnRectTransformDimensionsChange()
	{
		Init();
		SetSize(m_rectTransform.rect.size);
	}

	private void Init()
	{
		if (m_rectTransform == null)
		{
			m_rectTransform = GetComponent<RectTransform>();
			m_spriteRenderer = GetComponent<SpriteRenderer>();
		}
	}

	private void SetSize(Vector2 size)
	{
		m_spriteRenderer.size = size;
	}
}

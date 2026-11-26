using UnityEngine;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class LRectTransformSimulator : MonoBehaviour
{
	public RectTransform rectTransform;

	public Vector2 baseSize = new Vector2(1920f, 1080f);

	public float baseScale = 1f;

	private Vector2 m_scaleModifier = Vector2.one;

	private void OnEnable()
	{
		if (!rectTransform)
		{
			rectTransform = transform as RectTransform;
		}
	}

	private void Update()
	{
		if ((bool)rectTransform)
		{
			UpdateScaleModifier();
			Vector3 localScale = rectTransform.localScale;
			Vector2 vector = baseScale * m_scaleModifier;
			rectTransform.localScale = new Vector3(vector.x, vector.y, localScale.z);
		}
	}

	private void UpdateScaleModifier()
	{
		if (!rectTransform)
		{
			m_scaleModifier = Vector2.one;
			return;
		}
		Vector2 size = rectTransform.rect.size;
		m_scaleModifier = new Vector2(size.x / baseSize.x, size.y / baseSize.y);
	}
}

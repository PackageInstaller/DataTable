using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LWorldPositionFollow : MonoBehaviour
{
	private RectTransform m_rectTransform;

	private RectTransform m_parentTransform;

	private Canvas m_canvas;

	private Camera m_camera;

	public Transform target;

	public Camera cameraOfTarget;

	[Tooltip("If the renderTarget of the cameraOfTarget is a renderTexture, please set this to the rectTransform which render the renderTexture.")]
	public Graphic renderTextureRenderer;

	private void Awake()
	{
		m_rectTransform = transform as RectTransform;
		m_parentTransform = transform.parent as RectTransform;
		m_canvas = GetComponentInParent<Canvas>();
		if ((bool)m_canvas)
		{
			m_camera = m_canvas.worldCamera;
		}
	}

	private void Update()
	{
		UpdateFollow();
	}

	public void SetTarget(Transform targetTransform)
	{
		target = targetTransform;
		UpdateFollow();
	}

	public void SetTarget(Transform targetTransform, Camera camOfTarget, Graphic rtRenderer = null)
	{
		target = targetTransform;
		cameraOfTarget = camOfTarget;
		renderTextureRenderer = rtRenderer;
		UpdateFollow();
	}

	private void UpdateFollow()
	{
		if (m_rectTransform == null || m_parentTransform == null || target == null)
		{
			return;
		}
		Vector3 vector;
		if ((bool)cameraOfTarget)
		{
			vector = cameraOfTarget.WorldToScreenPoint(target.position);
			if ((bool)cameraOfTarget.targetTexture && (bool)renderTextureRenderer)
			{
				RenderTexture targetTexture = cameraOfTarget.targetTexture;
				Vector2 vector2 = new Vector2(vector.x / (float)targetTexture.width, vector.y / (float)targetTexture.height);
				Vector2 size = renderTextureRenderer.rectTransform.rect.size;
				Vector2 vector3 = new Vector2(size.x * (vector2.x - 0.5f), size.y * (vector2.y - 0.5f));
				vector = m_camera.WorldToScreenPoint(renderTextureRenderer.rectTransform.localToWorldMatrix.MultiplyPoint3x4(vector3));
			}
		}
		else
		{
			vector = m_camera.WorldToScreenPoint(target.position);
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector, m_camera, out var localPoint))
		{
			m_rectTransform.anchoredPosition = localPoint;
		}
	}
}

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIFinalMaskController : MonoBehaviour
{
	private RectTransform m_TargetTrans;

	private Material m_Material;

	private Image m_ImageComponent;

	private static readonly int m_MaskRectID = Shader.PropertyToID("_MaskRect");

	private void Awake()
	{
		m_TargetTrans = (RectTransform)transform.GetChild(0).transform;
		if (m_TargetTrans != null)
		{
			m_TargetTrans.gameObject.SetActive(value: false);
		}
		m_ImageComponent = GetComponent<Image>();
		m_Material = m_ImageComponent.material;
		((RectTransform)transform).anchorMin = Vector2.zero;
		((RectTransform)transform).anchorMax = Vector2.one;
		((RectTransform)transform).anchoredPosition = Vector2.zero;
		((RectTransform)transform).sizeDelta = Vector2.zero;
		Shader shader = Shader.Find("UI/FinalMask");
		if (m_Material == null || m_Material.shader != shader)
		{
			m_Material = new Material(shader);
			m_ImageComponent.material = m_Material;
		}
	}

	public void EnableRectFinalMask(Vector4 rect)
	{
		rect.z += rect.x;
		rect.w += rect.y;
		SetMaskType(isSphere: false);
		m_Material.SetVector(m_MaskRectID, rect);
	}

	public void EnableSphereFinalMask(Vector2 center, float radius)
	{
		Vector4 value = new Vector4(center.x, center.y, radius, 0f);
		SetMaskType(isSphere: true);
		m_Material.SetVector(m_MaskRectID, value);
	}

	[ContextMenu("EnableRectFinalMask")]
	public void EnableRectFinalMask()
	{
		EnableRectFinalMask(new Vector4(m_TargetTrans.anchoredPosition.x, m_TargetTrans.anchoredPosition.y, m_TargetTrans.rect.width, m_TargetTrans.rect.height));
	}

	[ContextMenu("EnableSphereFinalMask")]
	public void EnableSphereFinalMask(float radius)
	{
		EnableSphereFinalMask(m_TargetTrans.anchoredPosition, radius);
	}

	private void SetMaskType(bool isSphere)
	{
		if (isSphere)
		{
			m_Material.EnableKeyword("_SPHERE_TYPE");
		}
		else
		{
			m_Material.DisableKeyword("_SPHERE_TYPE");
		}
	}
}

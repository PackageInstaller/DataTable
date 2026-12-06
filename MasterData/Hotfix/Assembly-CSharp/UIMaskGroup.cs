using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(Graphic))]
public class UIMaskGroup : MonoBehaviour
{
	[Range(100f, 200f)]
	public int maskID = 100;

	private int lastMaskID;

	private Graphic m_Graphic;

	private Material m_Material;

	private void Awake()
	{
		m_Graphic = GetComponent<Graphic>();
		if (m_Graphic != null)
		{
			initMask();
		}
	}

	private void initMask()
	{
		if (m_Material == null)
		{
			m_Material = new Material(Shader.Find("VN/UI/Mask"));
			m_Material.name = "MaskGroup";
		}
		if (m_Material != null)
		{
			m_Material.SetFloat("_StencilComp", 8f);
			m_Material.SetFloat("_StencilOp", 2f);
			m_Material.SetFloat("_Stencil", maskID);
			m_Graphic.material = m_Material;
			lastMaskID = maskID;
		}
	}

	private void updateMaskValue()
	{
		if (m_Material != null)
		{
			m_Material.SetFloat("_Stencil", maskID);
			lastMaskID = maskID;
		}
	}

	private void Update()
	{
		if (maskID != lastMaskID)
		{
			updateMaskValue();
		}
	}
}

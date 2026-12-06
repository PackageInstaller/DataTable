using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(Graphic))]
public class UIMaskItem : MonoBehaviour
{
	private Graphic m_Graphic;

	private Material m_DefaultMaterial;

	private Material m_InstanceMaterial;

	private int stencilRefValue;

	public UIMaskGroup maskGroup;

	private void Awake()
	{
		m_Graphic = GetComponent<Graphic>();
		if (m_Graphic != null && m_InstanceMaterial == null)
		{
			m_DefaultMaterial = GetComponent<Graphic>().defaultMaterial;
			if (m_DefaultMaterial != null)
			{
				m_InstanceMaterial = Object.Instantiate(m_DefaultMaterial);
				m_InstanceMaterial.SetFloat("_StencilComp", 3f);
				m_Graphic.material = m_InstanceMaterial;
			}
		}
		setStencil();
	}

	private void setStencil()
	{
		if (m_InstanceMaterial != null && maskGroup != null && maskGroup.maskID != stencilRefValue)
		{
			stencilRefValue = maskGroup.maskID;
			m_InstanceMaterial.SetFloat("_Stencil", stencilRefValue);
		}
	}

	private void resetStencil()
	{
		if (m_Graphic != null && m_DefaultMaterial != null)
		{
			m_Graphic.material = m_DefaultMaterial;
			m_DefaultMaterial.SetFloat("_StencilComp", 8f);
			m_DefaultMaterial.SetFloat("_Stencil", 0f);
		}
	}

	private void OnDestroy()
	{
		resetStencil();
	}

	private void Update()
	{
		setStencil();
	}
}

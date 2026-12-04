using UnityEngine;

public class PushCoverEffectController : MonoBehaviour
{
	private Material m_Material;

	private int m_EmissionColorID = Shader.PropertyToID("_EmissionColor");

	public int ShaderMaterialIndex;

	public Color PickUpColor = Color.blue;

	public Color DropDownColor = Color.red;

	public void Start()
	{
		m_Material = GetComponent<MeshRenderer>().materials[ShaderMaterialIndex];
	}

	public void SetEmissionColorState(bool _isPickUp)
	{
		m_Material.SetColor(m_EmissionColorID, _isPickUp ? PickUpColor : DropDownColor);
	}
}

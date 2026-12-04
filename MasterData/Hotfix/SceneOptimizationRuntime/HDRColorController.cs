using UnityEngine;

[ExecuteAlways]
public class HDRColorController : MonoBehaviour
{
	public static int m_BaseColorID = Shader.PropertyToID("_MainColor");

	public Material m_Material;

	public Vector4 m_Color;

	public bool m_StartWriteColor;

	private void Update()
	{
		if (m_StartWriteColor)
		{
			m_Material.SetColor(m_BaseColorID, m_Color);
		}
	}
}

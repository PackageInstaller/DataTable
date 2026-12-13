using UnityEngine;

public class GrassVariableAutoSet : MonoBehaviour
{
	private int m_number;

	private Renderer[] m_materials;

	public float m_swingOffsetMin = 0.1f;

	public float m_swingOffsetMax = 0.8f;

	public float m_swingSpeedMin = 0.4f;

	public float m_swingSpeedMax = 1.7f;

	public int m_hideIndex;

	public bool m_isHide;

	public bool m_isNeedUpdate;

	public void Start()
	{
		m_materials = GetComponentsInChildren<Renderer>();
	}

	public void Update()
	{
		if (!m_isNeedUpdate)
		{
			return;
		}
		Renderer[] materials = m_materials;
		foreach (Renderer renderer in materials)
		{
			if (renderer.materials != null)
			{
				m_number++;
				renderer.material.SetFloat("SwingFrequency", (m_number % 2 == 0) ? m_swingOffsetMin : m_swingOffsetMax);
				renderer.material.SetFloat("SwingSpeed", (m_number % 2 == 0) ? m_swingSpeedMin : m_swingSpeedMax);
				renderer.material.SetFloat("RootHeight", renderer.transform.position.y);
				if (m_number % 2 == m_hideIndex)
				{
					renderer.gameObject.SetActive(!m_isHide);
				}
			}
		}
		m_number -= m_materials.Length;
	}
}

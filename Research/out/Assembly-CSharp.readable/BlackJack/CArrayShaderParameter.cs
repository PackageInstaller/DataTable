using UnityEngine;

namespace BlackJack;

public class CArrayShaderParameter
{
	public Vector4[] m_value;

	private int m_id;

	public CArrayShaderParameter(string p1, int p2)
	{
		m_value = new Vector4[p2];
		m_id = Shader.PropertyToID(p1);
	}

	public void UpdateShaderParameter()
	{
		Shader.SetGlobalVectorArray(m_id, m_value);
	}
}

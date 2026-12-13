using UnityEngine;

namespace BlackJack;

public class CArrayShaderParameter
{
	public Vector4[] m_value;

	private int m_id;

	public CArrayShaderParameter(string _1, int _1)
	{
		m_value = new Vector4[_1];
		m_id = Shader.PropertyToID(_1);
	}

	public void UpdateShaderParameter()
	{
		Shader.SetGlobalVectorArray(m_id, m_value);
	}
}

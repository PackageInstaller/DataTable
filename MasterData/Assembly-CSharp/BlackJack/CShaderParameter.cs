using UnityEngine;

namespace BlackJack;

public class CShaderParameter
{
	public Vector4 m_value = Vector4.zero;

	private int m_id = -1;

	private CArrayShaderParameter m_arrayShaderParameter;

	private int m_arrayIndex = -1;

	public CShaderParameter(string p1)
	{
		m_id = Shader.PropertyToID(p1);
	}

	public CShaderParameter(CArrayShaderParameter p1 = null, int p2 = -1)
	{
		m_arrayShaderParameter = p1;
		m_arrayIndex = p2;
	}

	public void UpdateShaderParameter()
	{
		if (-1 == m_id)
		{
			if (m_arrayShaderParameter != null)
			{
				m_arrayShaderParameter.m_value[m_arrayIndex] = m_value;
			}
		}
		else
		{
			Shader.SetGlobalVector(m_id, m_value);
		}
	}
}

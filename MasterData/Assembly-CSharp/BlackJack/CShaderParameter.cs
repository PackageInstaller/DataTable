using UnityEngine;

namespace BlackJack;

public class CShaderParameter
{
	public Vector4 m_value = Vector4.zero;

	private int m_id = -1;

	private CArrayShaderParameter m_arrayShaderParameter;

	private int m_arrayIndex = -1;

	public CShaderParameter(string _1)
	{
		m_id = Shader.PropertyToID(_1);
	}

	public CShaderParameter(CArrayShaderParameter _1 = null, int _1 = -1)
	{
		m_arrayShaderParameter = _1;
		m_arrayIndex = _1;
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

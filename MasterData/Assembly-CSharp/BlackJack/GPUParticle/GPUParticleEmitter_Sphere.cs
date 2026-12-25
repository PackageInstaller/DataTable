using UnityEngine;

namespace BlackJack.GPUParticle;

public class GPUParticleEmitter_Sphere : GPUParticleEmitter_Area
{
	protected override void _InitParticlePosition(GPUParticle p1)
	{
		float num = Random.Range(0f - m_axisAlignedSize.x, m_axisAlignedSize.x);
		float num2 = Random.Range(0f - m_axisAlignedSize.y, m_axisAlignedSize.y) * (1f - num * num / (m_axisAlignedSize.x * m_axisAlignedSize.x));
		float z = Random.Range(0f - m_axisAlignedSize.z, m_axisAlignedSize.z) * (1f - num * num / (m_axisAlignedSize.x * m_axisAlignedSize.x) - num2 * num2 / (m_axisAlignedSize.y * m_axisAlignedSize.y));
		p1.m_position = gameObject.transform.localPosition + new Vector3(num, num2, z);
	}
}

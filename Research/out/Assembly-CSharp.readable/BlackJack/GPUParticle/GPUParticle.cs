using UnityEngine;

namespace BlackJack.GPUParticle;

public class GPUParticle
{
	public Vector3 m_position;

	public Vector3 m_direction;

	public float m_velocity;

	public float m_selfRotation;

	public float m_selfRotateSpeed;

	public float m_timeToLive;

	public float m_bornTime;

	public Vector2 m_scale;

	public Vector2 m_scaleSpeed;

	public void FillMesh(out Vector3[] p1, out int[] p2, out Color32[] p3, out Vector3[] p4, out Vector4[] p5, out Vector4[] p6, out Vector4[] p7, out Vector4[] p8, out Vector4[] p9)
	{
		p1 = new Vector3[4];
		p1[0] = m_position;
		p1[1] = m_position;
		p1[2] = m_position;
		p1[3] = m_position;
		p2 = new int[6] { 2, 0, 3, 3, 0, 1 };
		p4 = new Vector3[4];
		p4[0] = m_velocity * m_direction;
		p4[1] = m_velocity * m_direction;
		p4[2] = m_velocity * m_direction;
		p4[3] = m_velocity * m_direction;
		p5 = new Vector4[4];
		p5[0] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		p5[1] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		p5[2] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		p5[3] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		p6 = new Vector4[4];
		p6[0] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		p6[1] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		p6[2] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		p6[3] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		p3 = new Color32[4];
		p3[0] = new Color32(0, 0, 0, 0);
		p3[1] = new Color32(byte.MaxValue, 0, 0, 0);
		p3[2] = new Color32(0, byte.MaxValue, 0, 0);
		p3[3] = new Color32(byte.MaxValue, byte.MaxValue, 0, 0);
		p7 = null;
		p8 = null;
		p9 = null;
	}
}

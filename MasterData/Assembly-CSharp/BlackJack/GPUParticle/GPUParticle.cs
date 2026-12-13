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

	public void FillMesh(out Vector3[] _1, out int[] _1, out Color32[] _1, out Vector3[] _1, out Vector4[] _1, out Vector4[] _1, out Vector4[] _1, out Vector4[] _1, out Vector4[] _1)
	{
		_1 = new Vector3[4];
		_1[0] = m_position;
		_1[1] = m_position;
		_1[2] = m_position;
		_1[3] = m_position;
		_1 = new int[6] { 2, 0, 3, 3, 0, 1 };
		_1 = new Vector3[4];
		_1[0] = m_velocity * m_direction;
		_1[1] = m_velocity * m_direction;
		_1[2] = m_velocity * m_direction;
		_1[3] = m_velocity * m_direction;
		_1 = new Vector4[4];
		_1[0] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		_1[1] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		_1[2] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		_1[3] = new Vector4(m_selfRotation, m_selfRotateSpeed, m_bornTime, m_timeToLive);
		_1 = new Vector4[4];
		_1[0] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		_1[1] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		_1[2] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		_1[3] = new Vector4(m_scale.x, m_scale.y, m_scaleSpeed.x, m_scaleSpeed.y);
		_1 = new Color32[4];
		_1[0] = new Color32(0, 0, 0, 0);
		_1[1] = new Color32(byte.MaxValue, 0, 0, 0);
		_1[2] = new Color32(0, byte.MaxValue, 0, 0);
		_1[3] = new Color32(byte.MaxValue, byte.MaxValue, 0, 0);
		_1 = null;
		_1 = null;
		_1 = null;
	}
}

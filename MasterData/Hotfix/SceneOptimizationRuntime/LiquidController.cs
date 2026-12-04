using System;
using UnityEngine;

public class LiquidController : MonoBehaviour
{
	public Transform m_LiquidPlane;

	private Vector3 m_LastPosition;

	private Vector2 m_LastVelocity;

	private Vector2 m_CurrentVelocity;

	private Vector2 m_CurrentAcceleration;

	private Vector2 m_Oscillation;

	private Vector2 m_OscillationVelocity;

	private bool m_IsInitialized;

	[SerializeField]
	private float m_ResponseFactor = 1f;

	[SerializeField]
	private float m_DampingFactor = 0.05f;

	[SerializeField]
	private float m_OscillationFrequency = 2f;

	[SerializeField]
	private float m_MaxOscillationAmplitude = 0.5f;

	[SerializeField]
	private float m_MaxDisplacement = 1f;

	private static readonly int s_AccelerationPropertyID = Shader.PropertyToID("_LiquidAcceleration");

	private void Start()
	{
		m_LastPosition = transform.position;
		m_LastVelocity = Vector2.zero;
		m_CurrentVelocity = Vector2.zero;
		m_CurrentAcceleration = Vector2.zero;
		m_Oscillation = Vector2.zero;
		m_OscillationVelocity = Vector2.zero;
	}

	private void FixedUpdate()
	{
		CalculateMotionData();
		UpdateOscillation();
		UpdateShaderProperty();
	}

	private void UpdateOscillation()
	{
		float fixedDeltaTime = Time.fixedDeltaTime;
		float num = Mathf.Pow(MathF.PI * 2f * m_OscillationFrequency, 2f);
		m_OscillationVelocity -= m_CurrentAcceleration * m_ResponseFactor * fixedDeltaTime;
		Vector2 vector = -m_Oscillation * num;
		m_OscillationVelocity += vector * fixedDeltaTime;
		float b = 1f - m_DampingFactor * fixedDeltaTime;
		m_OscillationVelocity *= Mathf.Max(0f, b);
		m_Oscillation += m_OscillationVelocity * fixedDeltaTime;
		float magnitude = m_Oscillation.magnitude;
		if (magnitude > m_MaxDisplacement)
		{
			m_Oscillation = Vector2.zero;
			m_OscillationVelocity = Vector2.zero;
		}
		else if (magnitude > m_MaxOscillationAmplitude)
		{
			m_Oscillation = m_Oscillation.normalized * m_MaxOscillationAmplitude;
			float num2 = Vector2.Dot(m_OscillationVelocity, m_Oscillation.normalized);
			if (num2 > 0f)
			{
				Vector2 vector2 = m_Oscillation.normalized * num2;
				m_OscillationVelocity -= vector2;
			}
		}
	}

	private void CalculateMotionData()
	{
		Vector3 position = transform.position;
		float fixedDeltaTime = Time.fixedDeltaTime;
		if (!m_IsInitialized)
		{
			m_LastPosition = position;
			m_IsInitialized = true;
			return;
		}
		Vector2 vector = new Vector2(position.x, position.z);
		Vector2 vector2 = new Vector2(m_LastPosition.x, m_LastPosition.z);
		m_CurrentVelocity = (vector - vector2) / fixedDeltaTime;
		m_CurrentAcceleration = (m_CurrentVelocity - m_LastVelocity) / fixedDeltaTime;
		m_LastPosition = position;
		m_LastVelocity = m_CurrentVelocity;
	}

	private void UpdateShaderProperty()
	{
		Shader.SetGlobalVector(s_AccelerationPropertyID, m_Oscillation);
	}
}

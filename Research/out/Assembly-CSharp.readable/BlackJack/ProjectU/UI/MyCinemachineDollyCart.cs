using Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackJack.ProjectU.UI;

public class MyCinemachineDollyCart : MonoBehaviour
{
	public CinemachinePathBase m_Path;

	public CinemachinePathBase.PositionUnits m_PositionUnits = CinemachinePathBase.PositionUnits.Distance;

	[FormerlySerializedAs("m_Velocity")]
	public float m_Speed;

	[FormerlySerializedAs("m_CurrentDistance")]
	public float m_Position;

	public void Tick()
	{
		float num = (Application.isPlaying ? m_Speed : 0f);
		SetCartPosition(m_Position + num * Time.deltaTime);
	}

	private void SetCartPosition(float p1)
	{
		if (m_Path != null)
		{
			m_Position = m_Path.StandardizeUnit(p1, m_PositionUnits);
			transform.position = m_Path.EvaluatePositionAtUnit(m_Position, m_PositionUnits);
			transform.rotation = m_Path.EvaluateOrientationAtUnit(m_Position, m_PositionUnits);
		}
	}
}

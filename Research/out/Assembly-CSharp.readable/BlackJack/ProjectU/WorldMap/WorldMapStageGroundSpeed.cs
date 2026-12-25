using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageGroundSpeed : MonoBehaviour
{
	[Header("GroundPoint_Front 的加速速度")]
	public float m_point_front_max_speed = 1.1f;

	[Header("GroundPoint_Front 的正常速度")]
	public float m_point_front_nor_speed = 0.85f;

	[Header("GroundPoint 的加速速度")]
	public float m_point_max_speed = 1.1f;

	[Header("GroundPoint 的正常速度")]
	public float m_point_nor_speed = 0.85f;

	[Header("GroundPoint_Back 的加速速度")]
	public float m_point_back_max_speed = 1.1f;

	[Header("GroundPoint_Back 的正常速度")]
	public float m_point_back_nor_speed = 0.85f;
}

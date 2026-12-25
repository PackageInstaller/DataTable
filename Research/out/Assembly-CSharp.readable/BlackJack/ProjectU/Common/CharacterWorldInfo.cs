using UnityEngine;

namespace BlackJack.ProjectU.Common;

[DisallowMultipleComponent]
public class CharacterWorldInfo : MonoBehaviour
{
	[Header("缩放比例")]
	[SerializeField]
	protected float m_scale;

	[Header("旋转角度")]
	[SerializeField]
	protected float m_angle;

	public float Scale => m_scale;

	public float Angle => m_angle;
}

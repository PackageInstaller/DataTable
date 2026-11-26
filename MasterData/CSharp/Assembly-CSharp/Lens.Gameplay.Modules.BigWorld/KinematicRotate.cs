using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[RequireComponent(typeof(Rigidbody))]
public class KinematicRotate : KinematicBase
{
	public float angle;

	private float m_targetAngle;

	public override void Init()
	{
	}

	public override void BeforeUpdate()
	{
		m_targetAngle += angle * Time.deltaTime;
		UpdateRotation(Quaternion.Euler(0f, m_targetAngle, 0f));
	}
}

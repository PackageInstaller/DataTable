using UnityEngine;

public class MovementComponent : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Current velocity of updated component.")]
	private Vector3 m_Velocity;

	protected Vector3 m_PlaneConstraintOrigin;

	protected Vector3 m_PlaneConstraintNormal;

	public bool bConstrainToPlane;

	public Vector3 Velocity
	{
		get
		{
			return m_Velocity;
		}
		set
		{
			m_Velocity = value;
		}
	}

	public virtual void SetPlaneConstraintNormal(Vector3 planeNormal)
	{
		m_PlaneConstraintNormal = planeNormal.normalized;
	}

	public virtual void SetPlaneConstraintOrigin(Vector3 planeOrigin)
	{
		m_PlaneConstraintOrigin = planeOrigin;
	}

	public virtual void SetPlaneConstraintEnabled(bool bEnabled)
	{
		bConstrainToPlane = bEnabled;
	}

	public virtual Vector3 ConstrainDirectionToPlane(Vector3 direction)
	{
		if (bConstrainToPlane)
		{
			direction = Vector3.ProjectOnPlane(direction, m_PlaneConstraintNormal);
		}
		return direction;
	}

	public virtual float GetMaxSpeed()
	{
		return 0f;
	}

	public virtual float GetGravityZ()
	{
		return 9.8f;
	}

	public virtual bool IsExceedingMaxSpeed(float maxSpeed)
	{
		maxSpeed = Mathf.Max(0f, maxSpeed);
		float num = maxSpeed * maxSpeed;
		float num2 = 1.01f;
		return Velocity.sqrMagnitude > num * num2;
	}

	public Vector3 GetActorFeetLocation()
	{
		return gameObject.transform.position;
	}
}

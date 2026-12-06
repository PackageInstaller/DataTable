using UnityEngine;

[AddComponentMenu("Dynamic Bone/Dynamic Bone Plane Collider")]
public class DynamicBonePlaneCollider : DynamicBoneColliderBase
{
	public override void KONGOCNKDFM(ref Vector3 ADNNJODAOPB, float HKEIAPBFPHC)
	{
		Vector3 vector = Vector3.up;
		switch (m_Direction)
		{
		case BJCGCNEIDEE.X:
			vector = transform.right;
			break;
		case BJCGCNEIDEE.Y:
			vector = transform.up;
			break;
		case BJCGCNEIDEE.Z:
			vector = transform.forward;
			break;
		}
		Vector3 inPoint = transform.TransformPoint(m_Center);
		float distanceToPoint = new Plane(vector, inPoint).GetDistanceToPoint(ADNNJODAOPB);
		if (m_Bound == CBHOMDGGIMA.Outside)
		{
			if (distanceToPoint < 0f)
			{
				ADNNJODAOPB -= vector * distanceToPoint;
			}
		}
		else if (distanceToPoint > 0f)
		{
			ADNNJODAOPB -= vector * distanceToPoint;
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (enabled)
		{
			if (m_Bound == CBHOMDGGIMA.Outside)
			{
				Gizmos.color = Color.yellow;
			}
			else
			{
				Gizmos.color = Color.magenta;
			}
			Vector3 vector = Vector3.up;
			switch (m_Direction)
			{
			case BJCGCNEIDEE.X:
				vector = transform.right;
				break;
			case BJCGCNEIDEE.Y:
				vector = transform.up;
				break;
			case BJCGCNEIDEE.Z:
				vector = transform.forward;
				break;
			}
			Vector3 vector2 = transform.TransformPoint(m_Center);
			Gizmos.DrawLine(vector2, vector2 + vector);
		}
	}

	private void OnValidate()
	{
	}
}

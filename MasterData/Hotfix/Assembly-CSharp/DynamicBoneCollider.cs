using UnityEngine;

[AddComponentMenu("Dynamic Bone/Dynamic Bone Collider")]
public class DynamicBoneCollider : DynamicBoneColliderBase
{
	public float m_Radius = 0.5f;

	public float m_Height;

	private static void OPCOALBHMDL(ref Vector3 ADNNJODAOPB, float HKEIAPBFPHC, Vector3 OJDLEKNDBOP, float AANGCEMNFOI)
	{
		float num = AANGCEMNFOI + HKEIAPBFPHC;
		float num2 = num * num;
		Vector3 vector = ADNNJODAOPB - OJDLEKNDBOP;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude > 0f && sqrMagnitude < num2)
		{
			float num3 = Mathf.Sqrt(sqrMagnitude);
			ADNNJODAOPB = OJDLEKNDBOP + vector * (num / num3);
		}
	}

	private static void IADGNMKHBMK(ref Vector3 ADNNJODAOPB, float HKEIAPBFPHC, Vector3 MBMDCHJDCPE, Vector3 IJDFOIPMLJL, float CNEHAIADCPN)
	{
		float num = CNEHAIADCPN + HKEIAPBFPHC;
		float num2 = num * num;
		Vector3 vector = IJDFOIPMLJL - MBMDCHJDCPE;
		Vector3 vector2 = ADNNJODAOPB - MBMDCHJDCPE;
		float num3 = Vector3.Dot(vector2, vector);
		if (num3 <= 0f)
		{
			float sqrMagnitude = vector2.sqrMagnitude;
			if (sqrMagnitude > 0f && sqrMagnitude < num2)
			{
				float num4 = Mathf.Sqrt(sqrMagnitude);
				ADNNJODAOPB = MBMDCHJDCPE + vector2 * (num / num4);
			}
			return;
		}
		float sqrMagnitude2 = vector.sqrMagnitude;
		if (num3 >= sqrMagnitude2)
		{
			vector2 = ADNNJODAOPB - IJDFOIPMLJL;
			float sqrMagnitude3 = vector2.sqrMagnitude;
			if (sqrMagnitude3 > 0f && sqrMagnitude3 < num2)
			{
				float num5 = Mathf.Sqrt(sqrMagnitude3);
				ADNNJODAOPB = IJDFOIPMLJL + vector2 * (num / num5);
			}
		}
		else if (sqrMagnitude2 > 0f)
		{
			num3 /= sqrMagnitude2;
			vector2 -= vector * num3;
			float sqrMagnitude4 = vector2.sqrMagnitude;
			if (sqrMagnitude4 > 0f && sqrMagnitude4 < num2)
			{
				float num6 = Mathf.Sqrt(sqrMagnitude4);
				ADNNJODAOPB += vector2 * ((num - num6) / num6);
			}
		}
	}

	private static void PIPKHHOODDM(ref Vector3 ADNNJODAOPB, float HKEIAPBFPHC, Vector3 MBMDCHJDCPE, Vector3 IJDFOIPMLJL, float CNEHAIADCPN)
	{
		float num = CNEHAIADCPN - HKEIAPBFPHC;
		float num2 = num * num;
		Vector3 vector = IJDFOIPMLJL - MBMDCHJDCPE;
		Vector3 vector2 = ADNNJODAOPB - MBMDCHJDCPE;
		float num3 = Vector3.Dot(vector2, vector);
		if (num3 <= 0f)
		{
			float sqrMagnitude = vector2.sqrMagnitude;
			if (sqrMagnitude > num2)
			{
				float num4 = Mathf.Sqrt(sqrMagnitude);
				ADNNJODAOPB = MBMDCHJDCPE + vector2 * (num / num4);
			}
			return;
		}
		float sqrMagnitude2 = vector.sqrMagnitude;
		if (num3 >= sqrMagnitude2)
		{
			vector2 = ADNNJODAOPB - IJDFOIPMLJL;
			float sqrMagnitude3 = vector2.sqrMagnitude;
			if (sqrMagnitude3 > num2)
			{
				float num5 = Mathf.Sqrt(sqrMagnitude3);
				ADNNJODAOPB = IJDFOIPMLJL + vector2 * (num / num5);
			}
		}
		else if (sqrMagnitude2 > 0f)
		{
			num3 /= sqrMagnitude2;
			vector2 -= vector * num3;
			float sqrMagnitude4 = vector2.sqrMagnitude;
			if (sqrMagnitude4 > num2)
			{
				float num6 = Mathf.Sqrt(sqrMagnitude4);
				ADNNJODAOPB += vector2 * ((num - num6) / num6);
			}
		}
	}

	public override void KONGOCNKDFM(ref Vector3 ADNNJODAOPB, float HKEIAPBFPHC)
	{
		float num = m_Radius * Mathf.Abs(transform.lossyScale.x);
		float num2 = m_Height * 0.5f - m_Radius;
		if (num2 <= 0f)
		{
			if (m_Bound == CBHOMDGGIMA.Outside)
			{
				OPCOALBHMDL(ref ADNNJODAOPB, HKEIAPBFPHC, transform.TransformPoint(m_Center), num);
			}
			else
			{
				BELFLMFKBMB(ref ADNNJODAOPB, HKEIAPBFPHC, transform.TransformPoint(m_Center), num);
			}
			return;
		}
		Vector3 center = m_Center;
		Vector3 center2 = m_Center;
		switch (m_Direction)
		{
		case BJCGCNEIDEE.X:
			center.x -= num2;
			center2.x += num2;
			break;
		case BJCGCNEIDEE.Y:
			center.y -= num2;
			center2.y += num2;
			break;
		case BJCGCNEIDEE.Z:
			center.z -= num2;
			center2.z += num2;
			break;
		}
		if (m_Bound == CBHOMDGGIMA.Outside)
		{
			IADGNMKHBMK(ref ADNNJODAOPB, HKEIAPBFPHC, transform.TransformPoint(center), transform.TransformPoint(center2), num);
		}
		else
		{
			PIPKHHOODDM(ref ADNNJODAOPB, HKEIAPBFPHC, transform.TransformPoint(center), transform.TransformPoint(center2), num);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!enabled)
		{
			return;
		}
		if (m_Bound == CBHOMDGGIMA.Outside)
		{
			Gizmos.color = Color.yellow;
		}
		else
		{
			Gizmos.color = Color.magenta;
		}
		float radius = m_Radius * Mathf.Abs(transform.lossyScale.x);
		float num = m_Height * 0.5f - m_Radius;
		if (num <= 0f)
		{
			Gizmos.DrawWireSphere(transform.TransformPoint(m_Center), radius);
			return;
		}
		Vector3 center = m_Center;
		Vector3 center2 = m_Center;
		switch (m_Direction)
		{
		case BJCGCNEIDEE.X:
			center.x -= num;
			center2.x += num;
			break;
		case BJCGCNEIDEE.Y:
			center.y -= num;
			center2.y += num;
			break;
		case BJCGCNEIDEE.Z:
			center.z -= num;
			center2.z += num;
			break;
		}
		Gizmos.DrawWireSphere(transform.TransformPoint(center), radius);
		Gizmos.DrawWireSphere(transform.TransformPoint(center2), radius);
	}

	private static void BELFLMFKBMB(ref Vector3 ADNNJODAOPB, float HKEIAPBFPHC, Vector3 OJDLEKNDBOP, float AANGCEMNFOI)
	{
		float num = AANGCEMNFOI - HKEIAPBFPHC;
		float num2 = num * num;
		Vector3 vector = ADNNJODAOPB - OJDLEKNDBOP;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude > num2)
		{
			float num3 = Mathf.Sqrt(sqrMagnitude);
			ADNNJODAOPB = OJDLEKNDBOP + vector * (num / num3);
		}
	}

	private void OnValidate()
	{
		m_Radius = Mathf.Max(m_Radius, 0f);
		m_Height = Mathf.Max(m_Height, 0f);
	}
}

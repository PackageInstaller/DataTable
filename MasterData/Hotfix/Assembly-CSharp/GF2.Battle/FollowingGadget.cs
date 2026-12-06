using System;
using UnityEngine;

namespace GF2.Battle;

public class FollowingGadget : MonoBehaviour, NEFPJNGDHCP
{
	public Vector3 FollowOffset = Vector3.back * 10f;

	public float Damping = 1f;

	public float RotateDamping = 1f;

	public float MaxDistance = -1f;

	public FEAFLBIGDDE Aim;

	public bool FaceDirOfMovement;

	public Transform Target;

	private float LIMOGCBOBMM = 1f;

	private Vector3 LHDGHOBJGKB;

	private float KFLPDEIMKED;

	[SerializeField]
	private float m_Radius = 0.15f;

	[SerializeField]
	private Vector3 m_ColliderCenter = Vector3.zero;

	[NonSerialized]
	public float MovingRadius;

	public FollowingGadgetAxis LockedAxis = FollowingGadgetAxis.Z;

	private Vector3 FMBOBDLMIFP;

	private float COOFNGMHHNG = 0.8f;

	private const float KDKFMMMBMPO = -4.6051702f;

	private const float DHMJLBDFJJA = 0.0001f;

	private Vector3 FNBCJAKBIGD(Vector3 IEELGIJIDAL, Vector3 IMJEPJKHLDA)
	{
		Vector3 vector = JEMHJKDBLIJ(IEELGIJIDAL) - JEMHJKDBLIJ(IMJEPJKHLDA);
		vector.y = 0f;
		return vector.normalized;
	}

	public void NNMFPHAGGGB()
	{
		if (!(Target == null))
		{
			LHDGHOBJGKB = FNBCJAKBIGD(Target.position, transform.position);
			NMEMPNFCFNJ(LHDGHOBJGKB);
		}
	}

	private void Update()
	{
		if (Target == null)
		{
			return;
		}
		Transform transform = base.transform;
		Vector3 vector = KHIFCNCGDLK.CNFBKHPHBLJ(Target.TransformPoint(FollowOffset), transform.position, m_Radius, Target.position, MovingRadius, m_ColliderCenter);
		Vector3 vector2 = transform.position;
		if (Damping > 0f)
		{
			Vector3 kAMOOMIPGHD = vector - vector2;
			kAMOOMIPGHD = NDOLFOIKBFI(kAMOOMIPGHD, Damping * LIMOGCBOBMM, Time.deltaTime);
			vector2 += kAMOOMIPGHD;
		}
		else
		{
			vector2 = vector;
		}
		LHDGHOBJGKB = KGJOBHKIAIN();
		bool flag = MaxDistance > 0f;
		bool flag2 = false;
		if (flag || FaceDirOfMovement)
		{
			Vector3 vector3 = vector - vector2;
			float sqrMagnitude = vector3.sqrMagnitude;
			if (flag && sqrMagnitude > MaxDistance * MaxDistance)
			{
				vector2 = vector - vector3.normalized * MaxDistance;
			}
			if (FaceDirOfMovement && AMNAGBGOHFA(vector, vector2))
			{
				LHDGHOBJGKB = FNBCJAKBIGD(vector2, transform.position);
				flag2 = true;
			}
		}
		transform.position = vector2;
		KFLPDEIMKED = (flag2 ? LKBOKNBFKKA(0f) : RotateDamping);
		Vector3 kJHBGFCCFCE = Vector3.Slerp(transform.forward, LHDGHOBJGKB, 2f * Time.deltaTime / KFLPDEIMKED);
		NMEMPNFCFNJ(kJHBGFCCFCE);
	}

	private Vector3 NDOLFOIKBFI(Vector3 KAMOOMIPGHD, float KIIPOMGJAED, float PHLIBECGKMO)
	{
		for (int i = 0; i < 3; i++)
		{
			KAMOOMIPGHD.set_Item(i, NDOLFOIKBFI(KAMOOMIPGHD.get_Item(i), KIIPOMGJAED, PHLIBECGKMO));
		}
		return KAMOOMIPGHD;
	}

	private Vector3 KGJOBHKIAIN()
	{
		switch (Aim)
		{
		case FEAFLBIGDDE.LookAtTarget:
			if (Target == null)
			{
				return LHDGHOBJGKB;
			}
			return FNBCJAKBIGD(Target.position, transform.position);
		case FEAFLBIGDDE.SameAsTarget:
			if (!(Target != null))
			{
				return LHDGHOBJGKB;
			}
			return Target.forward;
		default:
			return LHDGHOBJGKB;
		}
	}

	private float NDOLFOIKBFI(float KAMOOMIPGHD, float KIIPOMGJAED, float PHLIBECGKMO)
	{
		if (KIIPOMGJAED < 0.0001f || Mathf.Abs(KAMOOMIPGHD) < 0.0001f)
		{
			return KAMOOMIPGHD;
		}
		if (PHLIBECGKMO < 0.0001f)
		{
			return 0f;
		}
		float num = 4.6051702f / KIIPOMGJAED;
		return KAMOOMIPGHD * (1f - Mathf.Exp((0f - num) * PHLIBECGKMO));
	}

	private float LKBOKNBFKKA(float IEELGIJIDAL)
	{
		float kAMOOMIPGHD = IEELGIJIDAL - KFLPDEIMKED;
		kAMOOMIPGHD = NDOLFOIKBFI(kAMOOMIPGHD, 1f, Time.deltaTime);
		return KFLPDEIMKED + kAMOOMIPGHD;
	}

	private void NMEMPNFCFNJ(Vector3 KJHBGFCCFCE)
	{
		Vector3 eulerAngles = Quaternion.LookRotation(KJHBGFCCFCE).eulerAngles;
		if ((LockedAxis | FollowingGadgetAxis.X) == FollowingGadgetAxis.X)
		{
			eulerAngles.x = 0f;
		}
		if ((LockedAxis | FollowingGadgetAxis.Y) == FollowingGadgetAxis.Y)
		{
			eulerAngles.y = 0f;
		}
		if ((LockedAxis | FollowingGadgetAxis.Z) == FollowingGadgetAxis.Z)
		{
			eulerAngles.z = 0f;
		}
		transform.localEulerAngles = eulerAngles;
	}

	private Vector3 JEMHJKDBLIJ(Vector3 KABIAPCDDHC)
	{
		Vector3 zero = Vector3.zero;
		zero.x = Mathf.Round(KABIAPCDDHC.x * 100f) / 100f;
		zero.y = Mathf.Round(KABIAPCDDHC.y * 100f) / 100f;
		zero.z = Mathf.Round(KABIAPCDDHC.z * 100f) / 100f;
		return zero;
	}

	private void OnEnable()
	{
		if (Target != null)
		{
			transform.position = Target.TransformPoint(FollowOffset);
			LHDGHOBJGKB = KGJOBHKIAIN();
		}
	}

	private bool AMNAGBGOHFA(Vector3 AFEANGCIHIP, Vector3 NAFHJNMHMON)
	{
		float num = COOFNGMHHNG * LIMOGCBOBMM;
		if (Mathf.Abs(AFEANGCIHIP.z - NAFHJNMHMON.z) > num || Mathf.Abs(AFEANGCIHIP.x - NAFHJNMHMON.x) > num)
		{
			return true;
		}
		return false;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(transform.position + m_ColliderCenter, m_Radius);
	}

	public void MLCBIPNBJLE(Transform IEELGIJIDAL, float NLEPJEHDPIN)
	{
		Target = IEELGIJIDAL;
		LIMOGCBOBMM = Mathf.Max(1f, NLEPJEHDPIN);
		LHDGHOBJGKB = KGJOBHKIAIN();
	}
}

using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Dynamic Bone/Dynamic Bone")]
public class DynamicBone : MonoBehaviour
{
	public enum KOJJJOBPJJD
	{
		Normal,
		AnimatePhysics,
		UnscaledTime
	}

	public enum GDCAKPLHEPL
	{
		None,
		X,
		Y,
		Z
	}

	private class FDCOLFNMBJE
	{
		public Transform CGALHNDBCOK;

		public int JJLNKDNLFGE = -1;

		public float JKLHPAPICBB;

		public float MHCMLGKJIJK;

		public float EPNICPBBNNI;

		public float DNAKDCCKILO;

		public float CGDKDPOCBIE;

		public float GFLFAPLOLOJ;

		public Vector3 AHKLGLNKDPL = Vector3.zero;

		public Vector3 GOELJKBCBAC = Vector3.zero;

		public Vector3 MJBJAGOENLA = Vector3.zero;

		public Vector3 DPFOOLEPIIN = Vector3.zero;

		public Quaternion ADINDBNCOPF = Quaternion.identity;
	}

	public Transform m_Root;

	public float m_UpdateRate = 60f;

	public KOJJJOBPJJD m_UpdateMode;

	[Range(0f, 1f)]
	public float m_Damping = 0.1f;

	public AnimationCurve m_DampingDistrib;

	[Range(0f, 1f)]
	public float m_Elasticity = 0.1f;

	public AnimationCurve m_ElasticityDistrib;

	[Range(0f, 1f)]
	public float m_Stiffness = 0.1f;

	public AnimationCurve m_StiffnessDistrib;

	[Range(0f, 1f)]
	public float m_Inert;

	public AnimationCurve m_InertDistrib;

	public float m_Radius;

	public AnimationCurve m_RadiusDistrib;

	public float m_EndLength;

	public Vector3 m_EndOffset = Vector3.zero;

	public Vector3 m_Gravity = Vector3.zero;

	public Vector3 m_Force = Vector3.zero;

	public List<DynamicBoneColliderBase> m_Colliders;

	public List<Transform> m_Exclusions;

	public GDCAKPLHEPL m_FreezeAxis;

	public bool m_DistantDisable;

	public Transform m_ReferenceObject;

	public float m_DistanceToObject = 20f;

	private Vector3 JGMKOJGLPKA = Vector3.zero;

	private Vector3 FBEBLLDNPJM = Vector3.zero;

	private Vector3 NNOPFFJLBNI = Vector3.zero;

	private float ACFBNPJHOPN;

	private float PADGPFHOLFH = 1f;

	private float JHAPPEPODDK;

	private float IANBGIEKHBL = 1f;

	private bool CJBAKCPOCNM;

	private List<FDCOLFNMBJE> CECADHGKNCD = new List<FDCOLFNMBJE>();

	private void OnValidate()
	{
		m_UpdateRate = Mathf.Max(m_UpdateRate, 0f);
		m_Damping = Mathf.Clamp01(m_Damping);
		m_Elasticity = Mathf.Clamp01(m_Elasticity);
		m_Stiffness = Mathf.Clamp01(m_Stiffness);
		m_Inert = Mathf.Clamp01(m_Inert);
		m_Radius = Mathf.Max(m_Radius, 0f);
		if (Application.isEditor && Application.isPlaying)
		{
			MCLOFLLOGAF();
			DKMDEKPJAAK();
		}
	}

	private void GHJHAMIGCEI()
	{
		for (int i = 0; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			if (fDCOLFNMBJE.JJLNKDNLFGE >= 0)
			{
				fDCOLFNMBJE.GOELJKBCBAC += FBEBLLDNPJM;
				fDCOLFNMBJE.AHKLGLNKDPL += FBEBLLDNPJM;
				FDCOLFNMBJE fDCOLFNMBJE2 = CECADHGKNCD.get_Item(fDCOLFNMBJE.JJLNKDNLFGE);
				float num = ((!(fDCOLFNMBJE.CGALHNDBCOK != null)) ? fDCOLFNMBJE2.CGALHNDBCOK.localToWorldMatrix.MultiplyVector(fDCOLFNMBJE.MJBJAGOENLA).magnitude : (fDCOLFNMBJE2.CGALHNDBCOK.position - fDCOLFNMBJE.CGALHNDBCOK.position).magnitude);
				float num2 = Mathf.Lerp(1f, fDCOLFNMBJE.EPNICPBBNNI, IANBGIEKHBL);
				if (num2 > 0f)
				{
					Matrix4x4 localToWorldMatrix = fDCOLFNMBJE2.CGALHNDBCOK.localToWorldMatrix;
					localToWorldMatrix.SetColumn(3, fDCOLFNMBJE2.AHKLGLNKDPL);
					Vector3 vector = ((!(fDCOLFNMBJE.CGALHNDBCOK != null)) ? localToWorldMatrix.MultiplyPoint3x4(fDCOLFNMBJE.MJBJAGOENLA) : localToWorldMatrix.MultiplyPoint3x4(fDCOLFNMBJE.CGALHNDBCOK.localPosition));
					Vector3 vector2 = vector - fDCOLFNMBJE.AHKLGLNKDPL;
					float magnitude = vector2.magnitude;
					float num3 = num * (1f - num2) * 2f;
					if (magnitude > num3)
					{
						fDCOLFNMBJE.AHKLGLNKDPL += vector2 * ((magnitude - num3) / magnitude);
					}
				}
				Vector3 vector3 = fDCOLFNMBJE2.AHKLGLNKDPL - fDCOLFNMBJE.AHKLGLNKDPL;
				float magnitude2 = vector3.magnitude;
				if (magnitude2 > 0f)
				{
					fDCOLFNMBJE.AHKLGLNKDPL += vector3 * ((magnitude2 - num) / magnitude2);
				}
			}
			else
			{
				fDCOLFNMBJE.GOELJKBCBAC = fDCOLFNMBJE.AHKLGLNKDPL;
				fDCOLFNMBJE.AHKLGLNKDPL = fDCOLFNMBJE.CGALHNDBCOK.position;
			}
		}
	}

	private void MCLOFLLOGAF()
	{
		for (int i = 0; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			if (fDCOLFNMBJE.CGALHNDBCOK != null)
			{
				fDCOLFNMBJE.CGALHNDBCOK.localPosition = fDCOLFNMBJE.DPFOOLEPIIN;
				fDCOLFNMBJE.CGALHNDBCOK.localRotation = fDCOLFNMBJE.ADINDBNCOPF;
			}
		}
	}

	private void NDGHFOFOMHK(float GIANBBJADPH)
	{
		if (m_Root == null)
		{
			return;
		}
		PADGPFHOLFH = Mathf.Abs(transform.lossyScale.x);
		FBEBLLDNPJM = transform.position - NNOPFFJLBNI;
		NNOPFFJLBNI = transform.position;
		int num = 1;
		if (m_UpdateRate > 0f)
		{
			float num2 = 1f / m_UpdateRate;
			JHAPPEPODDK += GIANBBJADPH;
			num = 0;
			while (JHAPPEPODDK >= num2)
			{
				JHAPPEPODDK -= num2;
				if (++num >= 3)
				{
					JHAPPEPODDK = 0f;
					break;
				}
			}
		}
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				BNOCDDHLMHK();
				BMGPBGFDMBK();
				FBEBLLDNPJM = Vector3.zero;
			}
		}
		else
		{
			GHJHAMIGCEI();
		}
		FGCJAMANOHN();
	}

	public void FMIFFBLGHPL(float IEPEBCKJHKF)
	{
		if (IANBGIEKHBL != IEPEBCKJHKF)
		{
			if (IEPEBCKJHKF == 0f)
			{
				MCLOFLLOGAF();
			}
			else if (IANBGIEKHBL == 0f)
			{
				HFMJFGDPNEL();
			}
			IANBGIEKHBL = IEPEBCKJHKF;
		}
	}

	private void Update()
	{
		if (m_UpdateMode != KOJJJOBPJJD.AnimatePhysics)
		{
			FBCLJAGAHDG();
		}
	}

	private void OnDisable()
	{
		MCLOFLLOGAF();
	}

	private void BMGPBGFDMBK()
	{
		Plane plane = default;
		for (int i = 1; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			FDCOLFNMBJE fDCOLFNMBJE2 = CECADHGKNCD.get_Item(fDCOLFNMBJE.JJLNKDNLFGE);
			float num = ((!(fDCOLFNMBJE.CGALHNDBCOK != null)) ? fDCOLFNMBJE2.CGALHNDBCOK.localToWorldMatrix.MultiplyVector(fDCOLFNMBJE.MJBJAGOENLA).magnitude : (fDCOLFNMBJE2.CGALHNDBCOK.position - fDCOLFNMBJE.CGALHNDBCOK.position).magnitude);
			float num2 = Mathf.Lerp(1f, fDCOLFNMBJE.EPNICPBBNNI, IANBGIEKHBL);
			if (num2 > 0f || fDCOLFNMBJE.MHCMLGKJIJK > 0f)
			{
				Matrix4x4 localToWorldMatrix = fDCOLFNMBJE2.CGALHNDBCOK.localToWorldMatrix;
				localToWorldMatrix.SetColumn(3, fDCOLFNMBJE2.AHKLGLNKDPL);
				Vector3 vector = ((!(fDCOLFNMBJE.CGALHNDBCOK != null)) ? localToWorldMatrix.MultiplyPoint3x4(fDCOLFNMBJE.MJBJAGOENLA) : localToWorldMatrix.MultiplyPoint3x4(fDCOLFNMBJE.CGALHNDBCOK.localPosition));
				Vector3 vector2 = vector - fDCOLFNMBJE.AHKLGLNKDPL;
				fDCOLFNMBJE.AHKLGLNKDPL += vector2 * fDCOLFNMBJE.MHCMLGKJIJK;
				if (num2 > 0f)
				{
					vector2 = vector - fDCOLFNMBJE.AHKLGLNKDPL;
					float magnitude = vector2.magnitude;
					float num3 = num * (1f - num2) * 2f;
					if (magnitude > num3)
					{
						fDCOLFNMBJE.AHKLGLNKDPL += vector2 * ((magnitude - num3) / magnitude);
					}
				}
			}
			if (m_Colliders != null)
			{
				float hKEIAPBFPHC = fDCOLFNMBJE.CGDKDPOCBIE * PADGPFHOLFH;
				for (int j = 0; j < m_Colliders.Count; j++)
				{
					DynamicBoneColliderBase dynamicBoneColliderBase = m_Colliders.get_Item(j);
					if (dynamicBoneColliderBase != null && dynamicBoneColliderBase.enabled)
					{
						dynamicBoneColliderBase.KONGOCNKDFM(ref fDCOLFNMBJE.AHKLGLNKDPL, hKEIAPBFPHC);
					}
				}
			}
			if (m_FreezeAxis != GDCAKPLHEPL.None)
			{
				switch (m_FreezeAxis)
				{
				case GDCAKPLHEPL.X:
					plane.SetNormalAndPosition(fDCOLFNMBJE2.CGALHNDBCOK.right, fDCOLFNMBJE2.AHKLGLNKDPL);
					break;
				case GDCAKPLHEPL.Y:
					plane.SetNormalAndPosition(fDCOLFNMBJE2.CGALHNDBCOK.up, fDCOLFNMBJE2.AHKLGLNKDPL);
					break;
				case GDCAKPLHEPL.Z:
					plane.SetNormalAndPosition(fDCOLFNMBJE2.CGALHNDBCOK.forward, fDCOLFNMBJE2.AHKLGLNKDPL);
					break;
				}
				fDCOLFNMBJE.AHKLGLNKDPL -= plane.normal * plane.GetDistanceToPoint(fDCOLFNMBJE.AHKLGLNKDPL);
			}
			Vector3 vector3 = fDCOLFNMBJE2.AHKLGLNKDPL - fDCOLFNMBJE.AHKLGLNKDPL;
			float magnitude2 = vector3.magnitude;
			if (magnitude2 > 0f)
			{
				fDCOLFNMBJE.AHKLGLNKDPL += vector3 * ((magnitude2 - num) / magnitude2);
			}
		}
	}

	private void Start()
	{
		DKMDEKPJAAK();
	}

	private void BNOCDDHLMHK()
	{
		Vector3 gravity = m_Gravity;
		Vector3 normalized = m_Gravity.normalized;
		Vector3 lhs = m_Root.TransformDirection(JGMKOJGLPKA);
		Vector3 vector = normalized * Mathf.Max(Vector3.Dot(lhs, normalized), 0f);
		gravity -= vector;
		gravity = (gravity + m_Force) * PADGPFHOLFH;
		for (int i = 0; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			if (fDCOLFNMBJE.JJLNKDNLFGE >= 0)
			{
				Vector3 vector2 = fDCOLFNMBJE.AHKLGLNKDPL - fDCOLFNMBJE.GOELJKBCBAC;
				Vector3 vector3 = FBEBLLDNPJM * fDCOLFNMBJE.DNAKDCCKILO;
				fDCOLFNMBJE.GOELJKBCBAC = fDCOLFNMBJE.AHKLGLNKDPL + vector3;
				fDCOLFNMBJE.AHKLGLNKDPL += vector2 * (1f - fDCOLFNMBJE.JKLHPAPICBB) + gravity + vector3;
			}
			else
			{
				fDCOLFNMBJE.GOELJKBCBAC = fDCOLFNMBJE.AHKLGLNKDPL;
				fDCOLFNMBJE.AHKLGLNKDPL = fDCOLFNMBJE.CGALHNDBCOK.position;
			}
		}
	}

	private void FixedUpdate()
	{
		if (m_UpdateMode == KOJJJOBPJJD.AnimatePhysics)
		{
			FBCLJAGAHDG();
		}
	}

	private void LateUpdate()
	{
		if (m_DistantDisable)
		{
			NGABCFIBOBN();
		}
		if (IANBGIEKHBL > 0f && (!m_DistantDisable || !CJBAKCPOCNM))
		{
			float deltaTime = Time.deltaTime;
			NDGHFOFOMHK(deltaTime);
		}
	}

	private void FGCJAMANOHN()
	{
		for (int i = 1; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			FDCOLFNMBJE fDCOLFNMBJE2 = CECADHGKNCD.get_Item(fDCOLFNMBJE.JJLNKDNLFGE);
			if (fDCOLFNMBJE2.CGALHNDBCOK.childCount <= 1)
			{
				Vector3 direction = ((!(fDCOLFNMBJE.CGALHNDBCOK != null)) ? fDCOLFNMBJE.MJBJAGOENLA : fDCOLFNMBJE.CGALHNDBCOK.localPosition);
				Vector3 toDirection = fDCOLFNMBJE.AHKLGLNKDPL - fDCOLFNMBJE2.AHKLGLNKDPL;
				Quaternion quaternion = Quaternion.FromToRotation(fDCOLFNMBJE2.CGALHNDBCOK.TransformDirection(direction), toDirection);
				fDCOLFNMBJE2.CGALHNDBCOK.rotation = quaternion * fDCOLFNMBJE2.CGALHNDBCOK.rotation;
			}
			if (fDCOLFNMBJE.CGALHNDBCOK != null)
			{
				fDCOLFNMBJE.CGALHNDBCOK.position = fDCOLFNMBJE.AHKLGLNKDPL;
			}
		}
	}

	private void NGABCFIBOBN()
	{
		Transform referenceObject = m_ReferenceObject;
		if (referenceObject == null && Camera.main != null)
		{
			referenceObject = Camera.main.transform;
		}
		if (!(referenceObject != null))
		{
			return;
		}
		bool flag = (referenceObject.position - transform.position).sqrMagnitude > m_DistanceToObject * m_DistanceToObject;
		if (flag != CJBAKCPOCNM)
		{
			if (!flag)
			{
				HFMJFGDPNEL();
			}
			CJBAKCPOCNM = flag;
		}
	}

	private void OnEnable()
	{
		HFMJFGDPNEL();
	}

	private void DKMDEKPJAAK()
	{
		CECADHGKNCD.Clear();
		if (!(m_Root == null))
		{
			JGMKOJGLPKA = m_Root.InverseTransformDirection(m_Gravity);
			PADGPFHOLFH = Mathf.Abs(transform.lossyScale.x);
			NNOPFFJLBNI = transform.position;
			FBEBLLDNPJM = Vector3.zero;
			ACFBNPJHOPN = 0f;
			ALPGFJACNFJ(m_Root, -1, 0f);
			DBBKBKDBBFA();
		}
	}

	public float FOELBFEJIBO()
	{
		return IANBGIEKHBL;
	}

	private void FBCLJAGAHDG()
	{
		if (IANBGIEKHBL > 0f && (!m_DistantDisable || !CJBAKCPOCNM))
		{
			MCLOFLLOGAF();
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!enabled || m_Root == null)
		{
			return;
		}
		if (Application.isEditor && !Application.isPlaying && transform.hasChanged)
		{
			MCLOFLLOGAF();
			DKMDEKPJAAK();
		}
		Gizmos.color = Color.white;
		for (int i = 0; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			if (fDCOLFNMBJE.JJLNKDNLFGE >= 0)
			{
				FDCOLFNMBJE fDCOLFNMBJE2 = CECADHGKNCD.get_Item(fDCOLFNMBJE.JJLNKDNLFGE);
				Gizmos.DrawLine(fDCOLFNMBJE.AHKLGLNKDPL, fDCOLFNMBJE2.AHKLGLNKDPL);
			}
			if (fDCOLFNMBJE.CGDKDPOCBIE > 0f)
			{
				Gizmos.DrawWireSphere(fDCOLFNMBJE.AHKLGLNKDPL, fDCOLFNMBJE.CGDKDPOCBIE * PADGPFHOLFH);
			}
		}
	}

	private void HFMJFGDPNEL()
	{
		for (int i = 0; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			if (fDCOLFNMBJE.CGALHNDBCOK != null)
			{
				fDCOLFNMBJE.AHKLGLNKDPL = (fDCOLFNMBJE.GOELJKBCBAC = fDCOLFNMBJE.CGALHNDBCOK.position);
				continue;
			}
			Transform cGALHNDBCOK = CECADHGKNCD.get_Item(fDCOLFNMBJE.JJLNKDNLFGE).CGALHNDBCOK;
			fDCOLFNMBJE.AHKLGLNKDPL = (fDCOLFNMBJE.GOELJKBCBAC = cGALHNDBCOK.TransformPoint(fDCOLFNMBJE.MJBJAGOENLA));
		}
		NNOPFFJLBNI = transform.position;
	}

	public void DBBKBKDBBFA()
	{
		if (m_Root == null)
		{
			return;
		}
		JGMKOJGLPKA = m_Root.InverseTransformDirection(m_Gravity);
		for (int i = 0; i < CECADHGKNCD.Count; i++)
		{
			FDCOLFNMBJE fDCOLFNMBJE = CECADHGKNCD.get_Item(i);
			fDCOLFNMBJE.JKLHPAPICBB = m_Damping;
			fDCOLFNMBJE.MHCMLGKJIJK = m_Elasticity;
			fDCOLFNMBJE.EPNICPBBNNI = m_Stiffness;
			fDCOLFNMBJE.DNAKDCCKILO = m_Inert;
			fDCOLFNMBJE.CGDKDPOCBIE = m_Radius;
			if (ACFBNPJHOPN > 0f)
			{
				float time = fDCOLFNMBJE.GFLFAPLOLOJ / ACFBNPJHOPN;
				if (m_DampingDistrib != null && m_DampingDistrib.keys.Length != 0)
				{
					fDCOLFNMBJE.JKLHPAPICBB *= m_DampingDistrib.Evaluate(time);
				}
				if (m_ElasticityDistrib != null && m_ElasticityDistrib.keys.Length != 0)
				{
					fDCOLFNMBJE.MHCMLGKJIJK *= m_ElasticityDistrib.Evaluate(time);
				}
				if (m_StiffnessDistrib != null && m_StiffnessDistrib.keys.Length != 0)
				{
					fDCOLFNMBJE.EPNICPBBNNI *= m_StiffnessDistrib.Evaluate(time);
				}
				if (m_InertDistrib != null && m_InertDistrib.keys.Length != 0)
				{
					fDCOLFNMBJE.DNAKDCCKILO *= m_InertDistrib.Evaluate(time);
				}
				if (m_RadiusDistrib != null && m_RadiusDistrib.keys.Length != 0)
				{
					fDCOLFNMBJE.CGDKDPOCBIE *= m_RadiusDistrib.Evaluate(time);
				}
			}
			fDCOLFNMBJE.JKLHPAPICBB = Mathf.Clamp01(fDCOLFNMBJE.JKLHPAPICBB);
			fDCOLFNMBJE.MHCMLGKJIJK = Mathf.Clamp01(fDCOLFNMBJE.MHCMLGKJIJK);
			fDCOLFNMBJE.EPNICPBBNNI = Mathf.Clamp01(fDCOLFNMBJE.EPNICPBBNNI);
			fDCOLFNMBJE.DNAKDCCKILO = Mathf.Clamp01(fDCOLFNMBJE.DNAKDCCKILO);
			fDCOLFNMBJE.CGDKDPOCBIE = Mathf.Max(fDCOLFNMBJE.CGDKDPOCBIE, 0f);
		}
	}

	private void ALPGFJACNFJ(Transform FMDHHEJLPML, int HDOCGAJCHFA, float HGIDCKLMPPJ)
	{
		FDCOLFNMBJE fDCOLFNMBJE = new FDCOLFNMBJE();
		fDCOLFNMBJE.CGALHNDBCOK = FMDHHEJLPML;
		fDCOLFNMBJE.JJLNKDNLFGE = HDOCGAJCHFA;
		if (FMDHHEJLPML != null)
		{
			fDCOLFNMBJE.AHKLGLNKDPL = (fDCOLFNMBJE.GOELJKBCBAC = FMDHHEJLPML.position);
			fDCOLFNMBJE.DPFOOLEPIIN = FMDHHEJLPML.localPosition;
			fDCOLFNMBJE.ADINDBNCOPF = FMDHHEJLPML.localRotation;
		}
		else
		{
			Transform cGALHNDBCOK = CECADHGKNCD.get_Item(HDOCGAJCHFA).CGALHNDBCOK;
			if (m_EndLength > 0f)
			{
				Transform parent = cGALHNDBCOK.parent;
				if (parent != null)
				{
					fDCOLFNMBJE.MJBJAGOENLA = cGALHNDBCOK.InverseTransformPoint(cGALHNDBCOK.position * 2f - parent.position) * m_EndLength;
				}
				else
				{
					fDCOLFNMBJE.MJBJAGOENLA = new Vector3(m_EndLength, 0f, 0f);
				}
			}
			else
			{
				fDCOLFNMBJE.MJBJAGOENLA = cGALHNDBCOK.InverseTransformPoint(transform.TransformDirection(m_EndOffset) + cGALHNDBCOK.position);
			}
			fDCOLFNMBJE.AHKLGLNKDPL = (fDCOLFNMBJE.GOELJKBCBAC = cGALHNDBCOK.TransformPoint(fDCOLFNMBJE.MJBJAGOENLA));
		}
		if (HDOCGAJCHFA >= 0)
		{
			HGIDCKLMPPJ += (CECADHGKNCD.get_Item(HDOCGAJCHFA).CGALHNDBCOK.position - fDCOLFNMBJE.AHKLGLNKDPL).magnitude;
			fDCOLFNMBJE.GFLFAPLOLOJ = HGIDCKLMPPJ;
			ACFBNPJHOPN = Mathf.Max(ACFBNPJHOPN, HGIDCKLMPPJ);
		}
		int count = CECADHGKNCD.Count;
		CECADHGKNCD.Add(fDCOLFNMBJE);
		if (!(FMDHHEJLPML != null))
		{
			return;
		}
		for (int i = 0; i < FMDHHEJLPML.childCount; i++)
		{
			bool flag = false;
			if (m_Exclusions != null)
			{
				for (int j = 0; j < m_Exclusions.Count; j++)
				{
					if (m_Exclusions.get_Item(j) == FMDHHEJLPML.GetChild(i))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				ALPGFJACNFJ(FMDHHEJLPML.GetChild(i), count, HGIDCKLMPPJ);
			}
			else if (m_EndLength > 0f || m_EndOffset != Vector3.zero)
			{
				ALPGFJACNFJ(null, count, HGIDCKLMPPJ);
			}
		}
		if (FMDHHEJLPML.childCount == 0 && (m_EndLength > 0f || m_EndOffset != Vector3.zero))
		{
			ALPGFJACNFJ(null, count, HGIDCKLMPPJ);
		}
	}

	private static Vector3 NKIIPFMNDDC(Vector3 NECKPKCEBJM, Vector3 AINAKKLMPEA)
	{
		return NECKPKCEBJM - AINAKKLMPEA * (Vector3.Dot(NECKPKCEBJM, AINAKKLMPEA) * 2f);
	}
}

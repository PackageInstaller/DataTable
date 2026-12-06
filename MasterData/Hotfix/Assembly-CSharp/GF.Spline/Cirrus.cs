using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.Spline;

[ExecuteInEditMode]
public class Cirrus : MonoBehaviour
{
	[Serializable]
	private struct BoneBinding
	{
		public Transform bone;

		public float distanceFromRoot;

		public Quaternion frameToBoneRotation;

		public Vector3 bindFrameUp;

		public Vector3 bindWorldPosition;

		public Quaternion bindWorldRotation;

		public Vector3 bindLocalPosition;

		public Quaternion bindLocalRotation;
	}

	private const float DHMJLBDFJJA = 0.0001f;

	public Spline spline;

	public SkinnedMeshRenderer smr;

	private Transform LCHNDONNAPB;

	[Range(0f, 1f)]
	public float progress;

	[Range(0f, 1f)]
	public float growth = 1f;

	[Min(0f)]
	public float scale = 1f;

	public bool updateInEditMode = true;

	public bool keepRollStable = true;

	public Vector3 splineUpFallback = Vector3.up;

	[SerializeField]
	private List<BoneBinding> boneBindings = new List<BoneBinding>();

	private float LEGCIBOCCPB;

	private Spline BLMIMJPCLPM;

	private Transform DHJBCJODJIF;

	private int NJJEBGAJEEP;

	private int FKGKGCJDCGE;

	private bool EIPMOAHFJFH = true;

	private readonly HashSet<Transform> OIKFLLCFHLD = new HashSet<Transform>();

	private readonly Dictionary<Transform, Matrix4x4> DEEECEEPCMJ = new Dictionary<Transform, Matrix4x4>();

	private void NAJHBLKKABO()
	{
		DHNOPNNGDII(KOIOGLNOFPH: true);
		HFAILADNMPJ();
	}

	private Transform HJEPCGPEJJA(Transform[] MNDEJEILIJC)
	{
		if (MNDEJEILIJC == null || MNDEJEILIJC.Length == 0)
		{
			return null;
		}
		HashSet<Transform> hashSet = new HashSet<Transform>(MNDEJEILIJC);
		Transform transform = MNDEJEILIJC[0];
		Transform transform2 = transform;
		while (transform2 != null && transform2.parent != null && hashSet.Contains(transform2.parent))
		{
			transform2 = transform2.parent;
		}
		if (!(transform2 != null))
		{
			return transform;
		}
		return transform2;
	}

	private void NPFIBBNPIEH()
	{
		BLDDOAFPHBD();
		MBGMAOFMGGF();
		HHFENCHBLOC(spline);
		DGHDDNLBOBI();
		DHNOPNNGDII(KOIOGLNOFPH: false);
	}

	private void OnValidate()
	{
		progress = Mathf.Clamp01(progress);
		growth = Mathf.Clamp01(growth);
		scale = Mathf.Max(0f, scale);
		NPFIBBNPIEH();
		if (!Application.isPlaying && updateInEditMode)
		{
			HFAILADNMPJ();
		}
	}

	private Transform NFPIPHNAGOL(Transform JOCLPKEJGPM, HashSet<Transform> ICMGNMJFAJO)
	{
		if (JOCLPKEJGPM == null)
		{
			return null;
		}
		if (ICMGNMJFAJO == null || ICMGNMJFAJO.Count == 0)
		{
			if (JOCLPKEJGPM.childCount <= 0)
			{
				return null;
			}
			return JOCLPKEJGPM.GetChild(0);
		}
		for (int i = 0; i < JOCLPKEJGPM.childCount; i++)
		{
			Transform child = JOCLPKEJGPM.GetChild(i);
			if (ICMGNMJFAJO.Contains(child))
			{
				return child;
			}
		}
		return null;
	}

	private void LateUpdate()
	{
		if (Application.isPlaying || updateInEditMode)
		{
			HFAILADNMPJ();
		}
	}

	private Vector3 JGHLEPFILKO(Vector3 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = PIKAMOFOCNN(MAFGBGEHLBJ, Vector3.forward);
		Vector3 rhs = ((Mathf.Abs(Vector3.Dot(MAFGBGEHLBJ, Vector3.up)) < 0.99f) ? Vector3.up : Vector3.right);
		return Vector3.Cross(MAFGBGEHLBJ, rhs).normalized;
	}

	private Transform HJEPCGPEJJA(HashSet<Transform> HBEDJPHNKAC)
	{
		if (HBEDJPHNKAC == null || HBEDJPHNKAC.Count == 0)
		{
			return null;
		}
		Transform transform = null;
		foreach (Transform item in HBEDJPHNKAC)
		{
			if (item != null)
			{
				transform = item;
				break;
			}
		}
		if (transform == null)
		{
			return null;
		}
		Transform transform2 = transform;
		while (transform2 != null && transform2.parent != null && HBEDJPHNKAC.Contains(transform2.parent))
		{
			transform2 = transform2.parent;
		}
		if (!(transform2 != null))
		{
			return transform;
		}
		return transform2;
	}

	private Vector3 ICFGNKMNANG(Vector3 OKNEOPAPHGO, Vector3 EOOIKJNNCDD)
	{
		Vector3 vector = Vector3.ProjectOnPlane(EOOIKJNNCDD, OKNEOPAPHGO);
		if (vector.sqrMagnitude > 0.0001f)
		{
			return vector.normalized;
		}
		Vector3 vector2;
		if (spline != null)
		{
			vector2 = spline.transform.TransformDirection((splineUpFallback.sqrMagnitude > 0.0001f) ? splineUpFallback.normalized : Vector3.up);
		}
		else
		{
			vector2 = ((splineUpFallback.sqrMagnitude > 0.0001f) ? splineUpFallback.normalized : Vector3.up);
		}
		vector = Vector3.ProjectOnPlane(vector2, OKNEOPAPHGO);
		if (vector.sqrMagnitude > 0.0001f)
		{
			return vector.normalized;
		}
		return JGHLEPFILKO(OKNEOPAPHGO);
	}

	private void AMDEGDJHJKH()
	{
		HFAILADNMPJ();
	}

	private int JPEHHHGDMII(Transform CONEILLICCH, HashSet<Transform> ICMGNMJFAJO)
	{
		int num = 17;
		Transform transform = CONEILLICCH;
		while (transform != null)
		{
			num = num * 31 + transform.GetInstanceID();
			num = num * 31 + transform.childCount;
			transform = NFPIPHNAGOL(transform, ICMGNMJFAJO);
		}
		return num;
	}

	private bool BLDDOAFPHBD()
	{
		if (spline != null)
		{
			return true;
		}
		spline = GetComponent<Spline>();
		return spline != null;
	}

	private void HFAILADNMPJ()
	{
		if (!BLDDOAFPHBD() || spline == null)
		{
			return;
		}
		if (smr == null)
		{
			MBGMAOFMGGF();
		}
		DGHDDNLBOBI();
		if (EIPMOAHFJFH)
		{
			DHNOPNNGDII(KOIOGLNOFPH: false);
		}
		if (LCHNDONNAPB == null || boneBindings.Count == 0)
		{
			return;
		}
		float num = spline.LFBGOBBCKDE;
		if (num <= 0.0001f)
		{
			return;
		}
		float num2 = progress * num;
		float num3 = growth * scale;
		Transform transform = spline.transform;
		Vector3 vector = Vector3.zero;
		Vector3 bKJFOICPIGN = Vector3.zero;
		for (int i = 0; i < boneBindings.Count; i++)
		{
			BoneBinding boneBinding = boneBindings.get_Item(i);
			if (!(boneBinding.bone == null))
			{
				float mEEPBPJJGMN = num2 + boneBinding.distanceFromRoot * num3;
				spline.LEMPMANOANN(mEEPBPJJGMN, out var OPADFCOKLIM, out var OKNEOPAPHGO);
				Vector3 position = transform.TransformPoint(OPADFCOKLIM);
				Vector3 kABIAPCDDHC = transform.TransformDirection(OKNEOPAPHGO);
				kABIAPCDDHC = PIKAMOFOCNN(kABIAPCDDHC, (vector.sqrMagnitude > 0.0001f) ? vector : transform.forward);
				Vector3 upwards = ((i != 0 && keepRollStable) ? PHCODPPMMGM(bKJFOICPIGN, vector, kABIAPCDDHC) : ICFGNKMNANG(kABIAPCDDHC, boneBinding.bindFrameUp));
				Quaternion quaternion = Quaternion.LookRotation(kABIAPCDDHC, upwards);
				Quaternion rotation = quaternion * boneBinding.frameToBoneRotation;
				boneBinding.bone.SetPositionAndRotation(position, rotation);
				vector = kABIAPCDDHC;
				bKJFOICPIGN = quaternion * Vector3.up;
			}
		}
	}

	private void OnDisable()
	{
		HHFENCHBLOC(null);
	}

	private Vector3 GLJJOOJOAFN(Quaternion PEJMPHPFBFA, Vector3 KJHBGFCCFCE)
	{
		Vector3 vector = Vector3.ProjectOnPlane(PEJMPHPFBFA * Vector3.up, KJHBGFCCFCE);
		if (vector.sqrMagnitude > 0.0001f)
		{
			return vector.normalized;
		}
		Vector3 vector2 = Vector3.ProjectOnPlane(PEJMPHPFBFA * Vector3.right, KJHBGFCCFCE);
		if (vector2.sqrMagnitude > 0.0001f)
		{
			Vector3 vector3 = Vector3.Cross(KJHBGFCCFCE, vector2.normalized);
			if (vector3.sqrMagnitude > 0.0001f)
			{
				return vector3.normalized;
			}
		}
		return JGHLEPFILKO(KJHBGFCCFCE);
	}

	private Vector3 KPGNEDIGMKA(Vector3 CBPMPKEOGPA, Quaternion LABLNFKIJGJ, Vector3? IKFNEBPMKFK, Vector3? LEFINHGMCHI)
	{
		if (LEFINHGMCHI.HasValue)
		{
			return PIKAMOFOCNN(LEFINHGMCHI.Value - CBPMPKEOGPA, LABLNFKIJGJ * Vector3.forward);
		}
		if (IKFNEBPMKFK.HasValue)
		{
			return PIKAMOFOCNN(CBPMPKEOGPA - IKFNEBPMKFK.Value, LABLNFKIJGJ * Vector3.forward);
		}
		return PIKAMOFOCNN(LABLNFKIJGJ * Vector3.forward, Vector3.forward);
	}

	private Vector3 PHCODPPMMGM(Vector3 BKJFOICPIGN, Vector3 DAGJAKHMJIA, Vector3 BPGJCBAHMLG)
	{
		if (BKJFOICPIGN.sqrMagnitude <= 0.0001f || DAGJAKHMJIA.sqrMagnitude <= 0.0001f)
		{
			return ICFGNKMNANG(BPGJCBAHMLG, (BKJFOICPIGN.sqrMagnitude > 0.0001f) ? BKJFOICPIGN : Vector3.up);
		}
		Vector3 eOOIKJNNCDD = Quaternion.FromToRotation(DAGJAKHMJIA, BPGJCBAHMLG) * BKJFOICPIGN;
		return ICFGNKMNANG(BPGJCBAHMLG, eOOIKJNNCDD);
	}

	private void PKKOFGGILPC()
	{
		boneBindings.Clear();
		LEGCIBOCCPB = 0f;
		DHJBCJODJIF = null;
		NJJEBGAJEEP = 0;
		FKGKGCJDCGE = 0;
		EIPMOAHFJFH = true;
		OIKFLLCFHLD.Clear();
		DEEECEEPCMJ.Clear();
	}

	private void HHFENCHBLOC(Spline GOLFBCKODKK)
	{
		if (!(BLMIMJPCLPM == GOLFBCKODKK))
		{
			if (BLMIMJPCLPM != null)
			{
				BLMIMJPCLPM.DMHBIJDDLPH -= AMDEGDJHJKH;
			}
			BLMIMJPCLPM = GOLFBCKODKK;
			if (BLMIMJPCLPM != null)
			{
				BLMIMJPCLPM.DMHBIJDDLPH -= AMDEGDJHJKH;
				BLMIMJPCLPM.DMHBIJDDLPH += AMDEGDJHJKH;
			}
		}
	}

	private void NDPMCPAIHPD()
	{
		boneBindings.Clear();
		DEEECEEPCMJ.Clear();
	}

	private void MBGMAOFMGGF()
	{
		if (smr == null)
		{
			smr = GetComponentInChildren<SkinnedMeshRenderer>();
		}
		if (!(smr == null) && LCHNDONNAPB == null)
		{
			LCHNDONNAPB = ((smr.rootBone != null) ? smr.rootBone : HJEPCGPEJJA(smr.bones));
		}
	}

	private void DHNOPNNGDII(bool KOIOGLNOFPH)
	{
		Transform transform = ((LCHNDONNAPB != null) ? LCHNDONNAPB : HJEPCGPEJJA(OIKFLLCFHLD));
		if (transform == null)
		{
			PKKOFGGILPC();
		}
		else
		{
			if (!KOIOGLNOFPH && !EIPMOAHFJFH && boneBindings.Count > 0 && DHJBCJODJIF == transform)
			{
				return;
			}
			int num = JPEHHHGDMII(transform, OIKFLLCFHLD);
			if (!KOIOGLNOFPH && boneBindings.Count > 0 && DHJBCJODJIF == transform && NJJEBGAJEEP == num)
			{
				EIPMOAHFJFH = false;
				return;
			}
			boneBindings.Clear();
			DEEECEEPCMJ.Clear();
			LEGCIBOCCPB = 0f;
			bool flag = FBIIFNNALPE();
			Transform transform2 = transform;
			Transform transform3 = null;
			float num2 = 0f;
			while (transform2 != null)
			{
				Transform transform4 = NFPIPHNAGOL(transform2, OIKFLLCFHLD);
				EADGOHAHEEK(transform2, out var NMKNAJPAIIM, out var PCBCGFPMMGI);
				Vector3 NMKNAJPAIIM2;
				Quaternion PCBCGFPMMGI2;
				if (transform4 != null)
				{
					EADGOHAHEEK(transform4, out NMKNAJPAIIM2, out PCBCGFPMMGI2);
				}
				else
				{
					NMKNAJPAIIM2 = Vector3.zero;
					PCBCGFPMMGI2 = Quaternion.identity;
				}
				Vector3 NMKNAJPAIIM3;
				Quaternion PCBCGFPMMGI3;
				if (transform3 != null)
				{
					EADGOHAHEEK(transform3, out NMKNAJPAIIM3, out PCBCGFPMMGI3);
				}
				else
				{
					NMKNAJPAIIM3 = Vector3.zero;
					PCBCGFPMMGI3 = Quaternion.identity;
				}
				Vector3 vector = KPGNEDIGMKA(NMKNAJPAIIM, PCBCGFPMMGI, (transform3 != null) ? new Vector3?(NMKNAJPAIIM3) : ((Vector3?)null), (transform4 != null) ? new Vector3?(NMKNAJPAIIM2) : ((Vector3?)null));
				Vector3 vector2 = GLJJOOJOAFN(PCBCGFPMMGI, vector);
				Quaternion rotation = Quaternion.LookRotation(vector, vector2);
				Vector3 bindLocalPosition = ((flag && transform2.parent != null && DEEECEEPCMJ.ContainsKey(transform2.parent)) ? JNGOCLJLIIM(DEEECEEPCMJ.get_Item(transform2.parent).inverse, NMKNAJPAIIM) : transform2.localPosition);
				Quaternion bindLocalRotation = ((flag && transform2.parent != null && DEEECEEPCMJ.ContainsKey(transform2.parent)) ? (Quaternion.Inverse(DEEECEEPCMJ.get_Item(transform2.parent).rotation) * PCBCGFPMMGI) : transform2.localRotation);
				boneBindings.Add(new BoneBinding
				{
					bone = transform2,
					distanceFromRoot = num2,
					frameToBoneRotation = Quaternion.Inverse(rotation) * PCBCGFPMMGI,
					bindFrameUp = vector2,
					bindWorldPosition = NMKNAJPAIIM,
					bindWorldRotation = PCBCGFPMMGI,
					bindLocalPosition = bindLocalPosition,
					bindLocalRotation = bindLocalRotation
				});
				if (transform4 == null)
				{
					break;
				}
				num2 += Vector3.Distance(NMKNAJPAIIM, NMKNAJPAIIM2);
				transform3 = transform2;
				transform2 = transform4;
			}
			LEGCIBOCCPB = num2;
			DHJBCJODJIF = transform;
			NJJEBGAJEEP = num;
			EIPMOAHFJFH = false;
		}
	}

	private void OnEnable()
	{
		PKKOFGGILPC();
		NPFIBBNPIEH();
		HFAILADNMPJ();
	}

	private void Awake()
	{
		NPFIBBNPIEH();
		HFAILADNMPJ();
	}

	private bool FBIIFNNALPE()
	{
		if (smr == null || smr.sharedMesh == null)
		{
			return false;
		}
		Transform[] bones = smr.bones;
		Matrix4x4[] bindposes = smr.sharedMesh.bindposes;
		if (bones == null || bindposes == null || bones.Length == 0 || bones.Length != bindposes.Length)
		{
			return false;
		}
		Matrix4x4 localToWorldMatrix = smr.transform.localToWorldMatrix;
		for (int i = 0; i < bones.Length; i++)
		{
			Transform transform = bones[i];
			if (!(transform == null))
			{
				Matrix4x4 value = localToWorldMatrix * bindposes[i].inverse;
				DEEECEEPCMJ.set_Item(transform, value);
			}
		}
		return DEEECEEPCMJ.Count > 0;
	}

	private void NAHFNPOMAPC()
	{
		if (boneBindings == null || boneBindings.Count == 0)
		{
			return;
		}
		for (int i = 0; i < boneBindings.Count; i++)
		{
			BoneBinding boneBinding = boneBindings.get_Item(i);
			if (!(boneBinding.bone == null))
			{
				boneBinding.bone.localPosition = boneBinding.bindLocalPosition;
				boneBinding.bone.localRotation = boneBinding.bindLocalRotation;
			}
		}
	}

	private Vector3 JNGOCLJLIIM(Matrix4x4 OEMIGGHLOKM, Vector3 PLBJLNMMDCI)
	{
		return OEMIGGHLOKM.MultiplyPoint3x4(PLBJLNMMDCI);
	}

	private int DPNAKFKBAKO(Transform[] MNDEJEILIJC)
	{
		int num = 17;
		foreach (Transform transform in MNDEJEILIJC)
		{
			num = num * 31 + ((transform != null) ? transform.GetInstanceID() : 0);
		}
		return num;
	}

	private bool DGHDDNLBOBI()
	{
		if (smr == null)
		{
			if (OIKFLLCFHLD.Count > 0 || FKGKGCJDCGE != 0)
			{
				OIKFLLCFHLD.Clear();
				FKGKGCJDCGE = 0;
				EIPMOAHFJFH = true;
			}
			return false;
		}
		Transform[] bones = smr.bones;
		if (bones == null || bones.Length == 0)
		{
			if (OIKFLLCFHLD.Count > 0 || FKGKGCJDCGE != 0)
			{
				OIKFLLCFHLD.Clear();
				FKGKGCJDCGE = 0;
				EIPMOAHFJFH = true;
			}
			return false;
		}
		int num = DPNAKFKBAKO(bones);
		if (num == FKGKGCJDCGE && OIKFLLCFHLD.Count > 0)
		{
			return true;
		}
		OIKFLLCFHLD.Clear();
		foreach (Transform transform in bones)
		{
			if (transform != null)
			{
				OIKFLLCFHLD.Add(transform);
			}
		}
		if (num != FKGKGCJDCGE)
		{
			FKGKGCJDCGE = num;
			EIPMOAHFJFH = true;
		}
		return OIKFLLCFHLD.Count > 0;
	}

	private Vector3 PIKAMOFOCNN(Vector3 KABIAPCDDHC, Vector3 HHENFOPAKGD)
	{
		if (KABIAPCDDHC.sqrMagnitude > 0.0001f)
		{
			return KABIAPCDDHC.normalized;
		}
		if (HHENFOPAKGD.sqrMagnitude > 0.0001f)
		{
			return HHENFOPAKGD.normalized;
		}
		return Vector3.forward;
	}

	private void EADGOHAHEEK(Transform AJLOLMHNIPN, out Vector3 NMKNAJPAIIM, out Quaternion PCBCGFPMMGI)
	{
		if (DEEECEEPCMJ.TryGetValue(AJLOLMHNIPN, out var value))
		{
			NMKNAJPAIIM = value.MultiplyPoint3x4(Vector3.zero);
			PCBCGFPMMGI = value.rotation;
		}
		else
		{
			NMKNAJPAIIM = AJLOLMHNIPN.position;
			PCBCGFPMMGI = AJLOLMHNIPN.rotation;
		}
	}
}

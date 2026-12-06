using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace VLB;

[RequireComponent(typeof(VolumetricLightBeam))]
[ExecuteInEditMode]
[HelpURL("http://saladgamer.com/vlb-doc/comp-dynocclusion/")]
[DisallowMultipleComponent]
public class DynamicOcclusion : MonoBehaviour
{
	public class FJOMNILPGGE
	{
		public Vector3 PLBJLNMMDCI;

		public Vector3 EDMLKCMJGCP;

		public float MEEPBPJJGMN;

		private Collider2D DFAOAJLMDIH;

		private Collider PGGAJPLDJJG;

		public bool BFIJEMHCEJH
		{
			get
			{
				if (!DFAOAJLMDIH)
				{
					return PGGAJPLDJJG;
				}
				return true;
			}
		}

		public string LOFOELMBDBM
		{
			get
			{
				if ((bool)PGGAJPLDJJG)
				{
					return PGGAJPLDJJG.name;
				}
				if ((bool)DFAOAJLMDIH)
				{
					return DFAOAJLMDIH.name;
				}
				return "null collider";
			}
		}

		public Bounds DFADCJIPDON
		{
			get
			{
				if ((bool)PGGAJPLDJJG)
				{
					return PGGAJPLDJJG.bounds;
				}
				if ((bool)DFAOAJLMDIH)
				{
					return DFAOAJLMDIH.bounds;
				}
				return default;
			}
		}

		public FJOMNILPGGE(RaycastHit OIOFLIMGKAO)
		{
			PLBJLNMMDCI = OIOFLIMGKAO.point;
			EDMLKCMJGCP = OIOFLIMGKAO.normal;
			MEEPBPJJGMN = OIOFLIMGKAO.distance;
			PGGAJPLDJJG = OIOFLIMGKAO.collider;
			DFAOAJLMDIH = null;
		}

		public FJOMNILPGGE()
		{
			PLBJLNMMDCI = Vector3.zero;
			EDMLKCMJGCP = Vector3.zero;
			MEEPBPJJGMN = 0f;
			DFAOAJLMDIH = null;
			PGGAJPLDJJG = null;
		}

		public FJOMNILPGGE(RaycastHit2D LDDILCKNCCA)
		{
			PLBJLNMMDCI = LDDILCKNCCA.point;
			EDMLKCMJGCP = LDDILCKNCCA.normal;
			MEEPBPJJGMN = LDDILCKNCCA.distance;
			DFAOAJLMDIH = LDDILCKNCCA.collider;
			PGGAJPLDJJG = null;
		}
	}

	private enum BCEPKABEIIN
	{
		Up,
		Right,
		Down,
		Left
	}

	public MGGKBJOEFMG dimensions;

	public LayerMask layerMask = CMMJLJNNANI.BPBGFHGKHPH;

	public bool considerTriggers;

	public float minOccluderArea;

	public int waitFrameCount = 3;

	public float minSurfaceRatio = 0.5f;

	public float maxSurfaceDot = 0.25f;

	public LOHOFPGCLNI planeAlignment;

	public float planeOffset = 0.1f;

	public float fadeDistanceToPlane = 0.25f;

	[CompilerGenerated]
	private FJOMNILPGGE FFMIBFONGAJ__BackingField;

	private VolumetricLightBeam CPNPMCFGFCP;

	private int JENIEFLBELO;

	private float HDPCJMDOOHK = 1f;

	[CompilerGenerated]
	private Plane CCAJIKNHAMJ__BackingField;

	private uint NDDHPABDFLP;

	public FJOMNILPGGE FMOBOOJJJDJ
	{
		[CompilerGenerated]
		get
		{
			return FFMIBFONGAJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFMIBFONGAJ__BackingField = value;
		}
	}

	public Plane HCJAOOIFODM
	{
		[CompilerGenerated]
		get
		{
			return CCAJIKNHAMJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCAJIKNHAMJ__BackingField = value;
		}
	}

	private QueryTriggerInteraction FPHAKCAMBOI
	{
		get
		{
			if (!considerTriggers)
			{
				return QueryTriggerInteraction.Ignore;
			}
			return QueryTriggerInteraction.Collide;
		}
	}

	private float JFGBANJECPB => CPNPMCFGFCP.fallOffEnd * HDPCJMDOOHK * transform.lossyScale.z;

	private void GLJAIPHCOCB()
	{
		FJOMNILPGGE fJOMNILPGGE = PKBOMFPDDKH(transform.position, transform.forward);
		if (NJLIHDJHBFK(fJOMNILPGGE))
		{
			if (minSurfaceRatio > 0.5f)
			{
				for (uint num = 0u; num < (uint)Enum.GetValues(typeof(BCEPKABEIIN)).Length; num++)
				{
					Vector3 vector = FALOGGGHMHL(num + NDDHPABDFLP);
					Vector3 vector2 = transform.position + vector * CPNPMCFGFCP.coneRadiusStart * (minSurfaceRatio * 2f - 1f);
					Vector3 vector3 = transform.position + transform.forward * CPNPMCFGFCP.fallOffEnd + vector * CPNPMCFGFCP.JBKNPKEMAOM * (minSurfaceRatio * 2f - 1f);
					FJOMNILPGGE fJOMNILPGGE2 = PKBOMFPDDKH(vector2, vector3 - vector2);
					if (NJLIHDJHBFK(fJOMNILPGGE2))
					{
						if (fJOMNILPGGE2.MEEPBPJJGMN > fJOMNILPGGE.MEEPBPJJGMN)
						{
							fJOMNILPGGE = fJOMNILPGGE2;
						}
						continue;
					}
					NDDHPABDFLP = num;
					EIOKHKHAFFL();
					return;
				}
			}
			CKINDAAJEGA(fJOMNILPGGE);
		}
		else
		{
			EIOKHKHAFFL();
		}
	}

	private bool NJLIHDJHBFK(FJOMNILPGGE HCAMKFEPJJI)
	{
		if (HCAMKFEPJJI.BFIJEMHCEJH)
		{
			return Vector3.Dot(HCAMKFEPJJI.EDMLKCMJGCP, -transform.forward) >= maxSurfaceDot;
		}
		return false;
	}

	private void GGEMCPNCCAB(Plane JEOOLAIDHGC)
	{
		JEOOLAIDHGC = JEOOLAIDHGC.POMOLHCJFBL(JEOOLAIDHGC.normal * planeOffset);
		MABFIDMCABG(JEOOLAIDHGC);
		CPNPMCFGFCP.CEDFBBJEICN(this);
	}

	private void OnEnable()
	{
		CPNPMCFGFCP = GetComponent<VolumetricLightBeam>();
		FMOBOOJJJDJ = null;
	}

	private void OnValidate()
	{
		minOccluderArea = Mathf.Max(minOccluderArea, 0f);
		waitFrameCount = Mathf.Clamp(waitFrameCount, 1, 60);
		fadeDistanceToPlane = Mathf.Max(fadeDistanceToPlane, 0f);
	}

	private FJOMNILPGGE IBLAINJPBEJ(Vector3 NGDMDEJLKGG, Vector3 NLEHNENFBDG)
	{
		RaycastHit[] array = Physics.RaycastAll(NGDMDEJLKGG, NLEHNENFBDG, JFGBANJECPB, layerMask.value, FPHAKCAMBOI);
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].collider.bounds.FMGLJLPIHIP() >= minOccluderArea && array[i].distance < num2)
			{
				num2 = array[i].distance;
				num = i;
			}
		}
		if (num != -1)
		{
			return new FJOMNILPGGE(array[num]);
		}
		return new FJOMNILPGGE();
	}

	private FJOMNILPGGE MKCFKGPDACO(Vector3 NGDMDEJLKGG, Vector3 NLEHNENFBDG)
	{
		RaycastHit2D[] array = Physics2D.RaycastAll(new Vector2(NGDMDEJLKGG.x, NGDMDEJLKGG.y), new Vector2(NLEHNENFBDG.x, NLEHNENFBDG.y), JFGBANJECPB, layerMask.value);
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			if ((considerTriggers || !array[i].collider.isTrigger) && array[i].collider.bounds.FMGLJLPIHIP() >= minOccluderArea && array[i].distance < num2)
			{
				num2 = array[i].distance;
				num = i;
			}
		}
		if (num != -1)
		{
			return new FJOMNILPGGE(array[num]);
		}
		return new FJOMNILPGGE();
	}

	public bool HOBNLPIKMFB(Collider KILFPECINGN)
	{
		if (!HCJAOOIFODM.AFFJPPPMDLD())
		{
			return false;
		}
		return !GeometryUtility.TestPlanesAABB(new Plane[1] { HCJAOOIFODM }, KILFPECINGN.bounds);
	}

	private void MABFIDMCABG(Plane JEOOLAIDHGC)
	{
		HCJAOOIFODM = JEOOLAIDHGC;
	}

	private void CAEGCPOHHPC()
	{
		MABFIDMCABG(default);
		CPNPMCFGFCP.CEDFBBJEICN(null);
	}

	private Vector3 DFKIPPDJBPP(Vector3 MAFGBGEHLBJ, float OFHHJODCMLK)
	{
		float num = OFHHJODCMLK * 0.5f;
		return Quaternion.Euler(UnityEngine.Random.Range(0f - num, num), UnityEngine.Random.Range(0f - num, num), UnityEngine.Random.Range(0f - num, num)) * MAFGBGEHLBJ;
	}

	private void Start()
	{
		if (Application.isPlaying)
		{
			TriggerZone component = GetComponent<TriggerZone>();
			if ((bool)component)
			{
				HDPCJMDOOHK = Mathf.Max(1f, component.rangeMultiplier);
			}
		}
	}

	private FJOMNILPGGE PKBOMFPDDKH(Vector3 NGDMDEJLKGG, Vector3 NLEHNENFBDG)
	{
		if (dimensions != MGGKBJOEFMG.Occluders2D)
		{
			return IBLAINJPBEJ(NGDMDEJLKGG, NLEHNENFBDG);
		}
		return MKCFKGPDACO(NGDMDEJLKGG, NLEHNENFBDG);
	}

	private Vector3 FALOGGGHMHL(uint MGGJKCPLLFL)
	{
		MGGJKCPLLFL %= (uint)Enum.GetValues(typeof(BCEPKABEIIN)).Length;
		return MGGJKCPLLFL switch
		{
			0u => transform.up, 
			1u => transform.right, 
			2u => -transform.up, 
			3u => -transform.right, 
			_ => Vector3.zero, 
		};
	}

	private void CKINDAAJEGA(FJOMNILPGGE HCAMKFEPJJI)
	{
		LOHOFPGCLNI lOHOFPGCLNI = planeAlignment;
		if (lOHOFPGCLNI != LOHOFPGCLNI.Surface && lOHOFPGCLNI == LOHOFPGCLNI.Beam)
		{
			GGEMCPNCCAB(new Plane(-transform.forward, HCAMKFEPJJI.PLBJLNMMDCI));
		}
		else
		{
			GGEMCPNCCAB(new Plane(HCAMKFEPJJI.EDMLKCMJGCP, HCAMKFEPJJI.PLBJLNMMDCI));
		}
		FMOBOOJJJDJ = HCAMKFEPJJI;
	}

	private void OnDisable()
	{
		EIOKHKHAFFL();
	}

	private void EIOKHKHAFFL()
	{
		CAEGCPOHHPC();
		FMOBOOJJJDJ = null;
	}

	private void LateUpdate()
	{
		if (JENIEFLBELO <= 0)
		{
			GLJAIPHCOCB();
			JENIEFLBELO = waitFrameCount;
		}
		JENIEFLBELO--;
	}
}

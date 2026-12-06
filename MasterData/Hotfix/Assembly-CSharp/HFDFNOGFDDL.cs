using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using UnityEngine;
using UnityEngine.AI;

public sealed class HFDFNOGFDDL
{
	public sealed class HEOLKBNIMLA
	{
		public NavMeshLink CGLOBFDDGLJ;

		public Vector3 ODBJCNAFLFG;

		public Vector3 INBGJKIBEHO;

		public Vector3 GKAJGGPDEPI;

		public Vector3 KKGEHCPMFDC;

		public bool PBPBCHLBOHG;

		public bool HACDKFALHOD;

		public bool KPJMJDBIFAE;

		public bool AOPIHMAHJAP;

		public bool IMBGKJEDFNL;

		public NavMeshPathStatus EJOEPBPIHMF = NavMeshPathStatus.PathInvalid;

		public string MAAHNFPPCKM;
	}

	private const string LOGDKFALKIG = "CarrierNav";

	private const float KDDAJNJCAEM = 0.35f;

	private const float GMFHFEDELBP = 0.5f;

	private const float BINBKGJJHOA = 0.2f;

	private const float COFGHADMPON = 0.5f;

	public const float OCMCLIJOBGO = 2f;

	public const float BFEMMCAGNJL = 0.4f;

	private const float JPOOAKIDPCP = 0.25f;

	private const float HOBOEDEMNEG = 5000f;

	private GameObject HGPODEEDBEF;

	private DarKovRuntimeNavMeshRegion KLACBCEDCCH;

	private bool BDECBADFDKC;

	private NavMeshData CMEDEBOELMN;

	private readonly List<NavMeshLink> PEHHBBELALE = new List<NavMeshLink>();

	private readonly List<Vector3> OBKOOMAAPCG = new List<Vector3>();

	private readonly List<Vector3> HPIMICOHKPN = new List<Vector3>();

	[CompilerGenerated]
	private float BHPLGIIANAB__BackingField = 2f;

	[CompilerGenerated]
	private float DDDCHHALPEE__BackingField = 0.4f;

	public static readonly BLCMKMIGPLB[] IONEBDDAIKA = new BLCMKMIGPLB[4]
	{
		BLCMKMIGPLB.PosX,
		BLCMKMIGPLB.NegX,
		BLCMKMIGPLB.PosZ,
		BLCMKMIGPLB.NegZ
	};

	public bool NLFHNHPEALH => KLACBCEDCCH != null;

	public bool BINJHGPIMCI
	{
		get
		{
			if (KLACBCEDCCH != null)
			{
				return KLACBCEDCCH.BINJHGPIMCI;
			}
			return false;
		}
	}

	public float HHFMIMNONOL
	{
		[CompilerGenerated]
		get
		{
			return BHPLGIIANAB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHPLGIIANAB__BackingField = value;
		}
	}

	public float PHJPKDECOHA
	{
		[CompilerGenerated]
		get
		{
			return DDDCHHALPEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DDDCHHALPEE__BackingField = value;
		}
	}

	public List<HEOLKBNIMLA> IHCFNADEAJN(float JIFCOIFJCOE, float OLIMBPEFBFO, bool GHMDDJNJGPG)
	{
		JIFCOIFJCOE = ((float.IsNaN(JIFCOIFJCOE) || float.IsInfinity(JIFCOIFJCOE)) ? 2f : Mathf.Clamp(JIFCOIFJCOE, 0.5f, 10f));
		OLIMBPEFBFO = ((float.IsNaN(OLIMBPEFBFO) || float.IsInfinity(OLIMBPEFBFO)) ? 0.4f : Mathf.Clamp(OLIMBPEFBFO, 0.05f, 0.4f));
		List<HEOLKBNIMLA> list = new List<HEOLKBNIMLA>();
		for (int i = 0; i < PEHHBBELALE.Count; i++)
		{
			NavMeshLink navMeshLink = PEHHBBELALE.get_Item(i);
			if (!(navMeshLink == null))
			{
				list.Add(new HEOLKBNIMLA
				{
					CGLOBFDDGLJ = navMeshLink,
					AOPIHMAHJAP = navMeshLink.enabled,
					ODBJCNAFLFG = navMeshLink.transform.position + navMeshLink.transform.rotation * OBKOOMAAPCG.get_Item(i),
					INBGJKIBEHO = navMeshLink.transform.position + navMeshLink.transform.rotation * HPIMICOHKPN.get_Item(i)
				});
			}
		}
		if (GHMDDJNJGPG && !BINJHGPIMCI)
		{
			foreach (HEOLKBNIMLA item in list)
			{
				item.MAAHNFPPCKM = "Carrier is not docked; links cannot be enabled while moving";
			}
			return list;
		}
		if (GHMDDJNJGPG)
		{
			foreach (HEOLKBNIMLA item2 in list)
			{
				item2.CGLOBFDDGLJ.enabled = false;
			}
		}
		NavMeshSurface navMeshSurface = KLACBCEDCCH?.GLJMIKCKBDL;
		if (navMeshSurface == null || navMeshSurface.AGOMJJPIGOP == null)
		{
			foreach (HEOLKBNIMLA item3 in list)
			{
				item3.MAAHNFPPCKM = "CarrierNavData is missing";
			}
			return list;
		}
		Vector3 vector = Vector3.up * 5000f;
		NavMeshDataInstance navMeshDataInstance = NavMesh.AddNavMeshData(navMeshSurface.AGOMJJPIGOP, navMeshSurface.transform.position + vector, navMeshSurface.transform.rotation);
		if (!navMeshDataInstance.valid)
		{
			foreach (HEOLKBNIMLA item4 in list)
			{
				item4.MAAHNFPPCKM = "Failed to create the carrier NavMesh query instance";
			}
			return list;
		}
		try
		{
			NavMeshQueryFilter mODJLNFBHEH = new NavMeshQueryFilter
			{
				agentTypeID = navMeshSurface.JBMKPLJNBDA,
				areaMask = -1
			};
			foreach (HEOLKBNIMLA item5 in list)
			{
				KJBKLOAIFJH(item5, vector, mODJLNFBHEH, JIFCOIFJCOE, OLIMBPEFBFO);
			}
		}
		finally
		{
			navMeshDataInstance.Remove();
		}
		if (GHMDDJNJGPG)
		{
			HHFMIMNONOL = JIFCOIFJCOE;
			PHJPKDECOHA = OLIMBPEFBFO;
			foreach (HEOLKBNIMLA item6 in list)
			{
				NavMeshLink cGLOBFDDGLJ = item6.CGLOBFDDGLJ;
				cGLOBFDDGLJ.enabled = false;
				if (item6.KPJMJDBIFAE)
				{
					cGLOBFDDGLJ.enabled = true;
					Quaternion quaternion = Quaternion.Inverse(cGLOBFDDGLJ.transform.rotation);
					cGLOBFDDGLJ.JNLDMJGCKEP = quaternion * (item6.GKAJGGPDEPI - cGLOBFDDGLJ.transform.position);
					cGLOBFDDGLJ.EGOOMCHELHO = quaternion * (item6.KKGEHCPMFDC - cGLOBFDDGLJ.transform.position);
				}
			}
			DMAIBPDOCDD.PHJDODJPJOB?.FAJCGCOEAEF();
			bool flag = false;
			foreach (HEOLKBNIMLA item7 in list)
			{
				if (item7.KPJMJDBIFAE)
				{
					NavMeshPath navMeshPath = new NavMeshPath();
					NavMeshQueryFilter filter = new NavMeshQueryFilter
					{
						agentTypeID = item7.CGLOBFDDGLJ.JBMKPLJNBDA,
						areaMask = -1
					};
					bool flag2 = NavMesh.CalculatePath(item7.GKAJGGPDEPI, item7.KKGEHCPMFDC, filter, navMeshPath);
					item7.IMBGKJEDFNL = true;
					item7.EJOEPBPIHMF = (flag2 ? navMeshPath.status : NavMeshPathStatus.PathInvalid);
					if (item7.EJOEPBPIHMF != NavMeshPathStatus.PathComplete)
					{
						item7.KPJMJDBIFAE = false;
						item7.CGLOBFDDGLJ.enabled = false;
						flag = true;
						item7.MAAHNFPPCKM = $"Target found but no complete path after applying the link: {item7.EJOEPBPIHMF}";
					}
				}
			}
			if (flag)
			{
				DMAIBPDOCDD.PHJDODJPJOB?.FAJCGCOEAEF();
			}
		}
		return list;
	}

	private static void KJBKLOAIFJH(HEOLKBNIMLA PLDNADKNAIA, Vector3 MKEGPMGNMDA, NavMeshQueryFilter MODJLNFBHEH, float JIFCOIFJCOE, float OLIMBPEFBFO)
	{
		if (!NavMesh.SamplePosition(PLDNADKNAIA.ODBJCNAFLFG + MKEGPMGNMDA, out var hit, 0.5f, MODJLNFBHEH))
		{
			PLDNADKNAIA.MAAHNFPPCKM = "No carrier NavMesh within 0.5m of the start; check CarryCenter, FloorYOffset and the bake";
			return;
		}
		PLDNADKNAIA.PBPBCHLBOHG = true;
		PLDNADKNAIA.GKAJGGPDEPI = hit.position - MKEGPMGNMDA;
		Vector3 vector = PLDNADKNAIA.INBGJKIBEHO - PLDNADKNAIA.ODBJCNAFLFG;
		vector.y = 0f;
		vector.Normalize();
		Vector3 vector2 = Vector3.Cross(Vector3.up, vector);
		Vector3 vector3 = PLDNADKNAIA.ODBJCNAFLFG + vector * 0.35f;
		vector3.y = PLDNADKNAIA.GKAJGGPDEPI.y;
		float num = PLDNADKNAIA.CGLOBFDDGLJ.FGCMPAFPBJP * 0.5f;
		int num2 = Mathf.Clamp(Mathf.CeilToInt(num / 0.5f), 1, 16);
		int num3 = Mathf.CeilToInt(JIFCOIFJCOE / 0.25f);
		float num4 = float.MaxValue;
		float num5 = float.MaxValue;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		for (int i = 0; i <= num3; i++)
		{
			for (int j = -num2; j <= num2; j++)
			{
				if (!NavMesh.SamplePosition(vector3 + vector * Mathf.Min((float)i * 0.25f, JIFCOIFJCOE) + vector2 * (num * (float)j / (float)num2), out var hit2, 0.5f, MODJLNFBHEH))
				{
					continue;
				}
				Vector3 lhs = hit2.position - vector3;
				float num9 = Vector3.Dot(lhs, vector);
				float num10 = Mathf.Abs(Vector3.Dot(lhs, vector2));
				bool flag = num9 >= 0.05f && num9 <= JIFCOIFJCOE + 0.001f && num10 <= num + 0.001f;
				bool flag2 = Mathf.Abs(hit2.position.y - PLDNADKNAIA.GKAJGGPDEPI.y) <= OLIMBPEFBFO;
				bool flag3 = NavMesh.SamplePosition(hit2.position + MKEGPMGNMDA, out var _, 0.05f, MODJLNFBHEH);
				if ((!flag || !flag2) | flag3)
				{
					if (!flag)
					{
						num8++;
					}
					if (!flag2)
					{
						num6++;
					}
					if (flag3)
					{
						num7++;
					}
					float sqrMagnitude = (hit2.position - PLDNADKNAIA.INBGJKIBEHO).sqrMagnitude;
					if (!PLDNADKNAIA.KPJMJDBIFAE && sqrMagnitude < num5)
					{
						num5 = sqrMagnitude;
						PLDNADKNAIA.HACDKFALHOD = true;
						PLDNADKNAIA.KKGEHCPMFDC = hit2.position;
					}
				}
				else if (lhs.sqrMagnitude < num4)
				{
					num4 = lhs.sqrMagnitude;
					PLDNADKNAIA.HACDKFALHOD = (PLDNADKNAIA.KPJMJDBIFAE = true);
					PLDNADKNAIA.KKGEHCPMFDC = hit2.position;
				}
			}
		}
		PLDNADKNAIA.MAAHNFPPCKM = (PLDNADKNAIA.KPJMJDBIFAE ? $"Target found: distance={Vector3.Distance(vector3, PLDNADKNAIA.KKGEHCPMFDC):F2}m, heightDelta={PLDNADKNAIA.KKGEHCPMFDC.y - PLDNADKNAIA.GKAJGGPDEPI.y:F3}m" : $"No valid target: search={JIFCOIFJCOE:F2}m, heightTolerance={OLIMBPEFBFO:F2}m; rejected height={num6}, carrier={num7}, direction={num8}");
	}

	public void DNGOOEBKGBL(Transform EBAOKFMHBBK, NavMeshData NHFLJPCGAKA, Vector3 KHILNMLJJBN, Vector2 DKGMOEBPAEL, float KKIJLGMOOJM, BLCMKMIGPLB HOOHCPJLKKK)
	{
		if (!(EBAOKFMHBBK == null))
		{
			GCOIBHGFMOC();
			HGPODEEDBEF = new GameObject("CarrierNav");
			HGPODEEDBEF.SetActive(value: false);
			HGPODEEDBEF.transform.SetParent(EBAOKFMHBBK, worldPositionStays: false);
			NavMeshSurface navMeshSurface = HGPODEEDBEF.AddComponent<NavMeshSurface>();
			navMeshSurface.HKFFBAGGKLP = BEBKEJEFDPL.Children;
			KLACBCEDCCH = HGPODEEDBEF.AddComponent<DarKovRuntimeNavMeshRegion>();
			KLACBCEDCCH.HKEHOLENDNK = false;
			KLACBCEDCCH.FAIEDPIBLML = false;
			KLACBCEDCCH.PJFOKNPFLKF = true;
			KLACBCEDCCH.MPKKMGGENOG = true;
			KLACBCEDCCH.JDPEEEHNBAI = false;
			KLACBCEDCCH.CGMECBHEBPH = ANNALADNCEI;
			HGPODEEDBEF.SetActive(value: true);
			navMeshSurface.AGOMJJPIGOP = KOKCEHBNHOB(NHFLJPCGAKA, KHILNMLJJBN, DKGMOEBPAEL, KKIJLGMOOJM);
			BDECBADFDKC = navMeshSurface.AGOMJJPIGOP != null;
			if (!BDECBADFDKC)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[CarrierNav] " + EBAOKFMHBBK.name + " has no usable carrier nav data, bake it via DkElevatorConfig; stops will not be walkable");
			}
			CLJBCPLCANL(HGPODEEDBEF, KHILNMLJJBN, DKGMOEBPAEL, KKIJLGMOOJM, HOOHCPJLKKK);
		}
	}

	public static bool IENKDBHPLIN(BLCMKMIGPLB JHFANBOIACB, Vector3 KHILNMLJJBN, Vector2 DKGMOEBPAEL, float KKIJLGMOOJM, out Vector3 CONEILLICCH, out Vector3 JCECOLIPJCB, out Vector3 KKBFDBDKJOA, out float FGCMPAFPBJP)
	{
		CONEILLICCH = (JCECOLIPJCB = (KKBFDBDKJOA = Vector3.zero));
		FGCMPAFPBJP = 0f;
		if (DKGMOEBPAEL.x <= 0f || DKGMOEBPAEL.y <= 0f)
		{
			return false;
		}
		Vector3 vector;
		Vector3 vector2;
		float num;
		switch (JHFANBOIACB)
		{
		case BLCMKMIGPLB.PosX:
			vector = new Vector3(DKGMOEBPAEL.x, 0f, 0f);
			vector2 = Vector3.right;
			KKBFDBDKJOA = Vector3.forward;
			num = DKGMOEBPAEL.y * 2f;
			break;
		case BLCMKMIGPLB.NegX:
			vector = new Vector3(0f - DKGMOEBPAEL.x, 0f, 0f);
			vector2 = Vector3.left;
			KKBFDBDKJOA = Vector3.forward;
			num = DKGMOEBPAEL.y * 2f;
			break;
		case BLCMKMIGPLB.PosZ:
			vector = new Vector3(0f, 0f, DKGMOEBPAEL.y);
			vector2 = Vector3.forward;
			KKBFDBDKJOA = Vector3.right;
			num = DKGMOEBPAEL.x * 2f;
			break;
		case BLCMKMIGPLB.NegZ:
			vector = new Vector3(0f, 0f, 0f - DKGMOEBPAEL.y);
			vector2 = Vector3.back;
			KKBFDBDKJOA = Vector3.right;
			num = DKGMOEBPAEL.x * 2f;
			break;
		default:
			return false;
		}
		vector += new Vector3(KHILNMLJJBN.x, KKIJLGMOOJM, KHILNMLJJBN.z);
		FGCMPAFPBJP = Mathf.Max(0.2f, num - 0.4f);
		CONEILLICCH = vector - vector2 * 0.35f;
		JCECOLIPJCB = vector + vector2 * 0.5f;
		return true;
	}

	private NavMeshData KOKCEHBNHOB(NavMeshData NHFLJPCGAKA, Vector3 KHILNMLJJBN, Vector2 DKGMOEBPAEL, float KKIJLGMOOJM)
	{
		if (NHFLJPCGAKA == null || LKDNGLIEFPB.CGIKAJKOHFJ(NHFLJPCGAKA, 0))
		{
			return NHFLJPCGAKA;
		}
		CMEDEBOELMN = IMBOKDHEPAH.LCDPGLOIAGK(KHILNMLJJBN, DKGMOEBPAEL, KKIJLGMOOJM);
		ICGIBJMKKJL.JDBICMFCDPD("[CarrierNav] Baked data '" + NHFLJPCGAKA.name + "' has no Humanoid polygons; rebuilt from the configured carrier floor: " + ((CMEDEBOELMN != null) ? "success" : "failed"));
		return CMEDEBOELMN;
	}

	public void GCOIBHGFMOC()
	{
		if (KLACBCEDCCH != null)
		{
			KLACBCEDCCH.IDJIBAKHKNL();
			KLACBCEDCCH.CGMECBHEBPH = null;
			KLACBCEDCCH = null;
		}
		if (HGPODEEDBEF != null)
		{
			Object.Destroy(HGPODEEDBEF);
			HGPODEEDBEF = null;
		}
		if (CMEDEBOELMN != null)
		{
			Object.Destroy(CMEDEBOELMN);
			CMEDEBOELMN = null;
		}
		BDECBADFDKC = false;
		HHFMIMNONOL = 2f;
		PHJPKDECOHA = 0.4f;
		PEHHBBELALE.Clear();
		OBKOOMAAPCG.Clear();
		HPIMICOHKPN.Clear();
	}

	public void MBJEFIAFNJN()
	{
		if (!(KLACBCEDCCH == null) && BDECBADFDKC)
		{
			if (KLACBCEDCCH.BINJHGPIMCI)
			{
				ANNALADNCEI();
			}
			else if (!KLACBCEDCCH.MBJEFIAFNJN())
			{
				ICGIBJMKKJL.JDBICMFCDPD("[CarrierNav] dock failed under " + HGPODEEDBEF.transform.parent?.name + ", carrier floor is not walkable at this stop");
			}
		}
	}

	private void CLJBCPLCANL(GameObject NMHIDLMLBHE, Vector3 KHILNMLJJBN, Vector2 DKGMOEBPAEL, float KKIJLGMOOJM, BLCMKMIGPLB HOOHCPJLKKK)
	{
		BLCMKMIGPLB[] iONEBDDAIKA = IONEBDDAIKA;
		foreach (BLCMKMIGPLB bLCMKMIGPLB in iONEBDDAIKA)
		{
			if ((HOOHCPJLKKK & bLCMKMIGPLB) != 0 && IENKDBHPLIN(bLCMKMIGPLB, KHILNMLJJBN, DKGMOEBPAEL, KKIJLGMOOJM, out var CONEILLICCH, out var JCECOLIPJCB, out var _, out var FGCMPAFPBJP))
			{
				GameObject gameObject = new GameObject("Door" + bLCMKMIGPLB);
				gameObject.transform.SetParent(NMHIDLMLBHE.transform, worldPositionStays: false);
				NavMeshLink navMeshLink = gameObject.AddComponent<NavMeshLink>();
				navMeshLink.JNLDMJGCKEP = CONEILLICCH;
				navMeshLink.EGOOMCHELHO = JCECOLIPJCB;
				navMeshLink.FGCMPAFPBJP = FGCMPAFPBJP;
				navMeshLink.BMNKGJDAJAN = true;
				navMeshLink.DEPMOMBNFMD = false;
				navMeshLink.enabled = false;
				PEHHBBELALE.Add(navMeshLink);
				OBKOOMAAPCG.Add(CONEILLICCH);
				HPIMICOHKPN.Add(JCECOLIPJCB);
			}
		}
	}

	private void ANNALADNCEI()
	{
		foreach (HEOLKBNIMLA item in IHCFNADEAJN(HHFMIMNONOL, PHJPKDECOHA, GHMDDJNJGPG: true))
		{
			if (!item.KPJMJDBIFAE)
			{
				ICGIBJMKKJL.JDBICMFCDPD(string.Format("[CarrierNav] {0} closed: {1}; requestedStart={2}, sampledStart={3}, target={4}, heightDelta={5:F3}m", item.CGLOBFDDGLJ?.name, item.MAAHNFPPCKM, item.ODBJCNAFLFG.ToString("F3"), item.GKAJGGPDEPI.ToString("F3"), item.KKGEHCPMFDC.ToString("F3"), item.KKGEHCPMFDC.y - item.GKAJGGPDEPI.y));
			}
			else if (!item.AOPIHMAHJAP)
			{
				Debug.Log(string.Format("[CarrierNav] {0} connected: start={1}, target={2}, heightDelta={3:F3}m, path={4}", item.CGLOBFDDGLJ.name, item.GKAJGGPDEPI.ToString("F3"), item.KKGEHCPMFDC.ToString("F3"), item.KKGEHCPMFDC.y - item.GKAJGGPDEPI.y, item.EJOEPBPIHMF));
			}
		}
	}

	public void IDJIBAKHKNL()
	{
		KLACBCEDCCH?.IDJIBAKHKNL();
	}
}

using System.Collections.Generic;
using GF.DarKov;
using UnityEngine;
using UnityEngine.AI;

public class EEPFACLAADJ : KAPHADNMBFM, AALDJFEKHMN
{
	private MHACDLEBAIG CNJLPEHGNPD;

	private NavMeshPath LKOLDLILGJM;

	private int GCKJPIJOMJG = -1;

	private int GFIFBDIHMBN;

	private const int ICLIIKPADML = 128;

	private const float NLBCBEFNPLH = 0.75f;

	private static readonly int EHEKKIDNKFD = LayerMask.GetMask("Default", "Ground", "Environment", "DynamicEnvironment", "Cover");

	public const float BCMIAFODJFH = 0.5f;

	private NavMeshAgent BCEIOAPBEGC;

	private DrawPathLine NMGNKEGGNDM;

	private NavMeshQueryFilter KIPDKLDLEMK;

	private bool COJOPKFGLLN;

	private static readonly int[] LHPOCNDENCM = new int[2] { 0, 2 };

	private DJJIPCLPLAN DCLEGMAFLJJ;

	private float FGPEHAAJHED;

	private float PDFDFGENDJP;

	private bool NFKCMFKALIN;

	private const float IFINNCHFCNO = 0.5f;

	private const float KLBLMECJGMP = 0.05f;

	private const float OJNEDAEFENB = 80f;

	private bool FOMDEOFLGCC;

	private bool KLANAAKPCKL;

	private float NKAKMHLMGMD;

	private float ENDENIJFKCN;

	private float MLLECPHNOFF;

	private float OICBGKJACOF;

	private bool HHDIDNFGFFK;

	private ObstacleAvoidanceType OPIEBPHGPNG;

	private float DCFMLIBMNMF;

	private static readonly Vector3[] KLDODCILCFM = new Vector3[64];

	[SerializeField]
	private float linkMoveDirectionDotThreshold = 0.8f;

	[SerializeField]
	private float linkEnterProbeDistance = 0.3f;

	[SerializeField]
	private float linkEnterHeightTolerance = 1f;

	[SerializeField]
	private float linkEnterExtraWidth = 0.1f;

	[SerializeField]
	private float linkMinimumDropHeight = 0.1f;

	private float HCLFOAGPHBE
	{
		get
		{
			if (!NFKCMFKALIN && BCEIOAPBEGC != null)
			{
				PDFDFGENDJP = ENIFLOPECPH.DCPIBPBPIPM(FGPEHAAJHED, BCEIOAPBEGC.agentTypeID);
				NFKCMFKALIN = true;
			}
			return PDFDFGENDJP;
		}
	}

	public void PCPEDOIFLDN(float GMLNMKJCLGK, float MKHCHGJALEB)
	{
		if (!(BCEIOAPBEGC == null))
		{
			BCEIOAPBEGC.speed = Mathf.Max(0.01f, GMLNMKJCLGK);
			BCEIOAPBEGC.acceleration = 80f;
			BCEIOAPBEGC.angularSpeed = 720f;
			BCEIOAPBEGC.stoppingDistance = Mathf.Max(0.02f, MKHCHGJALEB);
			BCEIOAPBEGC.autoBraking = false;
			BCEIOAPBEGC.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
			if (Mathf.Abs(BCEIOAPBEGC.radius - 0.05f) > 0.001f)
			{
				BCEIOAPBEGC.radius = 0.05f;
			}
		}
	}

	public void JDAABADJCON()
	{
		if (!(BCEIOAPBEGC == null) && FOMDEOFLGCC)
		{
			FOMDEOFLGCC = false;
			BCEIOAPBEGC.speed = NKAKMHLMGMD;
			BCEIOAPBEGC.acceleration = ENDENIJFKCN;
			BCEIOAPBEGC.angularSpeed = MLLECPHNOFF;
			BCEIOAPBEGC.stoppingDistance = OICBGKJACOF;
			BCEIOAPBEGC.autoBraking = HHDIDNFGFFK;
			BCEIOAPBEGC.obstacleAvoidanceType = OPIEBPHGPNG;
			BCEIOAPBEGC.radius = DCFMLIBMNMF;
			BCEIOAPBEGC.enabled = KLANAAKPCKL;
		}
	}

	public void HCHJBPBDNKC(Vector3 NMKNAJPAIIM)
	{
		if (!(BCEIOAPBEGC == null) && BCEIOAPBEGC.enabled && BCEIOAPBEGC.isOnNavMesh)
		{
			BCEIOAPBEGC.nextPosition = NMKNAJPAIIM;
		}
	}

	public bool IEMNLIJMKOO(Vector3 HCIMEMEBJCO, out Vector3 AFEANGCIHIP)
	{
		AFEANGCIHIP = Vector3.zero;
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		Vector3 nFCIPBMPPDE = new Vector3(HCIMEMEBJCO.x, 0f, HCIMEMEBJCO.z);
		if (nFCIPBMPPDE.sqrMagnitude <= Mathf.Epsilon)
		{
			return false;
		}
		nFCIPBMPPDE.Normalize();
		return AIFLLEILPHO(HCIMEMEBJCO, nFCIPBMPPDE, out AFEANGCIHIP);
	}

	public static bool BGKAPIFODHC(Vector3 CONEILLICCH, NavMeshPathStatus PKLHLHFFCLD, Vector3[] OAFJKNEONNM, float PMGGCMEMJIF, out Vector3 JCECOLIPJCB)
	{
		JCECOLIPJCB = CONEILLICCH;
		if ((PKLHLHFFCLD != NavMeshPathStatus.PathComplete && PKLHLHFFCLD != NavMeshPathStatus.PathPartial) || OAFJKNEONNM == null || OAFJKNEONNM.Length < 2)
		{
			return false;
		}
		Vector3 vector = OAFJKNEONNM[OAFJKNEONNM.Length - 1];
		Vector3 vector2 = vector - CONEILLICCH;
		if (vector2.x * vector2.x + vector2.z * vector2.z <= PMGGCMEMJIF * PMGGCMEMJIF)
		{
			return false;
		}
		JCECOLIPJCB = vector;
		return true;
	}

	public bool JNLELNLOGKI(out Vector3 JCECOLIPJCB)
	{
		JCECOLIPJCB = Vector3.zero;
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.enabled || !BCEIOAPBEGC.isOnNavMesh || !BCEIOAPBEGC.hasPath)
		{
			return false;
		}
		JCECOLIPJCB = BCEIOAPBEGC.pathEndPosition;
		return true;
	}

	private void MCOIJFAICFO(NavMeshLink HDJGHIGNODI, string GCPPMNJLIEG, Vector3 BLDENLPOKIM, Vector3 JILBMNIKLCI, Vector3 NFCIPBMPPDE, Vector3 AKOPIEPIMGE, Vector3 CNAEFEOPFPD, ref float OHFFBNPLEMI, ref string OBEHNOOLDJK)
	{
		float a = GPCIJDFOOCF(BLDENLPOKIM, AKOPIEPIMGE);
		float b = GPCIJDFOOCF(JILBMNIKLCI, AKOPIEPIMGE);
		float num = Mathf.Min(a, b);
		if (!(num >= OHFFBNPLEMI))
		{
			OHFFBNPLEMI = num;
			Vector3 vector = new Vector3(CNAEFEOPFPD.x - AKOPIEPIMGE.x, 0f, CNAEFEOPFPD.z - AKOPIEPIMGE.z);
			float num2 = ((vector.sqrMagnitude > Mathf.Epsilon) ? Vector3.Dot(NFCIPBMPPDE, vector.normalized) : 0f);
			float num3 = Mathf.Max(0f, HDJGHIGNODI.FGCMPAFPBJP * 0.5f + linkEnterExtraWidth);
			OBEHNOOLDJK = $"{HDJGHIGNODI.name}.{GCPPMNJLIEG} entry={AKOPIEPIMGE}, exit={CNAEFEOPFPD}, distance={num:F3}/{num3:F3}, " + $"height={Mathf.Min(Mathf.Abs(BLDENLPOKIM.y - AKOPIEPIMGE.y), Mathf.Abs(JILBMNIKLCI.y - AKOPIEPIMGE.y)):F3}/" + $"{linkEnterHeightTolerance:F3}, drop={AKOPIEPIMGE.y - CNAEFEOPFPD.y:F3}/{linkMinimumDropHeight:F3}, " + $"dot={num2:F3}/{linkMoveDirectionDotThreshold:F3}, bidirectional={HDJGHIGNODI.BMNKGJDAJAN}, " + $"linkAgent={HDJGHIGNODI.JBMKPLJNBDA}, playerAgent={BCEIOAPBEGC.agentTypeID}, agentEnabled={BCEIOAPBEGC.enabled}";
		}
	}

	private static Vector3 HNGLNFEHOHG(NavMeshLink HDJGHIGNODI, Vector3 IFGJNIKONIP)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ > checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ > (int)checked((short)unchecked(/*Error near IL_000d: Stack underflow*/ * /*Error near IL_000d: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ == /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3u < 4u)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0020: Invalid branch target*/;
	}

	public bool JIEFEJOMPII(Vector3 OPADFCOKLIM, out Vector3 GHOPEGKKGML)
	{
		GHOPEGKKGML = OPADFCOKLIM;
		if (!HPLPPAJFJEK(OPADFCOKLIM, 0.02f, out var GHOPEGKKGML2) && !CDEMCGHJOPL(OPADFCOKLIM, out GHOPEGKKGML2))
		{
			return false;
		}
		NavMeshQueryFilter filter = DAPGAFFPJHP();
		float num = HCLFOAGPHBE + 0.05f;
		if (!NavMesh.FindClosestEdge(GHOPEGKKGML2, out var hit, filter))
		{
			return false;
		}
		Vector3 vector = GHOPEGKKGML2 - hit.position;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		if (magnitude < num)
		{
			vector = ((magnitude > 0.0001f) ? (vector / magnitude) : hit.normal);
			if (!NavMesh.SamplePosition(GHOPEGKKGML2 + vector * (num - magnitude + 0.02f), out var hit2, 0.1f, filter) || NavMesh.Raycast(GHOPEGKKGML2, hit2.position, out var _, filter) || !NavMesh.FindClosestEdge(hit2.position, out var hit4, filter))
			{
				return false;
			}
			Vector3 vector2 = hit2.position - hit4.position;
			if (vector2.x * vector2.x + vector2.z * vector2.z < num * num)
			{
				return false;
			}
			GHOPEGKKGML2 = hit2.position;
		}
		if ((GHOPEGKKGML2 - OPADFCOKLIM).sqrMagnitude > 25f || Mathf.Abs(GHOPEGKKGML2.y - OPADFCOKLIM.y) > 0.5f)
		{
			return false;
		}
		GHOPEGKKGML = GHOPEGKKGML2;
		return true;
	}

	public void CCHJJKCAEFI(bool NMBFAHLNFFF = true)
	{
		if (DCLEGMAFLJJ != null)
		{
			DCLEGMAFLJJ.OCHEEHEMFOP(NMBFAHLNFFF);
		}
		else
		{
			BCEIOAPBEGC.enabled = NMBFAHLNFFF;
		}
	}

	public bool NFDOOEAOOFL(Vector3 CONEILLICCH, Vector3 IEELGIJIDAL)
	{
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		if (!CDEMCGHJOPL(IEELGIJIDAL, out var MOJBGNCBFKB))
		{
			return true;
		}
		EMKDCEAOPID eMKDCEAOPID = DMAIBPDOCDD.PHJDODJPJOB;
		if (eMKDCEAOPID != null && eMKDCEAOPID.COHBGMEHGOP(CONEILLICCH, MOJBGNCBFKB, DAPGAFFPJHP(), out var GPFBHHPDCKF, out var NGDPPMINPNN) && GPFBHHPDCKF != NGDPPMINPNN)
		{
			return true;
		}
		if (LKOLDLILGJM == null)
		{
			LKOLDLILGJM = new NavMeshPath();
		}
		if (AMMHOPNKIPG(CONEILLICCH, MOJBGNCBFKB, LKOLDLILGJM, out var PKLHLHFFCLD))
		{
			return PKLHLHFFCLD != NavMeshPathStatus.PathComplete;
		}
		return true;
	}

	private bool FHGDOLOPFCG(Vector3 BLDENLPOKIM, Vector3 JILBMNIKLCI, Vector3 AKOPIEPIMGE, Vector3 CNAEFEOPFPD, float FGCMPAFPBJP, out float MNNPHPKDMIP)
	{
		MNNPHPKDMIP = float.MaxValue;
		Vector2 rhs = new Vector2(CNAEFEOPFPD.x - AKOPIEPIMGE.x, CNAEFEOPFPD.z - AKOPIEPIMGE.z);
		if (rhs.sqrMagnitude <= Mathf.Epsilon)
		{
			return false;
		}
		rhs.Normalize();
		Vector2 vector = new Vector2(0f - rhs.y, rhs.x);
		Vector2 vector2 = new Vector2(AKOPIEPIMGE.x, AKOPIEPIMGE.z);
		float num = FGCMPAFPBJP * 0.5f;
		Vector2 vector3 = vector2 - vector * num;
		Vector2 vector4 = vector2 + vector * num;
		KOKMIPGCDKC(BLDENLPOKIM, AKOPIEPIMGE.y, vector3, vector4, ref MNNPHPKDMIP);
		KOKMIPGCDKC(JILBMNIKLCI, AKOPIEPIMGE.y, vector3, vector4, ref MNNPHPKDMIP);
		Vector2 vector5 = new Vector2(BLDENLPOKIM.x, BLDENLPOKIM.z);
		Vector2 vector6 = new Vector2(JILBMNIKLCI.x - BLDENLPOKIM.x, JILBMNIKLCI.z - BLDENLPOKIM.z);
		float sqrMagnitude = vector6.sqrMagnitude;
		if (sqrMagnitude > Mathf.Epsilon)
		{
			float t = Mathf.Clamp01(Vector2.Dot(vector3 - vector5, vector6) / sqrMagnitude);
			float t2 = Mathf.Clamp01(Vector2.Dot(vector4 - vector5, vector6) / sqrMagnitude);
			KOKMIPGCDKC(Vector3.Lerp(BLDENLPOKIM, JILBMNIKLCI, t), AKOPIEPIMGE.y, vector3, vector4, ref MNNPHPKDMIP);
			KOKMIPGCDKC(Vector3.Lerp(BLDENLPOKIM, JILBMNIKLCI, t2), AKOPIEPIMGE.y, vector3, vector4, ref MNNPHPKDMIP);
			float num2 = Vector2.Dot(vector6, rhs);
			if (Mathf.Abs(num2) > Mathf.Epsilon)
			{
				float num3 = Vector2.Dot(vector2 - vector5, rhs) / num2;
				if (num3 >= 0f && num3 <= 1f)
				{
					KOKMIPGCDKC(Vector3.Lerp(BLDENLPOKIM, JILBMNIKLCI, num3), AKOPIEPIMGE.y, vector3, vector4, ref MNNPHPKDMIP);
				}
			}
		}
		return MNNPHPKDMIP < float.MaxValue;
	}

	public static bool AHEJGLPCHEO(Vector3 OPADFCOKLIM, Vector3 JAHKKHCNIIK, float KKLLNAOJDIL)
	{
		Vector3 vector = OPADFCOKLIM - JAHKKHCNIIK;
		if (vector.x * vector.x + vector.z * vector.z <= KKLLNAOJDIL * KKLLNAOJDIL)
		{
			return Mathf.Abs(vector.y) <= 0.5f;
		}
		return false;
	}

	public bool HGHAGIMDKJH()
	{
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		return BCEIOAPBEGC.remainingDistance < 0.1f;
	}

	public void MNJMLNNGHEL(bool EOODBPBMAJJ)
	{
		if (!(BCEIOAPBEGC == null) && BCEIOAPBEGC.enabled && BCEIOAPBEGC.isOnNavMesh)
		{
			if (EOODBPBMAJJ)
			{
				BCEIOAPBEGC.ResetPath();
			}
			BCEIOAPBEGC.isStopped = true;
		}
	}

	private static float GPCIJDFOOCF(Vector3 NEBKGLLPBPC, Vector3 DKHAJKOJBHF)
	{
		return Vector2.Distance(new Vector2(NEBKGLLPBPC.x, NEBKGLLPBPC.z), new Vector2(DKHAJKOJBHF.x, DKHAJKOJBHF.z));
	}

	private bool AIFLLEILPHO(Vector3 HCIMEMEBJCO, Vector3 NFCIPBMPPDE, out Vector3 AFEANGCIHIP)
	{
		AFEANGCIHIP = Vector3.zero;
		Vector3 position = BCEIOAPBEGC.transform.position;
		float num = Mathf.Max(new Vector2(HCIMEMEBJCO.x, HCIMEMEBJCO.z).magnitude, linkEnterProbeDistance);
		Vector3 jILBMNIKLCI = position + NFCIPBMPPDE * num;
		NavMeshLink[] array = Object.FindObjectsOfType<NavMeshLink>();
		bool PCGBBNKCLNB = false;
		float EAFHGCCDDKK = float.MinValue;
		float NDDNNBPKBFD = float.MaxValue;
		string OBEHNOOLDJK = "no active NavMeshLink";
		float OHFFBNPLEMI = float.MaxValue;
		foreach (NavMeshLink navMeshLink in array)
		{
			if (!(navMeshLink == null) && navMeshLink.enabled && navMeshLink.gameObject.activeInHierarchy)
			{
				Vector3 vector = HNGLNFEHOHG(navMeshLink, navMeshLink.JNLDMJGCKEP);
				Vector3 vector2 = HNGLNFEHOHG(navMeshLink, navMeshLink.EGOOMCHELHO);
				AMJEPIKEDLH(navMeshLink, position, jILBMNIKLCI, NFCIPBMPPDE, vector, vector2, ref OHFFBNPLEMI, ref OBEHNOOLDJK);
				INCEDLEPKFK(position, jILBMNIKLCI, NFCIPBMPPDE, vector, vector2, navMeshLink.FGCMPAFPBJP, ref PCGBBNKCLNB, ref EAFHGCCDDKK, ref NDDNNBPKBFD, ref AFEANGCIHIP);
				if (navMeshLink.BMNKGJDAJAN)
				{
					INCEDLEPKFK(position, jILBMNIKLCI, NFCIPBMPPDE, vector2, vector, navMeshLink.FGCMPAFPBJP, ref PCGBBNKCLNB, ref EAFHGCCDDKK, ref NDDNNBPKBFD, ref AFEANGCIHIP);
				}
			}
		}
		return PCGBBNKCLNB;
	}

	public void LBKBGHPFDGF(float FLLNGBBIFDJ)
	{
		FGPEHAAJHED = FLLNGBBIFDJ;
		NFKCMFKALIN = false;
	}

	public bool AFKIGBHEFED(Vector3 CNAEFEOPFPD, out Vector3 MDJGHNLBAGM, uint PBKALMJHNED = 0u)
	{
		MDJGHNLBAGM = CNAEFEOPFPD;
		if (ILNFONDDDAH(CNAEFEOPFPD, out MDJGHNLBAGM, PBKALMJHNED))
		{
			return PEPOEEFCCBH(MDJGHNLBAGM);
		}
		return false;
	}

	private EHCEJDNIGNI BLEHGFGDGJM(Vector3 AKOPIEPIMGE, Vector3 CNAEFEOPFPD)
	{
		if (AKOPIEPIMGE.y - CNAEFEOPFPD.y >= linkMinimumDropHeight)
		{
			return EHCEJDNIGNI.DropLink;
		}
		return EHCEJDNIGNI.GroundedLink;
	}

	public void KEHGDAMPOMJ(Vector3 IGPEAMDAAAF)
	{
		if (DCLEGMAFLJJ != null)
		{
			DCLEGMAFLJJ.LEKKJPKEGEA = IGPEAMDAAAF;
		}
		else
		{
			BCEIOAPBEGC.nextPosition = IGPEAMDAAAF;
		}
	}

	public bool GKGMGAFJGBN()
	{
		if (DCLEGMAFLJJ != null)
		{
			return DCLEGMAFLJJ.NIGONFFMMMO;
		}
		return false;
	}

	public bool MDIFHKFIBFH(out Vector3 CMFLMCPLOMG, out NavMeshPathStatus PNOBDELEFLA, out float CALAODAGCKP)
	{
		CMFLMCPLOMG = Vector3.zero;
		PNOBDELEFLA = NavMeshPathStatus.PathInvalid;
		CALAODAGCKP = 0f;
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.enabled || !BCEIOAPBEGC.isOnNavMesh)
		{
			return false;
		}
		CMFLMCPLOMG = BCEIOAPBEGC.desiredVelocity;
		PNOBDELEFLA = BCEIOAPBEGC.pathStatus;
		CALAODAGCKP = LIOODAFFIMP();
		return true;
	}

	private bool ILNFONDDDAH(Vector3 PLBJLNMMDCI, out Vector3 GHOPEGKKGML, uint PBKALMJHNED = 0u)
	{
		GHOPEGKKGML = PLBJLNMMDCI;
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		bool num;
		if (PBKALMJHNED != 0)
		{
			if (DMAIBPDOCDD.PHJDODJPJOB == null)
			{
				goto IL_006a;
			}
			num = DMAIBPDOCDD.PHJDODJPJOB.JBHFPKGEKPI(PBKALMJHNED, PLBJLNMMDCI, 0.75f, DAPGAFFPJHP(), out GHOPEGKKGML);
		}
		else
		{
			num = HPLPPAJFJEK(PLBJLNMMDCI, 0.75f, out GHOPEGKKGML);
		}
		if (num)
		{
			return Mathf.Abs(GHOPEGKKGML.y - PLBJLNMMDCI.y) <= 0.5f;
		}
		goto IL_006a;
		IL_006a:
		return false;
	}

	public Vector3 DAIPEGMMJPF()
	{
		return BCEIOAPBEGC.transform.position;
	}

	public void LPCOJDGNNMN()
	{
		if (!(BCEIOAPBEGC == null) && !FOMDEOFLGCC)
		{
			FOMDEOFLGCC = true;
			KLANAAKPCKL = BCEIOAPBEGC.enabled;
			NKAKMHLMGMD = BCEIOAPBEGC.speed;
			ENDENIJFKCN = BCEIOAPBEGC.acceleration;
			MLLECPHNOFF = BCEIOAPBEGC.angularSpeed;
			OICBGKJACOF = BCEIOAPBEGC.stoppingDistance;
			HHDIDNFGFFK = BCEIOAPBEGC.autoBraking;
			OPIEBPHGPNG = BCEIOAPBEGC.obstacleAvoidanceType;
			DCFMLIBMNMF = BCEIOAPBEGC.radius;
		}
	}

	public string NDDPDDMLFPG()
	{
		if (BCEIOAPBEGC == null)
		{
			return null;
		}
		return "radius=" + BCEIOAPBEGC.radius.ToString("F2") + " avoid=" + (int)BCEIOAPBEGC.obstacleAvoidanceType + " stopped=" + (BCEIOAPBEGC.isStopped ? 1 : 0);
	}

	public Vector3 FJJFIJHDJOG()
	{
		if (DCLEGMAFLJJ == null)
		{
			return BCEIOAPBEGC.nextPosition;
		}
		return DCLEGMAFLJJ.LEKKJPKEGEA;
	}

	public void KOGHELNCNPI(List<Vector3> OHOBGIGFMNL)
	{
		NMGNKEGGNDM.ABJPHMIPPPP(OHOBGIGFMNL);
	}

	private float LIOODAFFIMP()
	{
		float remainingDistance = BCEIOAPBEGC.remainingDistance;
		if (!float.IsInfinity(remainingDistance) || !BCEIOAPBEGC.hasPath)
		{
			return remainingDistance;
		}
		int cornersNonAlloc = BCEIOAPBEGC.path.GetCornersNonAlloc(KLDODCILCFM);
		if (cornersNonAlloc < 2)
		{
			return remainingDistance;
		}
		float num = 0f;
		for (int i = 1; i < cornersNonAlloc; i++)
		{
			num += Vector3.Distance(KLDODCILCFM[i - 1], KLDODCILCFM[i]);
		}
		if (cornersNonAlloc == KLDODCILCFM.Length)
		{
			num += Vector3.Distance(KLDODCILCFM[cornersNonAlloc - 1], BCEIOAPBEGC.pathEndPosition);
		}
		return num;
	}

	private void DFNLOADPCLJ(MAIDCLLFHKM GDOKHMHOCKH)
	{
		Vector3 iELCECJECBE = ((DCLEGMAFLJJ != null && DCLEGMAFLJJ.NIGONFFMMMO) ? DCLEGMAFLJJ.LEKKJPKEGEA : DAIPEGMMJPF());
		if (GDOKHMHOCKH == MAIDCLLFHKM.Recast && BBENFPHBMDF.CLMHKIKNFKA is IPMBDCHAOKH)
		{
			DCLEGMAFLJJ = new MFHGBCHBIGB(BBENFPHBMDF.CLMHKIKNFKA, iELCECJECBE);
		}
		else
		{
			DCLEGMAFLJJ = new BODIAELGKIN(BCEIOAPBEGC);
		}
	}

	public bool CDDBEGLLOHM(Vector3 HCIMEMEBJCO, out OGMJBGLBHEG KMDKPCOLHKD)
	{
		KMDKPCOLHKD = default;
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		Vector3 vector = new Vector3(HCIMEMEBJCO.x, 0f, HCIMEMEBJCO.z);
		if (vector.sqrMagnitude <= Mathf.Epsilon)
		{
			return false;
		}
		vector.Normalize();
		Vector3 position = BCEIOAPBEGC.transform.position;
		float num = Mathf.Max(new Vector2(HCIMEMEBJCO.x, HCIMEMEBJCO.z).magnitude, linkEnterProbeDistance);
		Vector3 fCDKIJEAMOF = position + vector * num;
		NavMeshLink[] array = Object.FindObjectsOfType<NavMeshLink>();
		float FKKECMPCOBM = float.MaxValue;
		float HOEIMGINKLA = linkMoveDirectionDotThreshold;
		foreach (NavMeshLink navMeshLink in array)
		{
			if (!(navMeshLink == null) && navMeshLink.isActiveAndEnabled && navMeshLink.JBMKPLJNBDA == BCEIOAPBEGC.agentTypeID)
			{
				Vector3 vector2 = HNGLNFEHOHG(navMeshLink, navMeshLink.JNLDMJGCKEP);
				Vector3 vector3 = HNGLNFEHOHG(navMeshLink, navMeshLink.EGOOMCHELHO);
				AEJGGELKPAC(navMeshLink, position, fCDKIJEAMOF, vector, vector2, vector3, ref FKKECMPCOBM, ref HOEIMGINKLA, ref KMDKPCOLHKD);
				if (navMeshLink.BMNKGJDAJAN)
				{
					AEJGGELKPAC(navMeshLink, position, fCDKIJEAMOF, vector, vector3, vector2, ref FKKECMPCOBM, ref HOEIMGINKLA, ref KMDKPCOLHKD);
				}
			}
		}
		return KMDKPCOLHKD.HPJHGCMDJAB != EHCEJDNIGNI.None;
	}

	private bool KCADMKMGAHP(Vector3 CONEILLICCH, Vector3 LCAIJIDFMKP, int BEDCEBOLBLP, out LIIBHJENOMI OBEPKIONOOC, out int EENLNOFMHOJ, bool EPFGMBGFDMK = true)
	{
		OBEPKIONOOC = default;
		EENLNOFMHOJ = 0;
		if (BEDCEBOLBLP <= 0 || BCEIOAPBEGC == null || !CDEMCGHJOPL(LCAIJIDFMKP, out var MOJBGNCBFKB))
		{
			return false;
		}
		if (CNJLPEHGNPD == null)
		{
			CNJLPEHGNPD = new MHACDLEBAIG();
		}
		bool result = CNJLPEHGNPD.PHKHPEGALFL(this, CONEILLICCH, MOJBGNCBFKB, FGBDGKPKGMO: false, default, out OBEPKIONOOC, out var _, DMAIBPDOCDD.PHJDODJPJOB, EPFGMBGFDMK, BEDCEBOLBLP);
		EENLNOFMHOJ = CNJLPEHGNPD.GCNCLAOACGJ;
		return result;
	}

	public int LCIOHMLDLPO(Vector3 JAHKKHCNIIK, Vector3? JNICOLDIEDF, List<PKANBNGCLPO> PLDNADKNAIA, int BEDCEBOLBLP)
	{
		if (BCEIOAPBEGC == null)
		{
			return 0;
		}
		return DMAIBPDOCDD.PHJDODJPJOB?.MIAGNKDJJFD(JAHKKHCNIIK, JNICOLDIEDF, DAPGAFFPJHP(), PLDNADKNAIA, BEDCEBOLBLP) ?? 0;
	}

	public JEBJGKIKIBA MCHLOJKMMPI()
	{
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.enabled)
		{
			return default;
		}
		if (!BCEIOAPBEGC.isOnNavMesh)
		{
			return new JEBJGKIKIBA(CFACBHFGIJJ: true, OIPFHLKJIKD: false, CDADJGDCBGG: true, CNNHFNMEKJA: false, AHIKDGKOGHM: false, DGMMDJFNLLM: false, NavMeshPathStatus.PathInvalid, BCEIOAPBEGC.transform.position, Vector3.zero, Vector3.zero, float.PositiveInfinity, BCEIOAPBEGC.stoppingDistance);
		}
		return new JEBJGKIKIBA(CFACBHFGIJJ: true, OIPFHLKJIKD: true, BCEIOAPBEGC.isStopped, BCEIOAPBEGC.pathPending, BCEIOAPBEGC.hasPath, BCEIOAPBEGC.isPathStale, BCEIOAPBEGC.pathStatus, BCEIOAPBEGC.nextPosition, BCEIOAPBEGC.desiredVelocity, BCEIOAPBEGC.velocity, LIOODAFFIMP(), BCEIOAPBEGC.stoppingDistance);
	}

	public Vector3 GDICGLJNECE(Vector3 HIBJHKBGELE, Vector3 HHENFOPAKGD)
	{
		if (NavMesh.SamplePosition(HIBJHKBGELE, out var hit, 0.5f, -1))
		{
			return hit.position;
		}
		return HHENFOPAKGD;
	}

	protected override bool ENJOHBDDLGM()
	{
		NMMOCLDOLIG.LLJMDMEOLKJ.PLEEIGGKEIJ<NavMeshAgent>();
		NMMOCLDOLIG.LLJMDMEOLKJ.PLEEIGGKEIJ<DrawPathLine>();
		BCEIOAPBEGC = NMMOCLDOLIG.HFDJAMHIMAA<NavMeshAgent>();
		NMGNKEGGNDM = NMMOCLDOLIG.HFDJAMHIMAA<DrawPathLine>();
		COJOPKFGLLN = false;
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		if (BCEIOAPBEGC.isOnNavMesh)
		{
			BCEIOAPBEGC.isStopped = true;
		}
		BCEIOAPBEGC.updatePosition = false;
		BCEIOAPBEGC.updateRotation = false;
		BCEIOAPBEGC.autoTraverseOffMeshLink = false;
		MFOBBBPJCLH();
		DFNLOADPCLJ(BBENFPHBMDF.BFPDEPBEOAK);
		BBENFPHBMDF.DJOMBJDIMOI += CAMKJOBFPCK;
		return true;
	}

	private static float HPAIKALNHCI(Vector2 PLBJLNMMDCI, Vector2 BMABOANNEOF, Vector2 MIALEPJKHAG)
	{
		Vector2 vector = MIALEPJKHAG - BMABOANNEOF;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude <= Mathf.Epsilon)
		{
			return Vector2.Distance(PLBJLNMMDCI, BMABOANNEOF);
		}
		float num = Mathf.Clamp01(Vector2.Dot(PLBJLNMMDCI - BMABOANNEOF, vector) / sqrMagnitude);
		Vector2 b = BMABOANNEOF + vector * num;
		return Vector2.Distance(PLBJLNMMDCI, b);
	}

	public int IGFENKFIKDN(List<Vector3> EJAPKFKLGAL)
	{
		EJAPKFKLGAL.Clear();
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.enabled || !BCEIOAPBEGC.isOnNavMesh || !BCEIOAPBEGC.hasPath)
		{
			return 0;
		}
		Vector3[] corners = BCEIOAPBEGC.path.corners;
		for (int i = 0; i < corners.Length; i++)
		{
			EJAPKFKLGAL.Add(corners[i]);
		}
		return corners.Length;
	}

	public bool HCJLOIEOMLM(Vector3 MJKKFAGFKPA, float KAPFPJGADNO = 1.5f, int OHMOPGFMDLD = -1)
	{
		if (DCLEGMAFLJJ != null)
		{
			return DCLEGMAFLJJ.OKOGBHFNHHD(MJKKFAGFKPA, KAPFPJGADNO, OHMOPGFMDLD);
		}
		return false;
	}

	public bool AMMHOPNKIPG(Vector3 CONEILLICCH, Vector3 JAHKKHCNIIK, NavMeshPath LJOKKHADJFE, out NavMeshPathStatus PKLHLHFFCLD)
	{
		PKLHLHFFCLD = NavMeshPathStatus.PathInvalid;
		if (BCEIOAPBEGC == null || LJOKKHADJFE == null)
		{
			return false;
		}
		LJOKKHADJFE.ClearCorners();
		if (!NavMesh.CalculatePath(CONEILLICCH, JAHKKHCNIIK, CHELNFCNKEF(), LJOKKHADJFE))
		{
			return false;
		}
		PKLHLHFFCLD = LJOKKHADJFE.status;
		return true;
	}

	public bool HNAACBOKIOL(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, uint GPFBHHPDCKF)
	{
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		if ((BHPNAHLMIHE - FEJNILNCPEL).sqrMagnitude <= 1E-06f)
		{
			return true;
		}
		EMKDCEAOPID eMKDCEAOPID = DMAIBPDOCDD.PHJDODJPJOB;
		if (eMKDCEAOPID == null || (GPFBHHPDCKF == 0 && !eMKDCEAOPID.LNMFDACOKKM(FEJNILNCPEL, out GPFBHHPDCKF)) || !eMKDCEAOPID.LNMFDACOKKM(BHPNAHLMIHE, out var PBKALMJHNED) || GPFBHHPDCKF != PBKALMJHNED)
		{
			return false;
		}
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH == null)
		{
			return false;
		}
		Vector3 vector = Vector3.up * 0.1f;
		Vector3 vector2 = Vector3.up * Mathf.Max(0.2f, BCEIOAPBEGC.height * 0.5f);
		if (!gBKHGKCNLLH.OOBLNHGAAIC(FEJNILNCPEL + vector, BHPNAHLMIHE + vector, out var PLDNADKNAIA))
		{
			return !gBKHGKCNLLH.OOBLNHGAAIC(FEJNILNCPEL + vector2, BHPNAHLMIHE + vector2, out PLDNADKNAIA);
		}
		return false;
	}

	public bool HPLPPAJFJEK(Vector3 OPADFCOKLIM, float KKLLNAOJDIL, out Vector3 GHOPEGKKGML)
	{
		GHOPEGKKGML = OPADFCOKLIM;
		if (BCEIOAPBEGC == null || !NavMesh.SamplePosition(OPADFCOKLIM, out var hit, KKLLNAOJDIL, DAPGAFFPJHP()))
		{
			return false;
		}
		GHOPEGKKGML = hit.position;
		return true;
	}

	public void KEMNINAJPFC(bool JHOLBIFPKFB = true)
	{
		DCLEGMAFLJJ?.OFCHJEBIIKP();
	}

	public bool IGAHKMNEPIN(PKANBNGCLPO HEHGOKEBIPF)
	{
		if (BCEIOAPBEGC != null && DMAIBPDOCDD.PHJDODJPJOB != null && DMAIBPDOCDD.PHJDODJPJOB.MIMJIGLLNMB(HEHGOKEBIPF, BCEIOAPBEGC.agentTypeID))
		{
			if (!(HEHGOKEBIPF.CGLOBFDDGLJ == null))
			{
				return (BCEIOAPBEGC.areaMask & (1 << HEHGOKEBIPF.CGLOBFDDGLJ.FHPEIBHNCNJ)) != 0;
			}
			return true;
		}
		return false;
	}

	public bool HIJGNBEMEBJ(Vector3 DCPJCKFKKAP, out Vector3 HPDLHDNJNPA)
	{
		HPDLHDNJNPA = DCPJCKFKKAP;
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.enabled || !BCEIOAPBEGC.isOnNavMesh)
		{
			return false;
		}
		return CDEMCGHJOPL(DCPJCKFKKAP, out HPDLHDNJNPA);
	}

	private void KOKMIPGCDKC(Vector3 PLBJLNMMDCI, float DBECCJKNCNC, Vector2 BMABOANNEOF, Vector2 MIALEPJKHAG, ref float MNNPHPKDMIP)
	{
		if (!(Mathf.Abs(PLBJLNMMDCI.y - DBECCJKNCNC) > linkEnterHeightTolerance))
		{
			float num = HPAIKALNHCI(new Vector2(PLBJLNMMDCI.x, PLBJLNMMDCI.z), BMABOANNEOF, MIALEPJKHAG);
			if (num <= linkEnterExtraWidth && num < MNNPHPKDMIP)
			{
				MNNPHPKDMIP = num;
			}
		}
	}

	public bool AMMHOPNKIPG(Vector3 DCPJCKFKKAP, NavMeshPath LJOKKHADJFE, out NavMeshPathStatus PKLHLHFFCLD)
	{
		PKLHLHFFCLD = NavMeshPathStatus.PathInvalid;
		if (BCEIOAPBEGC == null || LJOKKHADJFE == null || !BCEIOAPBEGC.enabled || !BCEIOAPBEGC.isOnNavMesh)
		{
			return false;
		}
		LJOKKHADJFE.ClearCorners();
		if (!BCEIOAPBEGC.CalculatePath(DCPJCKFKKAP, LJOKKHADJFE))
		{
			return false;
		}
		PKLHLHFFCLD = LJOKKHADJFE.status;
		return true;
	}

	private void INCEDLEPKFK(Vector3 BLDENLPOKIM, Vector3 JILBMNIKLCI, Vector3 NFCIPBMPPDE, Vector3 AKOPIEPIMGE, Vector3 CNAEFEOPFPD, float FGCMPAFPBJP, ref bool PCGBBNKCLNB, ref float EAFHGCCDDKK, ref float NDDNNBPKBFD, ref Vector3 AFEANGCIHIP)
	{
		if (AKOPIEPIMGE.y - CNAEFEOPFPD.y < linkMinimumDropHeight || !FHGDOLOPFCG(BLDENLPOKIM, JILBMNIKLCI, AKOPIEPIMGE, CNAEFEOPFPD, FGCMPAFPBJP, out var MNNPHPKDMIP))
		{
			return;
		}
		Vector3 rhs = new Vector3(CNAEFEOPFPD.x - AKOPIEPIMGE.x, 0f, CNAEFEOPFPD.z - AKOPIEPIMGE.z);
		if (rhs.sqrMagnitude <= Mathf.Epsilon)
		{
			return;
		}
		rhs.Normalize();
		float num = Vector3.Dot(NFCIPBMPPDE, rhs);
		if (num < linkMoveDirectionDotThreshold)
		{
			return;
		}
		if (PCGBBNKCLNB)
		{
			bool flag = num < EAFHGCCDDKK - 0.0001f;
			bool flag2 = Mathf.Abs(num - EAFHGCCDDKK) <= 0.0001f && MNNPHPKDMIP >= NDDNNBPKBFD;
			if (flag | flag2)
			{
				return;
			}
		}
		PCGBBNKCLNB = true;
		EAFHGCCDDKK = num;
		NDDNNBPKBFD = MNNPHPKDMIP;
		AFEANGCIHIP = JNGGEAALHJB(BLDENLPOKIM, AKOPIEPIMGE, CNAEFEOPFPD);
	}

	public bool GMPHAFBHKDN(Vector3 CONEILLICCH, Vector3 LCAIJIDFMKP, out LIIBHJENOMI OBEPKIONOOC, bool EPFGMBGFDMK = true)
	{
		int EENLNOFMHOJ;
		return KCADMKMGAHP(CONEILLICCH, LCAIJIDFMKP, 128, out OBEPKIONOOC, out EENLNOFMHOJ, EPFGMBGFDMK);
	}

	public bool FCJDAJKLOHP(out OGMJBGLBHEG KMDKPCOLHKD)
	{
		KMDKPCOLHKD = default;
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.enabled || !BCEIOAPBEGC.isOnNavMesh || !BCEIOAPBEGC.isOnOffMeshLink)
		{
			return false;
		}
		OffMeshLinkData currentOffMeshLinkData = BCEIOAPBEGC.currentOffMeshLinkData;
		if (!currentOffMeshLinkData.valid || !currentOffMeshLinkData.activated)
		{
			return false;
		}
		Vector3 nextPosition = BCEIOAPBEGC.nextPosition;
		bool flag = (nextPosition - currentOffMeshLinkData.startPos).sqrMagnitude <= (nextPosition - currentOffMeshLinkData.endPos).sqrMagnitude;
		Vector3 vector = (flag ? currentOffMeshLinkData.startPos : currentOffMeshLinkData.endPos);
		Vector3 vector2 = (flag ? currentOffMeshLinkData.endPos : currentOffMeshLinkData.startPos);
		KMDKPCOLHKD = new OGMJBGLBHEG(BLEHGFGDGJM(vector, vector2), vector, vector2);
		return true;
	}

	public bool HNAACBOKIOL(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		return HNAACBOKIOL(FEJNILNCPEL, BHPNAHLMIHE, 0u);
	}

	private bool KCLLAINCCLG(Vector3 OPADFCOKLIM, float MFFPMCGLOIO)
	{
		if (BCEIOAPBEGC != null && BCEIOAPBEGC.enabled && BCEIOAPBEGC.isOnNavMesh)
		{
			return (BCEIOAPBEGC.nextPosition - OPADFCOKLIM).sqrMagnitude <= MFFPMCGLOIO * MFFPMCGLOIO;
		}
		return false;
	}

	private NavMeshQueryFilter CHELNFCNKEF()
	{
		int areaMask = BCEIOAPBEGC.areaMask;
		if (!COJOPKFGLLN || KIPDKLDLEMK.areaMask != areaMask)
		{
			KIPDKLDLEMK = DAPGAFFPJHP();
			for (int i = 0; i < LHPOCNDENCM.Length; i++)
			{
				int num = LHPOCNDENCM[i];
				if ((areaMask & (1 << num)) != 0)
				{
					float areaCost = NavMesh.GetAreaCost(num);
					if (areaCost != 1f)
					{
						KIPDKLDLEMK.SetAreaCost(num, areaCost);
					}
				}
			}
			COJOPKFGLLN = true;
		}
		KIPDKLDLEMK.agentTypeID = BCEIOAPBEGC.agentTypeID;
		return KIPDKLDLEMK;
	}

	public bool KKPGGMDKBDO(Vector3 OPADFCOKLIM, float MFFPMCGLOIO)
	{
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.enabled || !BCEIOAPBEGC.isOnNavMesh)
		{
			return false;
		}
		BCEIOAPBEGC.nextPosition = OPADFCOKLIM;
		return KCLLAINCCLG(OPADFCOKLIM, MFFPMCGLOIO);
	}

	public bool PEPOEEFCCBH(Vector3 OPADFCOKLIM)
	{
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		BCEIOAPBEGC.enabled = true;
		bool flag = BCEIOAPBEGC.Warp(OPADFCOKLIM);
		MNJMLNNGHEL(EOODBPBMAJJ: true);
		MFOBBBPJCLH();
		if (flag)
		{
			return KCLLAINCCLG(OPADFCOKLIM, 0.01f);
		}
		return false;
	}

	public bool CDEMCGHJOPL(Vector3 HIBJHKBGELE, out Vector3 MOJBGNCBFKB)
	{
		MOJBGNCBFKB = HIBJHKBGELE;
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		NavMeshQueryFilter navMeshQueryFilter = DAPGAFFPJHP();
		EMKDCEAOPID eMKDCEAOPID = DMAIBPDOCDD.PHJDODJPJOB;
		if (eMKDCEAOPID == null || !eMKDCEAOPID.BOCGALMIJBO(HIBJHKBGELE, navMeshQueryFilter, out MOJBGNCBFKB))
		{
			if (!NavMesh.SamplePosition(HIBJHKBGELE, out var hit, 5f, navMeshQueryFilter) || Mathf.Abs(hit.position.y - HIBJHKBGELE.y) > 0.5f)
			{
				return false;
			}
			MOJBGNCBFKB = hit.position;
		}
		float num = HCLFOAGPHBE;
		if (num <= 0.02f || !NavMesh.FindClosestEdge(MOJBGNCBFKB, out var hit2, navMeshQueryFilter))
		{
			return true;
		}
		Vector3 vector = MOJBGNCBFKB - hit2.position;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		float num2 = num - magnitude;
		if (num2 <= 0.02f || magnitude < 0.0001f)
		{
			return true;
		}
		if (!NavMesh.SamplePosition(MOJBGNCBFKB + vector / magnitude * num2, out var hit3, 1f, navMeshQueryFilter) || Mathf.Abs(hit3.position.y - HIBJHKBGELE.y) > 0.5f || NavMesh.Raycast(MOJBGNCBFKB, hit3.position, out var _, navMeshQueryFilter) || !NavMesh.FindClosestEdge(hit3.position, out var hit5, navMeshQueryFilter))
		{
			return true;
		}
		Vector3 vector2 = hit3.position - hit5.position;
		vector2.y = 0f;
		if (vector2.sqrMagnitude > magnitude * magnitude)
		{
			MOJBGNCBFKB = hit3.position;
		}
		return true;
	}

	public bool KBFHEKHJAPI(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, PKANBNGCLPO? HEHGOKEBIPF = null)
	{
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (BCEIOAPBEGC == null || gBKHGKCNLLH == null)
		{
			return false;
		}
		Vector3 vector = Vector3.up * 0.1f;
		Vector3 vector2 = Vector3.up * Mathf.Max(0.2f, BCEIOAPBEGC.height * 0.5f);
		Vector3 vector3 = (FEJNILNCPEL + BHPNAHLMIHE) * 0.5f;
		if (gBKHGKCNLLH.OOBLNHGAAIC(FEJNILNCPEL + vector, BHPNAHLMIHE + vector, out var PLDNADKNAIA) || gBKHGKCNLLH.OOBLNHGAAIC(FEJNILNCPEL + vector2, BHPNAHLMIHE + vector2, out PLDNADKNAIA))
		{
			return false;
		}
		Vector3 vector4 = vector3 + Vector3.up * 0.5f;
		Vector3 jCECOLIPJCB = vector3 - Vector3.up * 0.5f;
		if (ENCAHCDECGJ.KAGMKEJJFNH(vector4, jCECOLIPJCB, out var _) || gBKHGKCNLLH.OOBLNHGAAIC(vector4, jCECOLIPJCB, out PLDNADKNAIA) || (Physics.Raycast(vector4, Vector3.down, out var hitInfo, 1f, EHEKKIDNKFD, QueryTriggerInteraction.Ignore) && hitInfo.normal.y >= 0.5f))
		{
			return true;
		}
		if (HEHGOKEBIPF.HasValue && DMAIBPDOCDD.PHJDODJPJOB != null)
		{
			return DMAIBPDOCDD.PHJDODJPJOB.ADLFMMFPHCP(HEHGOKEBIPF.Value, vector3, DAPGAFFPJHP());
		}
		return false;
	}

	public Vector3 IJNCAOGLCEK()
	{
		return BCEIOAPBEGC.transform.forward;
	}

	public bool MBNKLIJFCGH(Vector3 CONEILLICCH, Vector3 LCAIJIDFMKP, out Vector3 PLDNADKNAIA)
	{
		PLDNADKNAIA = LCAIJIDFMKP;
		if (GCKJPIJOMJG != Time.frameCount)
		{
			GCKJPIJOMJG = Time.frameCount;
			GFIFBDIHMBN = 0;
		}
		if (GFIFBDIHMBN >= 128)
		{
			return false;
		}
		bool flag = KCADMKMGAHP(CONEILLICCH, LCAIJIDFMKP, 128 - GFIFBDIHMBN, out var OBEPKIONOOC, out var EENLNOFMHOJ);
		GFIFBDIHMBN += EENLNOFMHOJ;
		if (!flag)
		{
			return false;
		}
		if (AHEJGLPCHEO(CONEILLICCH, OBEPKIONOOC.HDFLBEFCMAI, Mathf.Max(0.1f, BCEIOAPBEGC.stoppingDistance)))
		{
			return false;
		}
		PLDNADKNAIA = OBEPKIONOOC.HDFLBEFCMAI;
		return true;
	}

	private void CAMKJOBFPCK(MAIDCLLFHKM GDOKHMHOCKH)
	{
		DFNLOADPCLJ(GDOKHMHOCKH);
	}

	public void HCDHNKEKEDC(Vector3 HIBJHKBGELE)
	{
		PJBCMAGFKML(HIBJHKBGELE);
	}

	public bool PJBCMAGFKML(Vector3 HIBJHKBGELE)
	{
		if (BCEIOAPBEGC == null)
		{
			return false;
		}
		BCEIOAPBEGC.enabled = true;
		if (!BCEIOAPBEGC.isOnNavMesh)
		{
			return false;
		}
		bool flag = BCEIOAPBEGC.SetDestination(HIBJHKBGELE);
		if (flag)
		{
			BCEIOAPBEGC.isStopped = false;
		}
		return flag;
	}

	public void FNLLABPDKJJ()
	{
		if (BCEIOAPBEGC != null && BCEIOAPBEGC.enabled && BCEIOAPBEGC.isOnNavMesh && BCEIOAPBEGC.isOnOffMeshLink)
		{
			BCEIOAPBEGC.CompleteOffMeshLink();
		}
	}

	public bool NMMADDHBOAD(Vector3 HIBJHKBGELE, out Vector3 DPPELIBFEDH)
	{
		return ENIFLOPECPH.MMBIAHKCMDN(HIBJHKBGELE, HCLFOAGPHBE, out DPPELIBFEDH, 5f, -1);
	}

	private NavMeshQueryFilter DAPGAFFPJHP()
	{
		return new NavMeshQueryFilter
		{
			agentTypeID = BCEIOAPBEGC.agentTypeID,
			areaMask = BCEIOAPBEGC.areaMask
		};
	}

	private static Vector3 JNGGEAALHJB(Vector3 APAOJLKLEBF, Vector3 AKOPIEPIMGE, Vector3 CNAEFEOPFPD)
	{
		Vector2 vector = new Vector2(CNAEFEOPFPD.x - AKOPIEPIMGE.x, CNAEFEOPFPD.z - AKOPIEPIMGE.z);
		if (vector.sqrMagnitude <= Mathf.Epsilon)
		{
			return CNAEFEOPFPD;
		}
		vector.Normalize();
		Vector2 vector2 = new Vector2(0f - vector.y, vector.x);
		Vector2 vector3 = new Vector2(APAOJLKLEBF.x, APAOJLKLEBF.z);
		Vector2 vector4 = new Vector2(CNAEFEOPFPD.x, CNAEFEOPFPD.z);
		float num = Vector2.Dot(vector3 - vector4, vector2);
		Vector2 vector5 = vector4 + vector2 * num;
		return new Vector3(vector5.x, CNAEFEOPFPD.y, vector5.y);
	}

	public bool PNMJHEABNAE()
	{
		if (BCEIOAPBEGC == null || !BCEIOAPBEGC.isOnNavMesh)
		{
			return false;
		}
		return BCEIOAPBEGC.isStopped;
	}

	public void GHLJMLFGFCN(Vector3 HCIMEMEBJCO)
	{
		DCLEGMAFLJJ?.FEEJPOONKEC(HCIMEMEBJCO);
	}

	public void MFOBBBPJCLH()
	{
		BCEIOAPBEGC.transform.localPosition = Vector3.zero;
		BCEIOAPBEGC.transform.localRotation = Quaternion.Euler(Vector3.zero);
	}

	private void AEJGGELKPAC(NavMeshLink HDJGHIGNODI, Vector3 JOCLPKEJGPM, Vector3 FCDKIJEAMOF, Vector3 NFCIPBMPPDE, Vector3 AKOPIEPIMGE, Vector3 CNAEFEOPFPD, ref float FKKECMPCOBM, ref float HOEIMGINKLA, ref OGMJBGLBHEG KMDKPCOLHKD)
	{
		if (!FHGDOLOPFCG(JOCLPKEJGPM, FCDKIJEAMOF, AKOPIEPIMGE, CNAEFEOPFPD, HDJGHIGNODI.FGCMPAFPBJP, out var MNNPHPKDMIP))
		{
			return;
		}
		Vector3 vector = CNAEFEOPFPD - AKOPIEPIMGE;
		vector.y = 0f;
		if (!(vector.sqrMagnitude <= Mathf.Epsilon))
		{
			float num = Vector3.Dot(NFCIPBMPPDE, vector.normalized);
			if (!(num < linkMoveDirectionDotThreshold) && !(num < HOEIMGINKLA - 0.0001f) && (!(Mathf.Abs(num - HOEIMGINKLA) <= 0.0001f) || !(MNNPHPKDMIP >= FKKECMPCOBM)))
			{
				HOEIMGINKLA = num;
				FKKECMPCOBM = MNNPHPKDMIP;
				KMDKPCOLHKD = new OGMJBGLBHEG(BLEHGFGDGJM(AKOPIEPIMGE, CNAEFEOPFPD), AKOPIEPIMGE, JNGGEAALHJB(JOCLPKEJGPM, AKOPIEPIMGE, CNAEFEOPFPD), HDJGHIGNODI);
			}
		}
	}

	public bool AIFJKBDLMPD(Vector3 OPADFCOKLIM)
	{
		float num = 0.01f;
		if (HPLPPAJFJEK(OPADFCOKLIM, num, out var GHOPEGKKGML))
		{
			return (GHOPEGKKGML - OPADFCOKLIM).sqrMagnitude <= num * num;
		}
		return false;
	}

	public bool OCKGADEJGKF(PKANBNGCLPO HEHGOKEBIPF, out PKANBNGCLPO EOFDOIEAMBE)
	{
		EOFDOIEAMBE = HEHGOKEBIPF;
		if (!IGAHKMNEPIN(HEHGOKEBIPF) || !ILNFONDDDAH(HEHGOKEBIPF.KLEANFKHHMK, out var GHOPEGKKGML, HEHGOKEBIPF.IPJBJMLHOOF) || !ILNFONDDDAH(HEHGOKEBIPF.NNFJBNCIEJP, out var GHOPEGKKGML2, HEHGOKEBIPF.FPBKHFHPBFI))
		{
			return false;
		}
		if (HEHGOKEBIPF.CGLOBFDDGLJ == null && (Vector3.Distance(GHOPEGKKGML, GHOPEGKKGML2) > 2f || !KBFHEKHJAPI(GHOPEGKKGML, GHOPEGKKGML2, HEHGOKEBIPF)))
		{
			return false;
		}
		EOFDOIEAMBE = new PKANBNGCLPO(HEHGOKEBIPF.IPJBJMLHOOF, HEHGOKEBIPF.FPBKHFHPBFI, HEHGOKEBIPF.OGMACFEDJHG, GHOPEGKKGML, GHOPEGKKGML2, HEHGOKEBIPF.HBGMFPIEBEO, HEHGOKEBIPF.CGLOBFDDGLJ);
		return true;
	}

	private void AMJEPIKEDLH(NavMeshLink HDJGHIGNODI, Vector3 BLDENLPOKIM, Vector3 JILBMNIKLCI, Vector3 NFCIPBMPPDE, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, ref float OHFFBNPLEMI, ref string OBEHNOOLDJK)
	{
		MCOIJFAICFO(HDJGHIGNODI, "start", BLDENLPOKIM, JILBMNIKLCI, NFCIPBMPPDE, CONEILLICCH, JCECOLIPJCB, ref OHFFBNPLEMI, ref OBEHNOOLDJK);
		if (HDJGHIGNODI.BMNKGJDAJAN)
		{
			MCOIJFAICFO(HDJGHIGNODI, "end", BLDENLPOKIM, JILBMNIKLCI, NFCIPBMPPDE, JCECOLIPJCB, CONEILLICCH, ref OHFFBNPLEMI, ref OBEHNOOLDJK);
		}
	}

	private void OONPKLNIDAK()
	{
		BBENFPHBMDF.DJOMBJDIMOI -= CAMKJOBFPCK;
	}

	public bool AHLPFHPFFIL(NavMeshPath LJOKKHADJFE)
	{
		if (BCEIOAPBEGC == null || LJOKKHADJFE == null || LJOKKHADJFE.status == NavMeshPathStatus.PathInvalid)
		{
			return false;
		}
		BCEIOAPBEGC.enabled = true;
		if (!BCEIOAPBEGC.isOnNavMesh)
		{
			return false;
		}
		bool flag = BCEIOAPBEGC.SetPath(LJOKKHADJFE);
		if (flag)
		{
			BCEIOAPBEGC.isStopped = false;
		}
		return flag;
	}
}

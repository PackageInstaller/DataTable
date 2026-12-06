using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov;
using GF.DarKov.ECS;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Experimental.AI;

public class EMKDCEAOPID : NNMDFGDHBIO, CGPKHKENIJG
{
	[CompilerGenerated]
	private sealed class BHLKCHFHPBN
	{
		public uint regionId;

		public BHLKCHFHPBN()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool ILCFABEMODC(KeyValuePair<int, uint> pair)
		{
			return pair.Value == regionId;
		}
	}

	[CompilerGenerated]
	private uint PDBMHPHEMDD__BackingField;

	private const float EBEGAJLMNEE = 2f;

	public const int KKDNINLKFFD = 512;

	private const int PPKJNEJOMFE = 24;

	private readonly List<GGFAABCGDNP> CMGDFEBELNF = new List<GGFAABCGDNP>();

	private readonly List<Vector3> CFHLKMEGAIH = new List<Vector3>(10);

	private static readonly Vector2[] KIDAFAOFEHF = new Vector2[8]
	{
		Vector2.right,
		Vector2.up,
		Vector2.left,
		Vector2.down,
		new Vector2(1f, 1f),
		new Vector2(-1f, 1f),
		new Vector2(-1f, -1f),
		new Vector2(1f, -1f)
	};

	private const uint JFLICFKNCMC = uint.MaxValue;

	private const float EGIOFDHOOEE = 0.5f;

	private const float PLOLGKKMNMO = 0.002f;

	private uint AKBELJGAKHH = 4294967294u;

	private Dictionary<uint, GGFAABCGDNP> HBILKNDHACJ = new Dictionary<uint, GGFAABCGDNP>();

	private readonly HashSet<uint> KFEIMOFFALF = new HashSet<uint>();

	private readonly Dictionary<int, NavMeshLink> HPAKHNOMBMO = new Dictionary<int, NavMeshLink>();

	private readonly Dictionary<int, uint> CCNDLGGANCL = new Dictionary<int, uint>();

	private readonly Dictionary<int, PKANBNGCLPO> PEIHFAKOEHJ = new Dictionary<int, PKANBNGCLPO>();

	public HLOHGNEAHAE BPEGOHGHJIO = new HLOHGNEAHAE();

	private HashSet<uint> ILLNJGEKEMB = new HashSet<uint>();

	private static readonly List<Vector3> MHFMNLFOHNE = new List<Vector3>(64);

	private const float FFJNBOFAEKN = 0.1f;

	private Dictionary<uint, NavMeshObstacle> HNPMCLLEDGJ = new Dictionary<uint, NavMeshObstacle>();

	private static uint NCMKMLNFHMP;

	public uint CMFEICGJEHH
	{
		[CompilerGenerated]
		get
		{
			return PDBMHPHEMDD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDBMHPHEMDD__BackingField = value;
		}
	}

	private static uint DGIJJGIIJGD => ++NCMKMLNFHMP;

	public override void HFDIIEGCJFF()
	{
		BHAEOCEKPLG();
	}

	private void GJOENNKAJJH(uint PBKALMJHNED, NavMeshSurface AEBNHOBAMIG, ADKKBAEMDBP BLPFCCCIHMH)
	{
		if (!(AEBNHOBAMIG == null))
		{
			if (!HBILKNDHACJ.TryGetValue(PBKALMJHNED, out var value))
			{
				value = new GGFAABCGDNP(PBKALMJHNED, null);
				HBILKNDHACJ.set_Item(PBKALMJHNED, value);
			}
			value.GOBHEFBOIJL(AEBNHOBAMIG, BLPFCCCIHMH);
		}
	}

	public void PJAPEAGMDGP(Vector3 FEJNILNCPEL, Vector3 JAHKKHCNIIK, List<PKANBNGCLPO> PLDNADKNAIA)
	{
		OKBGEKAHENP(PLDNADKNAIA);
		EIICCFGHCFI(FEJNILNCPEL, JAHKKHCNIIK, PLDNADKNAIA);
	}

	private bool EGHIAAELOBJ(Vector3 FEJNILNCPEL, Vector3 IEELGIJIDAL, out uint BJKOBKNMBMA, out uint BEABJALEGBO)
	{
		BJKOBKNMBMA = (BEABJALEGBO = 0u);
		if (!NavMesh.SamplePosition(FEJNILNCPEL, out var hit, 0.75f, -1) || !NavMesh.SamplePosition(IEELGIJIDAL, out var hit2, 0.75f, -1))
		{
			return false;
		}
		LCGBJMPAKDP();
		BJKOBKNMBMA = (BEABJALEGBO = uint.MaxValue);
		float num = 4.0000004E-06f;
		float num2 = num;
		Vector3 vector = Vector3.up * 5000f;
		foreach (GGFAABCGDNP value2 in HBILKNDHACJ.Values)
		{
			if (value2.PBKALMJHNED == uint.MaxValue || !value2.ACGENNOBIBO || (value2.PFKPIFEAADB && value2.DHLIAHPGIBF.SqrDistance(hit.position) > 0.25f && value2.DHLIAHPGIBF.SqrDistance(hit2.position) > 0.25f) || !value2.DACIHGKKBNE.TryGetValue(0, out var value) || value == null || !value.isActiveAndEnabled || value.AGOMJJPIGOP == null)
			{
				continue;
			}
			NavMeshDataInstance navMeshDataInstance = NavMesh.AddNavMeshData(value.AGOMJJPIGOP, value.transform.position + vector, value.transform.rotation);
			if (!navMeshDataInstance.valid)
			{
				return false;
			}
			try
			{
				if (NavMesh.SamplePosition(hit.position + vector, out var hit3, 0.02f, -1))
				{
					float sqrMagnitude = (hit3.position - vector - hit.position).sqrMagnitude;
					if (sqrMagnitude <= num)
					{
						num = sqrMagnitude;
						BJKOBKNMBMA = value2.PBKALMJHNED;
					}
				}
				if (NavMesh.SamplePosition(hit2.position + vector, out hit3, 0.02f, -1))
				{
					float sqrMagnitude2 = (hit3.position - vector - hit2.position).sqrMagnitude;
					if (sqrMagnitude2 <= num2)
					{
						num2 = sqrMagnitude2;
						BEABJALEGBO = value2.PBKALMJHNED;
					}
				}
			}
			finally
			{
				navMeshDataInstance.Remove();
			}
		}
		return true;
	}

	public void GADBEDGFBJA(uint PBKALMJHNED, NavMeshSurface AEBNHOBAMIG)
	{
		BHLKCHFHPBN CS_0024_003C_003E8__locals5 = new BHLKCHFHPBN();
		CS_0024_003C_003E8__locals5.regionId = PBKALMJHNED;
		foreach (int item in (from pair in CCNDLGGANCL
			where pair.Value == CS_0024_003C_003E8__locals5.regionId
			select pair.Key).ToList())
		{
			CCNDLGGANCL.Remove(item);
			HPAKHNOMBMO.Remove(item);
		}
		if (HBILKNDHACJ.TryGetValue(CS_0024_003C_003E8__locals5.regionId, out var value) && AEBNHOBAMIG != null)
		{
			value.DACIHGKKBNE.Remove(AEBNHOBAMIG.JBMKPLJNBDA);
			value.AEECBPBGMCK.Remove(AEBNHOBAMIG.JBMKPLJNBDA);
			value.NJNHLDCKODK.Remove(AEBNHOBAMIG.JBMKPLJNBDA);
			if (value.IKNLDOJGAGM == AEBNHOBAMIG)
			{
				value.IKNLDOJGAGM = value.DACIHGKKBNE.Values.FirstOrDefault();
			}
			if (value.DACIHGKKBNE.Count == 0)
			{
				HBILKNDHACJ.Remove(CS_0024_003C_003E8__locals5.regionId);
				ILLNJGEKEMB.Remove(CS_0024_003C_003E8__locals5.regionId);
			}
		}
		FAJCGCOEAEF();
		BPEGOHGHJIO.KPOBJBNKLJP();
	}

	private bool CEHMNKMECGF(Vector3 OPADFCOKLIM, out uint PBKALMJHNED)
	{
		PBKALMJHNED = PHNOOABHBKP(OPADFCOKLIM);
		if (PBKALMJHNED != 0)
		{
			return true;
		}
		float num = 0.25f;
		PBKALMJHNED = 0u;
		foreach (GGFAABCGDNP value in HBILKNDHACJ.Values)
		{
			if (value.PBKALMJHNED != uint.MaxValue && value.PFKPIFEAADB)
			{
				float num2 = value.DHLIAHPGIBF.SqrDistance(OPADFCOKLIM);
				if (num2 <= num)
				{
					num = num2;
					PBKALMJHNED = value.PBKALMJHNED;
				}
			}
		}
		if (PBKALMJHNED != 0)
		{
			return true;
		}
		if (NavMesh.SamplePosition(OPADFCOKLIM, out var _, 0.75f, -1))
		{
			LCGBJMPAKDP();
			PBKALMJHNED = uint.MaxValue;
			return true;
		}
		return false;
	}

	private bool IPJBLKFLFKN(uint BJKOBKNMBMA, GGFAABCGDNP EPKNDKMBCBF, NavMeshQueryFilter MODJLNFBHEH)
	{
		if (EPKNDKMBCBF.PBKALMJHNED != BJKOBKNMBMA && EPKNDKMBCBF.CIPGOHOCHPI)
		{
			return COHJBNIPPMJ(EPKNDKMBCBF.PBKALMJHNED, MODJLNFBHEH.agentTypeID);
		}
		return false;
	}

	public void PEEKFHHLDIG(uint PBKALMJHNED, Bounds DFADCJIPDON)
	{
		OOJEJANBBCN(PBKALMJHNED, DFADCJIPDON, CIPGOHOCHPI: true);
	}

	private bool LCBJCEINPAO(Vector3 OPADFCOKLIM, uint IIEAPDELIDB, out uint PBKALMJHNED)
	{
		float num = 0.25f;
		PBKALMJHNED = 0u;
		foreach (GGFAABCGDNP value in HBILKNDHACJ.Values)
		{
			if (value.PBKALMJHNED != IIEAPDELIDB && value.PFKPIFEAADB)
			{
				float num2 = value.DHLIAHPGIBF.SqrDistance(OPADFCOKLIM);
				if (num2 <= num)
				{
					num = num2;
					PBKALMJHNED = value.PBKALMJHNED;
				}
			}
		}
		if (PBKALMJHNED != 0)
		{
			return true;
		}
		if (IIEAPDELIDB != uint.MaxValue && NavMesh.SamplePosition(OPADFCOKLIM, out var _, 0.75f, -1))
		{
			LCGBJMPAKDP();
			PBKALMJHNED = uint.MaxValue;
			return true;
		}
		return false;
	}

	public static bool OFCDBIPLNDJ(Vector3 HIBJHKBGELE, out Vector3 KDOGBLGEPFJ, int MOOIAKONNFG = -1)
	{
		return BBENFPHBMDF.CLMHKIKNFKA.OFCDBIPLNDJ(HIBJHKBGELE, MOOIAKONNFG, out KDOGBLGEPFJ);
	}

	private void LCGBJMPAKDP()
	{
		if (!HBILKNDHACJ.ContainsKey(uint.MaxValue))
		{
			HBILKNDHACJ.set_Item(uint.MaxValue, new GGFAABCGDNP(uint.MaxValue, null)
			{
				ACGENNOBIBO = true,
				CIPGOHOCHPI = true
			});
		}
	}

	public void EIGFIHOGLLP(uint PBKALMJHNED, int KCLDINHJKDC)
	{
		if (!HBILKNDHACJ.ContainsKey(PBKALMJHNED))
		{
			return;
		}
		GGFAABCGDNP gGFAABCGDNP = HBILKNDHACJ.get_Item(PBKALMJHNED);
		if (!gGFAABCGDNP.ACGENNOBIBO)
		{
			return;
		}
		if (KCLDINHJKDC >= 0)
		{
			if (gGFAABCGDNP.AEMOMLLHDPP(KCLDINHJKDC, out var AEBNHOBAMIG) && AEBNHOBAMIG != null)
			{
				AEBNHOBAMIG.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			gGFAABCGDNP.NJNHLDCKODK.Remove(KCLDINHJKDC);
		}
		else
		{
			foreach (KeyValuePair<int, NavMeshSurface> item in gGFAABCGDNP.DACIHGKKBNE)
			{
				item.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			gGFAABCGDNP.NJNHLDCKODK.Clear();
		}
		if (gGFAABCGDNP.NJNHLDCKODK.Count <= 0)
		{
			gGFAABCGDNP.ACGENNOBIBO = false;
			ILLNJGEKEMB.Remove(PBKALMJHNED);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Nav);
		}
	}

	public bool OIDOPNHMDNG(Vector3 LBMBKJEJAMC, Vector3 AIKBEILBMJH, out PKANBNGCLPO HEHGOKEBIPF)
	{
		return OIDOPNHMDNG(LBMBKJEJAMC, AIKBEILBMJH, out HEHGOKEBIPF, PPGMPAHCNHM: false);
	}

	public void GJOENNKAJJH(uint PBKALMJHNED, NavMeshSurface AEBNHOBAMIG)
	{
		GJOENNKAJJH(PBKALMJHNED, AEBNHOBAMIG, null);
	}

	private bool EMFIFOMIGBG(uint PBKALMJHNED, Vector3 PLBJLNMMDCI, NavMeshQueryFilter MODJLNFBHEH, NavMeshQuery BCGBGNEEECD, ref int GLCCCIMHHDB, out Vector3 GHOPEGKKGML)
	{
		if (MAPDCBKNFBN(PBKALMJHNED, PLBJLNMMDCI, 2f, MODJLNFBHEH, BCGBGNEEECD, ref GLCCCIMHHDB, out GHOPEGKKGML))
		{
			return true;
		}
		if (PBKALMJHNED != uint.MaxValue)
		{
			return false;
		}
		for (float num = 0.5f; num <= 2f; num += 0.5f)
		{
			if (GLCCCIMHHDB <= 0)
			{
				break;
			}
			Vector2[] kIDAFAOFEHF = KIDAFAOFEHF;
			foreach (Vector2 vector in kIDAFAOFEHF)
			{
				Vector2 normalized = vector.normalized;
				Vector3 pLBJLNMMDCI = PLBJLNMMDCI + new Vector3(normalized.x, 0f, normalized.y) * num;
				if (MAPDCBKNFBN(PBKALMJHNED, pLBJLNMMDCI, 0.25f, MODJLNFBHEH, BCGBGNEEECD, ref GLCCCIMHHDB, out GHOPEGKKGML) && Vector3.Distance(PLBJLNMMDCI, GHOPEGKKGML) <= 2f)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool COHBGMEHGOP(Vector3 FEJNILNCPEL, Vector3 JAHKKHCNIIK, NavMeshQueryFilter MODJLNFBHEH, NavMeshQuery? BCGBGNEEECD, out uint GPFBHHPDCKF, out uint NGDPPMINPNN)
	{
		GPFBHHPDCKF = (NGDPPMINPNN = 0u);
		if (!NavMesh.SamplePosition(FEJNILNCPEL, out var hit, 0.75f, MODJLNFBHEH) || !NavMesh.SamplePosition(JAHKKHCNIIK, out var hit2, 0.75f, MODJLNFBHEH))
		{
			return false;
		}
		LCGBJMPAKDP();
		GPFBHHPDCKF = HNFEGDCHLEA(hit.position, MODJLNFBHEH, BCGBGNEEECD);
		NGDPPMINPNN = (hit.position.Equals(hit2.position) ? GPFBHHPDCKF : HNFEGDCHLEA(hit2.position, MODJLNFBHEH, BCGBGNEEECD));
		return true;
	}

	public bool MIMJIGLLNMB(PKANBNGCLPO HEHGOKEBIPF, int KCLDINHJKDC)
	{
		if (!COHJBNIPPMJ(HEHGOKEBIPF.IPJBJMLHOOF, KCLDINHJKDC) || !COHJBNIPPMJ(HEHGOKEBIPF.FPBKHFHPBFI, KCLDINHJKDC))
		{
			return false;
		}
		if (HEHGOKEBIPF.CGLOBFDDGLJ == null)
		{
			if (HBILKNDHACJ.get_Item(HEHGOKEBIPF.IPJBJMLHOOF).CIPGOHOCHPI && HBILKNDHACJ.get_Item(HEHGOKEBIPF.FPBKHFHPBFI).CIPGOHOCHPI && Mathf.Abs(HEHGOKEBIPF.KLEANFKHHMK.y - HEHGOKEBIPF.NNFJBNCIEJP.y) <= 0.5f)
			{
				return Vector3.Distance(HEHGOKEBIPF.KLEANFKHHMK, HEHGOKEBIPF.NNFJBNCIEJP) <= 2f;
			}
			return false;
		}
		if (!OIPPFPAICON(HEHGOKEBIPF) || HEHGOKEBIPF.CGLOBFDDGLJ.JBMKPLJNBDA != KCLDINHJKDC)
		{
			return false;
		}
		if (!PEIHFAKOEHJ.TryGetValue(HEHGOKEBIPF.CGLOBFDDGLJ.GetInstanceID(), out var value))
		{
			return false;
		}
		Vector3 vector = HEHGOKEBIPF.CGLOBFDDGLJ.transform.position + HEHGOKEBIPF.CGLOBFDDGLJ.transform.rotation * HEHGOKEBIPF.CGLOBFDDGLJ.JNLDMJGCKEP;
		if ((value.KLEANFKHHMK - vector).sqrMagnitude >= 0.0001f)
		{
			value = value.LHCMHMIBDIF();
		}
		Vector3 vector2 = HEHGOKEBIPF.CGLOBFDDGLJ.transform.position + HEHGOKEBIPF.CGLOBFDDGLJ.transform.rotation * HEHGOKEBIPF.CGLOBFDDGLJ.EGOOMCHELHO;
		if ((value.KLEANFKHHMK - vector).sqrMagnitude > 0.0001f || (value.NNFJBNCIEJP - vector2).sqrMagnitude > 0.0001f)
		{
			return false;
		}
		if (!NPELOHBMPGE(value, HEHGOKEBIPF))
		{
			if (HEHGOKEBIPF.CGLOBFDDGLJ.BMNKGJDAJAN)
			{
				return NPELOHBMPGE(value.LHCMHMIBDIF(), HEHGOKEBIPF);
			}
			return false;
		}
		return true;
	}

	public void EIGFIHOGLLP(uint PBKALMJHNED)
	{
		EIGFIHOGLLP(PBKALMJHNED, -1);
	}

	private void JBAANNMDAGA(Vector3 PMMLMFADNNA, Vector3 JAHKKHCNIIK, NavMeshQueryFilter MODJLNFBHEH, List<PKANBNGCLPO> PLDNADKNAIA, ref int GLCCCIMHHDB)
	{
		if (GLCCCIMHHDB <= 0)
		{
			return;
		}
		using NavMeshQuery navMeshQuery = ADKKBAEMDBP.BGAKKCNHGCO();
		if (!COHBGMEHGOP(PMMLMFADNNA, JAHKKHCNIIK, MODJLNFBHEH, navMeshQuery, out var GPFBHHPDCKF, out var NGDPPMINPNN) || !HBILKNDHACJ.TryGetValue(GPFBHHPDCKF, out var value) || !value.CIPGOHOCHPI)
		{
			return;
		}
		int num = PLDNADKNAIA.Count + 24;
		CMGDFEBELNF.Clear();
		if (HBILKNDHACJ.TryGetValue(NGDPPMINPNN, out var value2) && IPJBLKFLFKN(GPFBHHPDCKF, value2, MODJLNFBHEH))
		{
			CMGDFEBELNF.Add(value2);
		}
		foreach (GGFAABCGDNP value3 in HBILKNDHACJ.Values)
		{
			if (value3.PBKALMJHNED != NGDPPMINPNN && IPJBLKFLFKN(GPFBHHPDCKF, value3, MODJLNFBHEH))
			{
				CMGDFEBELNF.Add(value3);
			}
		}
		foreach (GGFAABCGDNP item in CMGDFEBELNF)
		{
			if (GLCCCIMHHDB <= 0 || PLDNADKNAIA.Count >= num)
			{
				break;
			}
			if (EMFIFOMIGBG(item.PBKALMJHNED, PMMLMFADNNA, MODJLNFBHEH, navMeshQuery, ref GLCCCIMHHDB, out var GHOPEGKKGML))
			{
				DFKBONHCDJL(GPFBHHPDCKF, item.PBKALMJHNED, PMMLMFADNNA, GHOPEGKKGML, PLDNADKNAIA);
			}
		}
		foreach (GGFAABCGDNP item2 in CMGDFEBELNF)
		{
			if (GLCCCIMHHDB <= 0 || PLDNADKNAIA.Count >= num)
			{
				break;
			}
			GGFAABCGDNP gGFAABCGDNP = ((item2.PBKALMJHNED == uint.MaxValue) ? value : item2);
			CFHLKMEGAIH.Clear();
			LNEMKPJOCDJ(gGFAABCGDNP, GPFBHHPDCKF, item2.PBKALMJHNED, PMMLMFADNNA, MODJLNFBHEH, navMeshQuery, ref GLCCCIMHHDB, PLDNADKNAIA);
			if (GLCCCIMHHDB <= 0 || PLDNADKNAIA.Count >= num)
			{
				break;
			}
			LNEMKPJOCDJ(gGFAABCGDNP, GPFBHHPDCKF, item2.PBKALMJHNED, JAHKKHCNIIK, MODJLNFBHEH, navMeshQuery, ref GLCCCIMHHDB, PLDNADKNAIA);
			if (!gGFAABCGDNP.PFKPIFEAADB)
			{
				continue;
			}
			Bounds dHLIAHPGIBF = gGFAABCGDNP.DHLIAHPGIBF;
			Vector2[] kIDAFAOFEHF = KIDAFAOFEHF;
			for (int i = 0; i < kIDAFAOFEHF.Length; i++)
			{
				Vector2 vector = kIDAFAOFEHF[i];
				if (GLCCCIMHHDB <= 0 || PLDNADKNAIA.Count >= num)
				{
					break;
				}
				LNEMKPJOCDJ(FCDKIJEAMOF: new Vector3(dHLIAHPGIBF.center.x + dHLIAHPGIBF.extents.x * vector.x, PMMLMFADNNA.y, dHLIAHPGIBF.center.z + dHLIAHPGIBF.extents.z * vector.y), HFDJIDAKBIO: gGFAABCGDNP, BJKOBKNMBMA: GPFBHHPDCKF, BEABJALEGBO: item2.PBKALMJHNED, MODJLNFBHEH: MODJLNFBHEH, BCGBGNEEECD: navMeshQuery, GLCCCIMHHDB: ref GLCCCIMHHDB, PLDNADKNAIA: PLDNADKNAIA);
			}
		}
		CMGDFEBELNF.Clear();
	}

	private uint PHNOOABHBKP(Vector3 OPADFCOKLIM)
	{
		foreach (GGFAABCGDNP value in HBILKNDHACJ.Values)
		{
			if (value.IFJABGMAMOB(OPADFCOKLIM))
			{
				return value.PBKALMJHNED;
			}
		}
		return 0u;
	}

	public uint NCFMDPEDLIP(Vector3 HIBJHKBGELE, Vector3 MICLJJNHJEA, Vector3 OEKBDIEELED, Quaternion POBNEHJCFBH, bool FDCNIHBPOAJ = true)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.SetParent(DarKovGameRoot.Ins.DecoRoot.transform);
		NavMeshObstacle navMeshObstacle = gameObject.AddComponent<NavMeshObstacle>();
		navMeshObstacle.shape = NavMeshObstacleShape.Box;
		navMeshObstacle.size = MICLJJNHJEA;
		navMeshObstacle.center = OEKBDIEELED;
		gameObject.name = $"Obstacle_{gameObject.GetInstanceID()}";
		gameObject.transform.position = HIBJHKBGELE;
		gameObject.transform.rotation = POBNEHJCFBH;
		navMeshObstacle.carving = true;
		uint num = DGIJJGIIJGD;
		HNPMCLLEDGJ.Add(num, navMeshObstacle);
		if (FDCNIHBPOAJ)
		{
			BPEGOHGHJIO.KPOBJBNKLJP();
		}
		return num;
	}

	private bool COHJBNIPPMJ(uint PBKALMJHNED, int KCLDINHJKDC)
	{
		if (HBILKNDHACJ.TryGetValue(PBKALMJHNED, out var value) && value.ACGENNOBIBO)
		{
			if (PBKALMJHNED != uint.MaxValue)
			{
				return value.NJNHLDCKODK.Contains(KCLDINHJKDC);
			}
			return true;
		}
		return false;
	}

	public void OHNFINMNMCL(uint PBKALMJHNED)
	{
		OHNFINMNMCL(PBKALMJHNED, -1);
	}

	public bool LNMFDACOKKM(Vector3 OPADFCOKLIM, out uint PBKALMJHNED)
	{
		PBKALMJHNED = PHNOOABHBKP(OPADFCOKLIM);
		if (PBKALMJHNED != 0)
		{
			return true;
		}
		if (NavMesh.SamplePosition(OPADFCOKLIM, out var _, 0.75f, -1))
		{
			LCGBJMPAKDP();
			PBKALMJHNED = uint.MaxValue;
			return true;
		}
		return false;
	}

	public bool COHBGMEHGOP(Vector3 FEJNILNCPEL, Vector3 JAHKKHCNIIK, NavMeshQueryFilter MODJLNFBHEH, out uint GPFBHHPDCKF, out uint NGDPPMINPNN)
	{
		return COHBGMEHGOP(FEJNILNCPEL, JAHKKHCNIIK, MODJLNFBHEH, null, out GPFBHHPDCKF, out NGDPPMINPNN);
	}

	public void OMGHEMBAFNK(uint OBDDEDDMLLP)
	{
		if (HNPMCLLEDGJ.TryGetValue(OBDDEDDMLLP, out var value))
		{
			HNPMCLLEDGJ.Remove(OBDDEDDMLLP);
			Object.Destroy(value.gameObject);
			BPEGOHGHJIO.KPOBJBNKLJP();
		}
	}

	public bool FCAKPBHEEDD(uint PBKALMJHNED, NavMeshSurface AEBNHOBAMIG, Bounds NHIFFHODDDI, IEnumerable<NavMeshLink> FCGJDBKCKCH = null)
	{
		return FCAKPBHEEDD(PBKALMJHNED, AEBNHOBAMIG, NHIFFHODDDI, CIPGOHOCHPI: false, FCGJDBKCKCH);
	}

	public List<uint> NNBEMHGJMGA()
	{
		return new List<uint>(ILLNJGEKEMB);
	}

	private static bool BEDLKMNCCMG(float CONEILLICCH, float JCECOLIPJCB, float LIFDFIOOBNM, float HJFJGKIEGHE, ref float PIEJCMLCBBL, ref float CNAEFEOPFPD)
	{
		float num = JCECOLIPJCB - CONEILLICCH;
		if (Mathf.Abs(num) <= Mathf.Epsilon)
		{
			if (CONEILLICCH >= LIFDFIOOBNM)
			{
				return CONEILLICCH <= HJFJGKIEGHE;
			}
			return false;
		}
		float num2 = (LIFDFIOOBNM - CONEILLICCH) / num;
		float num3 = (HJFJGKIEGHE - CONEILLICCH) / num;
		if (num2 > num3)
		{
			float num4 = num3;
			float num5 = num2;
			num2 = num4;
			num3 = num5;
		}
		PIEJCMLCBBL = Mathf.Max(PIEJCMLCBBL, num2);
		CNAEFEOPFPD = Mathf.Min(CNAEFEOPFPD, num3);
		return PIEJCMLCBBL <= CNAEFEOPFPD;
	}

	private static bool DCNBMELOIBK(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, Bounds DFADCJIPDON, out float PIEJCMLCBBL, out float CNAEFEOPFPD)
	{
		PIEJCMLCBBL = 0f;
		CNAEFEOPFPD = 1f;
		if (BEDLKMNCCMG(CONEILLICCH.x, JCECOLIPJCB.x, DFADCJIPDON.min.x, DFADCJIPDON.max.x, ref PIEJCMLCBBL, ref CNAEFEOPFPD) && BEDLKMNCCMG(CONEILLICCH.y, JCECOLIPJCB.y, DFADCJIPDON.min.y, DFADCJIPDON.max.y, ref PIEJCMLCBBL, ref CNAEFEOPFPD))
		{
			return BEDLKMNCCMG(CONEILLICCH.z, JCECOLIPJCB.z, DFADCJIPDON.min.z, DFADCJIPDON.max.z, ref PIEJCMLCBBL, ref CNAEFEOPFPD);
		}
		return false;
	}

	public void OHNFINMNMCL(uint PBKALMJHNED, int KCLDINHJKDC)
	{
		if (!HBILKNDHACJ.ContainsKey(PBKALMJHNED))
		{
			return;
		}
		GGFAABCGDNP gGFAABCGDNP = HBILKNDHACJ.get_Item(PBKALMJHNED);
		if (KCLDINHJKDC >= 0 && gGFAABCGDNP.NJNHLDCKODK.Contains(KCLDINHJKDC))
		{
			return;
		}
		if (KCLDINHJKDC >= 0)
		{
			if (!gGFAABCGDNP.AEMOMLLHDPP(KCLDINHJKDC, out var AEBNHOBAMIG) || AEBNHOBAMIG == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD($"Region {PBKALMJHNED} has no surface for agentType:{KCLDINHJKDC}");
				return;
			}
			AEBNHOBAMIG.KJKHOEOBEPE(JLDANEKNAAH: true);
			gGFAABCGDNP.GPBIDELPFAI(AEBNHOBAMIG);
			gGFAABCGDNP.NJNHLDCKODK.Add(KCLDINHJKDC);
		}
		else
		{
			foreach (KeyValuePair<int, NavMeshSurface> item in gGFAABCGDNP.DACIHGKKBNE)
			{
				item.Value.KJKHOEOBEPE(JLDANEKNAAH: true);
				gGFAABCGDNP.GPBIDELPFAI(item.Value);
				gGFAABCGDNP.NJNHLDCKODK.Add(item.Key);
			}
		}
		gGFAABCGDNP.ACGENNOBIBO = true;
		ILLNJGEKEMB.Add(PBKALMJHNED);
	}

	private static float HPAIKALNHCI(Vector2 PLBJLNMMDCI, Vector2 CONEILLICCH, Vector2 JCECOLIPJCB)
	{
		Vector2 vector = JCECOLIPJCB - CONEILLICCH;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude <= Mathf.Epsilon)
		{
			return Vector2.Distance(PLBJLNMMDCI, CONEILLICCH);
		}
		float num = Mathf.Clamp01(Vector2.Dot(PLBJLNMMDCI - CONEILLICCH, vector) / sqrMagnitude);
		return Vector2.Distance(PLBJLNMMDCI, CONEILLICCH + vector * num);
	}

	public static bool KCNGCCGAKJE(Vector3 HIBJHKBGELE)
	{
		Vector3 HCAMKFEPJJI;
		return BBENFPHBMDF.CLMHKIKNFKA.OFBICPGPCLK(HIBJHKBGELE, 0.5f, -1, out HCAMKFEPJJI);
	}

	public override void DMACILDKJIL()
	{
	}

	public void NFMLKPOEAPB(uint IBHKLOGFJAI, NavMeshLink HDJGHIGNODI)
	{
		if (!(HDJGHIGNODI == null))
		{
			int instanceID = HDJGHIGNODI.GetInstanceID();
			HPAKHNOMBMO.set_Item(instanceID, HDJGHIGNODI);
			CCNDLGGANCL.set_Item(instanceID, IBHKLOGFJAI);
		}
	}

	public void FAJCGCOEAEF()
	{
		CMFEICGJEHH++;
		PEIHFAKOEHJ.Clear();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, NavMeshLink> item in HPAKHNOMBMO)
		{
			NavMeshLink value = item.Value;
			if (value == null)
			{
				list.Add(item.Key);
				continue;
			}
			KAADDBCJEAO(value);
			if (value.isActiveAndEnabled)
			{
				value.KPONFOPDDAL();
			}
		}
		foreach (int item2 in list)
		{
			HPAKHNOMBMO.Remove(item2);
			CCNDLGGANCL.Remove(item2);
		}
	}

	private bool JBHFPKGEKPI(uint PBKALMJHNED, Vector3 PLBJLNMMDCI, float KKLLNAOJDIL, NavMeshQueryFilter MODJLNFBHEH, NavMeshQuery? BCGBGNEEECD, out Vector3 GHOPEGKKGML)
	{
		GHOPEGKKGML = PLBJLNMMDCI;
		if (!COHJBNIPPMJ(PBKALMJHNED, MODJLNFBHEH.agentTypeID))
		{
			return false;
		}
		if (PBKALMJHNED == uint.MaxValue)
		{
			if (!NavMesh.SamplePosition(PLBJLNMMDCI, out var hit, KKLLNAOJDIL, MODJLNFBHEH) || HNFEGDCHLEA(hit.position, MODJLNFBHEH, BCGBGNEEECD) != uint.MaxValue)
			{
				return false;
			}
			GHOPEGKKGML = hit.position;
			return true;
		}
		GGFAABCGDNP gGFAABCGDNP = HBILKNDHACJ.get_Item(PBKALMJHNED);
		if (EPDOGLNEPCM(gGFAABCGDNP, MODJLNFBHEH.agentTypeID, out var AEBNHOBAMIG))
		{
			return gGFAABCGDNP.OLKMJMHGPLE(AEBNHOBAMIG, PLBJLNMMDCI, KKLLNAOJDIL, MODJLNFBHEH, CMFEICGJEHH, BCGBGNEEECD, out GHOPEGKKGML);
		}
		return false;
	}

	public NavMeshPath AMBMGOFJCBB(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(FEJNILNCPEL, BHPNAHLMIHE, -1, navMeshPath))
		{
			return navMeshPath;
		}
		return null;
	}

	private bool DBIBFCIJPGJ(uint PBKALMJHNED)
	{
		if (HBILKNDHACJ.TryGetValue(PBKALMJHNED, out var value) && value.ACGENNOBIBO)
		{
			return value.CDOAPPCFFPI;
		}
		return false;
	}

	public int MIAGNKDJJFD(Vector3 JAHKKHCNIIK, Vector3? JNICOLDIEDF, NavMeshQueryFilter MODJLNFBHEH, List<PKANBNGCLPO> PLDNADKNAIA, int BEDCEBOLBLP = 512)
	{
		OKBGEKAHENP(PLDNADKNAIA);
		int GLCCCIMHHDB;
		int num = (GLCCCIMHHDB = Mathf.Clamp(BEDCEBOLBLP, 0, 512));
		if (JNICOLDIEDF.HasValue)
		{
			JBAANNMDAGA(JNICOLDIEDF.Value, JAHKKHCNIIK, MODJLNFBHEH, PLDNADKNAIA, ref GLCCCIMHHDB);
		}
		return num - GLCCCIMHHDB;
	}

	public void OOJEJANBBCN(uint PBKALMJHNED, Bounds DFADCJIPDON, bool CIPGOHOCHPI)
	{
		if (!HBILKNDHACJ.TryGetValue(PBKALMJHNED, out var value))
		{
			value = new GGFAABCGDNP(PBKALMJHNED, null);
			HBILKNDHACJ.set_Item(PBKALMJHNED, value);
		}
		value.GFDBFLGJDLA(DFADCJIPDON, CIPGOHOCHPI);
		FAJCGCOEAEF();
	}

	private bool MAPDCBKNFBN(uint PBKALMJHNED, Vector3 PLBJLNMMDCI, float KKLLNAOJDIL, NavMeshQueryFilter MODJLNFBHEH, NavMeshQuery BCGBGNEEECD, ref int GLCCCIMHHDB, out Vector3 GHOPEGKKGML)
	{
		GHOPEGKKGML = PLBJLNMMDCI;
		if (GLCCCIMHHDB <= 0)
		{
			return false;
		}
		GLCCCIMHHDB--;
		return JBHFPKGEKPI(PBKALMJHNED, PLBJLNMMDCI, KKLLNAOJDIL, MODJLNFBHEH, BCGBGNEEECD, out GHOPEGKKGML);
	}

	public bool DOCDBJJCHEO(PKANBNGCLPO HEHGOKEBIPF, Vector3 LBMBKJEJAMC, Vector3 ADKOMONHHJN)
	{
		if (HEHGOKEBIPF.CGLOBFDDGLJ == null)
		{
			return Mathf.Abs(LBMBKJEJAMC.y - ADKOMONHHJN.y) <= 0.5f;
		}
		if (!HEHGOKEBIPF.CGLOBFDDGLJ.isActiveAndEnabled || HEHGOKEBIPF.OGMACFEDJHG.SqrDistance(LBMBKJEJAMC) > 0.25f)
		{
			return false;
		}
		Vector2 cONEILLICCH = new Vector2(HEHGOKEBIPF.KLEANFKHHMK.x, HEHGOKEBIPF.KLEANFKHHMK.z);
		Vector2 jCECOLIPJCB = new Vector2(HEHGOKEBIPF.NNFJBNCIEJP.x, HEHGOKEBIPF.NNFJBNCIEJP.z);
		Vector2 pLBJLNMMDCI = new Vector2(LBMBKJEJAMC.x, LBMBKJEJAMC.z);
		Vector2 pLBJLNMMDCI2 = new Vector2(ADKOMONHHJN.x, ADKOMONHHJN.z);
		float num = Mathf.Max(0.35f, HEHGOKEBIPF.HBGMFPIEBEO * 0.5f + 0.2f);
		if (!(HPAIKALNHCI(pLBJLNMMDCI, cONEILLICCH, jCECOLIPJCB) <= num))
		{
			return HPAIKALNHCI(pLBJLNMMDCI2, cONEILLICCH, jCECOLIPJCB) <= num;
		}
		return true;
	}

	public static bool NFLHAJKCCJG(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, float FFLBDPKLPCF, float BGLGFIOOHLK, ref List<Vector3> LJOKKHADJFE, float DINCEBGGDIL = 0.5f, float JLFPBEAAJPL = 9.8f, bool PFMIKDBGKNN = true, uint GAOCHIINDPA = 60u)
	{
		return ENCAHCDECGJ.LAFIMCLNGND(CONEILLICCH, JCECOLIPJCB, FFLBDPKLPCF, BGLGFIOOHLK, ref LJOKKHADJFE, DINCEBGGDIL, JLFPBEAAJPL, PFMIKDBGKNN, GAOCHIINDPA);
	}

	public bool ADLFMMFPHCP(PKANBNGCLPO HEHGOKEBIPF, Vector3 PLBJLNMMDCI, NavMeshQueryFilter MODJLNFBHEH)
	{
		if (!DBIBFCIJPGJ(HEHGOKEBIPF.IPJBJMLHOOF) && !DBIBFCIJPGJ(HEHGOKEBIPF.FPBKHFHPBFI))
		{
			return false;
		}
		float maxDistance = 0.3f;
		NavMeshHit hit;
		return NavMesh.SamplePosition(PLBJLNMMDCI, out hit, maxDistance, MODJLNFBHEH);
	}

	private uint HNFEGDCHLEA(Vector3 PLBJLNMMDCI, NavMeshQueryFilter MODJLNFBHEH, NavMeshQuery? BCGBGNEEECD)
	{
		uint result = uint.MaxValue;
		foreach (GGFAABCGDNP value in HBILKNDHACJ.Values)
		{
			if ((!value.PFKPIFEAADB || !(value.DHLIAHPGIBF.SqrDistance(PLBJLNMMDCI) > 0.25f)) && EPDOGLNEPCM(value, MODJLNFBHEH.agentTypeID, out var AEBNHOBAMIG) && value.OLKMJMHGPLE(AEBNHOBAMIG, PLBJLNMMDCI, 0.002f, MODJLNFBHEH, CMFEICGJEHH, BCGBGNEEECD, out var _))
			{
				result = value.PBKALMJHNED;
			}
		}
		return result;
	}

	private bool OIPPFPAICON(PKANBNGCLPO HEHGOKEBIPF)
	{
		if (HEHGOKEBIPF.CGLOBFDDGLJ != null && HEHGOKEBIPF.CGLOBFDDGLJ.isActiveAndEnabled && HBILKNDHACJ.TryGetValue(HEHGOKEBIPF.IPJBJMLHOOF, out var value) && value.ACGENNOBIBO && HBILKNDHACJ.TryGetValue(HEHGOKEBIPF.FPBKHFHPBFI, out var value2))
		{
			return value2.ACGENNOBIBO;
		}
		return false;
	}

	public void ACEDCOGDGLP(uint PBKALMJHNED)
	{
		if (HBILKNDHACJ.ContainsKey(PBKALMJHNED))
		{
			if (HBILKNDHACJ.get_Item(PBKALMJHNED).ACGENNOBIBO)
			{
				EIGFIHOGLLP(PBKALMJHNED);
			}
			HBILKNDHACJ.Remove(PBKALMJHNED);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Nav);
		}
	}

	public bool JBHFPKGEKPI(uint PBKALMJHNED, Vector3 PLBJLNMMDCI, float KKLLNAOJDIL, NavMeshQueryFilter MODJLNFBHEH, out Vector3 GHOPEGKKGML)
	{
		return JBHFPKGEKPI(PBKALMJHNED, PLBJLNMMDCI, KKLLNAOJDIL, MODJLNFBHEH, null, out GHOPEGKKGML);
	}

	public static bool FMGGODHBDBA(Vector3 HIBJHKBGELE, out Vector3 DPPELIBFEDH, float FLFFOBIOCPG = 5f, int MOOIAKONNFG = -1, bool CJKIGPHMAKG = true)
	{
		bool flag = BBENFPHBMDF.CLMHKIKNFKA.OFBICPGPCLK(HIBJHKBGELE, FLFFOBIOCPG, MOOIAKONNFG, out DPPELIBFEDH);
		if (!flag & CJKIGPHMAKG)
		{
			return BBENFPHBMDF.CLMHKIKNFKA.OFCDBIPLNDJ(HIBJHKBGELE, MOOIAKONNFG, out DPPELIBFEDH);
		}
		return flag;
	}

	private void OKBGEKAHENP(List<PKANBNGCLPO> PLDNADKNAIA)
	{
		foreach (PKANBNGCLPO value in PEIHFAKOEHJ.Values)
		{
			if (OIPPFPAICON(value))
			{
				Vector3 vector = value.CGLOBFDDGLJ.transform.position + value.CGLOBFDDGLJ.transform.rotation * value.CGLOBFDDGLJ.JNLDMJGCKEP;
				PKANBNGCLPO item = (((value.KLEANFKHHMK - vector).sqrMagnitude < 0.0001f) ? value : value.LHCMHMIBDIF());
				PLDNADKNAIA.Add(item);
				if (value.CGLOBFDDGLJ.BMNKGJDAJAN)
				{
					PLDNADKNAIA.Add(item.LHCMHMIBDIF());
				}
			}
		}
	}

	private static void DFKBONHCDJL(uint BJKOBKNMBMA, uint BEABJALEGBO, Vector3 AKOPIEPIMGE, Vector3 CNAEFEOPFPD, List<PKANBNGCLPO> PLDNADKNAIA)
	{
		if (Mathf.Abs(AKOPIEPIMGE.y - CNAEFEOPFPD.y) > 0.5f || Vector3.Distance(AKOPIEPIMGE, CNAEFEOPFPD) > 2f)
		{
			return;
		}
		foreach (PKANBNGCLPO PLDNADKNAIum in PLDNADKNAIA)
		{
			if (PLDNADKNAIum.CGLOBFDDGLJ == null && PLDNADKNAIum.IPJBJMLHOOF == BJKOBKNMBMA && PLDNADKNAIum.FPBKHFHPBFI == BEABJALEGBO && (PLDNADKNAIum.KLEANFKHHMK - AKOPIEPIMGE).sqrMagnitude < 0.0625f && (PLDNADKNAIum.NNFJBNCIEJP - CNAEFEOPFPD).sqrMagnitude < 0.0625f)
			{
				return;
			}
		}
		Bounds iHLDFIOGANB = new Bounds(AKOPIEPIMGE, Vector3.zero);
		iHLDFIOGANB.Encapsulate(CNAEFEOPFPD);
		iHLDFIOGANB.Expand(new Vector3(0.7f, 2f, 0.7f));
		PLDNADKNAIA.Add(new PKANBNGCLPO(BJKOBKNMBMA, BEABJALEGBO, iHLDFIOGANB, AKOPIEPIMGE, CNAEFEOPFPD, 0.7f, null));
	}

	public bool BOCGALMIJBO(Vector3 PLBJLNMMDCI, NavMeshQueryFilter MODJLNFBHEH, out Vector3 GHOPEGKKGML)
	{
		GHOPEGKKGML = PLBJLNMMDCI;
		float num = 0.5f;
		bool result = false;
		foreach (GGFAABCGDNP value in HBILKNDHACJ.Values)
		{
			if (value.CDOAPPCFFPI && value.ACGENNOBIBO && (!value.PFKPIFEAADB || !(value.DHLIAHPGIBF.SqrDistance(PLBJLNMMDCI) > 0.25f)) && JBHFPKGEKPI(value.PBKALMJHNED, PLBJLNMMDCI, 0.5f, MODJLNFBHEH, out var GHOPEGKKGML2))
			{
				Vector3 vector = GHOPEGKKGML2 - PLBJLNMMDCI;
				if (!(vector.x * vector.x + vector.z * vector.z > 0.0004f) && !(Mathf.Abs(vector.y) > num))
				{
					num = Mathf.Abs(vector.y);
					GHOPEGKKGML = GHOPEGKKGML2;
					result = true;
				}
			}
		}
		return result;
	}

	public static bool EFGIIGNLPNP(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, out Vector3 KDOGBLGEPFJ, out Vector3 EDMLKCMJGCP, int MOOIAKONNFG = -1, float FKCIMFNFAJJ = 0f)
	{
		KDOGBLGEPFJ = Vector3.zero;
		EDMLKCMJGCP = Vector3.zero;
		if (NavMesh.SamplePosition(JCECOLIPJCB, out var hit, 3f, MOOIAKONNFG))
		{
			if (Mathf.Approximately(hit.position.x, JCECOLIPJCB.x) && Mathf.Approximately(hit.position.z, JCECOLIPJCB.z))
			{
				if (hit.position.y + FKCIMFNFAJJ > JCECOLIPJCB.y)
				{
					KDOGBLGEPFJ = JCECOLIPJCB + (hit.position - JCECOLIPJCB) * 2f;
					EDMLKCMJGCP.y = 1f;
					return true;
				}
				return false;
			}
			if (JCECOLIPJCB.y - hit.position.y > NOPECNBKLGJ.IMEHFOJFKKB.LJHAPAFNDFN)
			{
				return false;
			}
			Vector3 vector = hit.position - JCECOLIPJCB;
			vector.y = 0f;
			if (LAPNMCKOFOK.NKEPNKDBIAA(CONEILLICCH, JCECOLIPJCB, hit.position, vector.normalized, ref KDOGBLGEPFJ))
			{
				Vector3 vector2 = JCECOLIPJCB + vector * 2f;
				EDMLKCMJGCP = vector2 - KDOGBLGEPFJ;
				EDMLKCMJGCP.y = 0f;
				EDMLKCMJGCP.Normalize();
				return true;
			}
		}
		return false;
	}

	private void BHAEOCEKPLG()
	{
		foreach (uint item in new List<uint>(ILLNJGEKEMB))
		{
			EIGFIHOGLLP(item);
		}
		HBILKNDHACJ.Clear();
		HPAKHNOMBMO.Clear();
		CCNDLGGANCL.Clear();
		PEIHFAKOEHJ.Clear();
		ILLNJGEKEMB.Clear();
		KFEIMOFFALF.Clear();
		AKBELJGAKHH = 4294967294u;
		foreach (KeyValuePair<uint, NavMeshObstacle> item2 in HNPMCLLEDGJ)
		{
			Object.Destroy(item2.Value.gameObject);
		}
		HNPMCLLEDGJ.Clear();
	}

	public override void BIAFEHHDHEF()
	{
	}

	public bool OIDOPNHMDNG(Vector3 LBMBKJEJAMC, Vector3 AIKBEILBMJH, out PKANBNGCLPO HEHGOKEBIPF, bool PPGMPAHCNHM)
	{
		HEHGOKEBIPF = default;
		uint PBKALMJHNED;
		uint BEABJALEGBO;
		if (PPGMPAHCNHM)
		{
			if (!EGHIAAELOBJ(LBMBKJEJAMC, AIKBEILBMJH, out PBKALMJHNED, out BEABJALEGBO))
			{
				return false;
			}
		}
		else if (!CEHMNKMECGF(LBMBKJEJAMC, out PBKALMJHNED) || !CEHMNKMECGF(AIKBEILBMJH, out BEABJALEGBO))
		{
			return false;
		}
		if (PBKALMJHNED == BEABJALEGBO)
		{
			return false;
		}
		if (HBILKNDHACJ.TryGetValue(PBKALMJHNED, out var value) && HBILKNDHACJ.TryGetValue(BEABJALEGBO, out var value2) && value.CIPGOHOCHPI && value2.CIPGOHOCHPI && Mathf.Abs(LBMBKJEJAMC.y - AIKBEILBMJH.y) <= 0.5f)
		{
			GDIGDHMGHDI(LBMBKJEJAMC, AIKBEILBMJH, value, value2, out var EJLGCJIEIKK, out var OAOPMHKBPMF);
			Bounds iHLDFIOGANB = new Bounds(EJLGCJIEIKK, Vector3.zero);
			iHLDFIOGANB.Encapsulate(OAOPMHKBPMF);
			iHLDFIOGANB.Expand(new Vector3(0.7f, 2f, 0.7f));
			HEHGOKEBIPF = new PKANBNGCLPO(PBKALMJHNED, BEABJALEGBO, iHLDFIOGANB, EJLGCJIEIKK, OAOPMHKBPMF, 0.7f, null);
			return true;
		}
		foreach (PKANBNGCLPO value3 in PEIHFAKOEHJ.Values)
		{
			if (value3.IPJBJMLHOOF == PBKALMJHNED && value3.FPBKHFHPBFI == BEABJALEGBO)
			{
				HEHGOKEBIPF = value3;
				return true;
			}
			if (value3.CGLOBFDDGLJ != null && value3.CGLOBFDDGLJ.BMNKGJDAJAN && value3.IPJBJMLHOOF == BEABJALEGBO && value3.FPBKHFHPBFI == PBKALMJHNED)
			{
				HEHGOKEBIPF = value3.LHCMHMIBDIF();
				return true;
			}
		}
		return false;
	}

	private static void GDIGDHMGHDI(Vector3 LBMBKJEJAMC, Vector3 AIKBEILBMJH, GGFAABCGDNP GPFBHHPDCKF, GGFAABCGDNP EPKNDKMBCBF, out Vector3 EJLGCJIEIKK, out Vector3 OAOPMHKBPMF)
	{
		EJLGCJIEIKK = LBMBKJEJAMC;
		OAOPMHKBPMF = AIKBEILBMJH;
		Vector3 rhs = AIKBEILBMJH - LBMBKJEJAMC;
		Vector3 vector = ((rhs.sqrMagnitude > Mathf.Epsilon) ? rhs.normalized : Vector3.forward);
		float CNAEFEOPFPD = 0f;
		float PIEJCMLCBBL = 1f;
		bool flag = GPFBHHPDCKF.PFKPIFEAADB && DCNBMELOIBK(LBMBKJEJAMC, AIKBEILBMJH, GPFBHHPDCKF.DHLIAHPGIBF, out var PIEJCMLCBBL2, out CNAEFEOPFPD);
		bool flag2 = EPKNDKMBCBF.PFKPIFEAADB && DCNBMELOIBK(LBMBKJEJAMC, AIKBEILBMJH, EPKNDKMBCBF.DHLIAHPGIBF, out PIEJCMLCBBL, out PIEJCMLCBBL2);
		if (flag)
		{
			EJLGCJIEIKK = Vector3.Lerp(LBMBKJEJAMC, AIKBEILBMJH, CNAEFEOPFPD);
		}
		if (flag2)
		{
			OAOPMHKBPMF = Vector3.Lerp(LBMBKJEJAMC, AIKBEILBMJH, PIEJCMLCBBL);
		}
		if (!flag & flag2)
		{
			EJLGCJIEIKK = OAOPMHKBPMF - vector * 0.05f;
		}
		else if (flag && !flag2)
		{
			OAOPMHKBPMF = EJLGCJIEIKK + vector * 0.05f;
		}
		if (Vector3.Dot(OAOPMHKBPMF - EJLGCJIEIKK, rhs) < 0f)
		{
			Vector3 vector2 = (EJLGCJIEIKK + OAOPMHKBPMF) * 0.5f;
			EJLGCJIEIKK = vector2 - vector * 0.025f;
			OAOPMHKBPMF = vector2 + vector * 0.025f;
		}
	}

	public void NPAFIOKBDPE(uint PBKALMJHNED)
	{
		if (HBILKNDHACJ.ContainsKey(PBKALMJHNED))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"Region {PBKALMJHNED} already exists!");
			return;
		}
		NavMeshSurface component = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("NavMeshSurface").GetComponent<NavMeshSurface>();
		if (component == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"Region {PBKALMJHNED} doesn't have NavMeshSurface component!");
			return;
		}
		component.AKHINCPIMIJ();
		GGFAABCGDNP gGFAABCGDNP = new GGFAABCGDNP(PBKALMJHNED, component);
		HBILKNDHACJ.set_Item(PBKALMJHNED, gGFAABCGDNP);
		component.KJKHOEOBEPE(JLDANEKNAAH: true);
		gGFAABCGDNP.ACGENNOBIBO = false;
		OHNFINMNMCL(PBKALMJHNED);
	}

	private void LNEMKPJOCDJ(GGFAABCGDNP HFDJIDAKBIO, uint BJKOBKNMBMA, uint BEABJALEGBO, Vector3 FCDKIJEAMOF, NavMeshQueryFilter MODJLNFBHEH, NavMeshQuery BCGBGNEEECD, ref int GLCCCIMHHDB, List<PKANBNGCLPO> PLDNADKNAIA)
	{
		float kKLLNAOJDIL = (HFDJIDAKBIO.PFKPIFEAADB ? Mathf.Max(2f, Mathf.Sqrt(HFDJIDAKBIO.DHLIAHPGIBF.SqrDistance(FCDKIJEAMOF)) + HFDJIDAKBIO.DHLIAHPGIBF.size.magnitude) : 2f);
		if (!MAPDCBKNFBN(HFDJIDAKBIO.PBKALMJHNED, FCDKIJEAMOF, kKLLNAOJDIL, MODJLNFBHEH, BCGBGNEEECD, ref GLCCCIMHHDB, out var GHOPEGKKGML))
		{
			return;
		}
		foreach (Vector3 item in CFHLKMEGAIH)
		{
			if ((item - GHOPEGKKGML).sqrMagnitude < 0.0625f)
			{
				return;
			}
		}
		CFHLKMEGAIH.Add(GHOPEGKKGML);
		bool flag = HFDJIDAKBIO.PBKALMJHNED == BJKOBKNMBMA;
		uint pBKALMJHNED = (flag ? BEABJALEGBO : BJKOBKNMBMA);
		if (EMFIFOMIGBG(pBKALMJHNED, GHOPEGKKGML, MODJLNFBHEH, BCGBGNEEECD, ref GLCCCIMHHDB, out var GHOPEGKKGML2))
		{
			DFKBONHCDJL(BJKOBKNMBMA, BEABJALEGBO, flag ? GHOPEGKKGML : GHOPEGKKGML2, flag ? GHOPEGKKGML2 : GHOPEGKKGML, PLDNADKNAIA);
		}
	}

	public bool EFAGHKBIIDB(Vector3 PLBJLNMMDCI, out Vector3 KDOGBLGEPFJ)
	{
		return BBENFPHBMDF.CLMHKIKNFKA.OFCDBIPLNDJ(PLBJLNMMDCI, -1, out KDOGBLGEPFJ);
	}

	public void PIPLMGGOBLK(uint PBKALMJHNED)
	{
		if (PBKALMJHNED != 0 && PBKALMJHNED != uint.MaxValue && KFEIMOFFALF.Remove(PBKALMJHNED) && PBKALMJHNED > AKBELJGAKHH)
		{
			AKBELJGAKHH = PBKALMJHNED;
		}
	}

	public uint BDDEPABKDDN(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, float KLCPEBDGJAM, Vector3 OEKBDIEELED, Quaternion POBNEHJCFBH, bool FDCNIHBPOAJ = true)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.SetParent(DarKovGameRoot.Ins.DecoRoot.transform);
		NavMeshObstacle navMeshObstacle = gameObject.AddComponent<NavMeshObstacle>();
		navMeshObstacle.shape = NavMeshObstacleShape.Capsule;
		navMeshObstacle.radius = KKLLNAOJDIL;
		navMeshObstacle.height = KLCPEBDGJAM;
		navMeshObstacle.center = OEKBDIEELED;
		gameObject.name = $"Obstacle_{gameObject.GetInstanceID()}";
		gameObject.transform.position = HIBJHKBGELE;
		gameObject.transform.rotation = POBNEHJCFBH;
		uint num = DGIJJGIIJGD;
		navMeshObstacle.carving = true;
		HNPMCLLEDGJ.Add(num, navMeshObstacle);
		if (FDCNIHBPOAJ)
		{
			BPEGOHGHJIO.KPOBJBNKLJP();
		}
		return num;
	}

	private static bool NPELOHBMPGE(PKANBNGCLPO JOCLPKEJGPM, PKANBNGCLPO GHOPEGKKGML)
	{
		if (JOCLPKEJGPM.IPJBJMLHOOF == GHOPEGKKGML.IPJBJMLHOOF && JOCLPKEJGPM.FPBKHFHPBFI == GHOPEGKKGML.FPBKHFHPBFI && (JOCLPKEJGPM.KLEANFKHHMK - GHOPEGKKGML.KLEANFKHHMK).sqrMagnitude <= 0.5625f)
		{
			return (JOCLPKEJGPM.NNFJBNCIEJP - GHOPEGKKGML.NNFJBNCIEJP).sqrMagnitude <= 0.5625f;
		}
		return false;
	}

	public bool KHFKGIDJFED(Vector3 HIBJHKBGELE, out Vector3 KDOGBLGEPFJ, float FLFFOBIOCPG = 0.5f)
	{
		return BBENFPHBMDF.CLMHKIKNFKA.OFBICPGPCLK(HIBJHKBGELE, FLFFOBIOCPG, -1, out KDOGBLGEPFJ);
	}

	internal bool FCAKPBHEEDD(uint PBKALMJHNED, NavMeshSurface AEBNHOBAMIG, Bounds NHIFFHODDDI, bool CIPGOHOCHPI, IEnumerable<NavMeshLink> FCGJDBKCKCH, ADKKBAEMDBP BLPFCCCIHMH)
	{
		if (PBKALMJHNED == 0 || PBKALMJHNED == uint.MaxValue || AEBNHOBAMIG == null || AEBNHOBAMIG.AGOMJJPIGOP == null)
		{
			return false;
		}
		if (BLPFCCCIHMH == null)
		{
			BLPFCCCIHMH = LKDNGLIEFPB.FMGMCEJGNEJ(AEBNHOBAMIG.AGOMJJPIGOP, AEBNHOBAMIG.JBMKPLJNBDA);
			if (BLPFCCCIHMH == null)
			{
				return false;
			}
		}
		GJOENNKAJJH(PBKALMJHNED, AEBNHOBAMIG, BLPFCCCIHMH);
		OOJEJANBBCN(PBKALMJHNED, NHIFFHODDDI, CIPGOHOCHPI);
		if (HBILKNDHACJ.TryGetValue(PBKALMJHNED, out var value))
		{
			value.ACGENNOBIBO = true;
			value.NJNHLDCKODK.Add(AEBNHOBAMIG.JBMKPLJNBDA);
			value.CDOAPPCFFPI = AEBNHOBAMIG.GetComponent<DarKovRuntimeNavMeshRegion>()?.MPKKMGGENOG ?? false;
		}
		ILLNJGEKEMB.Add(PBKALMJHNED);
		if (FCGJDBKCKCH != null)
		{
			foreach (NavMeshLink item in FCGJDBKCKCH)
			{
				NFMLKPOEAPB(PBKALMJHNED, item);
			}
		}
		FAJCGCOEAEF();
		BPEGOHGHJIO.KPOBJBNKLJP();
		return true;
	}

	private void EIICCFGHCFI(Vector3 FEJNILNCPEL, Vector3 JAHKKHCNIIK, List<PKANBNGCLPO> PLDNADKNAIA)
	{
		if (!LNMFDACOKKM(FEJNILNCPEL, out var PBKALMJHNED) || !HBILKNDHACJ.TryGetValue(PBKALMJHNED, out var value) || !value.ACGENNOBIBO || !value.CIPGOHOCHPI)
		{
			return;
		}
		LNMFDACOKKM(JAHKKHCNIIK, out var PBKALMJHNED2);
		LCGBJMPAKDP();
		foreach (GGFAABCGDNP value2 in HBILKNDHACJ.Values)
		{
			if (value2.PBKALMJHNED == PBKALMJHNED || !value2.ACGENNOBIBO || !value2.CIPGOHOCHPI)
			{
				continue;
			}
			Vector3 vector = ((!value2.PFKPIFEAADB || value2.PBKALMJHNED == PBKALMJHNED2) ? JAHKKHCNIIK : value2.DHLIAHPGIBF.ClosestPoint(FEJNILNCPEL));
			if (!(Mathf.Abs(FEJNILNCPEL.y - vector.y) > 0.5f))
			{
				GDIGDHMGHDI(FEJNILNCPEL, vector, value, value2, out var EJLGCJIEIKK, out var OAOPMHKBPMF);
				Vector3 normalized = (vector - FEJNILNCPEL).normalized;
				EJLGCJIEIKK -= normalized * 0.05f;
				OAOPMHKBPMF += normalized * 0.05f;
				if (!(Vector3.Distance(EJLGCJIEIKK, OAOPMHKBPMF) > 1f))
				{
					Bounds iHLDFIOGANB = new Bounds(EJLGCJIEIKK, Vector3.zero);
					iHLDFIOGANB.Encapsulate(OAOPMHKBPMF);
					iHLDFIOGANB.Expand(new Vector3(0.7f, 2f, 0.7f));
					PLDNADKNAIA.Add(new PKANBNGCLPO(PBKALMJHNED, value2.PBKALMJHNED, iHLDFIOGANB, EJLGCJIEIKK, OAOPMHKBPMF, 0.7f, null));
				}
			}
		}
	}

	public uint OMCACEJEEJI()
	{
		for (uint num = AKBELJGAKHH; num != 0; num--)
		{
			if (!HBILKNDHACJ.ContainsKey(num) && KFEIMOFFALF.Add(num))
			{
				AKBELJGAKHH = num - 1;
				return num;
			}
		}
		return 0u;
	}

	public static bool AMMHOPNKIPG(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC, int NKCGJIDFMHK, ref List<Vector3> LJOKKHADJFE)
	{
		if (LJOKKHADJFE == null)
		{
			LJOKKHADJFE = new List<Vector3>();
		}
		return BBENFPHBMDF.CLMHKIKNFKA.MIELPGNNDKD(IELCECJECBE, LLMIPOFIFOC, NKCGJIDFMHK, LJOKKHADJFE);
	}

	public bool FCAKPBHEEDD(uint PBKALMJHNED, NavMeshSurface AEBNHOBAMIG, Bounds NHIFFHODDDI, bool CIPGOHOCHPI, IEnumerable<NavMeshLink> FCGJDBKCKCH = null)
	{
		return FCAKPBHEEDD(PBKALMJHNED, AEBNHOBAMIG, NHIFFHODDDI, CIPGOHOCHPI, FCGJDBKCKCH, null);
	}

	public static bool IMHBIDPMKNF(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, out Vector3 KDOGBLGEPFJ, out Vector3 AOAIDJBOEHA, int MOOIAKONNFG = -1)
	{
		return BBENFPHBMDF.CLMHKIKNFKA.IMHBIDPMKNF(FEJNILNCPEL, BHPNAHLMIHE, MOOIAKONNFG, out KDOGBLGEPFJ, out AOAIDJBOEHA);
	}

	public bool AJOJLNMEOPK(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		return BBENFPHBMDF.CLMHKIKNFKA.IMHBIDPMKNF(FEJNILNCPEL, BHPNAHLMIHE, -1);
	}

	public void HCDHNKEKEDC(DarKovEntityMono DKCCIKDMMLJ, Vector3 HIBJHKBGELE)
	{
		DKCCIKDMMLJ.transform.PLEEIGGKEIJ<NavMeshAgent>().SetDestination(HIBJHKBGELE);
	}

	private bool KAADDBCJEAO(NavMeshLink HDJGHIGNODI)
	{
		Vector3 vector = HDJGHIGNODI.transform.position + HDJGHIGNODI.transform.rotation * HDJGHIGNODI.JNLDMJGCKEP;
		Vector3 vector2 = HDJGHIGNODI.transform.position + HDJGHIGNODI.transform.rotation * HDJGHIGNODI.EGOOMCHELHO;
		int instanceID = HDJGHIGNODI.GetInstanceID();
		if (!CCNDLGGANCL.TryGetValue(instanceID, out var value) || !HBILKNDHACJ.TryGetValue(value, out var value2))
		{
			return false;
		}
		bool num = value2.IFJABGMAMOB(vector) || value2.DHLIAHPGIBF.SqrDistance(vector) <= 0.25f;
		bool flag = value2.IFJABGMAMOB(vector2) || value2.DHLIAHPGIBF.SqrDistance(vector2) <= 0.25f;
		Vector3 vector3;
		Vector3 vector4;
		if (num && LCBJCEINPAO(vector2, value, out var PBKALMJHNED))
		{
			vector3 = vector;
			vector4 = vector2;
		}
		else
		{
			if (!flag || !LCBJCEINPAO(vector, value, out PBKALMJHNED))
			{
				return false;
			}
			vector3 = vector2;
			vector4 = vector;
		}
		if (!HBILKNDHACJ.ContainsKey(PBKALMJHNED))
		{
			return false;
		}
		Bounds iHLDFIOGANB = new Bounds(vector3, Vector3.zero);
		iHLDFIOGANB.Encapsulate(vector4);
		iHLDFIOGANB.Expand(new Vector3(Mathf.Max(0.7f, HDJGHIGNODI.FGCMPAFPBJP + 0.7f), 2f, Mathf.Max(0.7f, HDJGHIGNODI.FGCMPAFPBJP + 0.7f)));
		PEIHFAKOEHJ.set_Item(instanceID, new PKANBNGCLPO(value, PBKALMJHNED, iHLDFIOGANB, vector3, vector4, HDJGHIGNODI.FGCMPAFPBJP, HDJGHIGNODI));
		return true;
	}

	private static bool EPDOGLNEPCM(GGFAABCGDNP OFFJPDGKNDL, int HIHMPGOHDAO, out NavMeshSurface AEBNHOBAMIG)
	{
		AEBNHOBAMIG = null;
		if (OFFJPDGKNDL.PBKALMJHNED != uint.MaxValue && OFFJPDGKNDL.ACGENNOBIBO && OFFJPDGKNDL.NJNHLDCKODK.Contains(HIHMPGOHDAO) && OFFJPDGKNDL.DACIHGKKBNE.TryGetValue(HIHMPGOHDAO, out AEBNHOBAMIG) && AEBNHOBAMIG != null && AEBNHOBAMIG.isActiveAndEnabled)
		{
			return AEBNHOBAMIG.AGOMJJPIGOP != null;
		}
		return false;
	}

	public static bool AMMHOPNKIPG(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC, int NKCGJIDFMHK, out Vector3[] LJOKKHADJFE)
	{
		bool flag = BBENFPHBMDF.CLMHKIKNFKA.MIELPGNNDKD(IELCECJECBE, LLMIPOFIFOC, NKCGJIDFMHK, MHFMNLFOHNE);
		LJOKKHADJFE = (flag ? MHFMNLFOHNE.ToArray() : new Vector3[1] { IELCECJECBE });
		return flag;
	}
}

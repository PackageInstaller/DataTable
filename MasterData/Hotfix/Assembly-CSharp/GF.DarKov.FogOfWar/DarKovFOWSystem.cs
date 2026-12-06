using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace GF.DarKov.FogOfWar;

public sealed class DarKovFOWSystem : MonoBehaviour
{
	[Header("Config")]
	public VisionConfig Config = VisionConfig.Default;

	[Header("Layers")]
	public LayerMask OccluderLayerMask;

	[Header("Debug")]
	public bool debugMode = true;

	private ComputeBuffer ILIHCBPCAAD;

	private ComputeBuffer EOFJDCOHFOK;

	private ComputeBuffer HCDAPDDDJHG;

	public static readonly int MaxNodes = 64;

	public static readonly int MaxSegments = 2048;

	private GBBAGAGHLGJ BMJLHGPADPD;

	private readonly Dictionary<int, Segment2> JEGOECCOGEA = new Dictionary<int, Segment2>(4096);

	private readonly Dictionary<int, List<int>> LNLMOKLOOFN = new Dictionary<int, List<int>>(1024);

	private readonly uint[] GBGFPGIJGPN = new uint[64];

	private readonly ALCJAAEKOGJ[] GMNGCAHKNJK = new ALCJAAEKOGJ[64];

	private readonly IPEDLAJPMKD[] IOFGDPNFCDK = new IPEDLAJPMKD[2048];

	private readonly List<GDAEJIJCEHM> NCKJMAKMMNG = new List<GDAEJIJCEHM>();

	private int PGLBNHBJJAM;

	private int LDNHHOHOMCJ;

	private int DPADJPLODIB;

	private int KKGHCBFBICI = 1;

	private int DFONAEHGBIP = 1;

	private int GELJGHLFFME = 1;

	private FKMCBLNGOEE DKICCGAIELA;

	private readonly Collider[] HENONAPKMKL = new Collider[4096];

	private Vector2 KAEOGMPFGDJ;

	private IPEDLAJPMKD[] AIFJIINFNGH;

	private int KDLHDGKPFCK;

	public static readonly int _DarKovFOWFogColor = Shader.PropertyToID("_DarKovFOWFogColor");

	public static readonly int _DarKovFOWNoiseTex = Shader.PropertyToID("_DarKovFOWNoiseTex");

	public static readonly int _DarKovFOWWorldParams = Shader.PropertyToID("_DarKovFOWWorldParams");

	public static readonly int _DarKovFOWNoiseParams = Shader.PropertyToID("_DarKovFOWNoiseParams");

	public static readonly int _DarKovFOWHistoryBlend = Shader.PropertyToID("_DarKovFOWHistoryBlend");

	public static readonly int _DarKovFOWVisibilityThreshold = Shader.PropertyToID("_DarKovFOWVisibilityThreshold");

	public IReadOnlyList<GDAEJIJCEHM> CMBHBJJEGFM => NCKJMAKMMNG;

	public void HAPFJCHMCHA(GDAEJIJCEHM BCEIOAPBEGC)
	{
		NCKJMAKMMNG.Remove(BCEIOAPBEGC);
	}

	private void CHELOPPIHME()
	{
		ILIHCBPCAAD.SetData(GBGFPGIJGPN, 0, 0, PGLBNHBJJAM);
		EOFJDCOHFOK.SetData(GMNGCAHKNJK, 0, 0, LDNHHOHOMCJ);
		if (DPADJPLODIB > 0)
		{
			HCDAPDDDJHG.SetData(IOFGDPNFCDK, 0, 0, DPADJPLODIB);
		}
		Shader.SetGlobalInt("_ActiveNodeCount", PGLBNHBJJAM);
		Shader.SetGlobalBuffer("_ActiveNodeIndices", ILIHCBPCAAD);
		Shader.SetGlobalBuffer("_Nodes", EOFJDCOHFOK);
		Shader.SetGlobalBuffer("_Verts", HCDAPDDDJHG);
	}

	public void KPDDMBKHNCC(int EINHMLNLKGM, bool IMBDBDFDNLH)
	{
		if (LNLMOKLOOFN.TryGetValue(EINHMLNLKGM, out var value))
		{
			byte flags = (byte)(IMBDBDFDNLH ? 1u : 0u);
			for (int i = 0; i < value.Count; i++)
			{
				int key = value.get_Item(i);
				Segment2 value2 = JEGOECCOGEA.get_Item(key);
				value2.Flags = flags;
				JEGOECCOGEA.set_Item(key, value2);
			}
		}
	}

	public void MDAOHIPNFKD(Segment2[] IHFJDBBJPDI)
	{
		for (int i = 0; i < IHFJDBBJPDI.Length; i++)
		{
			int num = KKGHCBFBICI++;
			Segment2 value = IHFJDBBJPDI[i];
			value.SegmentId = num;
			value.Flags = 1;
			JEGOECCOGEA.set_Item(num, value);
			BMJLHGPADPD.CJCBJLFBFJH(value.SegmentId, value.Bounds);
		}
		DFONAEHGBIP += IHFJDBBJPDI.Length;
	}

	public GDAEJIJCEHM JKAEEABGCJL(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, float OHIPLHDLPNE, float OGGOMBMLIJF, float NMCAOBJAOHI = 1f)
	{
		GDAEJIJCEHM gDAEJIJCEHM = new GDAEJIJCEHM
		{
			BJHIGAPDGBP = GELJGHLFFME++,
			HFMEINEPBBE = FLGIOKLJFOH.Cone,
			BMPKMJAHGJB = HIBJHKBGELE,
			EAEOCKOMKAO = KKLLNAOJDIL,
			CKPOOPLNFIO = OHIPLHDLPNE,
			ACJGEPGAMBI = OGGOMBMLIJF,
			POECDIGJPJM = NMCAOBJAOHI,
			EOIKFJKFFMO = true
		};
		NCKJMAKMMNG.Add(gDAEJIJCEHM);
		return gDAEJIJCEHM;
	}

	private void NAKLINBBBJD(BoxCollider PEOMDIHIEGP, bool NNDKKKIIBOH, List<int> EEHCEPDBPDJ, float NLHCIPFCDDI = 0f)
	{
		FGCMGELEIFP(PEOMDIHIEGP, NLHCIPFCDDI, out var IDFFHLDMBCL, out var DHJCDCCAMOA, out var MMDAOCFNNBE, out var GLNHIDAOGFN);
		EEHCEPDBPDJ.Add(HCGDMFFPHGE(IDFFHLDMBCL, DHJCDCCAMOA, NNDKKKIIBOH));
		EEHCEPDBPDJ.Add(HCGDMFFPHGE(DHJCDCCAMOA, MMDAOCFNNBE, NNDKKKIIBOH));
		EEHCEPDBPDJ.Add(HCGDMFFPHGE(MMDAOCFNNBE, GLNHIDAOGFN, NNDKKKIIBOH));
		EEHCEPDBPDJ.Add(HCGDMFFPHGE(GLNHIDAOGFN, IDFFHLDMBCL, NNDKKKIIBOH));
	}

	public int EKGGJDNECHF(BoxCollider PEOMDIHIEGP, bool NNDKKKIIBOH)
	{
		int num = DFONAEHGBIP++;
		List<int> list = new List<int>(8);
		LNLMOKLOOFN.set_Item(num, list);
		NAKLINBBBJD(PEOMDIHIEGP, NNDKKKIIBOH, list, Config.Expand);
		for (int i = 0; i < list.Count; i++)
		{
			Segment2 segment = JEGOECCOGEA.get_Item(list.get_Item(i));
			BMJLHGPADPD.CJCBJLFBFJH(segment.SegmentId, segment.Bounds);
		}
		return num;
	}

	private void OnDestroy()
	{
		HCDAPDDDJHG?.Dispose();
		EOFJDCOHFOK?.Dispose();
	}

	private int HCGDMFFPHGE(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, bool NNDKKKIIBOH)
	{
		int num = KKGHCBFBICI++;
		Segment2 value = new Segment2
		{
			A = ACCGGGPIHAM,
			B = FMDHHEJLPML,
			SegmentId = num,
			Flags = 1
		};
		JEGOECCOGEA.set_Item(num, value);
		return num;
	}

	private void DJNBIIKPPBK(int ANAJHDFKLME, int EINHMLNLKGM, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		Segment2 value = JEGOECCOGEA.get_Item(ANAJHDFKLME);
		value.A = ACCGGGPIHAM;
		value.B = FMDHHEJLPML;
		JEGOECCOGEA.set_Item(ANAJHDFKLME, value);
		BMJLHGPADPD.NNAHKBPAPDE(ANAJHDFKLME, value.Bounds);
	}

	private void Update()
	{
		if (NCKJMAKMMNG.Count == 0)
		{
			return;
		}
		DKICCGAIELA.LEFEMHFPPKA(Config);
		CNILHMGAJCD();
		GDAEJIJCEHM gDAEJIJCEHM = NCKJMAKMMNG.get_Item(0);
		float time = Time.time;
		float cKPOOPLNFIO = gDAEJIJCEHM.CKPOOPLNFIO;
		float aCJGEPGAMBI = gDAEJIJCEHM.ACJGEPGAMBI;
		float eAEOCKOMKAO = gDAEJIJCEHM.EAEOCKOMKAO;
		DKICCGAIELA.JJMIBOCHHEM(gDAEJIJCEHM.BJHIGAPDGBP, gDAEJIJCEHM.HFMEINEPBBE, gDAEJIJCEHM.BMPKMJAHGJB, cKPOOPLNFIO, aCJGEPGAMBI, eAEOCKOMKAO, time);
		if (DKICCGAIELA.IJICDPCAINL(gDAEJIJCEHM.BJHIGAPDGBP, out var PLDNADKNAIA))
		{
			if (debugMode)
			{
				KAEOGMPFGDJ = PLDNADKNAIA.LAAAPEMFIIJ;
				AIFJIINFNGH = PLDNADKNAIA.IKKDMMPBHEL;
				KDLHDGKPFCK = PLDNADKNAIA.IALHGLODPEO;
			}
			if (!gDAEJIJCEHM.JEKKLONAJKK)
			{
				return;
			}
			PGLBNHBJJAM = 0;
			LDNHHOHOMCJ = 0;
			DPADJPLODIB = 0;
			FDPCJHBIHGL(PLDNADKNAIA);
			OIHFOICIAGF pLDNADKNAIA = new OIHFOICIAGF
			{
				LAAAPEMFIIJ = PLDNADKNAIA.LAAAPEMFIIJ,
				EAEOCKOMKAO = 1f,
				IKKDMMPBHEL = null,
				IALHGLODPEO = 0,
				HFMEINEPBBE = FLGIOKLJFOH.Circle,
				ACJGEPGAMBI = 360f,
				POECDIGJPJM = 1f,
				CKPOOPLNFIO = 0f
			};
			FDPCJHBIHGL(pLDNADKNAIA);
			CHELOPPIHME();
		}
		float deltaTime = Time.deltaTime;
		float value = 1f - Mathf.Exp((0f - deltaTime) / Config.HistoryFadeTime);
		Shader.SetGlobalColor(_DarKovFOWFogColor, Config.FogColor);
		Shader.SetGlobalVector(_DarKovFOWWorldParams, new Vector4(gDAEJIJCEHM.BMPKMJAHGJB.x - Config.WorldSize.x / 2f, gDAEJIJCEHM.BMPKMJAHGJB.z - Config.WorldSize.y / 2f, Config.WorldSize.x, Config.WorldSize.y));
		Shader.SetGlobalVector(_DarKovFOWNoiseParams, new Vector4(Config.NoiseStrength, Config.HeightCutoff, Config.HeightSmoothness, 0f));
		Shader.SetGlobalTexture(_DarKovFOWNoiseTex, Config.FOWNoiseTexture);
		Shader.SetGlobalFloat(_DarKovFOWHistoryBlend, value);
		Shader.SetGlobalFloat(_DarKovFOWVisibilityThreshold, Config.VisibilityThreshold);
	}

	private Segment2 NGIBOFEIPGK(int IHCHOJFOAAJ)
	{
		return JEGOECCOGEA.get_Item(IHCHOJFOAAJ);
	}

	private void Awake()
	{
		BMJLHGPADPD = new GBBAGAGHLGJ();
		DKICCGAIELA = new FKMCBLNGOEE(BMJLHGPADPD, NGIBOFEIPGK, Config);
		CNILHMGAJCD();
	}

	private static void FGCMGELEIFP(BoxCollider PEOMDIHIEGP, float NLHCIPFCDDI, out Vector2 IDFFHLDMBCL, out Vector2 DHJCDCCAMOA, out Vector2 MMDAOCFNNBE, out Vector2 GLNHIDAOGFN)
	{
		Transform transform = PEOMDIHIEGP.transform;
		Vector3 vector = transform.TransformPoint(PEOMDIHIEGP.center);
		float num = PEOMDIHIEGP.size.x * 0.5f * transform.lossyScale.x + NLHCIPFCDDI;
		float num2 = PEOMDIHIEGP.size.z * 0.5f * transform.lossyScale.z + NLHCIPFCDDI;
		Vector3 vector2 = transform.right * num;
		Vector3 vector3 = transform.forward * num2;
		Vector3 nECKPKCEBJM = vector + vector2 + vector3;
		Vector3 nECKPKCEBJM2 = vector + vector2 - vector3;
		Vector3 nECKPKCEBJM3 = vector - vector2 - vector3;
		Vector3 nECKPKCEBJM4 = vector - vector2 + vector3;
		IDFFHLDMBCL = nECKPKCEBJM.OHGJKNADPJK();
		DHJCDCCAMOA = nECKPKCEBJM2.OHGJKNADPJK();
		MMDAOCFNNBE = nECKPKCEBJM3.OHGJKNADPJK();
		GLNHIDAOGFN = nECKPKCEBJM4.OHGJKNADPJK();
	}

	private void CNILHMGAJCD()
	{
		if (ILIHCBPCAAD == null || ILIHCBPCAAD.count != MaxNodes)
		{
			ILIHCBPCAAD?.Dispose();
			ILIHCBPCAAD = new ComputeBuffer(MaxNodes, 4, ComputeBufferType.Structured);
		}
		if (EOFJDCOHFOK == null || EOFJDCOHFOK.count != MaxNodes)
		{
			EOFJDCOHFOK?.Dispose();
			EOFJDCOHFOK = new ComputeBuffer(MaxNodes, Marshal.SizeOf<ALCJAAEKOGJ>(), ComputeBufferType.Structured);
		}
		if (HCDAPDDDJHG == null || HCDAPDDDJHG.count != MaxSegments)
		{
			HCDAPDDDJHG?.Dispose();
			HCDAPDDDJHG = new ComputeBuffer(MaxSegments, Marshal.SizeOf<IPEDLAJPMKD>(), ComputeBufferType.Structured);
		}
	}

	public GDAEJIJCEHM FJOAGIEFOMI(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, float NMCAOBJAOHI = 1f)
	{
		GDAEJIJCEHM gDAEJIJCEHM = new GDAEJIJCEHM
		{
			BJHIGAPDGBP = GELJGHLFFME++,
			HFMEINEPBBE = FLGIOKLJFOH.Circle,
			BMPKMJAHGJB = HIBJHKBGELE,
			EAEOCKOMKAO = KKLLNAOJDIL,
			POECDIGJPJM = NMCAOBJAOHI,
			EOIKFJKFFMO = true
		};
		NCKJMAKMMNG.Add(gDAEJIJCEHM);
		return gDAEJIJCEHM;
	}

	public static float IKMHCFMNKBD(Transform GIANBBJADPH)
	{
		Vector3 forward = GIANBBJADPH.forward;
		forward.y = 0f;
		if (forward.sqrMagnitude < 1E-08f)
		{
			return 0f;
		}
		forward.Normalize();
		return Mathf.Atan2(forward.x, forward.z) * 57.29578f;
	}

	private void FDPCJHBIHGL(OIHFOICIAGF PLDNADKNAIA)
	{
		uint dPADJPLODIB = (uint)DPADJPLODIB;
		for (int i = 0; i < PLDNADKNAIA.IALHGLODPEO; i++)
		{
			IOFGDPNFCDK[DPADJPLODIB++] = PLDNADKNAIA.IKKDMMPBHEL[i];
		}
		uint lDNHHOHOMCJ = (uint)LDNHHOHOMCJ;
		GMNGCAHKNJK[LDNHHOHOMCJ++] = new ALCJAAEKOGJ
		{
			PNOFJDBAJCD = PLDNADKNAIA.LAAAPEMFIIJ.x,
			KGJAKHHMPOA = PLDNADKNAIA.LAAAPEMFIIJ.y,
			CKPOOPLNFIO = PLDNADKNAIA.CKPOOPLNFIO,
			ACJGEPGAMBI = PLDNADKNAIA.ACJGEPGAMBI,
			HFMEINEPBBE = (uint)PLDNADKNAIA.HFMEINEPBBE,
			EHAGHKMMJHB = dPADJPLODIB,
			PJIKAKFEBMO = (uint)PLDNADKNAIA.IALHGLODPEO,
			EAEOCKOMKAO = PLDNADKNAIA.EAEOCKOMKAO,
			POECDIGJPJM = PLDNADKNAIA.POECDIGJPJM
		};
		GBGFPGIJGPN[PGLBNHBJJAM++] = lDNHHOHOMCJ;
	}

	public void LNANMDLCABL(int EINHMLNLKGM, BoxCollider PEOMDIHIEGP)
	{
		if (LNLMOKLOOFN.TryGetValue(EINHMLNLKGM, out var value) && value.Count == 4)
		{
			FGCMGELEIFP(PEOMDIHIEGP, Config.Expand, out var IDFFHLDMBCL, out var DHJCDCCAMOA, out var MMDAOCFNNBE, out var GLNHIDAOGFN);
			DJNBIIKPPBK(value.get_Item(0), EINHMLNLKGM, IDFFHLDMBCL, DHJCDCCAMOA);
			DJNBIIKPPBK(value.get_Item(1), EINHMLNLKGM, DHJCDCCAMOA, MMDAOCFNNBE);
			DJNBIIKPPBK(value.get_Item(2), EINHMLNLKGM, MMDAOCFNNBE, GLNHIDAOGFN);
			DJNBIIKPPBK(value.get_Item(3), EINHMLNLKGM, GLNHIDAOGFN, IDFFHLDMBCL);
		}
	}

	public bool MJEHIOIJMED(out Vector3 FIMLDNPMIAJ, out IPEDLAJPMKD[] KBNPPGJCNMD, out int CCFNJIAIHMB)
	{
		if (AIFJIINFNGH == null || KDLHDGKPFCK <= 0)
		{
			FIMLDNPMIAJ = default;
			KBNPPGJCNMD = null;
			CCFNJIAIHMB = 0;
			return false;
		}
		FIMLDNPMIAJ = new Vector3(KAEOGMPFGDJ.x, 0f, KAEOGMPFGDJ.y);
		KBNPPGJCNMD = AIFJIINFNGH;
		CCFNJIAIHMB = KDLHDGKPFCK;
		return true;
	}

	public void JDBIBFEOOAC(Vector3 OEKBDIEELED, float KKLLNAOJDIL)
	{
		int num = Physics.OverlapSphereNonAlloc(OEKBDIEELED, KKLLNAOJDIL, HENONAPKMKL, OccluderLayerMask, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num; i++)
		{
			if (HENONAPKMKL[i] is BoxCollider pEOMDIHIEGP)
			{
				EKGGJDNECHF(pEOMDIHIEGP, NNDKKKIIBOH: false);
			}
		}
	}

	public void PDGGADDEDAF(int EINHMLNLKGM)
	{
		if (LNLMOKLOOFN.TryGetValue(EINHMLNLKGM, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				int num = value.get_Item(i);
				BMJLHGPADPD.LIFPDJEJPIA(num);
				JEGOECCOGEA.Remove(num);
			}
			LNLMOKLOOFN.Remove(EINHMLNLKGM);
		}
	}
}

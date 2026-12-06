using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

public class GCCJCEPFECO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PGOENILNPIJ
	{
		public Vector3 planeOrigin;

		public Vector3 axisU;

		public Vector3 axisV;

		public Quaternion invParentRot;

		public Vector3 furnitureWorldPos;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MIGHBJLMNCD
	{
		public Vector3 parentScale;
	}

	private GameObject JKGCGJEILDL;

	private Material KLLBEOJPPFP;

	private MaterialPropertyBlock JPKJANOEOON;

	private List<GameObject> MPMPNCGOCAF = new List<GameObject>();

	private List<GameObject> LJIAHKPKALG = new List<GameObject>();

	private List<GameObject> BIJPFABGDFN = new List<GameObject>();

	private List<GameObject> ACHNPBOEIPM = new List<GameObject>();

	private readonly Stack<GameObject> EFLBBPCJPKK = new Stack<GameObject>();

	private readonly Stack<GameObject> HLILNNMHLDJ = new Stack<GameObject>();

	private readonly Stack<GameObject> DONBEHKGDEC = new Stack<GameObject>();

	private readonly Stack<GameObject> HIIEHJBIMMI = new Stack<GameObject>();

	private readonly Transform MAGDHEIDPGE;

	private readonly Transform NFFNGGJOJAJ;

	private readonly Transform PHJIHMLFPAJ;

	private readonly Transform BOJDOHOKGKH;

	[CompilerGenerated]
	private bool FLJNAOLDLHD__BackingField = true;

	private const float CHGLBDNLCBI = 0.01f;

	private const float ALCELHKNMJJ = 0.02f;

	private const float MCGPBDJHNOB = 0.02f;

	private const float HAOBKGKJGMM = 0.01f;

	private const float CEFHOBIKDJF = 0f;

	private const float HDJHOLBJJJJ = 0.01f;

	private const float GBAODLLGCOF = 0.01f;

	private Dictionary<Vector2Int, float> OJLAFAPGJEG;

	private GameObject PKJEPMAPCMA;

	private MeshFilter DGDFGOCHKDK;

	private MeshRenderer CNIJOIELKDG;

	private Mesh FCEOCNLCCAI;

	private Material ELNBPPBMKGN;

	private bool MBJHNBJCFCJ = true;

	private const float PNMLIIFELIC = 0.05f;

	private const float HELHIMGJGFK = 0.025f;

	private const int JFCJNNIANDN = 3;

	private GameObject FNFGHEGKNLD;

	private MeshFilter AOFIJMAECKE;

	private MeshRenderer DIBFAPJJPCJ;

	private Mesh EPAHGJNJEBD;

	private Material FILAJEACPKF;

	public bool NJBLMEGDADC
	{
		[CompilerGenerated]
		get
		{
			return FLJNAOLDLHD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FLJNAOLDLHD__BackingField = value;
		}
	}

	public bool NFPCBJLKFBL
	{
		get
		{
			return JKGCGJEILDL.activeSelf;
		}
		set
		{
			JKGCGJEILDL.SetActive(value);
		}
	}

	private Material AIOEEKBBKKE
	{
		get
		{
			if (KLLBEOJPPFP == null)
			{
				KLLBEOJPPFP = new Material(Shader.Find("Sprites/Default"));
			}
			return KLLBEOJPPFP;
		}
	}

	private GameObject OHCDFCJNKIP(Stack<GameObject> JEKBCECGHJP, Transform LMJPLGAGIJI)
	{
		if (JEKBCECGHJP.Count > 0)
		{
			return JEKBCECGHJP.Pop();
		}
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject.transform.SetParent(LMJPLGAGIJI);
		return gameObject;
	}

	private GameObject IFOBBFMCHLF(Stack<GameObject> JEKBCECGHJP, string LOFOELMBDBM, Vector3 FPCBBCBABEO, Vector2Int HPFIIAAENEO, float GNPBLFGJKDM, float CGJEDFKJNCJ, float FKCIMFNFAJJ, Color DEMILDDLMBN, float? IIDLNHFNHMB = null)
	{
		GameObject gameObject = OHCDFCJNKIP(JEKBCECGHJP, IPFFHKGOJFP(JEKBCECGHJP));
		gameObject.name = LOFOELMBDBM;
		Vector3 position = new Vector3(y: (IIDLNHFNHMB ?? KGOJCKKDFGP(FPCBBCBABEO, HPFIIAAENEO)) + FKCIMFNFAJJ, x: FPCBBCBABEO.x + ((float)HPFIIAAENEO.x + 0.5f) * GNPBLFGJKDM, z: FPCBBCBABEO.z + ((float)HPFIIAAENEO.y + 0.5f) * GNPBLFGJKDM);
		gameObject.transform.position = position;
		gameObject.transform.localScale = new Vector3(CGJEDFKJNCJ, CGJEDFKJNCJ, 1f);
		gameObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		component.sharedMaterial = AIOEEKBBKKE;
		JPKJANOEOON.SetColor("_Color", DEMILDDLMBN);
		component.SetPropertyBlock(JPKJANOEOON);
		component.receiveShadows = false;
		component.shadowCastingMode = ShadowCastingMode.Off;
		Collider component2 = gameObject.GetComponent<Collider>();
		if (component2 != null)
		{
			UnityEngine.Object.Destroy(component2);
		}
		gameObject.SetActive(value: true);
		return gameObject;
	}

	public void NGIONLCMCDL(Quaternion NPLPKKKFJHO, Vector3 PONJMMNKOEG, IEnumerable<Vector2Int> BDFBDEOHGBC, IEnumerable<Vector2Int> BGHHBGOGMBG, float GNPBLFGJKDM)
	{
		NFPCBJLKFBL = true;
		CDGJJAKMHGI();
		Color dEMILDDLMBN = OGHFECDKBND.JPDCCPKBBJJ("00a0e9");
		Color dEMILDDLMBN2 = new Color(1f, 0f, 0f, 1f);
		float cGJEDFKJNCJ = GNPBLFGJKDM * 0.94f;
		foreach (Vector2Int item in BDFBDEOHGBC)
		{
			PDFNGDHFCPM(NPLPKKKFJHO, PONJMMNKOEG, item, GNPBLFGJKDM, cGJEDFKJNCJ, dEMILDDLMBN, DKIDBKLIFLA: false);
		}
		foreach (Vector2Int item2 in BGHHBGOGMBG)
		{
			PDFNGDHFCPM(NPLPKKKFJHO, PONJMMNKOEG, item2, GNPBLFGJKDM, cGJEDFKJNCJ, dEMILDDLMBN2, DKIDBKLIFLA: true);
		}
	}

	public void BMGILNMDLDM()
	{
		foreach (GameObject item in MPMPNCGOCAF)
		{
			HMIAOFJIMBH(EFLBBPCJPKK, item);
		}
		MPMPNCGOCAF.Clear();
	}

	[CompilerGenerated]
	internal static Vector3 LBPCKEDDDHI(Vector3 EMIDHIMKCLF, ref PGOENILNPIJ P_1, ref MIGHBJLMNCD P_2)
	{
		Vector3 vector = P_1.invParentRot * (EMIDHIMKCLF - P_1.furnitureWorldPos);
		return new Vector3(vector.x / P_2.parentScale.x, vector.y / P_2.parentScale.y, vector.z / P_2.parentScale.z);
	}

	public void NDKFIFFLFEE()
	{
		foreach (GameObject item in BIJPFABGDFN)
		{
			HMIAOFJIMBH(DONBEHKGDEC, item);
		}
		BIJPFABGDFN.Clear();
	}

	private void EPECGMAIBDB()
	{
		ELNBPPBMKGN = null;
		FILAJEACPKF = null;
		FCEOCNLCCAI = null;
		EPAHGJNJEBD = null;
		PKJEPMAPCMA = null;
		FNFGHEGKNLD = null;
		DGDFGOCHKDK = null;
		CNIJOIELKDG = null;
		AOFIJMAECKE = null;
		DIBFAPJJPCJ = null;
	}

	private void PDFNGDHFCPM(Quaternion NPLPKKKFJHO, Vector3 PONJMMNKOEG, Vector2Int HPFIIAAENEO, float GNPBLFGJKDM, float CGJEDFKJNCJ, Color DEMILDDLMBN, bool DKIDBKLIFLA)
	{
		GameObject gameObject = OHCDFCJNKIP(HIIEHJBIMMI, BOJDOHOKGKH);
		gameObject.name = (DKIDBKLIFLA ? $"PreviewWall_Invalid_{HPFIIAAENEO.x}_{HPFIIAAENEO.y}" : $"PreviewWall_Valid_{HPFIIAAENEO.x}_{HPFIIAAENEO.y}");
		Vector3 position = PONJMMNKOEG + NPLPKKKFJHO * new Vector3(((float)HPFIIAAENEO.x + 0.5f) * GNPBLFGJKDM, ((float)HPFIIAAENEO.y + 0.5f) * GNPBLFGJKDM, 0.01f);
		gameObject.transform.position = position;
		gameObject.transform.localScale = new Vector3(CGJEDFKJNCJ, CGJEDFKJNCJ, 1f);
		gameObject.transform.rotation = NPLPKKKFJHO;
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		component.sharedMaterial = AIOEEKBBKKE;
		JPKJANOEOON.SetColor("_Color", DEMILDDLMBN);
		component.SetPropertyBlock(JPKJANOEOON);
		component.receiveShadows = false;
		component.shadowCastingMode = ShadowCastingMode.Off;
		Collider component2 = gameObject.GetComponent<Collider>();
		if (component2 != null)
		{
			UnityEngine.Object.Destroy(component2);
		}
		gameObject.SetActive(value: true);
		ACHNPBOEIPM.Add(gameObject);
	}

	public void BGEOHDGJPOC()
	{
		MAILNAJLFAO();
		PBDGFGDCOEO(EFLBBPCJPKK);
		PBDGFGDCOEO(HLILNNMHLDJ);
		PBDGFGDCOEO(DONBEHKGDEC);
		PBDGFGDCOEO(HIIEHJBIMMI);
		EPECGMAIBDB();
		if (JKGCGJEILDL != null)
		{
			UnityEngine.Object.Destroy(JKGCGJEILDL);
		}
		if (KLLBEOJPPFP != null)
		{
			UnityEngine.Object.Destroy(KLLBEOJPPFP);
		}
	}

	public void KCJDNDFFFND(Transform EFNOMLFINLM, Vector3 AOEGFPJOIKJ, Quaternion NPLPKKKFJHO, int GPMJNEKMNGG, Vector3 PONJMMNKOEG, float GNPBLFGJKDM, List<Vector2Int> BDFBDEOHGBC, List<Vector2Int> BGHHBGOGMBG)
	{
		float z = -0.04f;
		Vector3 aNOAOHPBCCI = PONJMMNKOEG + NPLPKKKFJHO * new Vector3(0f, 0f, z);
		ICAECNENNFO(EFNOMLFINLM, AOEGFPJOIKJ, Quaternion.Inverse(NPLPKKKFJHO * Quaternion.Euler(0f, 0f, GPMJNEKMNGG)), aNOAOHPBCCI, NPLPKKKFJHO * Vector3.right, NPLPKKKFJHO * Vector3.up, GNPBLFGJKDM, 0.025f, BDFBDEOHGBC, BGHHBGOGMBG);
	}

	public void BNMIMODLHDJ()
	{
		NFPCBJLKFBL = false;
	}

	public void CDGJJAKMHGI()
	{
		foreach (GameObject item in ACHNPBOEIPM)
		{
			HMIAOFJIMBH(HIIEHJBIMMI, item);
		}
		ACHNPBOEIPM.Clear();
	}

	private float KGOJCKKDFGP(Vector3 FPCBBCBABEO, Vector2Int HPFIIAAENEO)
	{
		if (OJLAFAPGJEG != null && OJLAFAPGJEG.TryGetValue(HPFIIAAENEO, out var value))
		{
			return value;
		}
		return FPCBBCBABEO.y;
	}

	private static void MFENOLKLGKA(List<Vector3> CAEJPILLHOL, List<int> PIAHCADMAKO, Vector3 GFDCMBENLGK, Vector3 IOJBEAMJPMH, Vector3 BBNLGFMIFDH, Vector3 CHCJDLOALPJ, Vector3 CDIFGJAOCAE, Quaternion HFHBDGCEHDB, Vector3 EJAKPCHGBJN, bool DANLCBKOBHK)
	{
		Vector3 vector = HFHBDGCEHDB * (GFDCMBENLGK - CDIFGJAOCAE);
		Vector3 vector2 = HFHBDGCEHDB * (IOJBEAMJPMH - CDIFGJAOCAE);
		Vector3 vector3 = HFHBDGCEHDB * (CHCJDLOALPJ - CDIFGJAOCAE);
		Vector3 vector4 = HFHBDGCEHDB * (BBNLGFMIFDH - CDIFGJAOCAE);
		int count = CAEJPILLHOL.Count;
		CAEJPILLHOL.Add(new Vector3(vector.x / EJAKPCHGBJN.x, vector.y / EJAKPCHGBJN.y, vector.z / EJAKPCHGBJN.z));
		CAEJPILLHOL.Add(new Vector3(vector2.x / EJAKPCHGBJN.x, vector2.y / EJAKPCHGBJN.y, vector2.z / EJAKPCHGBJN.z));
		CAEJPILLHOL.Add(new Vector3(vector3.x / EJAKPCHGBJN.x, vector3.y / EJAKPCHGBJN.y, vector3.z / EJAKPCHGBJN.z));
		CAEJPILLHOL.Add(new Vector3(vector4.x / EJAKPCHGBJN.x, vector4.y / EJAKPCHGBJN.y, vector4.z / EJAKPCHGBJN.z));
		if (DANLCBKOBHK)
		{
			PIAHCADMAKO.Add(count);
			PIAHCADMAKO.Add(count + 3);
			PIAHCADMAKO.Add(count + 1);
			PIAHCADMAKO.Add(count + 1);
			PIAHCADMAKO.Add(count + 3);
			PIAHCADMAKO.Add(count + 2);
		}
		else
		{
			PIAHCADMAKO.Add(count);
			PIAHCADMAKO.Add(count + 1);
			PIAHCADMAKO.Add(count + 3);
			PIAHCADMAKO.Add(count + 1);
			PIAHCADMAKO.Add(count + 2);
			PIAHCADMAKO.Add(count + 3);
		}
	}

	public void EBBNIEECDBA(Vector3 FPCBBCBABEO, IEnumerable<Vector2Int> CGNLLOMBNLC, float GNPBLFGJKDM, float IIDLNHFNHMB)
	{
		float cGJEDFKJNCJ = GNPBLFGJKDM * 0.94f;
		Color dEMILDDLMBN = new Color(0f, 0f, 1f, 0.8f);
		foreach (Vector2Int item2 in CGNLLOMBNLC)
		{
			GameObject item = IFOBBFMCHLF(HLILNNMHLDJ, $"Occupied_{item2.x}_{item2.y}", FPCBBCBABEO, item2, GNPBLFGJKDM, cGJEDFKJNCJ, 0.02f, dEMILDDLMBN, IIDLNHFNHMB);
			LJIAHKPKALG.Add(item);
		}
	}

	private static void PDNPKGOFINN(List<Vector3> CAEJPILLHOL, List<int> PIAHCADMAKO, Vector3 EILLMOIGBGJ, float KKLLNAOJDIL, float CDDIJBKAPEL, float PBABNECGMEH, Vector3 CDIFGJAOCAE, Quaternion HFHBDGCEHDB, Vector3 EJAKPCHGBJN, Vector3 APJIGEOIPHF, Vector3 CMNMJBOLCOG)
	{
		Vector3 vector = HFHBDGCEHDB * (EILLMOIGBGJ - CDIFGJAOCAE);
		int count = CAEJPILLHOL.Count;
		CAEJPILLHOL.Add(new Vector3(vector.x / EJAKPCHGBJN.x, vector.y / EJAKPCHGBJN.y, vector.z / EJAKPCHGBJN.z));
		int count2 = CAEJPILLHOL.Count;
		for (int i = 0; i <= 3; i++)
		{
			float num = (float)i / 3f;
			float f = CDDIJBKAPEL + (PBABNECGMEH - CDDIJBKAPEL) * num;
			float num2 = KKLLNAOJDIL * Mathf.Cos(f);
			float num3 = KKLLNAOJDIL * Mathf.Sin(f);
			Vector3 vector2 = EILLMOIGBGJ + APJIGEOIPHF * num2 + CMNMJBOLCOG * num3;
			Vector3 vector3 = HFHBDGCEHDB * (vector2 - CDIFGJAOCAE);
			CAEJPILLHOL.Add(new Vector3(vector3.x / EJAKPCHGBJN.x, vector3.y / EJAKPCHGBJN.y, vector3.z / EJAKPCHGBJN.z));
		}
		for (int j = 0; j < 3; j++)
		{
			int item = count2 + j;
			int item2 = count2 + j + 1;
			PIAHCADMAKO.Add(count);
			PIAHCADMAKO.Add(item);
			PIAHCADMAKO.Add(item2);
		}
	}

	[CompilerGenerated]
	internal static Vector3 CIFMGAHECGL(float KFGMKBJHBGB, float NECKPKCEBJM, ref PGOENILNPIJ P_2)
	{
		return P_2.planeOrigin + P_2.axisU * KFGMKBJHBGB + P_2.axisV * NECKPKCEBJM;
	}

	private void HMIAOFJIMBH(Stack<GameObject> JEKBCECGHJP, GameObject MCHBGNCHBED)
	{
		if (!(MCHBGNCHBED == null))
		{
			MCHBGNCHBED.SetActive(value: false);
			JEKBCECGHJP.Push(MCHBGNCHBED);
		}
	}

	private static void PBDGFGDCOEO(Stack<GameObject> JEKBCECGHJP)
	{
		foreach (GameObject item in JEKBCECGHJP)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		JEKBCECGHJP.Clear();
	}

	public void EJGLOOPEIKB(Transform FHDEKGDEFHB, Vector3 CDIFGJAOCAE, int GPMJNEKMNGG, Vector3 EBJAPAPOHGL, float GNPBLFGJKDM, List<Vector2Int> BDFBDEOHGBC, List<Vector2Int> BGHHBGOGMBG)
	{
		float num = -0.18f;
		ICAECNENNFO(ANOAOHPBCCI: new Vector3(EBJAPAPOHGL.x, CDIFGJAOCAE.y + num, EBJAPAPOHGL.z), FHDEKGDEFHB: FHDEKGDEFHB, CDIFGJAOCAE: CDIFGJAOCAE, HFHBDGCEHDB: Quaternion.Inverse(Quaternion.Euler(0f, GPMJNEKMNGG, 0f)), APJIGEOIPHF: Vector3.right, CMNMJBOLCOG: Vector3.forward, GNPBLFGJKDM: GNPBLFGJKDM, JCOECHGEDCI: 0.05f, BDFBDEOHGBC: BDFBDEOHGBC, BGHHBGOGMBG: BGHHBGOGMBG);
	}

	public void EBNMLMKECEF(Quaternion NPLPKKKFJHO, Vector3 PONJMMNKOEG, IEnumerable<Vector2Int> CGNLLOMBNLC, float GNPBLFGJKDM)
	{
		Color value = new Color(0f, 0f, 1f, 0.8f);
		float num = GNPBLFGJKDM * 0.94f;
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			GameObject gameObject = OHCDFCJNKIP(HLILNNMHLDJ, NFFNGGJOJAJ);
			gameObject.name = $"OccupiedWall_{item.x}_{item.y}";
			Vector3 position = PONJMMNKOEG + NPLPKKKFJHO * new Vector3(((float)item.x + 0.5f) * GNPBLFGJKDM, ((float)item.y + 0.5f) * GNPBLFGJKDM, 0.01f);
			gameObject.transform.position = position;
			gameObject.transform.localScale = new Vector3(num, num, 1f);
			gameObject.transform.rotation = NPLPKKKFJHO;
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.sharedMaterial = AIOEEKBBKKE;
			JPKJANOEOON.SetColor("_Color", value);
			component.SetPropertyBlock(JPKJANOEOON);
			component.receiveShadows = false;
			component.shadowCastingMode = ShadowCastingMode.Off;
			Collider component2 = gameObject.GetComponent<Collider>();
			if (component2 != null)
			{
				UnityEngine.Object.Destroy(component2);
			}
			gameObject.SetActive(value: true);
			LJIAHKPKALG.Add(gameObject);
		}
	}

	public void BOBPGFOHIIE(Vector3 FPCBBCBABEO, IEnumerable<Vector2Int> BDFBDEOHGBC, IEnumerable<Vector2Int> BGHHBGOGMBG, float GNPBLFGJKDM, Dictionary<Vector2Int, float> EJIIHCBGHDL = null)
	{
		NFPCBJLKFBL = true;
		CDGJJAKMHGI();
		if (EJIIHCBGHDL != null)
		{
			OJLAFAPGJEG = EJIIHCBGHDL;
		}
		Color dEMILDDLMBN = OGHFECDKBND.JPDCCPKBBJJ("00a0e9");
		Color dEMILDDLMBN2 = new Color(1f, 0f, 0f, 1f);
		float cGJEDFKJNCJ = GNPBLFGJKDM * 0.94f;
		foreach (Vector2Int item3 in BDFBDEOHGBC)
		{
			GameObject item = IFOBBFMCHLF(HIIEHJBIMMI, $"Preview_Valid_{item3.x}_{item3.y}", FPCBBCBABEO, item3, GNPBLFGJKDM, cGJEDFKJNCJ, 0.02f, dEMILDDLMBN);
			ACHNPBOEIPM.Add(item);
		}
		foreach (Vector2Int item4 in BGHHBGOGMBG)
		{
			GameObject item2 = IFOBBFMCHLF(HIIEHJBIMMI, $"Preview_Invalid_{item4.x}_{item4.y}", FPCBBCBABEO, item4, GNPBLFGJKDM, cGJEDFKJNCJ, 0.02f, dEMILDDLMBN2);
			ACHNPBOEIPM.Add(item2);
		}
	}

	private Transform KJFOIDAFDMJ(string LOFOELMBDBM)
	{
		GameObject gameObject = new GameObject(LOFOELMBDBM);
		gameObject.transform.SetParent(JKGCGJEILDL.transform);
		return gameObject.transform;
	}

	public void MGIAEPKCEDB(Vector3 FPCBBCBABEO, int POBCFJPIIOE, int KDLCOLIPKOG, float GNPBLFGJKDM, Color LOGAMCFMCCP, Dictionary<Vector2Int, float> EJIIHCBGHDL = null, IReadOnlyCollection<Vector2Int> BDFBDEOHGBC = null)
	{
		NFPCBJLKFBL = true;
		MAILNAJLFAO();
		OJLAFAPGJEG = EJIIHCBGHDL;
		if (!NJBLMEGDADC)
		{
			return;
		}
		float cGJEDFKJNCJ = GNPBLFGJKDM * 0.94f;
		if (BDFBDEOHGBC != null)
		{
			foreach (Vector2Int item3 in BDFBDEOHGBC)
			{
				GameObject item = IFOBBFMCHLF(EFLBBPCJPKK, $"Grid_{item3.x}_{item3.y}", FPCBBCBABEO, item3, GNPBLFGJKDM, cGJEDFKJNCJ, 0.01f, LOGAMCFMCCP);
				MPMPNCGOCAF.Add(item);
			}
			return;
		}
		for (int i = 0; i < POBCFJPIIOE; i++)
		{
			for (int j = 0; j < KDLCOLIPKOG; j++)
			{
				GameObject item2 = IFOBBFMCHLF(HPFIIAAENEO: new Vector2Int(i, j), JEKBCECGHJP: EFLBBPCJPKK, LOFOELMBDBM: $"Grid_{i}_{j}", FPCBBCBABEO: FPCBBCBABEO, GNPBLFGJKDM: GNPBLFGJKDM, CGJEDFKJNCJ: cGJEDFKJNCJ, FKCIMFNFAJJ: 0.01f, DEMILDDLMBN: LOGAMCFMCCP);
				MPMPNCGOCAF.Add(item2);
			}
		}
	}

	public GCCJCEPFECO(Transform NMMILDIJDLE)
	{
		JKGCGJEILDL = new GameObject("[GridDebugVisualizer]");
		JKGCGJEILDL.transform.SetParent(NMMILDIJDLE);
		MAGDHEIDPGE = KJFOIDAFDMJ("FreeQuads");
		NFFNGGJOJAJ = KJFOIDAFDMJ("OccupiedQuads");
		PHJIHMLFPAJ = KJFOIDAFDMJ("SurfaceQuads");
		BOJDOHOKGKH = KJFOIDAFDMJ("PreviewQuads");
		JPKJANOEOON = new MaterialPropertyBlock();
	}

	public void HNLFMLCOPGH(Quaternion NPLPKKKFJHO, Vector3 PONJMMNKOEG, Vector2Int HGBFLAPDKOG, float GNPBLFGJKDM, Color LOGAMCFMCCP, IReadOnlyCollection<Vector2Int> FFAAFGKBBDH = null, Color FOLJKDMIOHH = default(Color))
	{
		if (!NJBLMEGDADC)
		{
			return;
		}
		float num = GNPBLFGJKDM * 0.94f;
		for (int i = 0; i < HGBFLAPDKOG.x; i++)
		{
			for (int j = 0; j < HGBFLAPDKOG.y; j++)
			{
				bool flag = Enumerable.Contains(value: new Vector2Int(i, j), source: FFAAFGKBBDH?) ?? false;
				Color value = (flag ? FOLJKDMIOHH : LOGAMCFMCCP);
				GameObject gameObject = OHCDFCJNKIP(EFLBBPCJPKK, MAGDHEIDPGE);
				gameObject.name = (flag ? $"WallGrid_Blocked_{i}_{j}" : $"WallGrid_{i}_{j}");
				Vector3 position = PONJMMNKOEG + NPLPKKKFJHO * new Vector3(((float)i + 0.5f) * GNPBLFGJKDM, ((float)j + 0.5f) * GNPBLFGJKDM, 0f);
				gameObject.transform.position = position;
				gameObject.transform.localScale = new Vector3(num, num, 1f);
				gameObject.transform.rotation = NPLPKKKFJHO;
				MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
				component.sharedMaterial = AIOEEKBBKKE;
				JPKJANOEOON.SetColor("_Color", value);
				component.SetPropertyBlock(JPKJANOEOON);
				component.receiveShadows = false;
				component.shadowCastingMode = ShadowCastingMode.Off;
				Collider component2 = gameObject.GetComponent<Collider>();
				if (component2 != null)
				{
					UnityEngine.Object.Destroy(component2);
				}
				gameObject.SetActive(value: true);
				MPMPNCGOCAF.Add(gameObject);
			}
		}
	}

	private Transform IPFFHKGOJFP(Stack<GameObject> JEKBCECGHJP)
	{
		if (JEKBCECGHJP == EFLBBPCJPKK)
		{
			return MAGDHEIDPGE;
		}
		if (JEKBCECGHJP == HLILNNMHLDJ)
		{
			return NFFNGGJOJAJ;
		}
		if (JEKBCECGHJP == DONBEHKGDEC)
		{
			return PHJIHMLFPAJ;
		}
		if (JEKBCECGHJP == HIIEHJBIMMI)
		{
			return BOJDOHOKGKH;
		}
		return JKGCGJEILDL.transform;
	}

	private void MCONCJEKLMK(Transform FHDEKGDEFHB)
	{
		if (FHDEKGDEFHB == null || (PKJEPMAPCMA != null && PKJEPMAPCMA.transform.parent == FHDEKGDEFHB))
		{
			return;
		}
		if (PKJEPMAPCMA != null)
		{
			PKJEPMAPCMA.SetActive(value: false);
			FNFGHEGKNLD.SetActive(value: false);
		}
		Transform transform = FHDEKGDEFHB.Find("PreviewGridMesh");
		Transform transform2 = FHDEKGDEFHB.Find("PreviewGridOuterMesh");
		if (transform != null && transform2 != null)
		{
			PKJEPMAPCMA = transform.gameObject;
			DGDFGOCHKDK = transform.GetComponent<MeshFilter>();
			CNIJOIELKDG = transform.GetComponent<MeshRenderer>();
			FCEOCNLCCAI = ((DGDFGOCHKDK != null) ? DGDFGOCHKDK.mesh : null);
			FNFGHEGKNLD = transform2.gameObject;
			AOFIJMAECKE = transform2.GetComponent<MeshFilter>();
			DIBFAPJJPCJ = transform2.GetComponent<MeshRenderer>();
			EPAHGJNJEBD = ((AOFIJMAECKE != null) ? AOFIJMAECKE.mesh : null);
			return;
		}
		PKJEPMAPCMA = new GameObject("PreviewGridMesh");
		PKJEPMAPCMA.transform.SetParent(FHDEKGDEFHB, worldPositionStays: false);
		PKJEPMAPCMA.transform.localPosition = Vector3.zero;
		PKJEPMAPCMA.transform.localRotation = Quaternion.identity;
		PKJEPMAPCMA.transform.localScale = Vector3.one;
		PKJEPMAPCMA.AddComponent<BoxCollider>();
		KBEBLHEANKM.CKHENGIOEJI(PKJEPMAPCMA.transform, NACKOCGAGBE.KPDAGMPMJAM);
		DGDFGOCHKDK = PKJEPMAPCMA.AddComponent<MeshFilter>();
		CNIJOIELKDG = PKJEPMAPCMA.AddComponent<MeshRenderer>();
		CNIJOIELKDG.receiveShadows = false;
		CNIJOIELKDG.shadowCastingMode = ShadowCastingMode.Off;
		FNFGHEGKNLD = new GameObject("PreviewGridOuterMesh");
		FNFGHEGKNLD.transform.SetParent(FHDEKGDEFHB, worldPositionStays: false);
		FNFGHEGKNLD.transform.localPosition = Vector3.zero;
		FNFGHEGKNLD.transform.localRotation = Quaternion.identity;
		FNFGHEGKNLD.transform.localScale = Vector3.one;
		FNFGHEGKNLD.AddComponent<BoxCollider>();
		KBEBLHEANKM.CKHENGIOEJI(FNFGHEGKNLD.transform, NACKOCGAGBE.KPDAGMPMJAM);
		AOFIJMAECKE = FNFGHEGKNLD.AddComponent<MeshFilter>();
		DIBFAPJJPCJ = FNFGHEGKNLD.AddComponent<MeshRenderer>();
		DIBFAPJJPCJ.receiveShadows = false;
		DIBFAPJJPCJ.shadowCastingMode = ShadowCastingMode.Off;
		if (ELNBPPBMKGN == null)
		{
			string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/Materials/Lobby/Lobby_interact_A.mat";
			ELNBPPBMKGN = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
		}
		if (FILAJEACPKF == null)
		{
			string lJOKKHADJFE2 = "Assets/ArtsResource/CommonRes/Materials/Lobby/Lobby_interact_B.mat";
			FILAJEACPKF = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE2);
		}
		CNIJOIELKDG.material = new Material(ELNBPPBMKGN);
		DIBFAPJJPCJ.material = new Material(FILAJEACPKF);
		FCEOCNLCCAI = new Mesh();
		FCEOCNLCCAI.MarkDynamic();
		EPAHGJNJEBD = new Mesh();
		EPAHGJNJEBD.MarkDynamic();
		PKJEPMAPCMA.SetActive(value: false);
		FNFGHEGKNLD.SetActive(value: false);
		MBJHNBJCFCJ = true;
	}

	public void JLKIOHNNANJ(Vector3 FPCBBCBABEO, IEnumerable<Vector2Int> CGNLLOMBNLC, float GNPBLFGJKDM, float GFNACGMBLFM, Color DEMILDDLMBN)
	{
		if (!NJBLMEGDADC)
		{
			return;
		}
		float num = GNPBLFGJKDM * 0.94f;
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			GameObject gameObject = OHCDFCJNKIP(DONBEHKGDEC, PHJIHMLFPAJ);
			gameObject.name = $"Surface_{item.x}_{item.y}";
			Vector3 position = new Vector3(FPCBBCBABEO.x + ((float)item.x + 0.5f) * GNPBLFGJKDM, GFNACGMBLFM + 0.01f, FPCBBCBABEO.z + ((float)item.y + 0.5f) * GNPBLFGJKDM);
			gameObject.transform.position = position;
			gameObject.transform.localScale = new Vector3(num, num, 1f);
			gameObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.sharedMaterial = AIOEEKBBKKE;
			JPKJANOEOON.SetColor("_Color", DEMILDDLMBN);
			component.SetPropertyBlock(JPKJANOEOON);
			component.receiveShadows = false;
			component.shadowCastingMode = ShadowCastingMode.Off;
			Collider component2 = gameObject.GetComponent<Collider>();
			if (component2 != null)
			{
				UnityEngine.Object.Destroy(component2);
			}
			gameObject.SetActive(value: true);
			BIJPFABGDFN.Add(gameObject);
		}
	}

	public void MAILNAJLFAO()
	{
		HABAIEHCGBL();
		CDGJJAKMHGI();
		NDKFIFFLFEE();
		BMGILNMDLDM();
	}

	public void AOIJFOGADFD()
	{
		if (PKJEPMAPCMA != null)
		{
			PKJEPMAPCMA.SetActive(value: false);
		}
		if (FNFGHEGKNLD != null)
		{
			FNFGHEGKNLD.SetActive(value: false);
		}
	}

	private void ICAECNENNFO(Transform FHDEKGDEFHB, Vector3 CDIFGJAOCAE, Quaternion HFHBDGCEHDB, Vector3 ANOAOHPBCCI, Vector3 APJIGEOIPHF, Vector3 CMNMJBOLCOG, float GNPBLFGJKDM, float JCOECHGEDCI, List<Vector2Int> BDFBDEOHGBC, List<Vector2Int> BGHHBGOGMBG)
	{
		PGOENILNPIJ pGOENILNPIJ = default;
		pGOENILNPIJ.planeOrigin = ANOAOHPBCCI;
		pGOENILNPIJ.axisU = APJIGEOIPHF;
		pGOENILNPIJ.axisV = CMNMJBOLCOG;
		pGOENILNPIJ.invParentRot = HFHBDGCEHDB;
		pGOENILNPIJ.furnitureWorldPos = CDIFGJAOCAE;
		MCONCJEKLMK(FHDEKGDEFHB);
		if (PKJEPMAPCMA == null || FCEOCNLCCAI == null || FNFGHEGKNLD == null || EPAHGJNJEBD == null)
		{
			return;
		}
		int num = BDFBDEOHGBC?.Count ?? 0;
		int num2 = BGHHBGOGMBG?.Count ?? 0;
		int num3 = num + num2;
		if (num3 == 0)
		{
			PKJEPMAPCMA.SetActive(value: false);
			FNFGHEGKNLD.SetActive(value: false);
			return;
		}
		List<Vector2Int> list = new List<Vector2Int>();
		if (BDFBDEOHGBC != null)
		{
			list.AddRange(BDFBDEOHGBC);
		}
		if (BGHHBGOGMBG != null)
		{
			list.AddRange(BGHHBGOGMBG);
		}
		if (MBJHNBJCFCJ)
		{
			MBJHNBJCFCJ = false;
			MIGHBJLMNCD mIGHBJLMNCD = default;
			mIGHBJLMNCD.parentScale = FHDEKGDEFHB.lossyScale;
			if (Mathf.Approximately(mIGHBJLMNCD.parentScale.x, 0f))
			{
				mIGHBJLMNCD.parentScale.x = 1f;
			}
			if (Mathf.Approximately(mIGHBJLMNCD.parentScale.y, 0f))
			{
				mIGHBJLMNCD.parentScale.y = 1f;
			}
			if (Mathf.Approximately(mIGHBJLMNCD.parentScale.z, 0f))
			{
				mIGHBJLMNCD.parentScale.z = 1f;
			}
			HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>(list);
			int num4 = num3;
			Vector3[] array = new Vector3[num4 * 4];
			Vector2[] array2 = new Vector2[num4 * 4];
			int[] array3 = new int[num4 * 6];
			for (int i = 0; i < num4; i++)
			{
				Vector2Int vector2Int = list.get_Item(i);
				float num5 = (float)vector2Int.x * GNPBLFGJKDM;
				float num6 = (float)vector2Int.y * GNPBLFGJKDM;
				int num7 = i * 4;
				array[num7] = LBPCKEDDDHI(CIFMGAHECGL(num5, num6, ref pGOENILNPIJ), ref pGOENILNPIJ, ref mIGHBJLMNCD);
				array[num7 + 1] = LBPCKEDDDHI(CIFMGAHECGL(num5 + GNPBLFGJKDM, num6, ref pGOENILNPIJ), ref pGOENILNPIJ, ref mIGHBJLMNCD);
				array[num7 + 2] = LBPCKEDDDHI(CIFMGAHECGL(num5, num6 + GNPBLFGJKDM, ref pGOENILNPIJ), ref pGOENILNPIJ, ref mIGHBJLMNCD);
				array[num7 + 3] = LBPCKEDDDHI(CIFMGAHECGL(num5 + GNPBLFGJKDM, num6 + GNPBLFGJKDM, ref pGOENILNPIJ), ref pGOENILNPIJ, ref mIGHBJLMNCD);
				array2[num7] = new Vector2(0f, 0f);
				array2[num7 + 1] = new Vector2(1f, 0f);
				array2[num7 + 2] = new Vector2(0f, 1f);
				array2[num7 + 3] = new Vector2(1f, 1f);
				int num8 = i * 6;
				array3[num8] = num7;
				array3[num8 + 1] = num7 + 1;
				array3[num8 + 2] = num7 + 2;
				array3[num8 + 3] = num7 + 1;
				array3[num8 + 4] = num7 + 3;
				array3[num8 + 5] = num7 + 2;
			}
			FCEOCNLCCAI.Clear();
			FCEOCNLCCAI.vertices = array;
			FCEOCNLCCAI.uv = array2;
			FCEOCNLCCAI.subMeshCount = 1;
			FCEOCNLCCAI.SetTriangles(array3, 0);
			FCEOCNLCCAI.RecalculateNormals();
			FCEOCNLCCAI.RecalculateBounds();
			DGDFGOCHKDK.mesh = FCEOCNLCCAI;
			List<Vector3> list2 = new List<Vector3>();
			List<int> list3 = new List<int>();
			foreach (Vector2Int item in list)
			{
				int x = item.x;
				int y = item.y;
				float num9 = (float)x * GNPBLFGJKDM;
				float num10 = (float)(x + 1) * GNPBLFGJKDM;
				float num11 = (float)y * GNPBLFGJKDM;
				float num12 = (float)(y + 1) * GNPBLFGJKDM;
				if (!hashSet.Contains(new Vector2Int(x + 1, y)))
				{
					MFENOLKLGKA(list2, list3, CIFMGAHECGL(num10, num11, ref pGOENILNPIJ), CIFMGAHECGL(num10, num12, ref pGOENILNPIJ), CIFMGAHECGL(num10 + JCOECHGEDCI, num11, ref pGOENILNPIJ), CIFMGAHECGL(num10 + JCOECHGEDCI, num12, ref pGOENILNPIJ), pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, DANLCBKOBHK: false);
				}
				if (!hashSet.Contains(new Vector2Int(x - 1, y)))
				{
					MFENOLKLGKA(list2, list3, CIFMGAHECGL(num9, num11, ref pGOENILNPIJ), CIFMGAHECGL(num9, num12, ref pGOENILNPIJ), CIFMGAHECGL(num9 - JCOECHGEDCI, num11, ref pGOENILNPIJ), CIFMGAHECGL(num9 - JCOECHGEDCI, num12, ref pGOENILNPIJ), pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, DANLCBKOBHK: true);
				}
				if (!hashSet.Contains(new Vector2Int(x, y + 1)))
				{
					MFENOLKLGKA(list2, list3, CIFMGAHECGL(num9, num12, ref pGOENILNPIJ), CIFMGAHECGL(num10, num12, ref pGOENILNPIJ), CIFMGAHECGL(num9, num12 + JCOECHGEDCI, ref pGOENILNPIJ), CIFMGAHECGL(num10, num12 + JCOECHGEDCI, ref pGOENILNPIJ), pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, DANLCBKOBHK: true);
				}
				if (!hashSet.Contains(new Vector2Int(x, y - 1)))
				{
					MFENOLKLGKA(list2, list3, CIFMGAHECGL(num9, num11, ref pGOENILNPIJ), CIFMGAHECGL(num10, num11, ref pGOENILNPIJ), CIFMGAHECGL(num9, num11 - JCOECHGEDCI, ref pGOENILNPIJ), CIFMGAHECGL(num10, num11 - JCOECHGEDCI, ref pGOENILNPIJ), pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, DANLCBKOBHK: false);
				}
				bool flag = !hashSet.Contains(new Vector2Int(x + 1, y));
				bool flag2 = !hashSet.Contains(new Vector2Int(x - 1, y));
				bool flag3 = !hashSet.Contains(new Vector2Int(x, y + 1));
				bool flag4 = !hashSet.Contains(new Vector2Int(x, y - 1));
				if (flag & flag3)
				{
					PDNPKGOFINN(list2, list3, CIFMGAHECGL(num10, num12, ref pGOENILNPIJ), JCOECHGEDCI, 0f, (float)Math.PI / 2f, pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, pGOENILNPIJ.axisU, pGOENILNPIJ.axisV);
				}
				if (flag2 & flag3)
				{
					PDNPKGOFINN(list2, list3, CIFMGAHECGL(num9, num12, ref pGOENILNPIJ), JCOECHGEDCI, (float)Math.PI / 2f, (float)Math.PI, pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, pGOENILNPIJ.axisU, pGOENILNPIJ.axisV);
				}
				if (flag2 & flag4)
				{
					PDNPKGOFINN(list2, list3, CIFMGAHECGL(num9, num11, ref pGOENILNPIJ), JCOECHGEDCI, (float)Math.PI, 4.712389f, pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, pGOENILNPIJ.axisU, pGOENILNPIJ.axisV);
				}
				if (flag & flag4)
				{
					PDNPKGOFINN(list2, list3, CIFMGAHECGL(num10, num11, ref pGOENILNPIJ), JCOECHGEDCI, -(float)Math.PI / 2f, 0f, pGOENILNPIJ.furnitureWorldPos, pGOENILNPIJ.invParentRot, mIGHBJLMNCD.parentScale, pGOENILNPIJ.axisU, pGOENILNPIJ.axisV);
				}
			}
			EPAHGJNJEBD.Clear();
			EPAHGJNJEBD.vertices = list2.ToArray();
			EPAHGJNJEBD.subMeshCount = 1;
			EPAHGJNJEBD.SetTriangles(list3.ToArray(), 0);
			EPAHGJNJEBD.RecalculateNormals();
			EPAHGJNJEBD.RecalculateBounds();
			AOFIJMAECKE.mesh = EPAHGJNJEBD;
		}
		Color color = ((num2 != 0) ? new Color(142f / 255f, 0f, 0f, 1f) : new Color(0f, 80f / 255f, 191f / 255f, 1f));
		float num13 = 1f;
		float num14 = 11f;
		float num15 = 3f;
		Vector4 value = new Vector4(color.r * num13, color.g * num13, color.b * num13, 1f);
		Vector4 value2 = new Vector4(color.r * num14, color.g * num14, color.b * num14, 1f);
		Vector4 vector = new Vector4(color.r * num15, color.g * num15, color.b * num15, 1f);
		CNIJOIELKDG.material.SetVector("_MainColor", value);
		DIBFAPJJPCJ.material.SetVector("_MainColor", value2);
		DMAIBPDOCDD.KHNJGALMAJD?.PMJGDODFJED(vector);
		PKJEPMAPCMA.SetActive(value: true);
		FNFGHEGKNLD.SetActive(value: true);
	}

	public void HABAIEHCGBL()
	{
		foreach (GameObject item in LJIAHKPKALG)
		{
			HMIAOFJIMBH(HLILNNMHLDJ, item);
		}
		LJIAHKPKALG.Clear();
	}
}

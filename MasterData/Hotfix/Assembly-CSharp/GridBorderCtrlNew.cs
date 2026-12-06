using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.FixedMath;
using Sirenix.Utilities;
using UnityEngine;

public class GridBorderCtrlNew : MonoBehaviour
{
	[Flags]
	public enum KAMMJFIKLPG
	{
		None = 0,
		Up = 1,
		Right = 2,
		Down = 4,
		Left = 8,
		UpRight = 0x10,
		UpLeft = 0x20,
		DownRight = 0x40,
		DownLeft = 0x80
	}

	[Flags]
	public enum BPOEBNJNOME
	{
		None = 0,
		UpRight = 1,
		UpLeft = 2,
		DownRight = 4,
		DownLeft = 8
	}

	[CompilerGenerated]
	private sealed class CLEHEPIMEDO
	{
		public MeshRenderer meshRenderer;

		public MeshRenderer insideMeshRenderer;

		public CLEHEPIMEDO()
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

		internal void JEOHIMFIOGN()
		{
			Color color = meshRenderer.material.GetColor("_FixColor");
			color.a = 0f;
			meshRenderer.material.SetColor("_FixColor", color);
			Color color2 = insideMeshRenderer.material.GetColor("_FixColor");
			color2.a = 0f;
			insideMeshRenderer.material.SetColor("_FixColor", color2);
		}
	}

	private readonly Vector2Int MDANKFBCFDK = new Vector2Int(-1, 0);

	private readonly Vector2Int MKFBKAAKLNP = new Vector2Int(0, -1);

	private readonly Vector2Int KOKKONFAHHP = new Vector2Int(1, 0);

	private readonly Vector2Int PDOJHIHOJKC = new Vector2Int(0, 1);

	private readonly Vector2Int NMKIIHDDKPP = new Vector2Int(-1, 1);

	private readonly Vector2Int DLNKMDIIPPJ = new Vector2Int(-1, -1);

	private readonly Vector2Int LGHJCBPAOCE = new Vector2Int(1, 1);

	private readonly Vector2Int CMHIMLMIMBE = new Vector2Int(1, -1);

	private Dictionary<Vector2Int, KAMMJFIKLPG> HHFDKHHKBFJ;

	private static List<uint> MCNOOCINHDE;

	private HashSet<Vector2Int> CJGGMGEDAPJ = new HashSet<Vector2Int>();

	private HashSet<Vector2Int> GFKEJMPGENL = new HashSet<Vector2Int>();

	private List<Vector3> JDEPPHKMMHG;

	private List<Vector2> GOKNMDIDKNB;

	private List<int> IGAIOFCCAMM;

	private List<Vector3> NHCHLJDKMID;

	private List<Vector2> JFFJJEJBBDL;

	private List<int> FJDOONNBBNB;

	private float MDEDNGEPNFM = 0.31f;

	private float FKCIMFNFAJJ = 1.1f;

	private float CDOCGHCNMNA = 0.3f;

	private float EENILFEDGOK = 0.165f;

	private float LKOENEHLNHH = 0.45f;

	public GameObject Insideobj;

	public GameObject FullEdge;

	public GameObject OneSide_HalfEdge;

	public GameObject TwoSide_HalfEdge;

	public GameObject Corner;

	public GameObject InsideFullEdge;

	public GameObject InsideOneSide_HalfEdge;

	public GameObject InsideCorner;

	public GameObject OutsideCorner;

	private GameObject MBABCNGBCGH;

	private GameObject PONJACCJPOA;

	private GameObject FOHADCKEJJN;

	private GameObject NJONFGMGEOL;

	private GameObject EHODMABDLOK;

	private GameObject IGLPOCIIPGH;

	private GameObject MECLKMDNHJO;

	private GameObject LCHCLLCLEKK;

	private MeshFilter BIDAFOHIBBB;

	private MeshFilter AAIJGLAHLIC;

	private MeshFilter OBHBDEIFDNA;

	private MeshFilter CKBMPPLMINA;

	private MeshFilter ADHDDNJCDAD;

	private MeshFilter GCPDAJIABOG;

	private MeshFilter OCJEMKODFGF;

	private MeshFilter HGLDHBNGFEB;

	private Sequence CKGCAOMHEGM;

	private Color NDLAGPIBJPA = new Color(0f, 146f / 255f, 191f / 255f, 0.75f);

	public Color Stage1Color = new Color(0f, 146f / 255f, 191f / 255f, 0.75f);

	public Color Stage2Color = new Color(100f / 255f, 22f / 255f, 0f, 1f);

	public float MtrIntensity;

	public float InsideMtrIntensity;

	public List<Vector2Int> testGrid;

	public Material material;

	public Material InsideMaterial;

	public void GPNFPMLCOFO(bool BKJIFAPNIJJ)
	{
		foreach (Vector2Int item in CJGGMGEDAPJ)
		{
			Vector2Int vector2Int = new Vector2Int(item.x, item.y);
			KAMMJFIKLPG kAMMJFIKLPG = KAMMJFIKLPG.None;
			if (CJGGMGEDAPJ.Contains(vector2Int + PDOJHIHOJKC))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.Up;
			}
			if (CJGGMGEDAPJ.Contains(vector2Int + KOKKONFAHHP))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.Right;
			}
			if (CJGGMGEDAPJ.Contains(vector2Int + MKFBKAAKLNP))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.Down;
			}
			if (CJGGMGEDAPJ.Contains(vector2Int + MDANKFBCFDK))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.Left;
			}
			if (CJGGMGEDAPJ.Contains(vector2Int + NMKIIHDDKPP))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.UpLeft;
			}
			if (CJGGMGEDAPJ.Contains(vector2Int + LGHJCBPAOCE))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.UpRight;
			}
			if (CJGGMGEDAPJ.Contains(vector2Int + DLNKMDIIPPJ))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.DownLeft;
			}
			if (CJGGMGEDAPJ.Contains(vector2Int + CMHIMLMIMBE))
			{
				kAMMJFIKLPG |= KAMMJFIKLPG.DownRight;
			}
			if (!kAMMJFIKLPG.BEBNEFOFODJ(KAMMJFIKLPG.Up | KAMMJFIKLPG.Right | KAMMJFIKLPG.Down | KAMMJFIKLPG.Left | KAMMJFIKLPG.UpRight | KAMMJFIKLPG.UpLeft | KAMMJFIKLPG.DownRight | KAMMJFIKLPG.DownLeft))
			{
				HHFDKHHKBFJ.Add(item, kAMMJFIKLPG);
			}
		}
		OOJMCKNLEAC(BKJIFAPNIJJ);
	}

	public void BAHLDGBAKIF(MeshRenderer CCBEAOLAHEG, MeshRenderer EFHEEDEFLGA)
	{
		CLEHEPIMEDO CS_0024_003C_003E8__locals8 = new CLEHEPIMEDO();
		CS_0024_003C_003E8__locals8.meshRenderer = CCBEAOLAHEG;
		CS_0024_003C_003E8__locals8.insideMeshRenderer = EFHEEDEFLGA;
		if (CKGCAOMHEGM != null && CKGCAOMHEGM.IsPlaying())
		{
			CKGCAOMHEGM.Kill();
		}
		gameObject.SetActive(value: true);
		CKGCAOMHEGM = DOTween.Sequence();
		CKGCAOMHEGM.InsertCallback(0f, () =>
		{
			Color color = CS_0024_003C_003E8__locals8.meshRenderer.material.GetColor("_FixColor");
			color.a = 0f;
			CS_0024_003C_003E8__locals8.meshRenderer.material.SetColor("_FixColor", color);
			Color color2 = CS_0024_003C_003E8__locals8.insideMeshRenderer.material.GetColor("_FixColor");
			color2.a = 0f;
			CS_0024_003C_003E8__locals8.insideMeshRenderer.material.SetColor("_FixColor", color2);
		});
		CKGCAOMHEGM.AppendInterval(0.3f);
		CKGCAOMHEGM.Append(CS_0024_003C_003E8__locals8.meshRenderer.material.DOFade(0.716f, "_FixColor", (float)LKPKEOCIFAI.CAHFMCNKGKL.NPGJGEGCAJI).SetEase(Ease.Linear));
		CKGCAOMHEGM.Insert(0.3f, CS_0024_003C_003E8__locals8.insideMeshRenderer.material.DOFade(1f, "_FixColor", (float)LKPKEOCIFAI.CAHFMCNKGKL.NPGJGEGCAJI).SetEase(Ease.Linear));
		CKGCAOMHEGM.PlayForward();
	}

	private void KOPEFMIMJMK()
	{
		HHFDKHHKBFJ.Clear();
		MCNOOCINHDE.Clear();
		CJGGMGEDAPJ.Clear();
		for (int i = 0; i < testGrid.Count; i++)
		{
			CJGGMGEDAPJ.AddRange(testGrid);
		}
		GPNFPMLCOFO(BKJIFAPNIJJ: false);
	}

	public void HCDOICMOAEB(List<NCNLJOAEJGK> FMDDONDECMJ, StageSide ECPLMNIMDGH, bool BKJIFAPNIJJ = false)
	{
		if (JDEPPHKMMHG == null)
		{
			MCNOOCINHDE = new List<uint>(64);
			JDEPPHKMMHG = new List<Vector3>(512);
			GOKNMDIDKNB = new List<Vector2>(512);
			IGAIOFCCAMM = new List<int>(1536);
			NHCHLJDKMID = new List<Vector3>(512);
			JFFJJEJBBDL = new List<Vector2>(512);
			FJDOONNBBNB = new List<int>(1536);
			HHFDKHHKBFJ = new Dictionary<Vector2Int, KAMMJFIKLPG>(64);
		}
		HHFDKHHKBFJ.Clear();
		MCNOOCINHDE.Clear();
		CJGGMGEDAPJ.Clear();
		switch (ECPLMNIMDGH)
		{
		case StageSide.NAN:
			NDLAGPIBJPA = Stage1Color;
			break;
		case StageSide.Player1:
			NDLAGPIBJPA = Stage1Color;
			break;
		case StageSide.Player2:
			NDLAGPIBJPA = new Color(100f / 255f, 22f / 255f, 0f, 1f);
			break;
		case StageSide.Player3:
			NDLAGPIBJPA = new Color(100f / 255f, 22f / 255f, 0f, 1f);
			break;
		case StageSide.Player4:
			NDLAGPIBJPA = Stage1Color;
			break;
		default:
			NDLAGPIBJPA = Stage1Color;
			break;
		}
		for (int i = 0; i < FMDDONDECMJ.Count; i++)
		{
			if (!MCNOOCINHDE.Contains(FMDDONDECMJ.get_Item(i).GPNEDNDNELJ))
			{
				MCNOOCINHDE.Add(FMDDONDECMJ.get_Item(i).GPNEDNDNELJ);
				CJGGMGEDAPJ.Add(new Vector2Int(FMDDONDECMJ.get_Item(i).HMAFMFPMMAA, FMDDONDECMJ.get_Item(i).PDJKLHDPGMC));
			}
		}
		if (GFKEJMPGENL != null && ((IEnumerable<Vector2Int>)GFKEJMPGENL).OrderBy((Func<Vector2Int, int>)((Vector2Int t) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		})).SequenceEqual(((IEnumerable<Vector2Int>)CJGGMGEDAPJ).OrderBy((Func<Vector2Int, int>)((Vector2Int t) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}))))
		{
			MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
			if (meshRenderer == null)
			{
				meshRenderer = gameObject.AddComponent<MeshRenderer>();
			}
			MeshRenderer meshRenderer2 = Insideobj.GetComponent<MeshRenderer>();
			if (meshRenderer2 == null)
			{
				meshRenderer2 = Insideobj.AddComponent<MeshRenderer>();
			}
			Color color = meshRenderer.material.GetColor("_FixColor");
			Color color2 = meshRenderer2.material.GetColor("_FixColor");
			color.a = 0.716f;
			color2.a = 1f;
			meshRenderer.material.SetColor("_FixColor", color);
			meshRenderer2.material.SetColor("_FixColor", color2);
			gameObject.SetActive(value: true);
		}
		else
		{
			GFKEJMPGENL = new HashSet<Vector2Int>(CJGGMGEDAPJ);
			GPNFPMLCOFO(BKJIFAPNIJJ);
		}
	}

	public void NKAOICDCIAH(float MKEMAJFGGCH)
	{
		FKCIMFNFAJJ = MKEMAJFGGCH;
	}

	private void Awake()
	{
		transform.position = Vector3.zero;
		MBABCNGBCGH = UnityEngine.Object.Instantiate(FullEdge, transform);
		BIDAFOHIBBB = MBABCNGBCGH.GetComponent<MeshFilter>();
		MBABCNGBCGH.SetActive(value: false);
		PONJACCJPOA = UnityEngine.Object.Instantiate(OneSide_HalfEdge, transform);
		AAIJGLAHLIC = PONJACCJPOA.GetComponent<MeshFilter>();
		PONJACCJPOA.SetActive(value: false);
		FOHADCKEJJN = UnityEngine.Object.Instantiate(TwoSide_HalfEdge, transform);
		OBHBDEIFDNA = FOHADCKEJJN.GetComponent<MeshFilter>();
		FOHADCKEJJN.SetActive(value: false);
		NJONFGMGEOL = UnityEngine.Object.Instantiate(Corner, transform);
		CKBMPPLMINA = NJONFGMGEOL.GetComponent<MeshFilter>();
		NJONFGMGEOL.SetActive(value: false);
		EHODMABDLOK = UnityEngine.Object.Instantiate(InsideFullEdge, transform);
		ADHDDNJCDAD = EHODMABDLOK.GetComponent<MeshFilter>();
		EHODMABDLOK.SetActive(value: false);
		IGLPOCIIPGH = UnityEngine.Object.Instantiate(InsideOneSide_HalfEdge, transform);
		GCPDAJIABOG = IGLPOCIIPGH.GetComponent<MeshFilter>();
		IGLPOCIIPGH.SetActive(value: false);
		MECLKMDNHJO = UnityEngine.Object.Instantiate(InsideCorner, transform);
		OCJEMKODFGF = MECLKMDNHJO.GetComponent<MeshFilter>();
		MECLKMDNHJO.SetActive(value: false);
		LCHCLLCLEKK = UnityEngine.Object.Instantiate(OutsideCorner, transform);
		HGLDHBNGFEB = LCHCLLCLEKK.GetComponent<MeshFilter>();
		LCHCLLCLEKK.SetActive(value: false);
	}

	private void OOJMCKNLEAC(bool BKJIFAPNIJJ)
	{
		MeshFilter meshFilter = GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = gameObject.AddComponent<MeshFilter>();
		}
		MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.material = material;
		MeshRenderer meshRenderer2 = Insideobj.GetComponent<MeshRenderer>();
		if (meshRenderer2 == null)
		{
			meshRenderer2 = Insideobj.AddComponent<MeshRenderer>();
		}
		MeshFilter meshFilter2 = Insideobj.GetComponent<MeshFilter>();
		if (meshFilter2 == null)
		{
			meshFilter2 = Insideobj.AddComponent<MeshFilter>();
		}
		meshRenderer2.material = InsideMaterial;
		if (!BKJIFAPNIJJ)
		{
			meshRenderer.material.SetColor("_FixColor", FGJKKFOFJIL(NDLAGPIBJPA, MtrIntensity));
			meshRenderer2.material.SetColor("_FixColor", FGJKKFOFJIL(NDLAGPIBJPA, 3.8f));
		}
		JDEPPHKMMHG.Clear();
		GOKNMDIDKNB.Clear();
		IGAIOFCCAMM.Clear();
		NHCHLJDKMID.Clear();
		JFFJJEJBBDL.Clear();
		FJDOONNBBNB.Clear();
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (KeyValuePair<Vector2Int, KAMMJFIKLPG> item in HHFDKHHKBFJ)
		{
			Vector2Int key = item.Key;
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(fix64.MEKONCAOKFG(key.x), fix64.MEKONCAOKFG(key.y));
			}
			BPOEBNJNOME bPOEBNJNOME = BPOEBNJNOME.None;
			Vector3 oAIDLDDMEKA = pJMCJFAEDFP.KOABAJHAPNJ((ushort)key.x, (ushort)key.y).DNDDFBCEICN;
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Down) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Left))
			{
				bPOEBNJNOME |= BPOEBNJNOME.DownLeft;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(-0.9f + MDEDNGEPNFM, FKCIMFNFAJJ, -0.9f + MDEDNGEPNFM), new Vector3(-90f, 0f, 180f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(-0.9f, CDOCGHCNMNA, -0.9f), new Vector3(-90f, 0f, 90f), MECLKMDNHJO, OCJEMKODFGF);
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Down | KAMMJFIKLPG.DownLeft) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Left))
			{
				bPOEBNJNOME |= BPOEBNJNOME.DownLeft;
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Left | KAMMJFIKLPG.DownLeft) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Down))
			{
				bPOEBNJNOME |= BPOEBNJNOME.DownLeft;
			}
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Up) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Left))
			{
				bPOEBNJNOME |= BPOEBNJNOME.UpLeft;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(-0.9f + MDEDNGEPNFM, FKCIMFNFAJJ, 0.9f - MDEDNGEPNFM), new Vector3(-90f, 0f, -90f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(-0.9f, CDOCGHCNMNA, 0.9f), new Vector3(-90f, 0f, 180f), MECLKMDNHJO, OCJEMKODFGF);
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Up | KAMMJFIKLPG.UpLeft) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Left))
			{
				bPOEBNJNOME |= BPOEBNJNOME.UpLeft;
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Left | KAMMJFIKLPG.UpLeft) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Up))
			{
				bPOEBNJNOME |= BPOEBNJNOME.UpLeft;
			}
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Up) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Right))
			{
				bPOEBNJNOME |= BPOEBNJNOME.UpRight;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f - MDEDNGEPNFM, FKCIMFNFAJJ, 0.9f - MDEDNGEPNFM), new Vector3(-90f, 0f, 0f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, 0.9f), new Vector3(-90f, 0f, -90f), MECLKMDNHJO, OCJEMKODFGF);
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Up | KAMMJFIKLPG.UpRight) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Right))
			{
				bPOEBNJNOME |= BPOEBNJNOME.UpRight;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f + MDEDNGEPNFM, FKCIMFNFAJJ, 0.9f - MDEDNGEPNFM), new Vector3(-90f, 0f, -90f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, 0.9f), new Vector3(-90f, 0f, 0f), LCHCLLCLEKK, HGLDHBNGFEB);
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Right | KAMMJFIKLPG.UpRight) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Up))
			{
				bPOEBNJNOME |= BPOEBNJNOME.UpRight;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f - MDEDNGEPNFM, FKCIMFNFAJJ, 0.9f + MDEDNGEPNFM), new Vector3(-90f, 0f, 90f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, 0.9f), new Vector3(-90f, 0f, 180f), LCHCLLCLEKK, HGLDHBNGFEB);
			}
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Down) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Right))
			{
				bPOEBNJNOME |= BPOEBNJNOME.DownRight;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f - MDEDNGEPNFM, FKCIMFNFAJJ, -0.9f + MDEDNGEPNFM), new Vector3(-90f, 0f, 90f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, -0.9f), new Vector3(-90f, 0f, 0f), MECLKMDNHJO, OCJEMKODFGF);
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Down | KAMMJFIKLPG.DownRight) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Right))
			{
				bPOEBNJNOME |= BPOEBNJNOME.DownRight;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f + MDEDNGEPNFM, FKCIMFNFAJJ, -0.9f + MDEDNGEPNFM), new Vector3(-90f, 0f, 180f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, -0.9f), new Vector3(-90f, 0f, -90f), LCHCLLCLEKK, HGLDHBNGFEB);
			}
			else if (item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Right | KAMMJFIKLPG.DownRight) && !item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Down))
			{
				bPOEBNJNOME |= BPOEBNJNOME.DownRight;
				NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f - MDEDNGEPNFM, FKCIMFNFAJJ, -0.9f - MDEDNGEPNFM), new Vector3(-90f, 0f, 0f), NJONFGMGEOL, CKBMPPLMINA);
				KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, -0.9f), new Vector3(-90f, 0f, 90f), LCHCLLCLEKK, HGLDHBNGFEB);
			}
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Up))
			{
				if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight | BPOEBNJNOME.UpLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0f, FKCIMFNFAJJ, 0.9f), new Vector3(-90f, 0f, 0f), FOHADCKEJJN, OBHBDEIFDNA);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpLeft) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(EENILFEDGOK, FKCIMFNFAJJ, 0.9f), new Vector3(-90f, 0f, 0f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(LKOENEHLNHH, CDOCGHCNMNA, 0.9f), new Vector3(-90f, 0f, 180f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0f - EENILFEDGOK, FKCIMFNFAJJ, 0.9f), new Vector3(-90f, 0f, 0f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0f - LKOENEHLNHH, CDOCGHCNMNA, 0.9f), new Vector3(-90f, 0f, 180f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (!bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight | BPOEBNJNOME.UpLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0f, FKCIMFNFAJJ, 0.9f), new Vector3(-90f, 0f, 0f), MBABCNGBCGH, BIDAFOHIBBB);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0f, CDOCGHCNMNA, 0.9f), new Vector3(-90f, 0f, 180f), EHODMABDLOK, ADHDDNJCDAD);
				}
			}
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Down))
			{
				if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownRight | BPOEBNJNOME.DownLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0f, FKCIMFNFAJJ, -0.9f), new Vector3(-90f, 0f, 0f), FOHADCKEJJN, OBHBDEIFDNA);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownLeft) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownRight))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(EENILFEDGOK, FKCIMFNFAJJ, -0.9f), new Vector3(-90f, 0f, 0f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(LKOENEHLNHH, CDOCGHCNMNA, -0.9f), new Vector3(-90f, 0f, 0f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownRight) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0f - EENILFEDGOK, FKCIMFNFAJJ, -0.9f), new Vector3(-90f, 0f, 0f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0f - LKOENEHLNHH, CDOCGHCNMNA, -0.9f), new Vector3(-90f, 0f, 0f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (!bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownRight | BPOEBNJNOME.DownLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0f, FKCIMFNFAJJ, -0.9f), new Vector3(-90f, 0f, 0f), MBABCNGBCGH, BIDAFOHIBBB);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0f, CDOCGHCNMNA, -0.9f), new Vector3(-90f, 0f, 0f), EHODMABDLOK, ADHDDNJCDAD);
				}
			}
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Left))
			{
				if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpLeft | BPOEBNJNOME.DownLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(-0.9f, FKCIMFNFAJJ, 0f), new Vector3(-90f, 0f, 90f), FOHADCKEJJN, OBHBDEIFDNA);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownLeft) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(-0.9f, FKCIMFNFAJJ, EENILFEDGOK), new Vector3(-90f, 0f, 90f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(-0.9f, CDOCGHCNMNA, LKOENEHLNHH), new Vector3(-90f, 0f, 90f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpLeft) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(-0.9f, FKCIMFNFAJJ, 0f - EENILFEDGOK), new Vector3(-90f, 0f, 90f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(-0.9f, CDOCGHCNMNA, 0f - LKOENEHLNHH), new Vector3(-90f, 0f, 90f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (!bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpLeft | BPOEBNJNOME.DownLeft))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(-0.9f, FKCIMFNFAJJ, 0f), new Vector3(-90f, 0f, 90f), MBABCNGBCGH, BIDAFOHIBBB);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(-0.9f, CDOCGHCNMNA, 0f), new Vector3(-90f, 0f, 90f), EHODMABDLOK, ADHDDNJCDAD);
				}
			}
			if (!item.Value.BEBNEFOFODJ(KAMMJFIKLPG.Right))
			{
				if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight | BPOEBNJNOME.DownRight))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f, FKCIMFNFAJJ, 0f), new Vector3(-90f, 0f, 90f), FOHADCKEJJN, OBHBDEIFDNA);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownRight) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f, FKCIMFNFAJJ, EENILFEDGOK), new Vector3(-90f, 0f, 90f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, LKOENEHLNHH), new Vector3(-90f, 0f, -90f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight) && !bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.DownRight))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f, FKCIMFNFAJJ, 0f - EENILFEDGOK), new Vector3(-90f, 0f, 90f), PONJACCJPOA, AAIJGLAHLIC);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, 0f - LKOENEHLNHH), new Vector3(-90f, 0f, -90f), IGLPOCIIPGH, GCPDAJIABOG);
				}
				else if (!bPOEBNJNOME.BEBNEFOFODJ(BPOEBNJNOME.UpRight | BPOEBNJNOME.DownRight))
				{
					NGCHFNCHCDB(oAIDLDDMEKA, new Vector3(0.9f, FKCIMFNFAJJ, 0f), new Vector3(-90f, 0f, 90f), MBABCNGBCGH, BIDAFOHIBBB);
					KDOBNHECABJ(oAIDLDDMEKA, new Vector3(0.9f, CDOCGHCNMNA, 0f), new Vector3(-90f, 0f, -90f), EHODMABDLOK, ADHDDNJCDAD);
				}
			}
		}
		Mesh mesh = new Mesh();
		mesh.SetVertices(JDEPPHKMMHG);
		mesh.SetUVs(0, GOKNMDIDKNB);
		mesh.SetTriangles(IGAIOFCCAMM, 0);
		meshFilter.mesh = mesh;
		Mesh mesh2 = new Mesh();
		mesh2.SetVertices(NHCHLJDKMID);
		mesh2.SetUVs(0, JFFJJEJBBDL);
		mesh2.SetTriangles(FJDOONNBBNB, 0);
		meshFilter2.mesh = mesh2;
		BAHLDGBAKIF(meshRenderer, meshRenderer2);
	}

	private Color FGJKKFOFJIL(Color EPCMFJADIGC, float BHCGKACPHII)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ <= 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error near IL_0007: Not a type handle*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ < /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ == /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Unknown opcode: 0xCB*/;
	}

	public void ENKLCNJMAOM(Material CGCNFBONLIK)
	{
		material = CGCNFBONLIK;
		Insideobj.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void KDOBNHECABJ(Vector3 OAIDLDDMEKA, Vector3 COIINPLNBKO, Vector3 NHOLIFGCJGI, GameObject LLJMDMEOLKJ, MeshFilter BIEBFNGBLIG)
	{
		LLJMDMEOLKJ.transform.position = OAIDLDDMEKA + COIINPLNBKO;
		Quaternion rotation = Quaternion.Euler(NHOLIFGCJGI);
		LLJMDMEOLKJ.transform.rotation = rotation;
		int count = NHCHLJDKMID.Count;
		Vector3[] vertices = BIEBFNGBLIG.mesh.vertices;
		foreach (Vector3 vector in vertices)
		{
			NHCHLJDKMID.Add(LLJMDMEOLKJ.transform.position + LLJMDMEOLKJ.transform.rotation * vector);
		}
		int[] triangles = BIEBFNGBLIG.mesh.triangles;
		foreach (int num in triangles)
		{
			FJDOONNBBNB.Add(num + count);
		}
		JFFJJEJBBDL.AddRange(BIEBFNGBLIG.mesh.uv.ToList());
	}

	private void NGCHFNCHCDB(Vector3 OAIDLDDMEKA, Vector3 COIINPLNBKO, Vector3 NHOLIFGCJGI, GameObject LLJMDMEOLKJ, MeshFilter BIEBFNGBLIG)
	{
		LLJMDMEOLKJ.transform.position = OAIDLDDMEKA + COIINPLNBKO;
		Quaternion rotation = Quaternion.Euler(NHOLIFGCJGI);
		LLJMDMEOLKJ.transform.rotation = rotation;
		int count = JDEPPHKMMHG.Count;
		Vector3[] vertices = BIEBFNGBLIG.mesh.vertices;
		foreach (Vector3 vector in vertices)
		{
			JDEPPHKMMHG.Add(LLJMDMEOLKJ.transform.position + LLJMDMEOLKJ.transform.rotation * vector);
		}
		int[] triangles = BIEBFNGBLIG.mesh.triangles;
		foreach (int num in triangles)
		{
			IGAIOFCCAMM.Add(num + count);
		}
		GOKNMDIDKNB.AddRange(BIEBFNGBLIG.mesh.uv.ToList());
	}
}

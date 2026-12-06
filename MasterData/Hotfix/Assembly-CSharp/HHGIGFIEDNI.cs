using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using DynamicWorld;
using GPUGrass;
using LogEngine;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HHGIGFIEDNI : PFBMJGNNMAN
{
	[CompilerGenerated]
	private sealed class AKBBFEJOING : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HHGIGFIEDNI _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected F8, but got I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (long)checked((ulong)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected F8, but got I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (long)checked((ulong)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public AKBBFEJOING(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			HHGIGFIEDNI hHGIGFIEDNI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				hHGIGFIEDNI.JBIDECBEEII = DateTime.Now.Ticks;
				break;
			case 1:
				_003C_003E1__state = -1;
				hHGIGFIEDNI.JBIDECBEEII = DateTime.Now.Ticks;
				break;
			}
			while (hHGIGFIEDNI.APIGPEMABDD)
			{
				bool flag = true;
				HKCJGGPOCBM hKCJGGPOCBM = hHGIGFIEDNI.EBJDCHAGEEO();
				if (hKCJGGPOCBM != null)
				{
					flag = false;
					hHGIGFIEDNI.MKJOIKMIHIF(hKCJGGPOCBM);
				}
				HKCJGGPOCBM hKCJGGPOCBM2 = hHGIGFIEDNI.FMOPFBEECLL();
				if (hKCJGGPOCBM2 != null)
				{
					flag = false;
					hHGIGFIEDNI.EKNLMAHKJJJ(hKCJGGPOCBM2);
				}
				IKNOCIGCPDI iKNOCIGCPDI = hHGIGFIEDNI.BBHDNDKLNJE(hHGIGFIEDNI.JBIDECBEEII);
				if (iKNOCIGCPDI != null)
				{
					flag = false;
					hHGIGFIEDNI.LBHMPCELNMH(iKNOCIGCPDI);
				}
				if (flag || hHGIGFIEDNI.GKOPICEKMKA())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	protected LEKNCFIBGJH IAFDJEGAPCB;

	[CompilerGenerated]
	private Camera CGIJCPNBKGK__BackingField;

	private List<DynamicWorldSubSceneData> KPCIAEKOFOM = new List<DynamicWorldSubSceneData>();

	private Dictionary<string, DynamicWorldSubSceneData> MNNIIOGDPIG = new Dictionary<string, DynamicWorldSubSceneData>();

	protected global::ODGKPFLDOKK<uint> HAACOBKDNBL = new global::ODGKPFLDOKK<uint>();

	protected global::ODGKPFLDOKK<uint> MAJBOPPIJIG = new global::ODGKPFLDOKK<uint>();

	protected global::ODGKPFLDOKK<uint> FOEJJHKAAAF = new global::ODGKPFLDOKK<uint>();

	private Material PEICKEGCJHE;

	protected Dictionary<uint, Material> NNEFDNCFCGO = new Dictionary<uint, Material>();

	protected List<uint> KFDHJMAGGJA = new List<uint>();

	private List<GameObject>[] DGFDCJKHBKD;

	private string[] JBKPPDMMGDO;

	private Dictionary<string, List<int>> HOOIAMKONDE;

	private Queue<HKCJGGPOCBM> KOPONIJKAPL = new Queue<HKCJGGPOCBM>();

	private Queue<HKCJGGPOCBM>[] ABGJACMKEDG;

	private int PPPFIPPLDAH;

	private int DKNMLGIJDDG;

	private LinkedList<uint> GJKIBNLLJBK = new LinkedList<uint>();

	private Dictionary<uint, HAPIHPBIJLG> HLMGFOFOMCL = new Dictionary<uint, HAPIHPBIJLG>();

	private global::NIIFNJBPFGG<HKCJGGPOCBM> CHJPPFCFKII = new global::NIIFNJBPFGG<HKCJGGPOCBM>(-1);

	private global::NIIFNJBPFGG<HAPIHPBIJLG> EAKBHNNDICE = new global::NIIFNJBPFGG<HAPIHPBIJLG>(-1);

	private Dictionary<string, Transform> EMFIEHCPEEP = new Dictionary<string, Transform>();

	private Dictionary<Transform, Transform> NLEFAJMJBHC = new Dictionary<Transform, Transform>();

	private Texture2D[] ILHLIPGFOJC;

	private Texture2D[] IKPJKOEHJKC;

	private bool[] CDFMOJGEODH;

	private LightmapData[] IOHIIPOBPEC;

	private Dictionary<int, int> FMOPFHFDGPP = new Dictionary<int, int>();

	private GameObject PGGNMFCPCFK;

	private List<DzFogWall> CBNGJINFGLF;

	private Color JKAJGJNGHFH;

	protected float LEBNFCGOCKL = 7.2f;

	protected int IKJFHHPCPHE = 3;

	protected float PNKGPDECDLB = 2f;

	protected float JDDJOPEBPAN = 3f;

	private LightProbes AFNCDAGIAPO;

	private Vector2Int[] PFDENEPPBLL;

	private bool APIGPEMABDD;

	private bool HBEMINHNHFF;

	protected bool JKBAEEENGOE;

	private bool ICKLFCPGBHC;

	private long JBIDECBEEII;

	private Vector3 DILNEBDMFNM;

	private Vector3 PLODJDILKJM;

	private bool ILAENIIFGHI;

	private float PPHKFHFJGHE;

	private bool LLPMJCABDED;

	private long PPKHPPHNJCK;

	private bool LNIPFIOOOAN;

	private float HOFJMDHGEBJ = 1225f;

	private const long OJBOELCLCDG = 500000000L;

	protected bool LHIDMENLKPN;

	protected Rect MOLOEFIHDEK;

	protected float MPBLPOGKIMH = 52.3f;

	protected float LJPDGPICPLG = 5f;

	private long CGDPDPKBHHK = 500000000L;

	private Coroutine ENPCELIPCDE;

	private const int KFGEECFJFLA = 100;

	private const string LGOGMKAPFPO = "Assets/ArtsResource/CommonRes/Materials/Terrain/CommonTerrainLit.mat";

	private const string BCOIBPOBFGP = "Assets/ConfigPrefab/Darkzone/FogWall/FogWall.prefab";

	private const string KKHNANJLMIO = "Assets/ConfigPrefab/Darkzone/LevelLightProbeData";

	private const long JCOFJECJPKP = 60000L;

	private const long DOHBJMBBGIP = 300000L;

	private const float NKCOBJJABML = 0.2f;

	private const float EGIAFNNLKHP = 10f;

	private const long PLGDPIJLPDL = 20L;

	private const float ECILFJACMOH = 8f;

	private const string LJLMKKJHGLH = "/_ArtNode/_Environment";

	private const string EAPCNKPCBEF = "/_ArtNode/_Environment_GFMB";

	private const string KDKEIHPGADD = "/_ArtNode/_Environment_GFPC";

	private static readonly LayerMask MEMNBOEEDNJ = LayerMask.NameToLayer("TransparentEnvironment");

	private static readonly string GLCDLKFJHIN = "TransparentHigh";

	private static readonly string HJLEAJNGCAM = "Transparent";

	private static readonly LayerMask KADPELEIJMG = LayerMask.NameToLayer("Water");

	private static readonly LayerMask EPIMNDFOBJG = LayerMask.NameToLayer("Ground");

	private float DOMMMKOFHAM = -1f;

	private MAIGOMPIEKM DEKJBFKEOII = new MAIGOMPIEKM();

	private List<MeshRenderer> OANCNIOHMIA = new List<MeshRenderer>(5);

	public Camera IDIFDAKBCOE
	{
		[CompilerGenerated]
		get
		{
			return CGIJCPNBKGK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CGIJCPNBKGK__BackingField = value;
		}
	}

	public event Action<float> KLBCMLBEECL;

	protected virtual void OMLLIAFNJAH(Coroutine EEPBANFOHEC)
	{
		if (GameRoot.Instance != null)
		{
			GameRoot.Instance.OFDOEHKHDFF(EEPBANFOHEC);
		}
		else
		{
			LoggerHelper.Error("[Dynamic World] GameRoot is null!");
		}
	}

	public void JGHIKIBDKHL()
	{
		ICKLFCPGBHC = true;
	}

	public virtual void DEOICCNGNGA()
	{
		JKBAEEENGOE = true;
		LHIDMENLKPN = false;
		ACHIDMDIEAL();
		JGHIKIBDKHL();
		PDCFIGGCOMI.IMEHFOJFKKB.NMBHDNFJGPC(PDCFIGGCOMI.IMEHFOJFKKB.FPJGNJCNGGO());
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (IDIFDAKBCOE == null || !APIGPEMABDD)
		{
			return;
		}
		if (JKBAEEENGOE || ICKLFCPGBHC)
		{
			PPHKFHFJGHE += Time.deltaTime;
			if (PPHKFHFJGHE > 0.2f || ICKLFCPGBHC)
			{
				Vector3 vector = HNGMNJAEIEH();
				if (DILNEBDMFNM != vector || ICKLFCPGBHC)
				{
					MOKEKDANOFO(vector);
					if (ILAENIIFGHI)
					{
						MOKEKDANOFO(PLODJDILKJM, IDNAGNLBKHM: true);
					}
					LCHEIBOFNMP();
				}
				APFHKNALDKG();
				DILNEBDMFNM = vector;
				PPHKFHFJGHE = 0f;
			}
			if (LNIPFIOOOAN)
			{
				JIGFEFMMCMJ.IMEHFOJFKKB.Update();
			}
			ICKLFCPGBHC = false;
		}
		NJJGDNKCAML();
		LEIKKGAPPNM();
	}

	private Transform BNJAAPHKMFI(string HMJBFGGCMLI, bool OAPGLONEPEF = false)
	{
		if (string.IsNullOrEmpty(HMJBFGGCMLI))
		{
			return null;
		}
		if (!EMFIEHCPEEP.TryGetValue(HMJBFGGCMLI, out var value))
		{
			GameObject gameObject = GameObject.Find(HMJBFGGCMLI);
			if (gameObject != null)
			{
				value = gameObject.transform;
				EMFIEHCPEEP.Add(HMJBFGGCMLI, value);
			}
		}
		if ((value == null) & OAPGLONEPEF)
		{
			string[] array = HMJBFGGCMLI.Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array.Length > 1)
			{
				GameObject gameObject2 = GameObject.Find(array[1]);
				if (gameObject2 == null)
				{
					gameObject2 = new GameObject(array[1]);
				}
				value = gameObject2.transform;
				for (int i = 2; i < array.Length; i++)
				{
					string text = array[i];
					Transform transform = value.Find(text);
					if (transform == null)
					{
						transform = new GameObject(text).transform;
						transform.SetParent(value);
					}
					value = transform;
				}
				EMFIEHCPEEP.Add(HMJBFGGCMLI, value);
			}
		}
		return value;
	}

	private void DFOEBHCHGIL(uint JAMKKMFGNAI)
	{
		if (HLMGFOFOMCL.TryGetValue(JAMKKMFGNAI, out var value))
		{
			GJKIBNLLJBK.Remove(value.ILFFKAOMCNN);
			HLMGFOFOMCL.Remove(JAMKKMFGNAI);
			EAKBHNNDICE.HCCMAMLINFC(value);
		}
	}

	private void FBEHIHODOAO(string[] CKGOMDHOBGK, Vector3[] NGGJIPMKALB, Dictionary<string, DynamicWorldSubSceneData> EPEMDHPKDBB, Vector2Int[] OJKFOHJMEOJ, List<KHGAFIOKINN> NEMPLHONMDF)
	{
		uint num = 0u;
		for (int i = 0; i < CKGOMDHOBGK.Length; i++)
		{
			string key = CKGOMDHOBGK[i];
			string oldValue = JBKPPDMMGDO[i];
			List<GameObject> list = DGFDCJKHBKD[i];
			List<int> list2 = HOOIAMKONDE.get_Item(key);
			string text = string.Empty;
			if (list2 != null && list2.Count > 1 && list != null && list.Count > 0)
			{
				text = "/" + list.get_Item(0).name;
			}
			DynamicWorldSceneObject[] sceneObjects = EPEMDHPKDBB.get_Item(key).sceneObjects;
			foreach (DynamicWorldSceneObject dynamicWorldSceneObject in sceneObjects)
			{
				EIAOKMNMOJK resourceType = dynamicWorldSceneObject.resourceType;
				if (resourceType != EIAOKMNMOJK.ArtNode)
				{
					string pKCDOAMKGCI = (string.IsNullOrEmpty(text) ? dynamicWorldSceneObject.hierarchyPath : dynamicWorldSceneObject.hierarchyPath.Replace(oldValue, text));
					IKNOCIGCPDI iKNOCIGCPDI = new IKNOCIGCPDI
					{
						IHCHOJFOAAJ = num++,
						AJCECMHHPDG = dynamicWorldSceneObject,
						FMFEGLDFNON = dynamicWorldSceneObject.resourceType,
						NGGJIPMKALB = NGGJIPMKALB[i],
						OJKFOHJMEOJ = OJKFOHJMEOJ[i],
						PKCDOAMKGCI = pKCDOAMKGCI,
						NDMBLPNMNBL = i
					};
					IAFDJEGAPCB.FMKMFPKDJBJ[iKNOCIGCPDI.IHCHOJFOAAJ] = iKNOCIGCPDI;
					if (resourceType == EIAOKMNMOJK.Floor)
					{
						KFDHJMAGGJA.Add(iKNOCIGCPDI.IHCHOJFOAAJ);
					}
				}
			}
		}
		if (NEMPLHONMDF == null)
		{
			return;
		}
		Vector3 vector = Vector3.one * 1.8f;
		foreach (KHGAFIOKINN item in NEMPLHONMDF)
		{
			DynamicWorldSceneObject dynamicWorldSceneObject2 = new DynamicWorldSceneObject
			{
				id = 0u,
				name = item.LOFOELMBDBM,
				assetPath = item.BEDLNMOFOIA,
				resourceType = EIAOKMNMOJK.DynamicDeport,
				bounds = new Bounds(item.OPADFCOKLIM, vector),
				position = item.OPADFCOKLIM,
				rotation = item.LLKOLAIIBDB,
				localScale = item.LEHHNMHJKJO,
				loadingDistance = ODCHLODIJKE.DGDAICPKAEP(vector)
			};
			IKNOCIGCPDI iKNOCIGCPDI2 = new IKNOCIGCPDI
			{
				IHCHOJFOAAJ = num++,
				AJCECMHHPDG = dynamicWorldSceneObject2,
				FMFEGLDFNON = dynamicWorldSceneObject2.resourceType,
				OFDOEOHMLMF = item.OFDOEOHMLMF
			};
			IAFDJEGAPCB.FMKMFPKDJBJ[iKNOCIGCPDI2.IHCHOJFOAAJ] = iKNOCIGCPDI2;
		}
	}

	private HKCJGGPOCBM EBJDCHAGEEO()
	{
		while (KOPONIJKAPL.Count > 0)
		{
			HKCJGGPOCBM hKCJGGPOCBM = KOPONIJKAPL.Dequeue();
			if (OCNFLODLIEG(hKCJGGPOCBM.OEOKDLCHBEC))
			{
				return hKCJGGPOCBM;
			}
			BDKJCLNIFDN(hKCJGGPOCBM);
		}
		return null;
	}

	private void LBJMCAFFDOH(uint IDACBDOJFDA, string[] CKGOMDHOBGK, Vector3[] NGGJIPMKALB, Vector2Int[] OJKFOHJMEOJ, List<KHGAFIOKINN> NEMPLHONMDF)
	{
		IAFDJEGAPCB = new LEKNCFIBGJH();
		int num = 0;
		int num2 = 0;
		LightmapsMode lightmapsMode = LightmapsMode.NonDirectional;
		DGFDCJKHBKD = new List<GameObject>[CKGOMDHOBGK.Length];
		JBKPPDMMGDO = new string[CKGOMDHOBGK.Length];
		HOOIAMKONDE = new Dictionary<string, List<int>>();
		for (int i = 0; i < CKGOMDHOBGK.Length; i++)
		{
			string text = CKGOMDHOBGK[i];
			DGFDCJKHBKD[i] = new List<GameObject>();
			if (!MNNIIOGDPIG.TryGetValue(text, out var value))
			{
				DynamicWorldSubSceneData dynamicWorldSubSceneData = EOOJPPCBNLE<DynamicWorldSubSceneData>(text);
				KPCIAEKOFOM.Add(dynamicWorldSubSceneData);
				value = HNGMIPAOACC(dynamicWorldSubSceneData);
				num += value.sceneObjects.Length;
				if (value.lightingData.lightmapsPath != null && value.lightingData.lightmapsPath.Length > 0)
				{
					lightmapsMode = value.lightingData.lightmapsMode;
				}
				MNNIIOGDPIG.Add(text, value);
				HOOIAMKONDE.set_Item(text, new List<int> { i });
			}
			else
			{
				HOOIAMKONDE.get_Item(text).Add(i);
			}
			num2 += value.sceneObjects.Length - value.artNodeIds.Length;
		}
		IAFDJEGAPCB.KBIBNCAEPHI = 0f;
		DynamicWorldLightingData dynamicWorldLightingData = new DynamicWorldLightingData();
		IAFDJEGAPCB.AJNKAABOAIP = dynamicWorldLightingData;
		dynamicWorldLightingData.lightmapsMode = lightmapsMode;
		if (NEMPLHONMDF != null)
		{
			num2 += NEMPLHONMDF.Count;
		}
		IAFDJEGAPCB.FMKMFPKDJBJ = new IKNOCIGCPDI[num2];
		FFCIMDPHFLI(CKGOMDHOBGK, MNNIIOGDPIG, HOOIAMKONDE);
		LDOJDBNDACC(IDACBDOJFDA, MNNIIOGDPIG);
		OGACHAOBDIC(CKGOMDHOBGK, MNNIIOGDPIG);
		PFHMHDLAMFO(CKGOMDHOBGK, NGGJIPMKALB, MNNIIOGDPIG);
		JKAICEGGKPB(MNNIIOGDPIG, out var GCLJEELFPFC);
		FBEHIHODOAO(CKGOMDHOBGK, NGGJIPMKALB, MNNIIOGDPIG, OJKFOHJMEOJ, NEMPLHONMDF);
		FJKLBGEEDPC(GCLJEELFPFC);
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/+ unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void LPIGDEPLAHA(HKCJGGPOCBM MFKMEHDOAHM)
	{
		if (CEBHOKCPBFK(MFKMEHDOAHM.OEOKDLCHBEC))
		{
			ABGJACMKEDG[MFKMEHDOAHM.OFEAMDIDEMG].Enqueue(MFKMEHDOAHM);
			return;
		}
		bool flag = MFKMEHDOAHM.OEOKDLCHBEC.PDPDNNHGBML == null;
		if (flag)
		{
			LoggerHelper.Error("[Dynamic World] GameObject asset is null! path:" + MFKMEHDOAHM.OEOKDLCHBEC.AJCECMHHPDG.assetPath);
		}
		BDKJCLNIFDN(MFKMEHDOAHM, flag);
	}

	private GameObject DLGIAKNOIHA(DynamicWorldSceneObject AJCECMHHPDG, Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject(AJCECMHHPDG.name);
		gameObject.transform.SetParent(NMMILDIJDLE);
		gameObject.transform.position = AJCECMHHPDG.position;
		gameObject.transform.rotation = AJCECMHHPDG.rotation;
		gameObject.transform.localScale = AJCECMHHPDG.localScale;
		gameObject.tag = AJCECMHHPDG.tag;
		gameObject.layer = AJCECMHHPDG.layer;
		return gameObject;
	}

	public void OOLBIAABHLE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/+ unchecked(/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void HDKNAFGPFMH(Camera NBKOHMKKJII, string KOGHONPJHDC)
	{
		if (!string.IsNullOrEmpty(KOGHONPJHDC) && !LNIPFIOOOAN)
		{
			GrassDistribution grassDistribution = EOOJPPCBNLE<GrassDistribution>(KOGHONPJHDC);
			if (grassDistribution != null)
			{
				JIGFEFMMCMJ jIGFEFMMCMJ = JIGFEFMMCMJ.IMEHFOJFKKB;
				jIGFEFMMCMJ.PANICNLFIIM = grassDistribution;
				jIGFEFMMCMJ.NKNEIOMHCII(NBKOHMKKJII);
				jIGFEFMMCMJ.PEBMLFCJLJI(IMBDBDFDNLH: true);
				LNIPFIOOOAN = true;
			}
			else
			{
				LoggerHelper.Error("Grass distribution path not exist! Path:" + KOGHONPJHDC);
			}
			if (DzDynamicLoaderDebug._ins != null)
			{
				PDCFIGGCOMI.IMEHFOJFKKB.LPGHBBNLIFA(DzDynamicLoaderDebug._ins.gameObject);
			}
		}
	}

	public void HLOPEHKNMDF(float FKNNKOABGNH)
	{
		HOFJMDHGEBJ = FKNNKOABGNH * FKNNKOABGNH;
	}

	private void GHHCLDDNJHG(IKNOCIGCPDI OEOKDLCHBEC)
	{
		OEOKDLCHBEC.EPLCIGLPGNK = true;
		long ticks = DateTime.Now.Ticks;
		uint iHCHOJFOAAJ = OEOKDLCHBEC.IHCHOJFOAAJ;
		if (HLMGFOFOMCL.TryGetValue(iHCHOJFOAAJ, out var value))
		{
			value.KHHCKKJBDGL = ticks;
			GJKIBNLLJBK.Remove(value.ILFFKAOMCNN);
			GJKIBNLLJBK.AddLast(value.ILFFKAOMCNN);
			return;
		}
		value = EAKBHNNDICE.JCOAMEFCCJG();
		if (value.ILFFKAOMCNN == null)
		{
			value.ILFFKAOMCNN = new LinkedListNode<uint>(iHCHOJFOAAJ);
		}
		value.ILFFKAOMCNN.Value = iHCHOJFOAAJ;
		value.KHHCKKJBDGL = ticks;
		value.JAMKKMFGNAI = iHCHOJFOAAJ;
		GJKIBNLLJBK.AddLast(value.ILFFKAOMCNN);
		HLMGFOFOMCL.Add(iHCHOJFOAAJ, value);
	}

	private void EIDMLGPOCPH(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			Texture2D texture2D = (Texture2D)BPNAMLNEDMJ;
			int num = (int)LCHDHKPOFMB;
			if (APIGPEMABDD && FMOPFHFDGPP.get_Item(num) > 0)
			{
				IOHIIPOBPEC[num].shadowMask = texture2D;
				LightmapSettings.lightmaps = IOHIIPOBPEC;
				IKPJKOEHJKC[num] = texture2D;
			}
			else
			{
				DEAGFOOGAHP(BPNAMLNEDMJ);
			}
		}
	}

	protected void NKHHAOFACFD(Rect MEJAOOLKOLC)
	{
		List<DzFogWall> cBNGJINFGLF = CBNGJINFGLF;
		if (cBNGJINFGLF == null || cBNGJINFGLF.Count <= 0)
		{
			return;
		}
		Vector3 vector = Vector3.one;
		for (int i = 0; i < CBNGJINFGLF.Count; i++)
		{
			DzFogWall dzFogWall = CBNGJINFGLF.get_Item(i);
			float num = (float)i * PNKGPDECDLB * 2f;
			dzFogWall.transform.position = new Vector3(MEJAOOLKOLC.center.x, 0f, MEJAOOLKOLC.center.y);
			Vector3 vector2 = new Vector3(MEJAOOLKOLC.size.x - num, 40f, MEJAOOLKOLC.size.y - num);
			dzFogWall.transform.localScale = vector2;
			if (i == 0)
			{
				vector = vector2;
			}
			else
			{
				float x = vector.x / vector2.x;
				float x2 = vector.z / vector2.z;
				if (dzFogWall.left != null)
				{
					Vector3 localScale = dzFogWall.left.transform.localScale;
					localScale.x = x2;
					dzFogWall.left.transform.localScale = localScale;
				}
				if (dzFogWall.right != null)
				{
					Vector3 localScale2 = dzFogWall.right.transform.localScale;
					localScale2.x = x2;
					dzFogWall.right.transform.localScale = localScale2;
				}
				if (dzFogWall.up != null)
				{
					Vector3 localScale3 = dzFogWall.up.transform.localScale;
					localScale3.x = x;
					dzFogWall.up.transform.localScale = localScale3;
				}
				if (dzFogWall.bottom != null)
				{
					Vector3 localScale4 = dzFogWall.bottom.transform.localScale;
					localScale4.x = x;
					dzFogWall.bottom.transform.localScale = localScale4;
				}
			}
			ExponentialHeightFog component = VolumeManager.instance.stack.GetComponent<ExponentialHeightFog>();
			JKAJGJNGHFH = component.LinearFogColor.value;
			Material[] array = dzFogWall.NIDCEEDEBIH();
			if (array != null && array.Length != 0)
			{
				Material[] array2 = array;
				foreach (Material material in array2)
				{
					if (material != null)
					{
						material.SetColor("_TintColor", JKAJGJNGHFH);
					}
				}
			}
			dzFogWall.gameObject.SetActive(value: true);
		}
	}

	private GameObject HNGMIPAOACC(GameObject PLCBPNIOECB)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 101 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private bool PHELEHOEKKE(int CLHNCJEBHKA)
	{
		DynamicWorldLightingData aJNKAABOAIP = IAFDJEGAPCB.AJNKAABOAIP;
		if (aJNKAABOAIP == null)
		{
			LoggerHelper.Error("Lighting data is null!");
			return false;
		}
		if (ILHLIPGFOJC == null)
		{
			LightmapSettings.lightmapsMode = aJNKAABOAIP.lightmapsMode;
			ILHLIPGFOJC = new Texture2D[aJNKAABOAIP.lightmapsPath.Length];
			IKPJKOEHJKC = new Texture2D[aJNKAABOAIP.shadowmaskPath.Length];
			IOHIIPOBPEC = new LightmapData[aJNKAABOAIP.lightmapsPath.Length];
			CDFMOJGEODH = new bool[aJNKAABOAIP.lightmapsPath.Length];
			for (int i = 0; i < IOHIIPOBPEC.Length; i++)
			{
				IOHIIPOBPEC[i] = new LightmapData();
				FMOPFHFDGPP.Add(i, 0);
			}
		}
		bool flag = IECKAILGAKP(CLHNCJEBHKA);
		if (flag && ILHLIPGFOJC[CLHNCJEBHKA] == null && !CDFMOJGEODH[CLHNCJEBHKA])
		{
			GAJCAICABIB<Texture2D>(aJNKAABOAIP.lightmapsPath[CLHNCJEBHKA], DHJFKGNGOPP, CLHNCJEBHKA);
			GAJCAICABIB<Texture2D>(aJNKAABOAIP.shadowmaskPath[CLHNCJEBHKA], EIDMLGPOCPH, CLHNCJEBHKA);
			CDFMOJGEODH[CLHNCJEBHKA] = true;
		}
		return flag;
	}

	private void DHJFKGNGOPP(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (!(BPNAMLNEDMJ != null))
		{
			return;
		}
		Texture2D texture2D = (Texture2D)BPNAMLNEDMJ;
		int num = (int)LCHDHKPOFMB;
		if (APIGPEMABDD && FMOPFHFDGPP.get_Item(num) > 0)
		{
			LightmapData lightmapData = IOHIIPOBPEC[num];
			if (LightmapSettings.lightmapsMode == LightmapsMode.NonDirectional)
			{
				lightmapData.lightmapColor = texture2D;
			}
			else
			{
				lightmapData.lightmapDir = texture2D;
			}
			LightmapData lightmapData2 = IOHIIPOBPEC[0];
			if (lightmapData2.lightmapColor == null && lightmapData2.lightmapDir == null)
			{
				lightmapData2.lightmapColor = lightmapData.lightmapColor;
				lightmapData2.lightmapDir = lightmapData.lightmapDir;
			}
			LightmapSettings.lightmaps = IOHIIPOBPEC;
			ILHLIPGFOJC[num] = texture2D;
		}
		else
		{
			DEAGFOOGAHP(BPNAMLNEDMJ);
		}
	}

	private Transform JFHJBNCJMBK(Transform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA != null)
		{
			if (IIHMKDNGOAA.gameObject.layer == (int)MEMNBOEEDNJ && (IIHMKDNGOAA.CompareTag(GLCDLKFJHIN) || IIHMKDNGOAA.CompareTag(HJLEAJNGCAM)))
			{
				return IIHMKDNGOAA;
			}
			return JFHJBNCJMBK(IIHMKDNGOAA.parent);
		}
		return null;
	}

	private bool LMHEGDMDFIO(string HMJBFGGCMLI)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ < (int)(uint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	private void OGACHAOBDIC(string[] CKGOMDHOBGK, Dictionary<string, DynamicWorldSubSceneData> EPEMDHPKDBB)
	{
		DynamicWorldSubSceneData dynamicWorldSubSceneData = EPEMDHPKDBB.get_Item(CKGOMDHOBGK[0]);
		if (dynamicWorldSubSceneData.subSceneFloorIds == null)
		{
			return;
		}
		int num = dynamicWorldSubSceneData.subSceneFloorIds.Length;
		if (num != CKGOMDHOBGK.Length - 1)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			uint key = dynamicWorldSubSceneData.subSceneFloorIds[i];
			DynamicWorldSubSceneData dynamicWorldSubSceneData2 = EPEMDHPKDBB.get_Item(CKGOMDHOBGK[i + 1]);
			if (!string.IsNullOrEmpty(dynamicWorldSubSceneData2.subSceneFloorMaterialPath))
			{
				Material value = EOOJPPCBNLE<Material>(dynamicWorldSubSceneData2.subSceneFloorMaterialPath);
				if (!NNEFDNCFCGO.ContainsKey(key))
				{
					NNEFDNCFCGO.Add(key, value);
				}
			}
		}
	}

	public override void FLEEKHBILKG()
	{
		GMHFHBKNDKN();
	}

	private void NKNEIOMHCII(Camera NBKOHMKKJII, string KOGHONPJHDC)
	{
		if (!HBEMINHNHFF)
		{
			HBEMINHNHFF = true;
			APIGPEMABDD = true;
			IDIFDAKBCOE = NBKOHMKKJII;
			PPHKFHFJGHE = float.MaxValue;
			DILNEBDMFNM = Vector3.negativeInfinity;
			PPPFIPPLDAH = 0;
			DKNMLGIJDDG = 0;
			PEICKEGCJHE = EOOJPPCBNLE<Material>("Assets/ArtsResource/CommonRes/Materials/Terrain/CommonTerrainLit.mat");
			ENPCELIPCDE = IKHAPCFFJFC(BDPFLEGLEPK());
			HDKNAFGPFMH(NBKOHMKKJII, KOGHONPJHDC);
			KIPPDHDAOHE();
		}
	}

	private void EKNLMAHKJJJ(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		EIAOKMNMOJK fMFEGLDFNON = oEOKDLCHBEC.FMFEGLDFNON;
		switch (fMFEGLDFNON)
		{
		case EIAOKMNMOJK.Normal:
		case EIAOKMNMOJK.CoverArtCtrl:
		case EIAOKMNMOJK.Floor:
		case EIAOKMNMOJK.DynamicDeport:
		{
			DynamicWorldSceneObject aJCECMHHPDG3 = oEOKDLCHBEC.AJCECMHHPDG;
			Transform nMMILDIJDLE = BNJAAPHKMFI(oEOKDLCHBEC.PKCDOAMKGCI);
			GameObject gameObject2 = HNGMIPAOACC(oEOKDLCHBEC.PDPDNNHGBML as GameObject, nMMILDIJDLE, DEOFNMNBAKN: false);
			if (gameObject2 == null)
			{
				LoggerHelper.Error("[Dynamic World] GameObject asset is null! path:" + oEOKDLCHBEC.AJCECMHHPDG.assetPath);
				BDKJCLNIFDN(MFKMEHDOAHM, JJBNLNLGIHJ: true);
				break;
			}
			gameObject2.name = aJCECMHHPDG3.name;
			gameObject2.transform.position = aJCECMHHPDG3.position + oEOKDLCHBEC.NGGJIPMKALB;
			gameObject2.transform.rotation = aJCECMHHPDG3.rotation;
			gameObject2.transform.localScale = aJCECMHHPDG3.localScale;
			if (fMFEGLDFNON != EIAOKMNMOJK.DynamicDeport)
			{
				OANCNIOHMIA?.Clear();
				gameObject2.GetComponentsInChildren(OANCNIOHMIA);
				List<MeshRenderer> oANCNIOHMIA = OANCNIOHMIA;
				for (int i = 0; i < oANCNIOHMIA.Count; i++)
				{
					try
					{
						DynamicWorldSubObject dynamicWorldSubObject = aJCECMHHPDG3.subObjects[i];
						MeshRenderer meshRenderer = oANCNIOHMIA.get_Item(i);
						if (BPPMBDJCKDF(dynamicWorldSubObject.lightmapIndex))
						{
							meshRenderer.lightmapIndex = dynamicWorldSubObject.lightmapIndex;
							meshRenderer.lightmapScaleOffset = dynamicWorldSubObject.lightmapScaleOffset;
							if (PHELEHOEKKE(dynamicWorldSubObject.lightmapIndex))
							{
								meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
							}
							else
							{
								meshRenderer.shadowCastingMode = dynamicWorldSubObject.shadowCastingMode;
							}
						}
						if (aJCECMHHPDG3.resourceType == EIAOKMNMOJK.Floor && NNEFDNCFCGO.TryGetValue(aJCECMHHPDG3.id, out var value))
						{
							meshRenderer.material = value;
						}
					}
					catch (Exception)
					{
					}
				}
				DynamicWorldBoxCollider[] boxColliders = aJCECMHHPDG3.boxColliders;
				if (boxColliders != null)
				{
					for (int j = 0; j < boxColliders.Length; j++)
					{
						DynamicWorldBoxCollider dynamicWorldBoxCollider2 = aJCECMHHPDG3.boxColliders[j];
						Transform transform2 = ((!dynamicWorldBoxCollider2.path.Equals(string.Empty)) ? gameObject2.transform.Find(dynamicWorldBoxCollider2.path) : gameObject2.transform);
						if (transform2 != null)
						{
							BoxCollider boxCollider2 = transform2.gameObject.AddComponent<BoxCollider>();
							boxCollider2.center = dynamicWorldBoxCollider2.center;
							boxCollider2.size = dynamicWorldBoxCollider2.size;
							transform2.gameObject.layer = dynamicWorldBoxCollider2.layer;
							transform2.gameObject.tag = dynamicWorldBoxCollider2.tag;
						}
					}
				}
				if (!oEOKDLCHBEC.KINKNJLFFAH)
				{
					oEOKDLCHBEC.KINKNJLFFAH = true;
					oEOKDLCHBEC.IEELGIJIDAL = JFHJBNCJMBK(gameObject2.transform.parent);
				}
			}
			if (fMFEGLDFNON == EIAOKMNMOJK.CoverArtCtrl)
			{
				CoverArtCtrl coverArtCtrl = gameObject2.GGIKAPJFCNL<CoverArtCtrl>();
				coverArtCtrl.DestructionPrefab = aJCECMHHPDG3.coverParams.destructionPrefab;
				coverArtCtrl.ArtSwitchPrefab = aJCECMHHPDG3.coverParams.artSwitchPrefab;
				coverArtCtrl.ArtRecoverPrefab = aJCECMHHPDG3.coverParams.artRecoverPrefab;
				coverArtCtrl.LogicArtConnectID = aJCECMHHPDG3.coverParams.logicArtConnectID;
				if (DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(oEOKDLCHBEC.NDMBLPNMNBL, out var FDDMBOMMIPI))
				{
					FDDMBOMMIPI.DKMBOOGOOGI.BEAEMMBAHLF(coverArtCtrl);
				}
			}
			NJFDBKNHGFN(oEOKDLCHBEC, gameObject2);
			BDKJCLNIFDN(MFKMEHDOAHM);
			break;
		}
		case EIAOKMNMOJK.Terrain:
		{
			DynamicWorldSceneObject aJCECMHHPDG2 = oEOKDLCHBEC.AJCECMHHPDG;
			GameObject gameObject = Terrain.CreateTerrainGameObject(oEOKDLCHBEC.PDPDNNHGBML as TerrainData);
			gameObject.name = aJCECMHHPDG2.name;
			gameObject.transform.position = aJCECMHHPDG2.position + oEOKDLCHBEC.NGGJIPMKALB;
			gameObject.transform.rotation = aJCECMHHPDG2.rotation;
			gameObject.transform.localScale = aJCECMHHPDG2.localScale;
			Terrain component = gameObject.GetComponent<Terrain>();
			component.lightmapIndex = aJCECMHHPDG2.lightmapIndex;
			component.lightmapScaleOffset = aJCECMHHPDG2.lightmapScaleOffset;
			if (BPPMBDJCKDF(aJCECMHHPDG2.lightmapIndex) && PHELEHOEKKE(aJCECMHHPDG2.lightmapIndex))
			{
				component.shadowCastingMode = ShadowCastingMode.Off;
			}
			if (PEICKEGCJHE != null)
			{
				component.materialTemplate = PEICKEGCJHE;
			}
			NJFDBKNHGFN(oEOKDLCHBEC, gameObject);
			BDKJCLNIFDN(MFKMEHDOAHM);
			break;
		}
		case EIAOKMNMOJK.ColliderNode:
		{
			DynamicWorldSceneObject aJCECMHHPDG = oEOKDLCHBEC.AJCECMHHPDG;
			Transform transform = BNJAAPHKMFI(oEOKDLCHBEC.PKCDOAMKGCI);
			if (transform != null)
			{
				if (aJCECMHHPDG.boxColliders.Length != 0)
				{
					DynamicWorldBoxCollider dynamicWorldBoxCollider = aJCECMHHPDG.boxColliders[0];
					BoxCollider boxCollider = transform.gameObject.AddComponent<BoxCollider>();
					boxCollider.center = dynamicWorldBoxCollider.center + oEOKDLCHBEC.NGGJIPMKALB;
					boxCollider.size = dynamicWorldBoxCollider.size;
					transform.gameObject.layer = dynamicWorldBoxCollider.layer;
					transform.gameObject.tag = dynamicWorldBoxCollider.tag;
					oEOKDLCHBEC.PDPDNNHGBML = boxCollider;
				}
				oEOKDLCHBEC.IEELGIJIDAL = transform;
				NJFDBKNHGFN(oEOKDLCHBEC, null);
			}
			BDKJCLNIFDN(MFKMEHDOAHM);
			break;
		}
		default:
			LoggerHelper.Error($"Resource type {fMFEGLDFNON} invalid!");
			BDKJCLNIFDN(MFKMEHDOAHM, JJBNLNLGIHJ: true);
			break;
		}
	}

	protected virtual void DEAGFOOGAHP(UnityEngine.Object BPNAMLNEDMJ)
	{
		DMAIBPDOCDD.GJAFHCNKCGF?.CEFACMAMGJM(BPNAMLNEDMJ);
	}

	public void HAFENBDBILN(uint IDACBDOJFDA, string[] CKGOMDHOBGK, Vector3[] NGGJIPMKALB, Vector2Int[] OJKFOHJMEOJ, Camera NKAPEHMHMDB, string KOGHONPJHDC = null, List<KHGAFIOKINN> NEMPLHONMDF = null)
	{
		if (CKGOMDHOBGK != null && CKGOMDHOBGK.Length != 0 && CKGOMDHOBGK.Length == NGGJIPMKALB?.Length)
		{
			JKBAEEENGOE = false;
			PPKHPPHNJCK = DateTime.Now.Ticks;
			LoggerHelper.Info("[Dynamic World] Loading.");
			LBJMCAFFDOH(IDACBDOJFDA, CKGOMDHOBGK, NGGJIPMKALB, OJKFOHJMEOJ, NEMPLHONMDF);
			NKNEIOMHCII(NKAPEHMHMDB, KOGHONPJHDC);
			LFPEABFONNM();
			LCHEIBOFNMP();
		}
	}

	private IKNOCIGCPDI BBHDNDKLNJE(long KHKEMDLALPD)
	{
		long num = BCPJIAGNIPB();
		LinkedListNode<uint> linkedListNode = GJKIBNLLJBK.First;
		while (linkedListNode != null)
		{
			uint value = linkedListNode.Value;
			if (HLMGFOFOMCL.TryGetValue(value, out var value2))
			{
				if (KHKEMDLALPD - value2.KHHCKKJBDGL > num)
				{
					IKNOCIGCPDI result = IAFDJEGAPCB.FMKMFPKDJBJ[value];
					DFOEBHCHGIL(value);
					return result;
				}
				return null;
			}
			linkedListNode = linkedListNode.Next;
			DFOEBHCHGIL(value);
		}
		return null;
	}

	private void NJFDBKNHGFN(IKNOCIGCPDI OEOKDLCHBEC, GameObject BJNGHCLFJAL)
	{
		OEOKDLCHBEC.BJNGHCLFJAL = BJNGHCLFJAL;
		OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Instantiated;
	}

	public void OAOBOJFHLNE(uint IHCHOJFOAAJ, bool ECACABAAFDJ)
	{
		if (LNIPFIOOOAN)
		{
			JIGFEFMMCMJ.IMEHFOJFKKB.CAMDKJIOEAH(IHCHOJFOAAJ, ECACABAAFDJ);
		}
	}

	private void KHOGOMNDGLM(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Unknown opcode: 0xCD*/;
	}

	public void EMCOJAIEDJE(Vector3 PLBJLNMMDCI)
	{
		ILAENIIFGHI = true;
		PLODJDILKJM = PLBJLNMMDCI;
		JGHIKIBDKHL();
	}

	private bool GKOPICEKMKA()
	{
		long num = DateTime.Now.Ticks - JBIDECBEEII;
		long num2 = ((!LLPMJCABDED) ? 300000 : 60000);
		return num > num2;
	}

	private void DEAGFOOGAHP(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC == null)
		{
			return;
		}
		EIAOKMNMOJK fMFEGLDFNON = OEOKDLCHBEC.FMFEGLDFNON;
		if (fMFEGLDFNON == EIAOKMNMOJK.ColliderNode)
		{
			DynamicWorldSceneObject aJCECMHHPDG = OEOKDLCHBEC.AJCECMHHPDG;
			if (aJCECMHHPDG != null && OEOKDLCHBEC.IEELGIJIDAL != null && HBFMGDOMLEN(aJCECMHHPDG))
			{
				Singleton<IMMEAJFCEDG>.Instance.JDBOBCBBAIE(OEOKDLCHBEC.IEELGIJIDAL.gameObject);
			}
			KHOGOMNDGLM(OEOKDLCHBEC.PDPDNNHGBML);
		}
		else
		{
			if (OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Instantiated)
			{
				switch (fMFEGLDFNON)
				{
				case EIAOKMNMOJK.Terrain:
					FIPGNLKIBMH(OEOKDLCHBEC.AJCECMHHPDG.lightmapIndex);
					break;
				case EIAOKMNMOJK.Normal:
				case EIAOKMNMOJK.Floor:
				{
					DynamicWorldSubObject[] subObjects = OEOKDLCHBEC.AJCECMHHPDG.subObjects;
					foreach (DynamicWorldSubObject dynamicWorldSubObject in subObjects)
					{
						FIPGNLKIBMH(dynamicWorldSubObject.lightmapIndex);
					}
					break;
				}
				}
			}
			DEAGFOOGAHP(OEOKDLCHBEC.PDPDNNHGBML);
		}
		OEOKDLCHBEC.PDPDNNHGBML = null;
		OEOKDLCHBEC.IEELGIJIDAL = null;
	}

	public override void NICOKPIEMHN()
	{
		if (!HBEMINHNHFF)
		{
			return;
		}
		APIGPEMABDD = false;
		HBEMINHNHFF = false;
		JKBAEEENGOE = false;
		if (LNIPFIOOOAN)
		{
			JIGFEFMMCMJ.IMEHFOJFKKB.OONPKLNIDAK();
		}
		LNIPFIOOOAN = false;
		OMLLIAFNJAH(ENPCELIPCDE);
		ENPCELIPCDE = null;
		KLBCMLBEECL = null;
		HAACOBKDNBL.NIJCKENBIHJ();
		MAJBOPPIJIG.NIJCKENBIHJ();
		IKNOCIGCPDI[] fMKMFPKDJBJ = IAFDJEGAPCB.FMKMFPKDJBJ;
		foreach (IKNOCIGCPDI oEOKDLCHBEC in fMKMFPKDJBJ)
		{
			LBHMPCELNMH(oEOKDLCHBEC);
		}
		Queue<HKCJGGPOCBM>[] aBGJACMKEDG = ABGJACMKEDG;
		for (int i = 0; i < aBGJACMKEDG.Length; i++)
		{
			foreach (HKCJGGPOCBM item in aBGJACMKEDG[i])
			{
				BDKJCLNIFDN(item);
			}
		}
		ABGJACMKEDG = null;
		GJKIBNLLJBK.Clear();
		HLMGFOFOMCL.Clear();
		EMFIEHCPEEP.Clear();
		if (ILHLIPGFOJC != null)
		{
			for (int j = 0; j < ILHLIPGFOJC.Length; j++)
			{
				FIPGNLKIBMH(j, EFAMAGKGPHI: true);
			}
		}
		ILHLIPGFOJC = null;
		IKPJKOEHJKC = null;
		IOHIIPOBPEC = null;
		CDFMOJGEODH = null;
		FMOPFHFDGPP.Clear();
		if (PEICKEGCJHE != null)
		{
			DEAGFOOGAHP(PEICKEGCJHE);
		}
		PEICKEGCJHE = null;
		foreach (Material value in NNEFDNCFCGO.Values)
		{
			DEAGFOOGAHP(value);
		}
		NNEFDNCFCGO.Clear();
		foreach (DynamicWorldSubSceneData value2 in MNNIIOGDPIG.Values)
		{
			KHOGOMNDGLM(value2);
		}
		foreach (DynamicWorldSubSceneData item2 in KPCIAEKOFOM)
		{
			DEAGFOOGAHP(item2);
		}
		MNNIIOGDPIG.Clear();
		KPCIAEKOFOM.Clear();
		IAFDJEGAPCB = null;
		if (CBNGJINFGLF != null)
		{
			foreach (DzFogWall item3 in CBNGJINFGLF)
			{
				item3.GCOIBHGFMOC();
				KHOGOMNDGLM(item3.gameObject);
			}
		}
		CBNGJINFGLF = null;
		if (PGGNMFCPCFK != null)
		{
			DEAGFOOGAHP(PGGNMFCPCFK);
		}
		if (AFNCDAGIAPO != null)
		{
			DEAGFOOGAHP(AFNCDAGIAPO);
		}
		List<GameObject>[] dGFDCJKHBKD = DGFDCJKHBKD;
		if (dGFDCJKHBKD != null && dGFDCJKHBKD.Length != 0)
		{
			List<GameObject>[] dGFDCJKHBKD2 = DGFDCJKHBKD;
			foreach (List<GameObject> list in dGFDCJKHBKD2)
			{
				if (list == null || list.Count <= 0)
				{
					continue;
				}
				foreach (GameObject item4 in list)
				{
					KHOGOMNDGLM(item4);
				}
			}
		}
		DGFDCJKHBKD = null;
		JBKPPDMMGDO = null;
		HOOIAMKONDE = null;
		PDCFIGGCOMI.IMEHFOJFKKB.GCOIBHGFMOC();
	}

	private HKCJGGPOCBM FMOPFBEECLL()
	{
		for (int num = ABGJACMKEDG.Length - 1; num >= 0; num--)
		{
			Queue<HKCJGGPOCBM> queue = ABGJACMKEDG[num];
			while (queue.Count > 0)
			{
				HKCJGGPOCBM hKCJGGPOCBM = queue.Dequeue();
				if (CEBHOKCPBFK(hKCJGGPOCBM.OEOKDLCHBEC))
				{
					return hKCJGGPOCBM;
				}
				bool flag = hKCJGGPOCBM.OEOKDLCHBEC.PDPDNNHGBML == null;
				if (flag)
				{
					LoggerHelper.Error("[Dynamic World] GameObject asset is null! path:" + hKCJGGPOCBM.OEOKDLCHBEC.AJCECMHHPDG.assetPath);
				}
				BDKJCLNIFDN(hKCJGGPOCBM, flag);
			}
		}
		return null;
	}

	private void LBHMPCELNMH(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC == null)
		{
			return;
		}
		NOOPBJAPMDP pKLHLHFFCLD = OEOKDLCHBEC.PKLHLHFFCLD;
		if (pKLHLHFFCLD != NOOPBJAPMDP.Loaded && pKLHLHFFCLD != NOOPBJAPMDP.Instantiated)
		{
			return;
		}
		GameObject bJNGHCLFJAL = OEOKDLCHBEC.BJNGHCLFJAL;
		if (bJNGHCLFJAL != null)
		{
			if (OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.CoverArtCtrl && DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(OEOKDLCHBEC.NDMBLPNMNBL, out var FDDMBOMMIPI))
			{
				FDDMBOMMIPI.DKMBOOGOOGI.DBIHNGHNJPE(OEOKDLCHBEC.AJCECMHHPDG.coverParams.logicArtConnectID);
			}
			if (OEOKDLCHBEC.IEELGIJIDAL != null)
			{
				Singleton<IMMEAJFCEDG>.Instance.JDBOBCBBAIE(OEOKDLCHBEC.IEELGIJIDAL.gameObject);
			}
			KHOGOMNDGLM(bJNGHCLFJAL);
			OEOKDLCHBEC.BJNGHCLFJAL = null;
		}
		DEAGFOOGAHP(OEOKDLCHBEC);
		OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
		OEOKDLCHBEC.EPLCIGLPGNK = false;
	}

	private void ACHIDMDIEAL()
	{
		List<DzFogWall> cBNGJINFGLF = CBNGJINFGLF;
		if (cBNGJINFGLF == null || cBNGJINFGLF.Count <= 0)
		{
			return;
		}
		foreach (DzFogWall item in CBNGJINFGLF)
		{
			item.gameObject.SetActive(value: false);
		}
	}

	private void LBFNCAODMPL(HKCJGGPOCBM MFKMEHDOAHM)
	{
		KOPONIJKAPL.Enqueue(MFKMEHDOAHM);
	}

	private void MKJOIKMIHIF(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		oEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loading;
		DynamicWorldSceneObject aJCECMHHPDG = oEOKDLCHBEC.AJCECMHHPDG;
		GAJCAICABIB<GameObject>(aJCECMHHPDG.assetPath, OGELGHBDDGK, MFKMEHDOAHM);
	}

	protected virtual void GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		DMAIBPDOCDD.GJAFHCNKCGF?.KOPENHLFFMP<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	private T HNGMIPAOACC<T>(T PLCBPNIOECB) where T : UnityEngine.Object
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}

	protected virtual void EBKCHBPHJAJ(DynamicWorldSceneObject AJCECMHHPDG, uint BEENALNFGJN, Dictionary<int, int> BLIDOPKGHDK)
	{
		uint id = AJCECMHHPDG.id + BEENALNFGJN;
		AJCECMHHPDG.id = id;
		if (BPPMBDJCKDF(AJCECMHHPDG.lightmapIndex) && BLIDOPKGHDK.TryGetValue(AJCECMHHPDG.lightmapIndex, out var value))
		{
			AJCECMHHPDG.lightmapIndex = value;
		}
		DynamicWorldSubObject[] subObjects = AJCECMHHPDG.subObjects;
		foreach (DynamicWorldSubObject dynamicWorldSubObject in subObjects)
		{
			if (BPPMBDJCKDF(dynamicWorldSubObject.lightmapIndex) && BLIDOPKGHDK.TryGetValue(dynamicWorldSubObject.lightmapIndex, out var value2))
			{
				dynamicWorldSubObject.lightmapIndex = value2;
			}
		}
	}

	public void NDIIMENPJHD(bool IMBDBDFDNLH)
	{
		if (LNIPFIOOOAN)
		{
			JIGFEFMMCMJ.IMEHFOJFKKB.NDIIMENPJHD(IMBDBDFDNLH);
		}
	}

	protected void APFHKNALDKG()
	{
		for (int num = MAJBOPPIJIG.OCIPEFDNGOB - 1; num >= 0; num--)
		{
			uint num2 = MAJBOPPIJIG.JOKJKBCBJAG(num);
			if (!HAACOBKDNBL.IFJABGMAMOB(num2, DEKJBFKEOII))
			{
				foreach (uint item in IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)num2).PPNBPKJIDPK)
				{
					IKNOCIGCPDI oEOKDLCHBEC = IAFDJEGAPCB.FMKMFPKDJBJ[item];
					GHHCLDDNJHG(oEOKDLCHBEC);
				}
				MAJBOPPIJIG.LNCCPPNBIDH(num);
			}
		}
	}

	public void NMNCAAENCJI(float GBCDHGCNHLD)
	{
		CGDPDPKBHHK = (long)(GBCDHGCNHLD * 10000000f);
	}

	protected void MOKEKDANOFO(Vector3 OGLFKDNGCMG, bool IDNAGNLBKHM = false)
	{
		if (!IDNAGNLBKHM)
		{
			HAACOBKDNBL.NIJCKENBIHJ();
		}
		Vector3 fBKIJEMJCAJ = IAFDJEGAPCB.DBEFJPLGBJH;
		int num = -1;
		Vector2Int vector2Int = new Vector2Int(int.MaxValue, int.MaxValue);
		foreach (uint item in IAFDJEGAPCB.DFHDOHCHCBG)
		{
			JPDFAHJLJFM jPDFAHJLJFM = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)item);
			int jJDBINEHHEK = jPDFAHJLJFM.JJDBINEHHEK;
			float mICLJJNHJEA = jPDFAHJLJFM.MICLJJNHJEA;
			if (jJDBINEHHEK != num)
			{
				num = jJDBINEHHEK;
				Vector2Int cPOLMMPMDHC = PFDENEPPBLL[jJDBINEHHEK];
				vector2Int = JLLGOGJKIAP(OGLFKDNGCMG, fBKIJEMJCAJ, cPOLMMPMDHC, mICLJJNHJEA);
			}
			int num2 = Mathf.Abs(vector2Int.x - jPDFAHJLJFM.MBGNAOPMGKG);
			int num3 = Mathf.Abs(vector2Int.y - jPDFAHJLJFM.EDKFLBJHOEB);
			if (num2 <= 1 && num3 <= 1 && (!IDNAGNLBKHM || !HAACOBKDNBL.IFJABGMAMOB(item)))
			{
				HAACOBKDNBL.LDLOOKIHCMO(item);
			}
		}
	}

	private bool LPBMCFJHPOB(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (!(OEOKDLCHBEC.PDPDNNHGBML != null))
		{
			return OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode;
		}
		return true;
	}

	private void FFCIMDPHFLI(string[] CKGOMDHOBGK, Dictionary<string, DynamicWorldSubSceneData> EPEMDHPKDBB, Dictionary<string, List<int>> GOBBLGDLMFG)
	{
		for (int i = 0; i < CKGOMDHOBGK.Length; i++)
		{
			string key = CKGOMDHOBGK[i];
			DynamicWorldSubSceneData dynamicWorldSubSceneData = EPEMDHPKDBB.get_Item(key);
			uint[] artNodeIds = dynamicWorldSubSceneData.artNodeIds;
			if (artNodeIds == null || artNodeIds.Length == 0)
			{
				continue;
			}
			string name = dynamicWorldSubSceneData.sceneObjects[dynamicWorldSubSceneData.artNodeIds[0]].name;
			string text = "/" + name;
			List<int> list = HOOIAMKONDE.get_Item(key);
			int num = 0;
			if (list != null && list.Count > 0)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j) == i)
					{
						num = j;
						break;
					}
				}
			}
			string text2 = ((num > 0) ? $"{name}_{num}" : name);
			string newValue = "/" + text2;
			uint[] artNodeIds2 = dynamicWorldSubSceneData.artNodeIds;
			foreach (uint num2 in artNodeIds2)
			{
				DynamicWorldSceneObject dynamicWorldSceneObject = dynamicWorldSubSceneData.sceneObjects[num2];
				string hMJBFGGCMLI = ((num > 0) ? dynamicWorldSceneObject.hierarchyPath.Replace(text, newValue) : dynamicWorldSceneObject.hierarchyPath);
				Transform transform = BNJAAPHKMFI(hMJBFGGCMLI, OAPGLONEPEF: true);
				if (transform != null)
				{
					if (LMHEGDMDFIO(dynamicWorldSceneObject.hierarchyPath))
					{
						GameObject gameObject = DLGIAKNOIHA(dynamicWorldSceneObject, transform);
						gameObject.name = text2;
						DGFDCJKHBKD[i]?.Add(gameObject);
						JBKPPDMMGDO[i] = text;
					}
					else
					{
						DLGIAKNOIHA(dynamicWorldSceneObject, transform);
					}
				}
			}
		}
	}

	private void KIPPDHDAOHE()
	{
		if (!(PGGNMFCPCFK == null))
		{
			return;
		}
		PGGNMFCPCFK = EOOJPPCBNLE<GameObject>("Assets/ConfigPrefab/Darkzone/FogWall/FogWall.prefab");
		if (PGGNMFCPCFK != null)
		{
			CBNGJINFGLF = new List<DzFogWall>(IKJFHHPCPHE);
			for (int i = 0; i < IKJFHHPCPHE; i++)
			{
				GameObject gameObject = HNGMIPAOACC(PGGNMFCPCFK);
				DzFogWall component = gameObject.GetComponent<DzFogWall>();
				if (component != null)
				{
					gameObject.SetActive(value: false);
					CBNGJINFGLF.Add(component);
					component.NIDCEEDEBIH();
				}
			}
		}
		else
		{
			LoggerHelper.Error("[Dynamic World] File not exist! Assets/ConfigPrefab/Darkzone/FogWall/FogWall.prefab");
		}
	}

	protected void LCHEIBOFNMP()
	{
		Vector3 oGLFKDNGCMG = HNGMNJAEIEH();
		using IEnumerator<uint> enumerator = HAACOBKDNBL.GGGLCIHLBOA();
		while (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			if (!MAJBOPPIJIG.IFJABGMAMOB(current, DEKJBFKEOII))
			{
				MAJBOPPIJIG.LDLOOKIHCMO(current);
			}
			JPDFAHJLJFM jPDFAHJLJFM = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)current);
			foreach (uint item in jPDFAHJLJFM.PPNBPKJIDPK)
			{
				IKNOCIGCPDI iKNOCIGCPDI = IAFDJEGAPCB.FMKMFPKDJBJ[item];
				DynamicWorldSceneObject aJCECMHHPDG = iKNOCIGCPDI.AJCECMHHPDG;
				if (iKNOCIGCPDI.FMFEGLDFNON == EIAOKMNMOJK.CoverArtCtrl && DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(iKNOCIGCPDI.NDMBLPNMNBL, out var FDDMBOMMIPI) && FDDMBOMMIPI.DKMBOOGOOGI.HFGANNAJIOJ(aJCECMHHPDG.coverParams.logicArtConnectID))
				{
					continue;
				}
				if (!JGHJELEKCBD(oGLFKDNGCMG, iKNOCIGCPDI))
				{
					switch (iKNOCIGCPDI.PKLHLHFFCLD)
					{
					case NOOPBJAPMDP.WaitForLoading:
						iKNOCIGCPDI.PKLHLHFFCLD = NOOPBJAPMDP.None;
						break;
					case NOOPBJAPMDP.Loading:
					case NOOPBJAPMDP.Loaded:
					case NOOPBJAPMDP.Instantiated:
						GHHCLDDNJHG(iKNOCIGCPDI);
						break;
					}
					continue;
				}
				if (iKNOCIGCPDI.EPLCIGLPGNK)
				{
					iKNOCIGCPDI.EPLCIGLPGNK = false;
					DFOEBHCHGIL(iKNOCIGCPDI.IHCHOJFOAAJ);
					switch (iKNOCIGCPDI.PKLHLHFFCLD)
					{
					case NOOPBJAPMDP.Loaded:
					{
						HKCJGGPOCBM hKCJGGPOCBM = CHJPPFCFKII.JCOAMEFCCJG();
						hKCJGGPOCBM.OFEAMDIDEMG = jPDFAHJLJFM.JJDBINEHHEK;
						hKCJGGPOCBM.OEOKDLCHBEC = iKNOCIGCPDI;
						LPIGDEPLAHA(hKCJGGPOCBM);
						break;
					}
					}
				}
				if (iKNOCIGCPDI.PKLHLHFFCLD == NOOPBJAPMDP.None)
				{
					HKCJGGPOCBM hKCJGGPOCBM2 = CHJPPFCFKII.JCOAMEFCCJG();
					hKCJGGPOCBM2.OFEAMDIDEMG = jPDFAHJLJFM.JJDBINEHHEK;
					hKCJGGPOCBM2.OEOKDLCHBEC = iKNOCIGCPDI;
					if (hKCJGGPOCBM2.OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode)
					{
						iKNOCIGCPDI.PKLHLHFFCLD = NOOPBJAPMDP.Loaded;
						LPIGDEPLAHA(hKCJGGPOCBM2);
					}
					else
					{
						iKNOCIGCPDI.PKLHLHFFCLD = NOOPBJAPMDP.WaitForLoading;
						LBFNCAODMPL(hKCJGGPOCBM2);
					}
					if (!LLPMJCABDED)
					{
						PPPFIPPLDAH++;
					}
				}
			}
		}
	}

	public List<GameObject> IJHHPDJPFHG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0)
		{
			List<GameObject>[] dGFDCJKHBKD = DGFDCJKHBKD;
			if (dGFDCJKHBKD != null && dGFDCJKHBKD.Length > JFDBEBMJNEE)
			{
				return DGFDCJKHBKD[JFDBEBMJNEE];
			}
		}
		return null;
	}

	private void OGELGHBDDGK(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			if (APIGPEMABDD)
			{
				HKCJGGPOCBM hKCJGGPOCBM = LCHDHKPOFMB as HKCJGGPOCBM;
				IKNOCIGCPDI oEOKDLCHBEC = hKCJGGPOCBM.OEOKDLCHBEC;
				oEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loaded;
				oEOKDLCHBEC.PDPDNNHGBML = BPNAMLNEDMJ;
				LPIGDEPLAHA(hKCJGGPOCBM);
			}
			else
			{
				(LCHDHKPOFMB as HKCJGGPOCBM).OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
				DEAGFOOGAHP(BPNAMLNEDMJ);
			}
		}
		else
		{
			DKNMLGIJDDG++;
			LoggerHelper.Error("Load scene object asset failed! Path: " + LJOKKHADJFE);
		}
	}

	public void PEFFIGJFCOC(Rect MEJAOOLKOLC)
	{
		LCLGKELMBHF(MEJAOOLKOLC);
	}

	[IteratorStateMachine(typeof(AKBBFEJOING))]
	private IEnumerator BDPFLEGLEPK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AKBBFEJOING(0)
		{
			_003C_003E4__this = this
		};
	}

	public void BDHNNFEOILM(Action<float> JJKNCOLEFOO)
	{
		KLBCMLBEECL -= JJKNCOLEFOO;
	}

	[CompilerGenerated]
	private int GBIKCILHCLA(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		JPDFAHJLJFM jPDFAHJLJFM = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)ACCGGGPIHAM);
		JPDFAHJLJFM jPDFAHJLJFM2 = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)FMDHHEJLPML);
		if (jPDFAHJLJFM.JJDBINEHHEK <= jPDFAHJLJFM2.JJDBINEHHEK)
		{
			return 1;
		}
		return -1;
	}

	private void JKAICEGGKPB(Dictionary<string, DynamicWorldSubSceneData> EPEMDHPKDBB, out float GCLJEELFPFC)
	{
		uint num = 0u;
		GCLJEELFPFC = float.MinValue;
		DynamicWorldLightingData aJNKAABOAIP = IAFDJEGAPCB.AJNKAABOAIP;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (DynamicWorldSubSceneData value in EPEMDHPKDBB.Values)
		{
			string[] lightmapsPath = value.lightingData.lightmapsPath;
			for (int i = 0; i < lightmapsPath.Length; i++)
			{
				string text = lightmapsPath[i];
				if (dictionary.ContainsKey(i))
				{
					continue;
				}
				for (int j = 0; j < aJNKAABOAIP.lightmapsPath.Length; j++)
				{
					string text2 = aJNKAABOAIP.lightmapsPath[j];
					if (text == text2)
					{
						dictionary.Add(i, j);
					}
				}
			}
			DynamicWorldSceneObject[] sceneObjects = value.sceneObjects;
			foreach (DynamicWorldSceneObject dynamicWorldSceneObject in sceneObjects)
			{
				EBKCHBPHJAJ(dynamicWorldSceneObject, num, dictionary);
				GCLJEELFPFC = Mathf.Max(dynamicWorldSceneObject.loadingDistance, GCLJEELFPFC);
			}
			num += (uint)value.sceneObjects.Length;
			dictionary.Clear();
		}
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		LCLGKELMBHF(BLBAOLKJKLI.GJHNCCFKFKC);
	}

	private void BDKJCLNIFDN(HKCJGGPOCBM MFKMEHDOAHM, bool JJBNLNLGIHJ = false)
	{
		if (MFKMEHDOAHM != null)
		{
			if (JJBNLNLGIHJ)
			{
				GHHCLDDNJHG(MFKMEHDOAHM.OEOKDLCHBEC);
			}
			MFKMEHDOAHM.GGMBBFPLMHH();
			CHJPPFCFKII.HCCMAMLINFC(MFKMEHDOAHM);
			DKNMLGIJDDG++;
		}
	}

	private bool IECKAILGAKP(int CLHNCJEBHKA)
	{
		if (CLHNCJEBHKA < FMOPFHFDGPP.Count)
		{
			FMOPFHFDGPP.get_Item(CLHNCJEBHKA)++;
			return true;
		}
		return false;
	}

	protected virtual T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		NNIHACENKBK nNIHACENKBK = DMAIBPDOCDD.GJAFHCNKCGF;
		if (nNIHACENKBK == null)
		{
			return null;
		}
		return nNIHACENKBK.EOOJPPCBNLE<T>(LJOKKHADJFE);
	}

	private void GMHFHBKNDKN()
	{
	}

	private void LEIKKGAPPNM()
	{
		if (!LHIDMENLKPN || !(IDIFDAKBCOE != null))
		{
			return;
		}
		List<DzFogWall> cBNGJINFGLF = CBNGJINFGLF;
		if (cBNGJINFGLF == null || cBNGJINFGLF.Count <= 0)
		{
			return;
		}
		Vector3 position = IDIFDAKBCOE.transform.position;
		Vector2 center = MOLOEFIHDEK.center;
		Vector2 vector = new Vector2(position.x, position.z) - center;
		for (int i = 1; i < CBNGJINFGLF.Count; i++)
		{
			DzFogWall dzFogWall = CBNGJINFGLF.get_Item(i);
			Vector3 localScale = dzFogWall.transform.localScale;
			Material[] array = dzFogWall.NIDCEEDEBIH();
			if (array == null || array.Length != 4)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				Material material = array[j];
				if (material != null)
				{
					Color jKAJGJNGHFH = JKAJGJNGHFH;
					float a = jKAJGJNGHFH.a;
					float a2 = 1f;
					if (j == 0)
					{
						a2 = vector.x + localScale.x / 2f;
					}
					if (j == 1)
					{
						a2 = localScale.x / 2f - vector.x;
					}
					if (j == 2)
					{
						a2 = localScale.z / 2f - vector.y;
					}
					if (j == 3)
					{
						a2 = vector.y + localScale.z / 2f;
					}
					a = Mathf.Lerp(0f, 1f, Mathf.Min(a2, JDDJOPEBPAN) / JDDJOPEBPAN);
					jKAJGJNGHFH.a = a;
					material.SetColor("_TintColor", jKAJGJNGHFH);
				}
			}
		}
	}

	private bool JADJOMIJDKI(DynamicWorldSceneObject AJCECMHHPDG)
	{
		if (AJCECMHHPDG.layer != (int)KADPELEIJMG)
		{
			return AJCECMHHPDG.layer == (int)EPIMNDFOBJG;
		}
		return true;
	}

	protected virtual bool JGHJELEKCBD(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC)
	{
		Bounds bounds = OEOKDLCHBEC.AJCECMHHPDG.bounds;
		OGLFKDNGCMG.y = bounds.center.y;
		bounds.center += OEOKDLCHBEC.NGGJIPMKALB;
		bool flag = false;
		if (LHIDMENLKPN)
		{
			bool flag2 = new Rect(bounds.min.x, bounds.min.z, bounds.size.x, bounds.size.z).Overlaps(MOLOEFIHDEK);
			flag = ((OEOKDLCHBEC.FMFEGLDFNON != EIAOKMNMOJK.DynamicDeport) ? (flag2 || bounds.SqrDistance(new Vector3(MOLOEFIHDEK.center.x, 0f, MOLOEFIHDEK.center.y)) < HOFJMDHGEBJ) : (OEOKDLCHBEC.OFDOEOHMLMF & flag2));
		}
		else
		{
			flag = bounds.Contains(OGLFKDNGCMG) || bounds.SqrDistance(OGLFKDNGCMG) < HOFJMDHGEBJ;
			if (ILAENIIFGHI)
			{
				Vector3 pLODJDILKJM = PLODJDILKJM;
				pLODJDILKJM.y = bounds.center.y;
				flag |= bounds.Contains(pLODJDILKJM) || bounds.SqrDistance(pLODJDILKJM) < HOFJMDHGEBJ;
			}
		}
		return flag;
	}

	[CompilerGenerated]
	private void PFGFMJKEKKN(string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE)
	{
		if (BPHHALPPCME != null)
		{
			if (APIGPEMABDD)
			{
				AFNCDAGIAPO = BPHHALPPCME as LightProbes;
				LightmapSettings.lightProbes = AFNCDAGIAPO;
			}
			else
			{
				DEAGFOOGAHP(AFNCDAGIAPO);
			}
		}
	}

	private void PFHMHDLAMFO(string[] CKGOMDHOBGK, Vector3[] NGGJIPMKALB, Dictionary<string, DynamicWorldSubSceneData> EPEMDHPKDBB)
	{
		Bounds dFADCJIPDON = default;
		for (int i = 0; i < CKGOMDHOBGK.Length; i++)
		{
			Bounds sceneBounds = EPEMDHPKDBB.get_Item(CKGOMDHOBGK[i]).sceneBounds;
			sceneBounds.center += NGGJIPMKALB[i];
			if (i == 0)
			{
				dFADCJIPDON = sceneBounds;
			}
			else
			{
				dFADCJIPDON.Encapsulate(sceneBounds);
			}
		}
		dFADCJIPDON.Expand(10f);
		IAFDJEGAPCB.DFADCJIPDON = dFADCJIPDON;
	}

	private void LDOJDBNDACC(uint IDACBDOJFDA, Dictionary<string, DynamicWorldSubSceneData> EPEMDHPKDBB)
	{
		DynamicWorldLightingData aJNKAABOAIP = IAFDJEGAPCB.AJNKAABOAIP;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (DynamicWorldSubSceneData value in EPEMDHPKDBB.Values)
		{
			DynamicWorldLightingData lightingData = value.lightingData;
			for (int i = 0; i < lightingData.lightmapsPath.Length; i++)
			{
				string item = lightingData.lightmapsPath[i];
				string item2 = lightingData.shadowmaskPath[i];
				if (!list.Contains(item))
				{
					list.Add(item);
					list2.Add(item2);
				}
			}
		}
		aJNKAABOAIP.lightmapsPath = list.ToArray();
		aJNKAABOAIP.shadowmaskPath = list2.ToArray();
		string text = string.Format("{0}/{1}.asset", "Assets/ConfigPrefab/Darkzone/LevelLightProbeData", IDACBDOJFDA);
		if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text))
		{
			LoggerHelper.Info("[Dynamic World] Light probe asset not exists:" + text);
			return;
		}
		GAJCAICABIB<LightProbes>(text, (string ILNNHDBMNMF, UnityEngine.Object BPHHALPPCME, object KBPOAHCNKOE) =>
		{
			if (BPHHALPPCME != null)
			{
				if (APIGPEMABDD)
				{
					AFNCDAGIAPO = BPHHALPPCME as LightProbes;
					LightmapSettings.lightProbes = AFNCDAGIAPO;
				}
				else
				{
					DEAGFOOGAHP(AFNCDAGIAPO);
				}
			}
		});
	}

	protected virtual Coroutine IKHAPCFFJFC(IEnumerator EEPBANFOHEC)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ > 8)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ < 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ != /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0014: Unknown opcode: 0xE9*/;
	}

	public virtual void LCLGKELMBHF(Rect MEJAOOLKOLC)
	{
		JKBAEEENGOE = false;
		LHIDMENLKPN = true;
		MOLOEFIHDEK = MEJAOOLKOLC;
		NKHHAOFACFD(MEJAOOLKOLC.Expand(LEBNFCGOCKL));
		ANCGCOHBNLA(MEJAOOLKOLC.Expand(LEBNFCGOCKL));
		LCHEIBOFNMP();
		APFHKNALDKG();
		PDCFIGGCOMI.IMEHFOJFKKB.NMBHDNFJGPC(DOPNDNCHIAB: false);
	}

	private bool DBNHGJIGFKF(int CLHNCJEBHKA)
	{
		if (CLHNCJEBHKA < FMOPFHFDGPP.Count && FMOPFHFDGPP.get_Item(CLHNCJEBHKA) > 0)
		{
			FMOPFHFDGPP.get_Item(CLHNCJEBHKA)--;
			return true;
		}
		return false;
	}

	public void PMIFEKHMPAD(Action<float> JJKNCOLEFOO)
	{
		KLBCMLBEECL += JJKNCOLEFOO;
	}

	private bool BPPMBDJCKDF(int CLHNCJEBHKA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0002: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xCC*/;
	}

	private GameObject HNGMIPAOACC(GameObject PLCBPNIOECB, Transform NMMILDIJDLE, bool DEOFNMNBAKN)
	{
		if (PLCBPNIOECB == null)
		{
			return null;
		}
		return UnityEngine.Object.Instantiate(PLCBPNIOECB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public void ANCGCOHBNLA(Rect MEJAOOLKOLC)
	{
		HAACOBKDNBL.NIJCKENBIHJ();
		foreach (JPDFAHJLJFM item in IAFDJEGAPCB.HBCJPILKCEA)
		{
			float mICLJJNHJEA = item.MICLJJNHJEA;
			float num = item.MICLJJNHJEA / 2f;
			Vector2 position = new Vector2(item.OPADFCOKLIM.x - num, item.OPADFCOKLIM.z - num);
			if (new Rect(position, new Vector2(mICLJJNHJEA, mICLJJNHJEA)).Overlaps(MEJAOOLKOLC))
			{
				HAACOBKDNBL.LDLOOKIHCMO(item.IHCHOJFOAAJ);
			}
		}
	}

	private bool CEBHOKCPBFK(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (!OEOKDLCHBEC.EPLCIGLPGNK && OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Loaded)
		{
			return LPBMCFJHPOB(OEOKDLCHBEC);
		}
		return false;
	}

	public void MCMDJIIFCHC(float IMBDBDFDNLH)
	{
		MPBLPOGKIMH = IMBDBDFDNLH;
	}

	private bool HBFMGDOMLEN(DynamicWorldSceneObject AJCECMHHPDG)
	{
		string tag = AJCECMHHPDG.tag;
		if (AJCECMHHPDG.layer == (int)MEMNBOEEDNJ)
		{
			if (!(tag == GLCDLKFJHIN))
			{
				return tag == HJLEAJNGCAM;
			}
			return true;
		}
		return false;
	}

	public void KCPJIFKFMGE()
	{
		ILAENIIFGHI = false;
		JGHIKIBDKHL();
	}

	private void FJKLBGEEDPC(float GCLJEELFPFC)
	{
		Bounds dFADCJIPDON = IAFDJEGAPCB.DFADCJIPDON;
		Vector3 vector = IAFDJEGAPCB.DBEFJPLGBJH;
		float num = Mathf.Max(dFADCJIPDON.size.x, dFADCJIPDON.size.z);
		float num2 = 64f;
		GCLJEELFPFC = Mathf.Min(GCLJEELFPFC, num);
		float num3 = num2 * (float)(int)(GCLJEELFPFC / num2);
		if (GCLJEELFPFC > num3)
		{
			num3 += num2;
		}
		List<float> list = new List<float>();
		for (float num4 = 8f; num4 <= num3; num4 = ((!(num4 < num2)) ? (num4 + num2) : (num4 * 2f)))
		{
			list.Add(num4);
		}
		IAFDJEGAPCB.AKFLPIPOLAJ = list;
		List<JPDFAHJLJFM[]> list2 = new List<JPDFAHJLJFM[]>();
		ABGJACMKEDG = new Queue<HKCJGGPOCBM>[list.Count];
		PFDENEPPBLL = new Vector2Int[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			float num5 = list.get_Item(i);
			int num6 = 1 + Mathf.CeilToInt((num - num5) / 2f / num5) * 2;
			int num7 = num6;
			PFDENEPPBLL[i] = new Vector2Int(num6, num7);
			list2.Add(new JPDFAHJLJFM[num6 * num7]);
			ABGJACMKEDG[i] = new Queue<HKCJGGPOCBM>();
		}
		uint num8 = 0u;
		IAFDJEGAPCB.HBCJPILKCEA = new List<JPDFAHJLJFM>();
		IAFDJEGAPCB.DFHDOHCHCBG = new List<uint>();
		IKNOCIGCPDI[] fMKMFPKDJBJ = IAFDJEGAPCB.FMKMFPKDJBJ;
		foreach (IKNOCIGCPDI iKNOCIGCPDI in fMKMFPKDJBJ)
		{
			DynamicWorldSceneObject aJCECMHHPDG = iKNOCIGCPDI.AJCECMHHPDG;
			float num9 = 1f;
			float loadingDistance = aJCECMHHPDG.loadingDistance;
			int num10 = 0;
			for (int k = 0; k < list.Count; k++)
			{
				float num11 = (num9 = list.get_Item(k));
				num10 = k;
				if (num11 > loadingDistance)
				{
					break;
				}
			}
			Vector3 vector2 = aJCECMHHPDG.bounds.center + iKNOCIGCPDI.NGGJIPMKALB;
			Vector2Int vector2Int = PFDENEPPBLL[num10];
			int x = vector2Int.x;
			int y = vector2Int.y;
			Vector3 vector3 = new Vector3((float)(-y) / 2f * num9 + vector.x, 0f, (float)(-x) / 2f * num9 + vector.z);
			int num12 = (int)((vector2.z - vector3.z) / num9);
			int num13 = (int)((vector2.x - vector3.x) / num9);
			int num14 = num12 * y + num13;
			JPDFAHJLJFM[] array = list2.get_Item(num10);
			if (num14 < array.Length)
			{
				JPDFAHJLJFM jPDFAHJLJFM = array[num14];
				if (jPDFAHJLJFM == null)
				{
					jPDFAHJLJFM = (array[num14] = new JPDFAHJLJFM
					{
						IHCHOJFOAAJ = num8++,
						OPADFCOKLIM = new Vector3(vector3.x + ((float)num13 + 0.5f) * num9, 0f, vector3.z + ((float)num12 + 0.5f) * num9),
						JJDBINEHHEK = num10,
						MICLJJNHJEA = num9,
						MBGNAOPMGKG = num12,
						EDKFLBJHOEB = num13
					});
					IAFDJEGAPCB.HBCJPILKCEA.Add(jPDFAHJLJFM);
					IAFDJEGAPCB.DFHDOHCHCBG.Add(jPDFAHJLJFM.IHCHOJFOAAJ);
				}
				jPDFAHJLJFM.PPNBPKJIDPK.Add(iKNOCIGCPDI.IHCHOJFOAAJ);
				if (JADJOMIJDKI(iKNOCIGCPDI.AJCECMHHPDG) && !FOEJJHKAAAF.IFJABGMAMOB(jPDFAHJLJFM.IHCHOJFOAAJ, DEKJBFKEOII))
				{
					FOEJJHKAAAF.LDLOOKIHCMO(jPDFAHJLJFM.IHCHOJFOAAJ);
				}
			}
			else
			{
				LoggerHelper.Error($"物体包围盒位置超出范围，Object Center：{vector2} Scene Bounds: {dFADCJIPDON}");
			}
		}
		IAFDJEGAPCB.DFHDOHCHCBG.Sort((uint ACCGGGPIHAM, uint FMDHHEJLPML) =>
		{
			JPDFAHJLJFM jPDFAHJLJFM2 = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)ACCGGGPIHAM);
			JPDFAHJLJFM jPDFAHJLJFM3 = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)FMDHHEJLPML);
			return (jPDFAHJLJFM2.JJDBINEHHEK <= jPDFAHJLJFM3.JJDBINEHHEK) ? 1 : (-1);
		});
	}

	protected virtual long BCPJIAGNIPB()
	{
		if (!LHIDMENLKPN)
		{
			return CGDPDPKBHHK;
		}
		return 0L;
	}

	private Vector2Int JLLGOGJKIAP(Vector3 OGLFKDNGCMG, Vector3 FBKIJEMJCAJ, Vector2Int CPOLMMPMDHC, float PCLNDLHAMKN)
	{
		int x = CPOLMMPMDHC.x;
		int y = CPOLMMPMDHC.y;
		Vector3 vector = new Vector3((float)(-y) / 2f * PCLNDLHAMKN + FBKIJEMJCAJ.x, 0f, (float)(-x) / 2f * PCLNDLHAMKN + FBKIJEMJCAJ.z);
		return new Vector2Int((int)((OGLFKDNGCMG.z - vector.z) / PCLNDLHAMKN), (int)((OGLFKDNGCMG.x - vector.x) / PCLNDLHAMKN));
	}

	public void LFPEABFONNM()
	{
		Vector3 oGLFKDNGCMG = HNGMNJAEIEH();
		Vector3 fBKIJEMJCAJ = IAFDJEGAPCB.DBEFJPLGBJH;
		int num = -1;
		Vector2Int vector2Int = new Vector2Int(int.MaxValue, int.MaxValue);
		foreach (uint item in IAFDJEGAPCB.DFHDOHCHCBG)
		{
			JPDFAHJLJFM jPDFAHJLJFM = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)item);
			int jJDBINEHHEK = jPDFAHJLJFM.JJDBINEHHEK;
			float mICLJJNHJEA = jPDFAHJLJFM.MICLJJNHJEA;
			if (jJDBINEHHEK != num)
			{
				num = jJDBINEHHEK;
				Vector2Int cPOLMMPMDHC = PFDENEPPBLL[jJDBINEHHEK];
				vector2Int = JLLGOGJKIAP(oGLFKDNGCMG, fBKIJEMJCAJ, cPOLMMPMDHC, mICLJJNHJEA);
			}
			int num2 = Mathf.Abs(vector2Int.x - jPDFAHJLJFM.MBGNAOPMGKG);
			int num3 = Mathf.Abs(vector2Int.y - jPDFAHJLJFM.EDKFLBJHOEB);
			if (num2 == 0 && num3 == 0)
			{
				HAACOBKDNBL.LDLOOKIHCMO(item);
			}
		}
		using IEnumerator<uint> enumerator2 = FOEJJHKAAAF.GGGLCIHLBOA();
		while (enumerator2.MoveNext())
		{
			uint current2 = enumerator2.Current;
			if (!HAACOBKDNBL.IFJABGMAMOB(current2, DEKJBFKEOII))
			{
				HAACOBKDNBL.LDLOOKIHCMO(current2);
			}
		}
	}

	private void DHGKACLELPN(Vector3 OPADFCOKLIM)
	{
		if (ILHLIPGFOJC == null || IKPJKOEHJKC == null)
		{
			return;
		}
		IKNOCIGCPDI iKNOCIGCPDI = null;
		foreach (uint item in KFDHJMAGGJA)
		{
			IKNOCIGCPDI iKNOCIGCPDI2 = IAFDJEGAPCB.FMKMFPKDJBJ[item];
			Bounds bounds = iKNOCIGCPDI2.AJCECMHHPDG.bounds;
			OPADFCOKLIM.y = bounds.center.y;
			int lightmapIndex = iKNOCIGCPDI2.AJCECMHHPDG.lightmapIndex;
			Texture2D texture2D = null;
			Texture2D texture2D2 = null;
			if (BPPMBDJCKDF(lightmapIndex) && lightmapIndex < ILHLIPGFOJC.Length)
			{
				texture2D = ILHLIPGFOJC[lightmapIndex];
				texture2D2 = IKPJKOEHJKC[lightmapIndex];
			}
			if (texture2D != null && texture2D2 != null)
			{
				if (iKNOCIGCPDI == null && bounds.Contains(OPADFCOKLIM))
				{
					iKNOCIGCPDI = iKNOCIGCPDI2;
					texture2D.requestedMipmapLevel = 0;
					texture2D2.requestedMipmapLevel = 0;
				}
				else if (iKNOCIGCPDI == null || iKNOCIGCPDI.AJCECMHHPDG.lightmapIndex != lightmapIndex)
				{
					texture2D.requestedMipmapLevel = 1;
					texture2D2.requestedMipmapLevel = 1;
				}
			}
		}
	}

	private void NJJGDNKCAML()
	{
		if (!APIGPEMABDD || LLPMJCABDED)
		{
			return;
		}
		try
		{
			if (PPPFIPPLDAH > 0)
			{
				KLBCMLBEECL?.Invoke(Mathf.Clamp01((float)DKNMLGIJDDG / (float)PPPFIPPLDAH));
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.Message);
		}
		if (PPPFIPPLDAH > 0)
		{
			long num = (DateTime.Now.Ticks - PPKHPPHNJCK) / 10000000;
			bool flag = num > 20;
			if (flag)
			{
				KLBCMLBEECL?.Invoke(1f);
				LoggerHelper.Info("[Dynamic World] Initializing timeout!");
			}
			if ((DKNMLGIJDDG >= PPPFIPPLDAH) | flag)
			{
				LoggerHelper.Info($"[Dynamic World] Load finished. Time consuming: {num}. Loaded jobs: {DKNMLGIJDDG}/{PPPFIPPLDAH}");
				DKNMLGIJDDG = 0;
				PPPFIPPLDAH = 0;
				LLPMJCABDED = true;
				PPKHPPHNJCK = 0L;
				JKBAEEENGOE = true;
			}
		}
	}

	private bool OCNFLODLIEG(IKNOCIGCPDI OEOKDLCHBEC)
	{
		return OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.WaitForLoading;
	}

	private bool FIPGNLKIBMH(int CLHNCJEBHKA, bool EFAMAGKGPHI = false)
	{
		if (!BPPMBDJCKDF(CLHNCJEBHKA))
		{
			return false;
		}
		if (IAFDJEGAPCB.AJNKAABOAIP == null || ILHLIPGFOJC == null || CLHNCJEBHKA >= ILHLIPGFOJC.Length)
		{
			LoggerHelper.Error("Lighting data is null!");
			return false;
		}
		if (!EFAMAGKGPHI)
		{
			DBNHGJIGFKF(CLHNCJEBHKA);
		}
		if ((FMOPFHFDGPP.get_Item(CLHNCJEBHKA) <= 0 && ILHLIPGFOJC[CLHNCJEBHKA] != null) | EFAMAGKGPHI)
		{
			LightmapData lightmapData = IOHIIPOBPEC[CLHNCJEBHKA];
			LightmapData lightmapData2 = IOHIIPOBPEC[0];
			if (lightmapData2.lightmapColor == null || (lightmapData2.lightmapColor != null && lightmapData2.lightmapColor == lightmapData.lightmapColor))
			{
				for (int i = 1; i < IOHIIPOBPEC.Length; i++)
				{
					if (i != CLHNCJEBHKA)
					{
						LightmapData lightmapData3 = IOHIIPOBPEC[i];
						if (lightmapData3.lightmapColor != null || lightmapData3.lightmapDir != null)
						{
							IOHIIPOBPEC[0].lightmapColor = lightmapData3.lightmapColor;
							IOHIIPOBPEC[0].lightmapDir = lightmapData3.lightmapDir;
							IOHIIPOBPEC[0].shadowMask = lightmapData3.shadowMask;
						}
					}
				}
			}
			lightmapData.lightmapColor = null;
			lightmapData.lightmapDir = null;
			lightmapData.shadowMask = null;
			LightmapSettings.lightmaps = IOHIIPOBPEC;
			DEAGFOOGAHP(ILHLIPGFOJC[CLHNCJEBHKA]);
			DEAGFOOGAHP(IKPJKOEHJKC[CLHNCJEBHKA]);
			ILHLIPGFOJC[CLHNCJEBHKA] = null;
			IKPJKOEHJKC[CLHNCJEBHKA] = null;
			CDFMOJGEODH[CLHNCJEBHKA] = false;
		}
		return true;
	}

	public void LIAKFMBLCDK()
	{
		if (null == DzDynamicLoaderDebug._ins)
		{
			return;
		}
		uint debugLevel = DzDynamicLoaderDebug._ins.debugLevel;
		foreach (JPDFAHJLJFM item in IAFDJEGAPCB.HBCJPILKCEA)
		{
			if (item.JJDBINEHHEK == debugLevel)
			{
				Gizmos.color = Color.white;
				Gizmos.DrawWireCube(item.OPADFCOKLIM, new Vector3(item.MICLJJNHJEA, item.MICLJJNHJEA, item.MICLJJNHJEA));
			}
		}
		using (IEnumerator<uint> enumerator2 = MAJBOPPIJIG.GGGLCIHLBOA())
		{
			while (enumerator2.MoveNext())
			{
				uint current2 = enumerator2.Current;
				JPDFAHJLJFM jPDFAHJLJFM = IAFDJEGAPCB.HBCJPILKCEA.get_Item((int)current2);
				if (jPDFAHJLJFM.JJDBINEHHEK == debugLevel)
				{
					Gizmos.color = Color.cyan;
					Gizmos.DrawWireCube(jPDFAHJLJFM.OPADFCOKLIM, new Vector3(jPDFAHJLJFM.MICLJJNHJEA, jPDFAHJLJFM.MICLJJNHJEA, jPDFAHJLJFM.MICLJJNHJEA));
				}
			}
		}
		Gizmos.color = Color.red;
		Vector3 vector = HNGMNJAEIEH();
		Vector2Int vector2Int = PFDENEPPBLL[debugLevel];
		int x = vector2Int.x;
		int y = vector2Int.y;
		float num = IAFDJEGAPCB.AKFLPIPOLAJ.get_Item((int)debugLevel);
		Vector3 vector2 = IAFDJEGAPCB.DBEFJPLGBJH;
		Vector3 vector3 = new Vector3((float)(-y) / 2f * num + vector2.x, 0f, (float)(-x) / 2f * num + vector2.z);
		int num2 = (int)((vector.z - vector3.z) / num);
		int num3 = (int)((vector.x - vector3.x) / num);
		Gizmos.DrawWireCube(new Vector3(vector3.x + ((float)num3 + 0.5f) * num, 0f, vector3.z + ((float)num2 + 0.5f) * num), new Vector3(num, num, num));
	}

	public virtual Vector3 HNGMNJAEIEH()
	{
		if (DzDynamicLoaderDebug._ins != null && DzDynamicLoaderDebug._ins.useCameraRaycastPosition)
		{
			if (IDIFDAKBCOE != null)
			{
				if (ODCHLODIJKE.EGOMMBBEFBL(IDIFDAKBCOE.transform.position, IDIFDAKBCOE.transform.forward, IAFDJEGAPCB.KBIBNCAEPHI, out var HCAMKFEPJJI))
				{
					return HCAMKFEPJJI;
				}
				UnityEngine.Debug.LogError("The main camera has no intersection with terrain plane.");
			}
			else
			{
				UnityEngine.Debug.LogError("Main camera is null!");
			}
			return Vector3.zero;
		}
		return DMAIBPDOCDD.CNEGNMJOJDI.HGIKCDLBACE;
	}

	public override void GHPCAEGMIMN()
	{
	}

	private void OEHJGEJDEAH(GameObject IIHMKDNGOAA, int MOOIAKONNFG, string LCHEENAAGGA)
	{
		IIHMKDNGOAA.gameObject.layer = MOOIAKONNFG;
		IIHMKDNGOAA.gameObject.tag = LCHEENAAGGA;
		foreach (Transform item in IIHMKDNGOAA.transform)
		{
			OEHJGEJDEAH(item.gameObject, MOOIAKONNFG, LCHEENAAGGA);
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

public class KW_ShorelineWaves : MonoBehaviour
{
	[Serializable]
	public class ShorelineWaveInfo
	{
		[SerializeField]
		public int ID;

		[SerializeField]
		public float PositionX;

		[SerializeField]
		public float PositionZ;

		[SerializeField]
		public float EulerRotation;

		[SerializeField]
		public float ScaleX = 14f;

		[SerializeField]
		public float ScaleY = 4.5f;

		[SerializeField]
		public float ScaleZ = 16f;

		[SerializeField]
		public float TimeOffset;

		[SerializeField]
		public float DefaultScaleX = 14f;

		[SerializeField]
		public float DefaultScaleY = 4.5f;

		[SerializeField]
		public float DefaultScaleZ = 16f;
	}

	private class AGKHDAJEFOJ
	{
		public GameObject MJKGBIBNEHC;

		public GameObject[] EDCINKJDBBH;

		public GameObject[] IGMMJGGIPCK;

		public Vector3 BMPKMJAHGJB;

		public int JAEPLDAHLBD = -1;
	}

	[CompilerGenerated]
	private sealed class LNJIHBGBFEG
	{
		public KW_ShorelineWaves _003C_003E4__this;

		public Action<List<ShorelineWaveInfo>> callback;

		public LNJIHBGBFEG()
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

		internal void AFIKKHOGDIP(List<ShorelineWaveInfo> o)
		{
			_003C_003E4__this.GCAJEJBCBMK = o;
			if (_003C_003E4__this.GCAJEJBCBMK == null)
			{
				_003C_003E4__this.GCAJEJBCBMK = new List<ShorelineWaveInfo>();
			}
			callback?.Invoke(_003C_003E4__this.GCAJEJBCBMK);
		}
	}

	[CompilerGenerated]
	private sealed class KAAOBBEHNBM
	{
		public Action<bool> callback;

		public KW_ShorelineWaves _003C_003E4__this;

		public string GUID;

		public int shorelineAreaSize;

		public Vector3 shorelineAreaPos;

		public KAAOBBEHNBM()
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

		internal void GKPHOAAGJNN(List<ShorelineWaveInfo> shorelineWavesData)
		{
			AHHKFLHPIKP CS_0024_003C_003E8__locals10 = new AHHKFLHPIKP();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals10.shorelineWavesData = shorelineWavesData;
			if (CS_0024_003C_003E8__locals10.shorelineWavesData == null || CS_0024_003C_003E8__locals10.shorelineWavesData.Count == 0)
			{
				callback?.Invoke(obj: false);
			}
			if (!_003C_003E4__this.NCJDDKDIFNK)
			{
				_003C_003E4__this.JGGICILLMCO(GUID, () =>
				{
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.NFHHBBODFCH(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.shorelineAreaSize, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.shorelineAreaPos);
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MEOIKHCMBPJ(CS_0024_003C_003E8__locals10.shorelineWavesData);
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.callback?.Invoke(obj: true);
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class AHHKFLHPIKP
	{
		public List<ShorelineWaveInfo> shorelineWavesData;

		public KAAOBBEHNBM CS_0024_003C_003E8__locals1;

		internal void GELPOPNNDOF()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.NFHHBBODFCH(CS_0024_003C_003E8__locals1.shorelineAreaSize, CS_0024_003C_003E8__locals1.shorelineAreaPos);
			CS_0024_003C_003E8__locals1._003C_003E4__this.MEOIKHCMBPJ(shorelineWavesData);
			CS_0024_003C_003E8__locals1.callback?.Invoke(obj: true);
		}

		public AHHKFLHPIKP()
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
	}

	[CompilerGenerated]
	private sealed class NMMKEMBANFO
	{
		public KW_ShorelineWaves _003C_003E4__this;

		public int allAsyncTask;

		public bool initTaskFinish;

		public Action callback;

		internal void JOPFNGMADFL(Mesh o)
		{
			_003C_003E4__this.EGFALENOFEM = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void MIHABDOEPCH(Mesh o)
		{
			_003C_003E4__this.ECJEHOEKBGG = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void HONELCBMIBB(Mesh o)
		{
			_003C_003E4__this.BAPOKOLEDJA = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void LBJEICHFLCD(Mesh o)
		{
			_003C_003E4__this.JMDFNBCDNLA = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void CHLLHMLGBOE(Texture2D o)
		{
			_003C_003E4__this.VAT_Alpha = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void GMEDMIHBAPP(Texture2D o)
		{
			_003C_003E4__this.FMBJBNINJKN = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void JAHAJADMAAB(Mesh o)
		{
			_003C_003E4__this.ALFNNDFOOHD = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		public NMMKEMBANFO()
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

		internal void JEDHGDAABIC(Texture2D o)
		{
			_003C_003E4__this.OJOMHGINMAI = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void DDJPAIPDACJ(Mesh o)
		{
			_003C_003E4__this.IODLFMLDOPM = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void OCHIDHNABBE(Mesh o)
		{
			_003C_003E4__this.MJHHLGAJLML = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void KNMGKCHPHKP(Texture2D o)
		{
			_003C_003E4__this.KKHAKHGPOCJ = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void JECOMDHOANK(Mesh o)
		{
			_003C_003E4__this.MNDIHNKKPDF = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void JKLMOHFJAKP(Texture2D o)
		{
			_003C_003E4__this.VAT_Position = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}

		internal void FMMCECIACFN(Texture2D o)
		{
			_003C_003E4__this.HKGMKELONME = o;
			allAsyncTask--;
			_003C_003E4__this.MCLNDIHKHFC(allAsyncTask, initTaskFinish, callback);
		}
	}

	private const string FADFKJLHMJH = "Assets/ShaderLab/GF2URP/WaterSystem/KW_ShorelineWavePosition.shader";

	private const string HAFCABLPIMJ = "Assets/ShaderLab/GF2URP/WaterSystem/KW_FoamParticles.shader";

	private const string EJGGDDLDMJM = "ShorelineMaps";

	private const string NAKIMAHFOHB = "KW_ShorelineWavesData";

	private const string KLNBGJECBGH = "KW_Shoreline_DepthData";

	private const string LJMABAPHMJM = "KW_Shoreline_Depth";

	private const string EDIAFGJEMPI = "KW_Shoreline1_UV_Angle_Alpha";

	private const string ANBGIIHLKKD = "KW_BakedWaves1_TimeOffset_Scale";

	private const string KPBNGLGECDB = "KW_Shoreline2_UV_Angle_Alpha";

	private const string ODKJJMAFMCD = "KW_BakedWaves2_TimeOffset_Scale";

	private const string BFJBHDCPHAB = "Shoreline_Pos_14x15";

	private const string LJHAPDALDJK = "Shoreline_Norm_14x15";

	private const string CPJICLJELNK = "VAT_Mesh_Lod0";

	private const string NENAENOMJAE = "VAT_Mesh_Lod1";

	private const string BOFOGHLABHG = "VAT_Mesh_Lod2";

	private const string HFIMAONCFLE = "VAT_Mesh_Lod3";

	private const string LLANKKFGCAO = "VAT_Mesh_Lod4";

	private const string BDBPIOBFJAC = "VAT_Mesh_Lod5";

	private const string LEIOCFFCGLP = "VAT_Mesh_Lod6";

	private const string GJFGIAAHJLO = "VAT_Mesh_Lod7";

	private const string FNMLEBIAKLG = "VAT_Position";

	private const string HCCFACKKDAI = "VAT_Alpha";

	private const string ENAIDJCLJGP = "VAT_RangeLookup";

	private const string LNOPOKMGGOM = "BeachWaveParticlesOffset";

	private int OODMLAIMABK = Shader.PropertyToID("KW_ShorelineAreaPos");

	private int HCHDBAHNFKM = Shader.PropertyToID("KW_ShorelineDepthTex");

	private int ALEKJLGECBN = Shader.PropertyToID("KW_ShorelineDepthOrthoSize");

	private int ANCOOIDGFJF = Shader.PropertyToID("KW_ShorelineDepth_Near_Far_Dist");

	private int JFAMLOLIANP = Shader.PropertyToID("KW_ShorelineWaveDisplacement");

	private int KFNOIGMOPDI = Shader.PropertyToID("KW_ShorelineWaveNormal");

	private int EBNCDPBAKNM = Shader.PropertyToID("KW_Vat_Mesh");

	private int DDGLGLBAMKI = Shader.PropertyToID("KW_VAT_Position");

	private int AAJCNDFCGNB = Shader.PropertyToID("KW_VAT_Alpha");

	private int EKHHGJDFDMM = Shader.PropertyToID("KW_VAT_RangeLookup");

	private int HNKDLODLJPM = Shader.PropertyToID("KW_VAT_Offset");

	private int EOMBCGFBIIB = Shader.PropertyToID("KW_WavesMapSize");

	private Texture2D HKGMKELONME;

	private Texture2D KKHAKHGPOCJ;

	private Mesh MJHHLGAJLML;

	private Mesh ECJEHOEKBGG;

	private Mesh ALFNNDFOOHD;

	private Mesh BAPOKOLEDJA;

	private Mesh MNDIHNKKPDF;

	private Mesh JMDFNBCDNLA;

	private Mesh IODLFMLDOPM;

	private Mesh EGFALENOFEM;

	public Texture2D VAT_Position;

	public Texture2D VAT_Alpha;

	private Texture2D FMBJBNINJKN;

	private Texture2D OJOMHGINMAI;

	private Camera FIDKFDAAMKD;

	private GameObject OOCEGNMLJLB;

	private Camera ONDPIGGIHPG;

	private GameObject MFANMDOEBMD;

	private Material FOLIFLOOOFN;

	private Material KKMJJAAFNKM;

	private GameObject MCHBGNCHBED;

	public RenderTexture depth_rt;

	public RenderTexture waves1_rt;

	public RenderTexture waves2_rt;

	public RenderTexture wavesData1_rt;

	public RenderTexture wavesData2_rt;

	public Texture2D depth_tex;

	public Texture2D waves_tex1;

	public Texture2D waves_tex2;

	public Texture2D wavesData1_tex;

	public Texture2D wavesData2_tex;

	private List<GameObject> MDBNHNOBHBH = new List<GameObject>();

	private Dictionary<int, AGKHDAJEFOJ> EBBHJFLHAMO = new Dictionary<int, AGKHDAJEFOJ>();

	private List<GameObject> JIBPAKDKOCG = new List<GameObject>();

	private List<ShorelineWaveInfo> GCAJEJBCBMK;

	private IGEFBPHHHMP.OrthoDepthParams KAFIACNGMML;

	private bool PCMKGHLOEMK;

	private bool NCJDDKDIFNK;

	private const float CPEDHIPDBDL = 7000f;

	private const float PMABMBJMEDM = 7010f;

	private const float JAOBBHOMCFI = 34f;

	private const float OBHCCDIBNHH = 1f;

	private const int MJGAPBHGJHL = -2;

	private const int PGDMNHHHJLG = 100;

	private const int KBONOJDBCDC = 4096;

	public float[] LodFoamSize = new float[8] { 0f, 0.02f, 0.045f, 0.07f, 0.11f, 0.15f, 0.22f, 0.3f };

	public float[] LodDistances_High = new float[8] { 40f, 43f, 46f, 50f, 54f, 60f, 70f, 90f };

	public float[] LodDistances_Medium = new float[8] { 20f, 25f, 30f, 35f, 40f, 45f, 50f, 70f };

	public float[] LodDistances_Low = new float[8] { 10f, 13f, 16f, 20f, 24f, 30f, 40f, 60f };

	private float DKONKAGHOKC = 0.5f;

	private float PAPBOFDINEC;

	private bool OAEKICPICKL;

	private bool JJICKNJFCJP;

	public async Task<bool> OEBBPINPNOI(int GLNIJKNKKLL, Vector3 ICKMDKAGNHB, string EGFEGPBOOPE)
	{
		List<ShorelineWaveInfo> shorelineWavesData = await JONPOGEKGJF(EGFEGPBOOPE);
		if (shorelineWavesData == null || shorelineWavesData.Count == 0)
		{
			return false;
		}
		if (!NCJDDKDIFNK)
		{
			await GBHMFEADKED(EGFEGPBOOPE);
		}
		NFHHBBODFCH(GLNIJKNKKLL, ICKMDKAGNHB);
		MEOIKHCMBPJ(shorelineWavesData);
		return true;
	}

	[CompilerGenerated]
	private void BIMOGFLAAAK(Texture2D BPHHALPPCME)
	{
		wavesData2_tex = BPHHALPPCME;
	}

	private void NMHNPHHEAGK()
	{
		FOLIFLOOOFN = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/KW_ShorelineWavePosition.shader");
		MCHBGNCHBED = GameObject.CreatePrimitive(PrimitiveType.Quad);
		MCHBGNCHBED.transform.parent = transform;
		FBLGOECNBDG.OHPHKOCAHFB(MCHBGNCHBED.GetComponent<Collider>());
		OOCEGNMLJLB = new GameObject("ShorelineCamera");
		OOCEGNMLJLB.transform.parent = transform;
		FIDKFDAAMKD = OOCEGNMLJLB.AddComponent<Camera>();
		FIDKFDAAMKD.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		FIDKFDAAMKD.backgroundColor = new Color(0f, 0f, 0f, 0f);
		FIDKFDAAMKD.clearFlags = CameraClearFlags.Color;
		FIDKFDAAMKD.allowHDR = false;
		FIDKFDAAMKD.allowMSAA = false;
		FIDKFDAAMKD.nearClipPlane = -2f;
		FIDKFDAAMKD.farClipPlane = 2f;
		FIDKFDAAMKD.depth = -1000f;
		FIDKFDAAMKD.orthographic = true;
		FIDKFDAAMKD.enabled = false;
		ONDPIGGIHPG = IGEFBPHHHMP.HODHLGHFCCN(-2f, 100f, transform);
		MFANMDOEBMD = ONDPIGGIHPG.gameObject;
		PCMKGHLOEMK = true;
	}

	[CompilerGenerated]
	private void PNGDLDPGOML(Texture2D BPHHALPPCME)
	{
		waves_tex1 = BPHHALPPCME;
	}

	public async Task GGKDADJABJN(string EGFEGPBOOPE)
	{
		await GBHMFEADKED(EGFEGPBOOPE);
	}

	public void MIGMJCMKOKC()
	{
		if (MDBNHNOBHBH != null)
		{
			foreach (GameObject item in MDBNHNOBHBH)
			{
				FBLGOECNBDG.OHPHKOCAHFB(item);
			}
			MDBNHNOBHBH.Clear();
		}
		if (EBBHJFLHAMO != null)
		{
			foreach (KeyValuePair<int, AGKHDAJEFOJ> item2 in EBBHJFLHAMO)
			{
				FBLGOECNBDG.OHPHKOCAHFB(item2.Value.MJKGBIBNEHC);
			}
			EBBHJFLHAMO.Clear();
		}
		JIBPAKDKOCG.Clear();
	}

	private void NFHHBBODFCH(int GLNIJKNKKLL, Vector3 LFJIKNGJPGB)
	{
		Shader.SetGlobalTexture("KW_BakedWaves1_UV_Angle_Alpha", (waves1_rt != null) ? ((Texture)waves1_rt) : ((Texture)waves_tex1));
		Shader.SetGlobalTexture("KW_BakedWaves2_UV_Angle_Alpha", (waves2_rt != null) ? ((Texture)waves2_rt) : ((Texture)waves_tex2));
		Shader.SetGlobalTexture("KW_BakedWaves1_TimeOffset_Scale", (wavesData1_rt != null) ? ((Texture)wavesData1_rt) : ((Texture)wavesData1_tex));
		Shader.SetGlobalTexture("KW_BakedWaves2_TimeOffset_Scale", (wavesData2_rt != null) ? ((Texture)wavesData2_rt) : ((Texture)wavesData2_tex));
		Shader.SetGlobalFloat("KW_GlobalTimeOffsetMultiplier", 34f);
		Shader.SetGlobalFloat("KW_GlobalTimeSpeedMultiplier", 1f);
		if (KAFIACNGMML != null)
		{
			Shader.SetGlobalTexture(HCHDBAHNFKM, (depth_rt != null) ? ((Texture)depth_rt) : ((Texture)depth_tex));
			Shader.SetGlobalFloat(ALEKJLGECBN, KAFIACNGMML.OtrhograpicSize);
			Shader.SetGlobalVector(ANCOOIDGFJF, new Vector3(-2f, 100f, 102f));
		}
		Shader.SetGlobalTexture(JFAMLOLIANP, HKGMKELONME);
		Shader.SetGlobalTexture(KFNOIGMOPDI, KKHAKHGPOCJ);
		Shader.SetGlobalFloat(EOMBCGFBIIB, GLNIJKNKKLL);
		Shader.SetGlobalVector(OODMLAIMABK, LFJIKNGJPGB);
	}

	[CompilerGenerated]
	private void EHNPPDKCDGO(Texture2D BPHHALPPCME)
	{
		depth_tex = BPHHALPPCME;
	}

	private GameObject BIPMCJLEEME()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(MCHBGNCHBED);
		gameObject.transform.parent = transform;
		gameObject.GetComponent<MeshRenderer>().sharedMaterial = FOLIFLOOOFN;
		gameObject.SetActive(value: false);
		return gameObject;
	}

	public void GBHMFEADKED(string EGFEGPBOOPE, Action<bool> LBMGENDDBAI)
	{
	}

	[CompilerGenerated]
	private void FIHIAACEBHM(IGEFBPHHHMP.OrthoDepthParams BPHHALPPCME)
	{
		KAFIACNGMML = BPHHALPPCME;
	}

	private void CDNPELIMKAE(string KKLALDBIEIE, string EGFEGPBOOPE)
	{
		string path = Path.Combine(KKLALDBIEIE, "ShorelineMaps", EGFEGPBOOPE);
		if (waves_tex1 == null)
		{
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(path, "KW_Shoreline1_UV_Angle_Alpha"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Clamp, (Texture2D BPHHALPPCME) =>
			{
				waves_tex1 = BPHHALPPCME;
			});
		}
		if (waves_tex2 == null)
		{
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(path, "KW_Shoreline2_UV_Angle_Alpha"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Clamp, (Texture2D BPHHALPPCME) =>
			{
				waves_tex2 = BPHHALPPCME;
			});
		}
		if (wavesData1_tex == null)
		{
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(path, "KW_BakedWaves1_TimeOffset_Scale"), KAPNKALOIBL: true, FilterMode.Point, TextureWrapMode.Clamp, (Texture2D BPHHALPPCME) =>
			{
				wavesData1_tex = BPHHALPPCME;
			});
		}
		if (wavesData2_tex == null)
		{
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(path, "KW_BakedWaves2_TimeOffset_Scale"), KAPNKALOIBL: true, FilterMode.Point, TextureWrapMode.Clamp, (Texture2D BPHHALPPCME) =>
			{
				wavesData2_tex = BPHHALPPCME;
			});
		}
		FBLGOECNBDG.AKHGLHFHNDI(Path.Combine(KKLALDBIEIE, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline_DepthData"), (IGEFBPHHHMP.OrthoDepthParams BPHHALPPCME) =>
		{
			KAFIACNGMML = BPHHALPPCME;
		});
		if (depth_tex == null)
		{
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(KKLALDBIEIE, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline_Depth"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Repeat, (Texture2D BPHHALPPCME) =>
			{
				depth_tex = BPHHALPPCME;
			});
		}
	}

	public async Task IAPFMHEMKGP(int AEIPCNLMLBC, Vector3 ICKMDKAGNHB, float EOKKJGOANFA, Vector3 DNCHALLJAEJ, string EGFEGPBOOPE)
	{
		List<ShorelineWaveInfo> list = await JONPOGEKGJF(EGFEGPBOOPE);
		if (list == null || list.Count == 0)
		{
			return;
		}
		if (!PCMKGHLOEMK)
		{
			NMHNPHHEAGK();
		}
		foreach (GameObject item in MDBNHNOBHBH)
		{
			item.SetActive(value: false);
		}
		int val = AEIPCNLMLBC * 2;
		val = Math.Min(val, 4096);
		for (int i = 0; i < list.Count; i++)
		{
			if (i == MDBNHNOBHBH.Count)
			{
				MDBNHNOBHBH.Add(BIPMCJLEEME());
			}
			MDBNHNOBHBH.get_Item(i).SetActive(value: true);
			float num = 1f * (float)AEIPCNLMLBC / (float)val;
			Vector2 vector = new Vector2(Mathf.Round(list.get_Item(i).PositionX / num) * num, Mathf.Round(list.get_Item(i).PositionZ / num) * num);
			Vector2 vector2 = new Vector2(Mathf.Round(list.get_Item(i).ScaleX / num) * num, Mathf.Round(list.get_Item(i).ScaleZ / num) * num);
			float y = ((list.get_Item(i).ID % 2 == 0) ? 7000f : 7010f);
			Transform transform = MDBNHNOBHBH.get_Item(i).transform;
			transform.position = new Vector3(vector.x, y, vector.y);
			transform.rotation = Quaternion.Euler(270f, 0f, list.get_Item(i).EulerRotation);
			transform.localScale = vector2;
			Vector2 vector3 = new Vector2(num * transform.localScale.x, num * transform.localScale.y);
			Vector2 vector4 = new Vector2(1f - (vector3.x - num) / vector3.x, 1f - (vector3.y - num) / vector3.y);
			Vector2 vector5 = new Vector2(num * transform.localScale.x, num * transform.localScale.y);
			Vector2 vector6 = new Vector2(1f - (vector5.x - 1f) / vector5.x, 1f - (vector5.y - 1f) / vector5.y);
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			float num2 = list.get_Item(i).ScaleY / list.get_Item(i).DefaultScaleY;
			if (num2 < 1f)
			{
				num2 *= Mathf.Lerp(0.25f, 1f, num2);
			}
			MeshRenderer component = MDBNHNOBHBH.get_Item(i).GetComponent<MeshRenderer>();
			component.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetVector("KW_WavesUVOffset", new Vector4(vector4.x, vector4.y, vector6.x, vector6.y));
			materialPropertyBlock.SetFloat("KW_WaveScale", num2);
			materialPropertyBlock.SetFloat("KW_WaveTimeOffset", list.get_Item(i).TimeOffset);
			materialPropertyBlock.SetFloat("KW_WaveAngle", transform.rotation.eulerAngles.y % 360f / 360f);
			component.SetPropertyBlock(materialPropertyBlock);
		}
		APIGDEENFHM(val);
		ICKMDKAGNHB.y = 7000f;
		FIDKFDAAMKD.transform.position = ICKMDKAGNHB;
		FIDKFDAAMKD.orthographicSize = (float)AEIPCNLMLBC * 0.5f;
		FIDKFDAAMKD.nearClipPlane = -2f;
		FIDKFDAAMKD.farClipPlane = 2f;
		Shader.SetGlobalFloat("_ShorelineBake_mrtBufferIdx", 0f);
		FIDKFDAAMKD.targetTexture = waves1_rt;
		FIDKFDAAMKD.Render();
		Shader.SetGlobalFloat("_ShorelineBake_mrtBufferIdx", 1f);
		FIDKFDAAMKD.targetTexture = wavesData1_rt;
		FIDKFDAAMKD.Render();
		ICKMDKAGNHB.y = 7010f;
		FIDKFDAAMKD.transform.position = ICKMDKAGNHB;
		Shader.SetGlobalFloat("_ShorelineBake_mrtBufferIdx", 0f);
		FIDKFDAAMKD.targetTexture = waves2_rt;
		FIDKFDAAMKD.Render();
		Shader.SetGlobalFloat("_ShorelineBake_mrtBufferIdx", 1f);
		FIDKFDAAMKD.targetTexture = wavesData2_rt;
		FIDKFDAAMKD.Render();
		int kBONOJDBCDC = Mathf.Min(4096, (int)((float)val * EOKKJGOANFA));
		ICKMDKAGNHB.y = base.transform.position.y;
		depth_rt = IGEFBPHHHMP.PCPJCAFKHHC(ONDPIGGIHPG, depth_rt, ICKMDKAGNHB, AEIPCNLMLBC, kBONOJDBCDC);
		if (KAFIACNGMML == null)
		{
			KAFIACNGMML = new IGEFBPHHHMP.OrthoDepthParams();
		}
		KAFIACNGMML.PKBKGFGNFBL(AEIPCNLMLBC, DNCHALLJAEJ);
		NFHHBBODFCH(AEIPCNLMLBC, ICKMDKAGNHB);
	}

	private GameObject HFGGPGCOMJC(string EHBECDHHMPJ, Transform NMMILDIJDLE, Mesh CEMFPDKCEDH, MaterialPropertyBlock EFEMECHHBMC, float CFABGGLCDGO, float KJDFEABBOOG, bool BHKOMDJAGGB)
	{
		GameObject gameObject = new GameObject(EHBECDHHMPJ);
		gameObject.SetActive(value: false);
		gameObject.transform.parent = NMMILDIJDLE;
		gameObject.layer = 4;
		gameObject.AddComponent<MeshFilter>().sharedMesh = CEMFPDKCEDH;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = KKMJJAAFNKM;
		meshRenderer.shadowCastingMode = (BHKOMDJAGGB ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.Off);
		meshRenderer.GetPropertyBlock(EFEMECHHBMC);
		EFEMECHHBMC.SetFloat("KW_WaveTimeOffset", CFABGGLCDGO);
		EFEMECHHBMC.SetFloat("KW_SizeAdditiveScale", KJDFEABBOOG);
		meshRenderer.SetPropertyBlock(EFEMECHHBMC);
		return gameObject;
	}

	public void JGGICILLMCO(string EGFEGPBOOPE, Action JJKNCOLEFOO)
	{
		NMMKEMBANFO CS_0024_003C_003E8__locals103 = new NMMKEMBANFO();
		CS_0024_003C_003E8__locals103._003C_003E4__this = this;
		CS_0024_003C_003E8__locals103.callback = JJKNCOLEFOO;
		string text = FBLGOECNBDG.BIPJFPEPAFL();
		CS_0024_003C_003E8__locals103.allAsyncTask = 0;
		CS_0024_003C_003E8__locals103.initTaskFinish = false;
		if (HKGMKELONME == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(text, "ShorelineMaps", "Shoreline_Pos_14x15"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Repeat, (Texture2D o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.HKGMKELONME = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (KKHAKHGPOCJ == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(text, "ShorelineMaps", "Shoreline_Norm_14x15"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Repeat, (Texture2D o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.KKHAKHGPOCJ = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (VAT_Position == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(text, "ShorelineMaps", "VAT_Position"), KAPNKALOIBL: true, FilterMode.Point, TextureWrapMode.Repeat, (Texture2D o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.VAT_Position = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (VAT_Alpha == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(text, "ShorelineMaps", "VAT_Alpha"), KAPNKALOIBL: true, FilterMode.Point, TextureWrapMode.Repeat, (Texture2D o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.VAT_Alpha = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (FMBJBNINJKN == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(text, "ShorelineMaps", "VAT_RangeLookup"), KAPNKALOIBL: true, FilterMode.Point, TextureWrapMode.Repeat, (Texture2D o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.FMBJBNINJKN = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (OJOMHGINMAI == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.NCHDMBKNBEC(Path.Combine(text, "ShorelineMaps", "BeachWaveParticlesOffset"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Repeat, (Texture2D o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.OJOMHGINMAI = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (MJHHLGAJLML == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod0"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.MJHHLGAJLML = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (ECJEHOEKBGG == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod1"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.ECJEHOEKBGG = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (ALFNNDFOOHD == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod2"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.ALFNNDFOOHD = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (BAPOKOLEDJA == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod3"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.BAPOKOLEDJA = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (MNDIHNKKPDF == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod4"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.MNDIHNKKPDF = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (JMDFNBCDNLA == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod5"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.JMDFNBCDNLA = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (IODLFMLDOPM == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod6"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.IODLFMLDOPM = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		if (EGFALENOFEM == null)
		{
			CS_0024_003C_003E8__locals103.allAsyncTask++;
			FBLGOECNBDG.JFNAIMBPNJP(Path.Combine(text, "ShorelineMaps", "VAT_Mesh_Lod7"), new Vector3(14f, 4.5f, 16f) * 0.75f, (Mesh o) =>
			{
				CS_0024_003C_003E8__locals103._003C_003E4__this.EGFALENOFEM = o;
				CS_0024_003C_003E8__locals103.allAsyncTask--;
				CS_0024_003C_003E8__locals103._003C_003E4__this.MCLNDIHKHFC(CS_0024_003C_003E8__locals103.allAsyncTask, CS_0024_003C_003E8__locals103.initTaskFinish, CS_0024_003C_003E8__locals103.callback);
			});
		}
		CS_0024_003C_003E8__locals103.initTaskFinish = true;
		CDNPELIMKAE(text, EGFEGPBOOPE);
	}

	public void GCOIBHGFMOC()
	{
		FBLGOECNBDG.OHPHKOCAHFB(OOCEGNMLJLB);
		FBLGOECNBDG.NCEJJOPECAA(FOLIFLOOOFN);
		FBLGOECNBDG.OHPHKOCAHFB(MCHBGNCHBED);
		MIGMJCMKOKC();
		if (GCAJEJBCBMK != null)
		{
			GCAJEJBCBMK.Clear();
		}
		PPABLKAAHAO();
		FBLGOECNBDG.NCEJJOPECAA(KKMJJAAFNKM);
		KKMJJAAFNKM = null;
		FBLGOECNBDG.OHPHKOCAHFB(HKGMKELONME, KKHAKHGPOCJ, VAT_Position, VAT_Alpha, FMBJBNINJKN, OJOMHGINMAI);
		FBLGOECNBDG.JIACLGOPPIA(MJHHLGAJLML, ECJEHOEKBGG, ALFNNDFOOHD, BAPOKOLEDJA, MNDIHNKKPDF, JMDFNBCDNLA, IODLFMLDOPM, EGFALENOFEM);
		NCJDDKDIFNK = false;
		PCMKGHLOEMK = false;
		PAPBOFDINEC = 0f;
		JJICKNJFCJP = false;
	}

	public async Task<List<ShorelineWaveInfo>> JONPOGEKGJF(string EGFEGPBOOPE)
	{
		if (GCAJEJBCBMK == null || GCAJEJBCBMK.Count == 0)
		{
			GCAJEJBCBMK = await FBLGOECNBDG.GNAJMIADGJF<List<ShorelineWaveInfo>>(Path.Combine(Path.Combine(FBLGOECNBDG.BIPJFPEPAFL(), "ShorelineMaps", EGFEGPBOOPE), "KW_ShorelineWavesData"));
			if (GCAJEJBCBMK == null)
			{
				GCAJEJBCBMK = new List<ShorelineWaveInfo>();
			}
		}
		return GCAJEJBCBMK;
	}

	private void OBILPIHCGIP(List<int> LIHAKOLDBGC)
	{
		foreach (KeyValuePair<int, AGKHDAJEFOJ> item in EBBHJFLHAMO.ToList())
		{
			if (!LIHAKOLDBGC.Contains(item.Key))
			{
				FBLGOECNBDG.OHPHKOCAHFB(EBBHJFLHAMO.get_Item(item.Key).MJKGBIBNEHC);
				EBBHJFLHAMO.Remove(item.Key);
			}
		}
	}

	public void JHBIDLBIFBN(Vector3 NMKIMMPDHHP, int GNFGHLLFBCD, bool CPFPJNFFHJN)
	{
		if (!NCJDDKDIFNK || EBBHJFLHAMO.Count == 0)
		{
			return;
		}
		foreach (GameObject item in JIBPAKDKOCG)
		{
			if (item != null)
			{
				item.SetActive(value: false);
			}
		}
		if (PAPBOFDINEC < 0f)
		{
			PAPBOFDINEC = 0f;
		}
		PAPBOFDINEC += FBLGOECNBDG.NOINMHMPKMJ();
		if (PAPBOFDINEC < DKONKAGHOKC)
		{
			return;
		}
		PAPBOFDINEC = 0f;
		JIBPAKDKOCG.Clear();
		foreach (KeyValuePair<int, AGKHDAJEFOJ> item2 in EBBHJFLHAMO)
		{
			if (item2.Value == null)
			{
				continue;
			}
			AGKHDAJEFOJ value = item2.Value;
			GameObject[] eDCINKJDBBH = value.EDCINKJDBBH;
			float num = Vector3.Distance(NMKIMMPDHHP, value.BMPKMJAHGJB);
			int num2 = 0;
			for (int i = 0; i < eDCINKJDBBH.Length; i++)
			{
				float num3 = 10f;
				switch (GNFGHLLFBCD)
				{
				case 0:
					num3 = LodDistances_High[i];
					break;
				case 1:
					num3 = LodDistances_Medium[i];
					break;
				case 2:
					num3 = LodDistances_Low[i];
					break;
				}
				if (num > num3)
				{
					num2 = i;
				}
			}
			if (num2 != value.JAEPLDAHLBD)
			{
				if (value.JAEPLDAHLBD != -1)
				{
					JIBPAKDKOCG.Add(eDCINKJDBBH[value.JAEPLDAHLBD]);
				}
				value.JAEPLDAHLBD = num2;
				eDCINKJDBBH[num2].SetActive(value: true);
			}
		}
		if (JJICKNJFCJP == CPFPJNFFHJN)
		{
			return;
		}
		foreach (KeyValuePair<int, AGKHDAJEFOJ> item3 in EBBHJFLHAMO)
		{
			if (item3.Value != null)
			{
				GameObject[] iGMMJGGIPCK = item3.Value.IGMMJGGIPCK;
				for (int j = 0; j < iGMMJGGIPCK.Length; j++)
				{
					iGMMJGGIPCK[j].SetActive(CPFPJNFFHJN);
				}
			}
		}
		JJICKNJFCJP = CPFPJNFFHJN;
	}

	public void HPNNOEJCLMH(string EGFEGPBOOPE)
	{
		MIGMJCMKOKC();
		if (GCAJEJBCBMK != null)
		{
			GCAJEJBCBMK.Clear();
		}
		string path = Path.Combine(FBLGOECNBDG.BIPJFPEPAFL(), "ShorelineMaps", EGFEGPBOOPE);
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
		}
		PPABLKAAHAO();
		PCMKGHLOEMK = false;
	}

	[CompilerGenerated]
	private void MMPCPGOPDKA(Texture2D BPHHALPPCME)
	{
		waves_tex2 = BPHHALPPCME;
	}

	public void PCNCKBMPOGB(string EGFEGPBOOPE)
	{
		FBLGOECNBDG.NNFGJBHFGOA(Path.Combine(FBLGOECNBDG.BIPJFPEPAFL(), "ShorelineMaps", EGFEGPBOOPE, "KW_ShorelineWavesData"), GCAJEJBCBMK);
	}

	public void EAGFCLAANGC(string EGFEGPBOOPE)
	{
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		IGEFBPHHHMP.BKIJJMKJHGB(depth_rt, Path.Combine(path, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline_Depth"));
		IGEFBPHHHMP.GMACICJIBBG(KAFIACNGMML, Path.Combine(path, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline_DepthData"));
	}

	public async Task GBHMFEADKED(string EGFEGPBOOPE)
	{
		string pathToBakedDataFolder = FBLGOECNBDG.BIPJFPEPAFL();
		if (HKGMKELONME == null)
		{
			HKGMKELONME = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "Shoreline_Pos_14x15"));
		}
		if (KKHAKHGPOCJ == null)
		{
			KKHAKHGPOCJ = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "Shoreline_Norm_14x15"));
		}
		if (VAT_Position == null)
		{
			VAT_Position = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Position"), KAPNKALOIBL: true, FilterMode.Point);
		}
		if (VAT_Alpha == null)
		{
			VAT_Alpha = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Alpha"), KAPNKALOIBL: true, FilterMode.Point);
		}
		if (FMBJBNINJKN == null)
		{
			FMBJBNINJKN = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_RangeLookup"), KAPNKALOIBL: true, FilterMode.Point);
		}
		if (OJOMHGINMAI == null)
		{
			OJOMHGINMAI = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "BeachWaveParticlesOffset"));
		}
		if (MJHHLGAJLML == null)
		{
			MJHHLGAJLML = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod0"), new Vector3(14f, 4.5f, 16f) * 0.75f);
			ECJEHOEKBGG = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod1"), new Vector3(14f, 4.5f, 16f) * 0.75f);
			ALFNNDFOOHD = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod2"), new Vector3(14f, 4.5f, 16f) * 0.75f);
			BAPOKOLEDJA = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod3"), new Vector3(14f, 4.5f, 16f) * 0.75f);
			MNDIHNKKPDF = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod4"), new Vector3(14f, 4.5f, 16f) * 0.75f);
			JMDFNBCDNLA = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod5"), new Vector3(14f, 4.5f, 16f) * 0.75f);
			IODLFMLDOPM = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod6"), new Vector3(14f, 4.5f, 16f) * 0.75f);
			EGFALENOFEM = await FBLGOECNBDG.KLDHJMEALNP(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Mesh_Lod7"), new Vector3(14f, 4.5f, 16f) * 0.75f);
		}
		if (KKMJJAAFNKM != null)
		{
			KKMJJAAFNKM.SetTexture(DDGLGLBAMKI, VAT_Position);
			KKMJJAAFNKM.SetTexture(AAJCNDFCGNB, VAT_Alpha);
			KKMJJAAFNKM.SetTexture(EKHHGJDFDMM, FMBJBNINJKN);
			KKMJJAAFNKM.SetTexture(HNKDLODLJPM, OJOMHGINMAI);
		}
		if (KKMJJAAFNKM != null && (bool)MJHHLGAJLML && VAT_Position != null)
		{
			NCJDDKDIFNK = true;
		}
		string pathToShorelineDirectory = Path.Combine(pathToBakedDataFolder, "ShorelineMaps", EGFEGPBOOPE);
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(Path.Combine(pathToShorelineDirectory, "KW_Shoreline1_UV_Angle_Alpha.asset").Replace("\\", "/")))
		{
			if (waves_tex1 == null)
			{
				waves_tex1 = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToShorelineDirectory, "KW_Shoreline1_UV_Angle_Alpha"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
			}
			if (waves_tex2 == null)
			{
				waves_tex2 = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToShorelineDirectory, "KW_Shoreline2_UV_Angle_Alpha"), KAPNKALOIBL: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
			}
			if (wavesData1_tex == null)
			{
				wavesData1_tex = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToShorelineDirectory, "KW_BakedWaves1_TimeOffset_Scale"), KAPNKALOIBL: true, FilterMode.Point, TextureWrapMode.Clamp);
			}
			if (wavesData2_tex == null)
			{
				wavesData2_tex = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToShorelineDirectory, "KW_BakedWaves2_TimeOffset_Scale"), KAPNKALOIBL: true, FilterMode.Point, TextureWrapMode.Clamp);
			}
			KAFIACNGMML = await FBLGOECNBDG.GNAJMIADGJF<IGEFBPHHHMP.OrthoDepthParams>(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline_DepthData"));
			if (depth_tex == null)
			{
				depth_tex = await FBLGOECNBDG.DEPGCGLOPGE(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline_Depth"));
			}
		}
	}

	public void PPABLKAAHAO()
	{
		FBLGOECNBDG.OHPHKOCAHFB(waves_tex1, waves_tex2, wavesData1_tex, wavesData2_tex, depth_tex, OOCEGNMLJLB, MFANMDOEBMD);
		FBLGOECNBDG.NJPMBDONFMB(waves1_rt, waves2_rt, wavesData1_rt, wavesData2_rt, depth_rt);
	}

	private void MEOIKHCMBPJ(List<ShorelineWaveInfo> JKABPCOPFCL)
	{
		if (MJHHLGAJLML == null || KKMJJAAFNKM == null)
		{
			return;
		}
		Mesh[] array = new Mesh[8] { MJHHLGAJLML, ECJEHOEKBGG, ALFNNDFOOHD, BAPOKOLEDJA, MNDIHNKKPDF, JMDFNBCDNLA, IODLFMLDOPM, EGFALENOFEM };
		MaterialPropertyBlock eFEMECHHBMC = new MaterialPropertyBlock();
		List<int> list = new List<int>();
		foreach (ShorelineWaveInfo item in JKABPCOPFCL)
		{
			if (!EBBHJFLHAMO.ContainsKey(item.ID))
			{
				GameObject gameObject = new GameObject("FoamParticles");
				gameObject.transform.parent = transform;
				AGKHDAJEFOJ aGKHDAJEFOJ = new AGKHDAJEFOJ();
				aGKHDAJEFOJ.MJKGBIBNEHC = gameObject;
				aGKHDAJEFOJ.EDCINKJDBBH = new GameObject[array.Length];
				aGKHDAJEFOJ.IGMMJGGIPCK = new GameObject[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					GameObject gameObject2 = HFGGPGCOMJC("FoamParticles_Lod" + i, gameObject.transform, array[i], eFEMECHHBMC, item.TimeOffset, LodFoamSize[i], BHKOMDJAGGB: false);
					Mesh cEMFPDKCEDH = ((array.Length > i + 3) ? array[i + 3] : array.Last());
					GameObject gameObject3 = HFGGPGCOMJC("FoamParticlesShadow_Lod" + i, gameObject2.transform, cEMFPDKCEDH, eFEMECHHBMC, item.TimeOffset, LodFoamSize[i] + 0.15f, BHKOMDJAGGB: true);
					aGKHDAJEFOJ.EDCINKJDBBH[i] = gameObject2;
					aGKHDAJEFOJ.IGMMJGGIPCK[i] = gameObject3;
				}
				EBBHJFLHAMO.Add(item.ID, aGKHDAJEFOJ);
			}
			list.Add(item.ID);
			AGKHDAJEFOJ aGKHDAJEFOJ2 = EBBHJFLHAMO.get_Item(item.ID);
			float num = Mathf.Lerp(0.15f, 0f, Mathf.Clamp01(item.ScaleY / item.DefaultScaleY));
			aGKHDAJEFOJ2.MJKGBIBNEHC.transform.position = new Vector3(item.PositionX, transform.position.y + num, item.PositionZ);
			aGKHDAJEFOJ2.MJKGBIBNEHC.transform.rotation = Quaternion.Euler(0f, item.EulerRotation, 0f);
			aGKHDAJEFOJ2.MJKGBIBNEHC.transform.localScale = new Vector3(item.ScaleX / item.DefaultScaleX, item.ScaleY / item.DefaultScaleY, item.ScaleZ / item.DefaultScaleZ);
			aGKHDAJEFOJ2.BMPKMJAHGJB = aGKHDAJEFOJ2.MJKGBIBNEHC.transform.position;
		}
		OBILPIHCGIP(list);
	}

	private void APIGDEENFHM(int MICLJJNHJEA)
	{
		waves1_rt = FBLGOECNBDG.JLCBMPAIHCJ(waves1_rt, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGB32, null, JMBIMHFNJDD: false, EBBEOJMKNPD: false, TextureWrapMode.Clamp);
		waves2_rt = FBLGOECNBDG.JLCBMPAIHCJ(waves2_rt, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGB32, null, JMBIMHFNJDD: false, EBBEOJMKNPD: false, TextureWrapMode.Clamp);
		wavesData1_rt = FBLGOECNBDG.JLCBMPAIHCJ(wavesData1_rt, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBHalf, null, JMBIMHFNJDD: false, EBBEOJMKNPD: false, TextureWrapMode.Clamp);
		wavesData2_rt = FBLGOECNBDG.JLCBMPAIHCJ(wavesData2_rt, MICLJJNHJEA, MICLJJNHJEA, 0, RenderTextureFormat.ARGBHalf, null, JMBIMHFNJDD: false, EBBEOJMKNPD: false, TextureWrapMode.Clamp);
	}

	public void HPMNDEEBGAB(string EGFEGPBOOPE, Action<List<ShorelineWaveInfo>> JJKNCOLEFOO)
	{
		LNJIHBGBFEG CS_0024_003C_003E8__locals8 = new LNJIHBGBFEG();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
		if (GCAJEJBCBMK == null || GCAJEJBCBMK.Count == 0)
		{
			FBLGOECNBDG.AKHGLHFHNDI(Path.Combine(Path.Combine(FBLGOECNBDG.BIPJFPEPAFL(), "ShorelineMaps", EGFEGPBOOPE), "KW_ShorelineWavesData"), (List<ShorelineWaveInfo> o) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.GCAJEJBCBMK = o;
				if (CS_0024_003C_003E8__locals8._003C_003E4__this.GCAJEJBCBMK == null)
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.GCAJEJBCBMK = new List<ShorelineWaveInfo>();
				}
				CS_0024_003C_003E8__locals8.callback?.Invoke(CS_0024_003C_003E8__locals8._003C_003E4__this.GCAJEJBCBMK);
			});
		}
		else
		{
			CS_0024_003C_003E8__locals8.callback?.Invoke(GCAJEJBCBMK);
		}
	}

	private void MCLNDIHKHFC(int GFFBHLLIIHG, bool DBNABOPIIOG, Action JJKNCOLEFOO)
	{
		if ((GFFBHLLIIHG == 0) & DBNABOPIIOG)
		{
			if (KKMJJAAFNKM != null)
			{
				KKMJJAAFNKM.SetTexture(DDGLGLBAMKI, VAT_Position);
				KKMJJAAFNKM.SetTexture(AAJCNDFCGNB, VAT_Alpha);
				KKMJJAAFNKM.SetTexture(EKHHGJDFDMM, FMBJBNINJKN);
				KKMJJAAFNKM.SetTexture(HNKDLODLJPM, OJOMHGINMAI);
			}
			if (KKMJJAAFNKM != null && (bool)MJHHLGAJLML && VAT_Position != null)
			{
				NCJDDKDIFNK = true;
			}
			JJKNCOLEFOO?.Invoke();
		}
	}

	public void PPPGMAFGAOP(string EGFEGPBOOPE)
	{
		string path = FBLGOECNBDG.BIPJFPEPAFL();
		FBLGOECNBDG.NNFGJBHFGOA(Path.Combine(path, "ShorelineMaps", EGFEGPBOOPE, "KW_ShorelineWavesData"), GCAJEJBCBMK);
		waves1_rt.PCIHEDKGFIN(Path.Combine(path, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline1_UV_Angle_Alpha"), TextureFormat.RGBAHalf);
		waves2_rt.PCIHEDKGFIN(Path.Combine(path, "ShorelineMaps", EGFEGPBOOPE, "KW_Shoreline2_UV_Angle_Alpha"), TextureFormat.RGBAHalf);
		wavesData1_rt.PCIHEDKGFIN(Path.Combine(path, "ShorelineMaps", EGFEGPBOOPE, "KW_BakedWaves1_TimeOffset_Scale"), TextureFormat.RGHalf);
		wavesData2_rt.PCIHEDKGFIN(Path.Combine(path, "ShorelineMaps", EGFEGPBOOPE, "KW_BakedWaves2_TimeOffset_Scale"), TextureFormat.RGHalf);
	}

	[CompilerGenerated]
	private void DPJMBBKLPKB(Texture2D BPHHALPPCME)
	{
		wavesData1_tex = BPHHALPPCME;
	}

	public void KHEKPPKCDAI(List<Material> PONDINGMCGP)
	{
		if (KKMJJAAFNKM == null)
		{
			KKMJJAAFNKM = FBLGOECNBDG.GKGLLNJPEDM("Assets/ShaderLab/GF2URP/WaterSystem/KW_FoamParticles.shader");
		}
		if (!PONDINGMCGP.Contains(KKMJJAAFNKM))
		{
			PONDINGMCGP.Add(KKMJJAAFNKM);
		}
	}

	public void MHJHDIAPBPP(int GLNIJKNKKLL, Vector3 ICKMDKAGNHB, string EGFEGPBOOPE, Action<bool> JJKNCOLEFOO)
	{
		KAAOBBEHNBM CS_0024_003C_003E8__locals16 = new KAAOBBEHNBM();
		CS_0024_003C_003E8__locals16.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.GUID = EGFEGPBOOPE;
		CS_0024_003C_003E8__locals16.shorelineAreaSize = GLNIJKNKKLL;
		CS_0024_003C_003E8__locals16.shorelineAreaPos = ICKMDKAGNHB;
		HPMNDEEBGAB(CS_0024_003C_003E8__locals16.GUID, (List<ShorelineWaveInfo> shorelineWavesData) =>
		{
			AHHKFLHPIKP CS_0024_003C_003E8__locals22 = new AHHKFLHPIKP();
			CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals16;
			CS_0024_003C_003E8__locals22.shorelineWavesData = shorelineWavesData;
			if (CS_0024_003C_003E8__locals22.shorelineWavesData == null || CS_0024_003C_003E8__locals22.shorelineWavesData.Count == 0)
			{
				CS_0024_003C_003E8__locals16.callback?.Invoke(obj: false);
			}
			if (!CS_0024_003C_003E8__locals16._003C_003E4__this.NCJDDKDIFNK)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.JGGICILLMCO(CS_0024_003C_003E8__locals16.GUID, () =>
				{
					CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1._003C_003E4__this.NFHHBBODFCH(CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.shorelineAreaSize, CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.shorelineAreaPos);
					CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1._003C_003E4__this.MEOIKHCMBPJ(CS_0024_003C_003E8__locals22.shorelineWavesData);
					CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1.callback?.Invoke(obj: true);
				});
			}
		});
	}

	private void OnDisable()
	{
	}
}

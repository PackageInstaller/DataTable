using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using CommonFrameWork;
using KriptoFX.WaterSystem;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class FBLGOECNBDG
{
	[Serializable]
	public class SerializableMeshInfo
	{
		[SerializeField]
		public float[] verticesX;

		[SerializeField]
		public float[] verticesY;

		[SerializeField]
		public float[] verticesZ;

		[SerializeField]
		public int[] tris;

		[SerializeField]
		public float[] uv_x;

		[SerializeField]
		public float[] uv_y;

		[SerializeField]
		public float[] uv2_x;

		[SerializeField]
		public float[] uv2_y;

		[SerializeField]
		public float[] uv2_z;

		[SerializeField]
		public float[] uv2_w;

		public SerializableMeshInfo()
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

	public class LHBFIELELJO
	{
		public Vector3[] JDEPPHKMMHG;

		public int[] PIAHCADMAKO;

		public Vector2[] GOKNMDIDKNB;

		public Vector4[] NIIGCJIMPPJ;

		public LHBFIELELJO()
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

	public class AJCBCAJMDHC
	{
		[CompilerGenerated]
		private int ENKOHPAHDIL__BackingField;

		[CompilerGenerated]
		private readonly RenderTargetIdentifier EMKFEBHLMBB__BackingField;

		public RenderTextureDescriptor PIJAIFNMPPK;

		public int IHCHOJFOAAJ
		{
			[CompilerGenerated]
			get
			{
				return ENKOHPAHDIL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				ENKOHPAHDIL__BackingField = value;
			}
		}

		public RenderTargetIdentifier MNNBGKPBAKA
		{
			[CompilerGenerated]
			get
			{
				return EMKFEBHLMBB__BackingField;
			}
		}

		public AJCBCAJMDHC(CommandBuffer FJIJPJEHALB, string LOFOELMBDBM, int FGCMPAFPBJP, int KLCPEBDGJAM, int KABDNJFGKME, RenderTextureFormat BBKGLKJHKAJ, bool LGOKOBCIFAK = true, FilterMode MJOJBJIMBME = FilterMode.Bilinear)
		{
			IHCHOJFOAAJ = Shader.PropertyToID(LOFOELMBDBM);
			EMKFEBHLMBB__BackingField = new RenderTargetIdentifier(LOFOELMBDBM);
			PIJAIFNMPPK = new RenderTextureDescriptor(FGCMPAFPBJP, KLCPEBDGJAM, BBKGLKJHKAJ, KABDNJFGKME);
			PIJAIFNMPPK.sRGB = !LGOKOBCIFAK;
			PIJAIFNMPPK.useMipMap = false;
			FJIJPJEHALB.GetTemporaryRT(IHCHOJFOAAJ, PIJAIFNMPPK, MJOJBJIMBME);
		}

		public AJCBCAJMDHC(CommandBuffer FJIJPJEHALB, string LOFOELMBDBM, int FGCMPAFPBJP, int KLCPEBDGJAM, int KABDNJFGKME, RenderTextureFormat BBKGLKJHKAJ, bool LGOKOBCIFAK, FilterMode MJOJBJIMBME = FilterMode.Bilinear, bool GPJGLHDDLHG = false, bool EBBEOJMKNPD = false, TextureDimension JKCLFDJCDBM = TextureDimension.Tex2D, int LHFKNHLAGJO = 1)
		{
			IHCHOJFOAAJ = Shader.PropertyToID(LOFOELMBDBM);
			EMKFEBHLMBB__BackingField = new RenderTargetIdentifier(LOFOELMBDBM);
			PIJAIFNMPPK = new RenderTextureDescriptor(FGCMPAFPBJP, KLCPEBDGJAM, BBKGLKJHKAJ, KABDNJFGKME);
			PIJAIFNMPPK.sRGB = !LGOKOBCIFAK;
			PIJAIFNMPPK.useMipMap = EBBEOJMKNPD;
			PIJAIFNMPPK.dimension = JKCLFDJCDBM;
			PIJAIFNMPPK.enableRandomWrite = GPJGLHDDLHG;
			PIJAIFNMPPK.msaaSamples = LHFKNHLAGJO;
			FJIJPJEHALB.GetTemporaryRT(IHCHOJFOAAJ, PIJAIFNMPPK, MJOJBJIMBME);
		}
	}

	private enum HFCLNABGOPP
	{
		Unsupported,
		BuiltInPipeline,
		UniversalPipeline,
		HDPipeline
	}

	[CompilerGenerated]
	private sealed class OKPCHDKMHCP
	{
		public Action<Material> callback;

		public OKPCHDKMHCP()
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

		internal void MOBBKGGGKLM(string path, UnityEngine.Object obj, object o)
		{
			if (obj != null)
			{
				Material obj2 = new Material(obj as Shader)
				{
					hideFlags = HideFlags.DontSave
				};
				callback?.Invoke(obj2);
			}
			else
			{
				callback?.Invoke(null);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GCCBDJKDOFE<T>
	{
		public string relativePath;

		public GCCBDJKDOFE()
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

		internal T KJMBINLKLAO()
		{
			KW_SerializeData kW_SerializeData = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<KW_SerializeData>(relativePath);
			T result = kW_SerializeData.CPHAJOBJLKL<T>();
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(kW_SerializeData);
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class HLKOFAFDLKP<T> where T : class
	{
		public Action<T> callback;

		public HLKOFAFDLKP()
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

		internal void HJCOCDDBMNL(string path, UnityEngine.Object obj, object userdata)
		{
			NFNNFOPKCJI<T> CS_0024_003C_003E8__locals6 = new NFNNFOPKCJI<T>();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals6.obj = obj;
			if (CS_0024_003C_003E8__locals6.obj != null)
			{
				(CS_0024_003C_003E8__locals6.obj as KW_SerializeData).LMJKIMMAKEA((T serDataObj) =>
				{
					CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.callback?.Invoke(serDataObj);
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals6.obj);
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class NFNNFOPKCJI<T> where T : class
	{
		public UnityEngine.Object obj;

		public HLKOFAFDLKP<T> CS_0024_003C_003E8__locals1;

		internal void MBFIMBLFAFP(T serDataObj)
		{
			CS_0024_003C_003E8__locals1.callback?.Invoke(serDataObj);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(obj);
		}

		public NFNNFOPKCJI()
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
	private sealed class ABBGFGHNHDK
	{
		public Vector3 bounds;

		public Action<Mesh> callback;

		internal void LOACOBOMONK(string path, UnityEngine.Object o, object userdata)
		{
			if (o != null)
			{
				Mesh mesh = o as Mesh;
				mesh.bounds = new Bounds(Vector3.zero, bounds);
				callback?.Invoke(mesh);
			}
		}

		public ABBGFGHNHDK()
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
	private sealed class AGOMPHFFPKN
	{
		public FilterMode filterMode;

		public TextureWrapMode wrapMode;

		public Action<Texture2D> callback;

		public AGOMPHFFPKN()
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

		internal void AIGNPLKMDMN(string path, UnityEngine.Object obj, object userdata)
		{
			NEPGEJABCHM CS_0024_003C_003E8__locals6 = new NEPGEJABCHM();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals6.obj = obj;
			if (CS_0024_003C_003E8__locals6.obj != null)
			{
				(CS_0024_003C_003E8__locals6.obj as KW_TextureData).LMJKIMMAKEA(filterMode, wrapMode, (UnityEngine.Object textData) =>
				{
					CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.callback?.Invoke(textData as Texture2D);
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals6.obj);
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class NEPGEJABCHM
	{
		public UnityEngine.Object obj;

		public AGOMPHFFPKN CS_0024_003C_003E8__locals1;

		public NEPGEJABCHM()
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

		internal void LFIKBJIKLCA(UnityEngine.Object textData)
		{
			CS_0024_003C_003E8__locals1.callback?.Invoke(textData as Texture2D);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(obj);
		}
	}

	private static float CKKKEDKGNMM;

	private static float HHPOIOBHEKG;

	public static void NMENEGNDIFB(Light AKGFJPOGHIF, string LOFOELMBDBM, LightEvent JAJALACCNCB)
	{
		if (AKGFJPOGHIF == null)
		{
			return;
		}
		CommandBuffer[] commandBuffers = AKGFJPOGHIF.GetCommandBuffers(JAJALACCNCB);
		foreach (CommandBuffer commandBuffer in commandBuffers)
		{
			if (commandBuffer.name == LOFOELMBDBM)
			{
				AKGFJPOGHIF.RemoveCommandBuffer(JAJALACCNCB, commandBuffer);
			}
		}
	}

	public static void PCIHEDKGFIN(this RenderTexture APGDOBGPBLP, string JHJLKDGJAJK, TextureFormat HECGDPCBOHH)
	{
	}

	public static void ABEJDCCHPIK(this Texture2D AJFJAIAOOCK, string JHJLKDGJAJK)
	{
	}

	public static void OHPHKOCAHFB(params UnityEngine.Object[] ILMGCCFPDEN)
	{
		UnityEngine.Object[] array;
		if (!Application.isPlaying)
		{
			array = ILMGCCFPDEN;
			foreach (UnityEngine.Object obj in array)
			{
				if (obj != null)
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
			}
			return;
		}
		array = ILMGCCFPDEN;
		foreach (UnityEngine.Object obj2 in array)
		{
			if (obj2 != null)
			{
				UnityEngine.Object.Destroy(obj2);
			}
		}
	}

	public static void BDOENEBHOOK(this CommandBuffer EJAPKFKLGAL, string KPCLALOPPDC, bool DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM)
		{
			EJAPKFKLGAL.EnableShaderKeyword(KPCLALOPPDC);
		}
		else
		{
			EJAPKFKLGAL.EnableShaderKeyword(KPCLALOPPDC);
		}
	}

	public static void NCHDMBKNBEC(string JHJLKDGJAJK, bool KAPNKALOIBL = true, FilterMode MJOJBJIMBME = FilterMode.Bilinear, TextureWrapMode INNNFBOHCLE = TextureWrapMode.Repeat, Action<Texture2D> JJKNCOLEFOO = null)
	{
		AGOMPHFFPKN CS_0024_003C_003E8__locals11 = new AGOMPHFFPKN();
		CS_0024_003C_003E8__locals11.filterMode = MJOJBJIMBME;
		CS_0024_003C_003E8__locals11.wrapMode = INNNFBOHCLE;
		CS_0024_003C_003E8__locals11.callback = JJKNCOLEFOO;
		string lJOKKHADJFE = JHJLKDGJAJK.Replace("\\", "/") + ".asset";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<KW_TextureData>(lJOKKHADJFE, (string path, UnityEngine.Object obj, object userdata) =>
		{
			NEPGEJABCHM CS_0024_003C_003E8__locals13 = new NEPGEJABCHM();
			CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals11;
			CS_0024_003C_003E8__locals13.obj = obj;
			if (CS_0024_003C_003E8__locals13.obj != null)
			{
				(CS_0024_003C_003E8__locals13.obj as KW_TextureData).LMJKIMMAKEA(CS_0024_003C_003E8__locals11.filterMode, CS_0024_003C_003E8__locals11.wrapMode, (UnityEngine.Object textData) =>
				{
					CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.callback?.Invoke(textData as Texture2D);
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals13.obj);
				});
			}
		});
	}

	public static string BIPJFPEPAFL()
	{
		string text = Path.Combine(NEJNFLJHLPG.ILBMJJGCBMH, "WaterSystemData");
		if (true)
		{
			return text;
		}
		if (Directory.Exists(text))
		{
			return text;
		}
		string[] directories = Directory.GetDirectories(Application.dataPath, "WaterSystemData", SearchOption.AllDirectories);
		if (directories.Length != 0 && Directory.Exists(directories[0]))
		{
			return directories[0];
		}
		Debug.LogError("Can't find 'Assets/StreamingAssets/WaterSystemData' data folder");
		return string.Empty;
	}

	public static void OOIGPKDOHFL()
	{
		if (!Application.isPlaying)
		{
			HHPOIOBHEKG = Time.realtimeSinceStartup - CKKKEDKGNMM;
			CKKKEDKGNMM = Time.realtimeSinceStartup;
		}
	}

	public static void NMENEGNDIFB(Camera FIDKFDAAMKD, string LOFOELMBDBM, params CameraEvent[] BDPLKFFDLCC)
	{
		if (FIDKFDAAMKD == null)
		{
			return;
		}
		foreach (CameraEvent evt in BDPLKFFDLCC)
		{
			CommandBuffer[] commandBuffers = FIDKFDAAMKD.GetCommandBuffers(evt);
			foreach (CommandBuffer commandBuffer in commandBuffers)
			{
				if (commandBuffer.name == LOFOELMBDBM)
				{
					FIDKFDAAMKD.RemoveCommandBuffer(evt, commandBuffer);
				}
			}
		}
	}

	public static async Task<T> GNAJMIADGJF<T>(string JIEAKDGBENP)
	{
		GCCBDJKDOFE<T> CS_0024_003C_003E8__locals3 = new GCCBDJKDOFE<T>();
		string fileNameWithoutExtenstion = JIEAKDGBENP + ".asset";
		CS_0024_003C_003E8__locals3.relativePath = JIEAKDGBENP.Replace("\\", "/") + ".asset";
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(CS_0024_003C_003E8__locals3.relativePath))
		{
			return await BDIAFAMLKEA.IOOKOJONOME(() =>
			{
				KW_SerializeData kW_SerializeData = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<KW_SerializeData>(CS_0024_003C_003E8__locals3.relativePath);
				T result = kW_SerializeData.CPHAJOBJLKL<T>();
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(kW_SerializeData);
				return result;
			});
		}
		try
		{
			using FileStream fileStream = File.Open(fileNameWithoutExtenstion, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
			using GZipStream decompressionStream = new GZipStream(fileStream, CompressionMode.Decompress);
			using MemoryStream stream = new MemoryStream();
			await decompressionStream.CopyToAsync(stream);
			stream.Seek(0L, SeekOrigin.Begin);
			return (T)new BinaryFormatter().Deserialize(stream);
		}
		catch (Exception ex)
		{
			Debug.Log("Error Deserialize From File " + Path.GetFileName(fileNameWithoutExtenstion) + Environment.NewLine + ex.Message);
			return default;
		}
	}

	public static float FJGEBJEBPJG()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ != 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ != 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_0008: ldarg 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Invalid branch target*/;
	}

	public static void LBKPPLFJAJP(Camera FIDKFDAAMKD)
	{
		ScriptableRenderContext context = LGAKJCFHAAN.GACICCFIKJK();
		UniversalRenderPipeline.RenderSingleCamera(context, FIDKFDAAMKD);
	}

	public static byte[] CEBNFNIGIFL(byte[] LAPECPONGPF, byte[] HDONKAAPFGN)
	{
		byte[] array = new byte[LAPECPONGPF.Length + HDONKAAPFGN.Length];
		Buffer.BlockCopy(LAPECPONGPF, 0, array, 0, LAPECPONGPF.Length);
		Buffer.BlockCopy(HDONKAAPFGN, 0, array, LAPECPONGPF.Length, HDONKAAPFGN.Length);
		return array;
	}

	public static void NNFGJBHFGOA(string HLDBBEAKJIB, object DMLAAAJAFLL)
	{
	}

	private static HFCLNABGOPP CIEPICEHAIP()
	{
		if (GraphicsSettings.renderPipelineAsset != null)
		{
			string text = GraphicsSettings.renderPipelineAsset.GetType().ToString();
			if (text.Contains("HDRenderPipelineAsset"))
			{
				return HFCLNABGOPP.HDPipeline;
			}
			if (text.Contains("UniversalRenderPipelineAsset"))
			{
				return HFCLNABGOPP.UniversalPipeline;
			}
			return HFCLNABGOPP.Unsupported;
		}
		return HFCLNABGOPP.BuiltInPipeline;
	}

	public static CameraEvent IMJLLCLDAJP(Camera OIJBBNILBJH)
	{
		if (OIJBBNILBJH.actualRenderingPath == RenderingPath.DeferredLighting || OIJBBNILBJH.actualRenderingPath == RenderingPath.DeferredShading)
		{
			return CameraEvent.BeforeGBuffer;
		}
		return CameraEvent.BeforeDepthTexture;
	}

	public static void KGKDPDMBPNM(string DKHGBAMAFGN, Action<Material> JJKNCOLEFOO)
	{
		OKPCHDKMHCP CS_0024_003C_003E8__locals3 = new OKPCHDKMHCP();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Shader>(DKHGBAMAFGN, (string path, UnityEngine.Object obj, object o) =>
		{
			if (obj != null)
			{
				Material obj2 = new Material(obj as Shader)
				{
					hideFlags = HideFlags.DontSave
				};
				CS_0024_003C_003E8__locals3.callback?.Invoke(obj2);
			}
			else
			{
				CS_0024_003C_003E8__locals3.callback?.Invoke(null);
			}
		});
	}

	public static void BDOENEBHOOK(this Material DJJEAPHOLIM, string KPCLALOPPDC, bool DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM)
		{
			DJJEAPHOLIM.EnableKeyword(KPCLALOPPDC);
		}
		else
		{
			DJJEAPHOLIM.DisableKeyword(KPCLALOPPDC);
		}
	}

	public static void EGAJMLJBKKO(RenderTexture DCPJCKFKKAP, Material GBHHJDCNCLH, int BLCEFMLOIFG = 0)
	{
		if (GBHHJDCNCLH.SetPass(BLCEFMLOIFG))
		{
			Graphics.SetRenderTarget(DCPJCKFKKAP);
			GL.PushMatrix();
			GL.LoadOrtho();
			GL.Begin(7);
			Vector3 v = new Vector3(0f, 0f, 0f);
			GL.TexCoord(v);
			GL.Vertex(v);
			Vector3 v2 = new Vector3(1f, 0f, 0f);
			GL.TexCoord(v2);
			GL.Vertex(v2);
			Vector3 v3 = new Vector3(1f, 1f, 0f);
			GL.TexCoord(v3);
			GL.Vertex(v3);
			Vector3 v4 = new Vector3(0f, 1f, 0f);
			GL.TexCoord(v4);
			GL.Vertex(v4);
			GL.End();
			GL.PopMatrix();
		}
	}

	public static void PKMBDLAAKGF(RenderTexture APGDOBGPBLP, Color DEMILDDLMBN)
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = APGDOBGPBLP;
		GL.Clear(clearDepth: true, clearColor: true, DEMILDDLMBN);
		RenderTexture.active = active;
	}

	public static async Task<Mesh> KLDHJMEALNP(string OGANFKFCCHH, Vector3 DFADCJIPDON)
	{
		string text = OGANFKFCCHH.Replace("\\", "/");
		Mesh mesh = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Mesh>(text + ".asset");
		mesh.bounds = new Bounds(Vector3.zero, DFADCJIPDON);
		return mesh;
	}

	public static float NOINMHMPKMJ()
	{
		if (Application.isPlaying)
		{
			return Time.deltaTime;
		}
		return HHPOIOBHEKG;
	}

	public static RenderTextureFormat HLACFLGNKGB()
	{
		if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float))
		{
			return RenderTextureFormat.RGB111110Float;
		}
		if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB2101010))
		{
			return RenderTextureFormat.ARGB2101010;
		}
		return RenderTextureFormat.DefaultHDR;
	}

	public static void NJPMBDONFMB(params RenderTexture[] IJPOCFJIKKF)
	{
		for (int i = 0; i < IJPOCFJIKKF.Length; i++)
		{
			if (!(IJPOCFJIKKF[i] == null))
			{
				IJPOCFJIKKF[i].Release();
				IJPOCFJIKKF[i] = null;
			}
		}
	}

	public static void AKHGLHFHNDI<T>(string JIEAKDGBENP, Action<T> JJKNCOLEFOO) where T : class
	{
		HLKOFAFDLKP<T> CS_0024_003C_003E8__locals4 = new HLKOFAFDLKP<T>();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		string lJOKKHADJFE = JIEAKDGBENP.Replace("\\", "/") + ".asset";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<KW_SerializeData>(lJOKKHADJFE, (string path, UnityEngine.Object obj, object userdata) =>
		{
			NFNNFOPKCJI<T> CS_0024_003C_003E8__locals9 = new NFNNFOPKCJI<T>();
			CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals4;
			CS_0024_003C_003E8__locals9.obj = obj;
			if (CS_0024_003C_003E8__locals9.obj != null)
			{
				(CS_0024_003C_003E8__locals9.obj as KW_SerializeData).LMJKIMMAKEA((T serDataObj) =>
				{
					CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.callback?.Invoke(serDataObj);
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals9.obj);
				});
			}
		});
	}

	public static async Task<Texture2D> DEPGCGLOPGE(string JHJLKDGJAJK, bool KAPNKALOIBL = true, FilterMode MJOJBJIMBME = FilterMode.Bilinear, TextureWrapMode INNNFBOHCLE = TextureWrapMode.Repeat)
	{
		string lJOKKHADJFE = JHJLKDGJAJK.Replace("\\", "/") + ".asset";
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE))
		{
			KW_TextureData kW_TextureData = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<KW_TextureData>(lJOKKHADJFE);
			Texture2D result = kW_TextureData.CPHAJOBJLKL(MJOJBJIMBME, INNNFBOHCLE);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(kW_TextureData);
			return result;
		}
		if (!File.Exists(JHJLKDGJAJK + ".gz"))
		{
			Debug.LogError("Can't find the file: " + JHJLKDGJAJK);
			return null;
		}
		try
		{
			Texture2D texture2D;
			using (FileStream fileStream = File.Open(JHJLKDGJAJK + ".gz", FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
			{
				using (GZipStream gzip = new GZipStream(fileStream, CompressionMode.Decompress))
				{
					using MemoryStream stream = new MemoryStream();
					await gzip.CopyToAsync(stream);
					byte[] rawTextureDataWithInfo = new byte[stream.Length];
					stream.Seek(0L, SeekOrigin.Begin);
					await stream.ReadAsync(rawTextureDataWithInfo, 0, rawTextureDataWithInfo.Length);
					TextureFormat textureFormat = (TextureFormat)BitConverter.ToInt32(rawTextureDataWithInfo, 0);
					int width = BitConverter.ToInt32(rawTextureDataWithInfo, 4);
					int height = BitConverter.ToInt32(rawTextureDataWithInfo, 8);
					byte[] array = new byte[rawTextureDataWithInfo.Length - 12];
					Array.Copy(rawTextureDataWithInfo, 12, array, 0, array.Length);
					texture2D = new Texture2D(width, height, textureFormat, mipChain: false, linear: true);
					texture2D.filterMode = MJOJBJIMBME;
					texture2D.wrapMode = INNNFBOHCLE;
					texture2D.LoadRawTextureData(array);
					texture2D.Apply();
					stream.Close();
					gzip.Close();
				}
				fileStream.Close();
			}
			return texture2D;
		}
		catch (Exception ex)
		{
			Debug.LogError("ReadTextureFromFileAsync error: " + ex.Message);
			return null;
		}
	}

	public static void NCEJJOPECAA(Material DJJEAPHOLIM)
	{
		if (DJJEAPHOLIM != null && DJJEAPHOLIM.shader != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DJJEAPHOLIM.shader);
		}
		if (!Application.isPlaying)
		{
			if (DJJEAPHOLIM != null)
			{
				UnityEngine.Object.DestroyImmediate(DJJEAPHOLIM);
			}
		}
		else if (DJJEAPHOLIM != null)
		{
			UnityEngine.Object.Destroy(DJJEAPHOLIM);
		}
	}

	public static bool BOHBIBECGIO(Camera FIDKFDAAMKD, string LOFOELMBDBM, params CameraEvent[] JPNKHDOIHPA)
	{
		if (FIDKFDAAMKD == null)
		{
			return false;
		}
		foreach (CameraEvent evt in JPNKHDOIHPA)
		{
			CommandBuffer[] commandBuffers = FIDKFDAAMKD.GetCommandBuffers(evt);
			for (int j = 0; j < commandBuffers.Length; j++)
			{
				if (commandBuffers[j].name == LOFOELMBDBM)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void JIACLGOPPIA(params UnityEngine.Object[] ILMGCCFPDEN)
	{
		foreach (UnityEngine.Object obj in ILMGCCFPDEN)
		{
			if (obj != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(obj);
			}
		}
	}

	public static Material GKGLLNJPEDM(string DKHGBAMAFGN)
	{
		Shader shader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>(DKHGBAMAFGN);
		if (shader == null)
		{
			Debug.LogError("着色器未找到: " + DKHGBAMAFGN);
		}
		return new Material(shader)
		{
			hideFlags = HideFlags.DontSave
		};
	}

	public static void KIFNJFPFGOF(Vector3[] JDEPPHKMMHG, int[] PIAHCADMAKO, Vector2[] GOKNMDIDKNB, Vector4[] NIIGCJIMPPJ, string JHJLKDGJAJK)
	{
		SerializableMeshInfo serializableMeshInfo = new SerializableMeshInfo();
		serializableMeshInfo.verticesX = new float[JDEPPHKMMHG.Length];
		serializableMeshInfo.verticesY = new float[JDEPPHKMMHG.Length];
		serializableMeshInfo.verticesZ = new float[JDEPPHKMMHG.Length];
		serializableMeshInfo.tris = new int[PIAHCADMAKO.Length];
		serializableMeshInfo.uv_x = new float[GOKNMDIDKNB.Length];
		serializableMeshInfo.uv_y = new float[GOKNMDIDKNB.Length];
		serializableMeshInfo.uv2_x = new float[NIIGCJIMPPJ.Length];
		serializableMeshInfo.uv2_y = new float[NIIGCJIMPPJ.Length];
		serializableMeshInfo.uv2_z = new float[NIIGCJIMPPJ.Length];
		serializableMeshInfo.uv2_w = new float[NIIGCJIMPPJ.Length];
		for (int i = 0; i < JDEPPHKMMHG.Length; i++)
		{
			serializableMeshInfo.verticesX[i] = JDEPPHKMMHG[i].x;
			serializableMeshInfo.verticesY[i] = JDEPPHKMMHG[i].y;
			serializableMeshInfo.verticesZ[i] = JDEPPHKMMHG[i].z;
		}
		for (int j = 0; j < PIAHCADMAKO.Length; j++)
		{
			serializableMeshInfo.tris[j] = PIAHCADMAKO[j];
		}
		for (int k = 0; k < GOKNMDIDKNB.Length; k++)
		{
			serializableMeshInfo.uv_x[k] = GOKNMDIDKNB[k].x;
			serializableMeshInfo.uv_y[k] = GOKNMDIDKNB[k].y;
		}
		for (int l = 0; l < NIIGCJIMPPJ.Length; l++)
		{
			serializableMeshInfo.uv2_x[l] = NIIGCJIMPPJ[l].x;
			serializableMeshInfo.uv2_y[l] = NIIGCJIMPPJ[l].y;
			serializableMeshInfo.uv2_z[l] = NIIGCJIMPPJ[l].z;
			serializableMeshInfo.uv2_w[l] = NIIGCJIMPPJ[l].w;
		}
		NNFGJBHFGOA(JHJLKDGJAJK, serializableMeshInfo);
	}

	public static RenderTexture JLCBMPAIHCJ(RenderTexture APGDOBGPBLP, int FGCMPAFPBJP, int KLCPEBDGJAM, int KABDNJFGKME, RenderTextureFormat BBKGLKJHKAJ, Color? KBICGEOFFCA = null, bool JMBIMHFNJDD = false, bool EBBEOJMKNPD = false, TextureWrapMode INNNFBOHCLE = TextureWrapMode.Repeat, FilterMode MJOJBJIMBME = FilterMode.Bilinear)
	{
		if (APGDOBGPBLP == null || APGDOBGPBLP.width != FGCMPAFPBJP || APGDOBGPBLP.height != KLCPEBDGJAM)
		{
			if (APGDOBGPBLP != null)
			{
				APGDOBGPBLP.Release();
				APGDOBGPBLP = null;
			}
			APGDOBGPBLP = new RenderTexture(FGCMPAFPBJP, KLCPEBDGJAM, KABDNJFGKME, BBKGLKJHKAJ, RenderTextureReadWrite.Linear);
			if (JMBIMHFNJDD)
			{
				APGDOBGPBLP.enableRandomWrite = JMBIMHFNJDD;
			}
			if (INNNFBOHCLE != TextureWrapMode.Repeat)
			{
				APGDOBGPBLP.wrapMode = INNNFBOHCLE;
			}
			if (MJOJBJIMBME != FilterMode.Bilinear)
			{
				APGDOBGPBLP.filterMode = MJOJBJIMBME;
			}
			if (KBICGEOFFCA.HasValue)
			{
				PKMBDLAAKGF(APGDOBGPBLP, KBICGEOFFCA.Value);
			}
			if (EBBEOJMKNPD)
			{
				APGDOBGPBLP.useMipMap = true;
			}
		}
		return APGDOBGPBLP;
	}

	public static Vector3 BLLLJKDJBIE(Camera FIDKFDAAMKD, float AEIPCNLMLBC, float KDCPOHLFPOK)
	{
		Vector3 position = FIDKFDAAMKD.transform.position;
		Vector3 normalized = (FIDKFDAAMKD.ViewportToWorldPoint(new Vector3(0.5f, 0f, FIDKFDAAMKD.nearClipPlane)) - position).normalized;
		float t = Vector3.Dot(normalized, Vector3.right) / 2f + 0.5f;
		float t2 = Vector3.Dot(normalized, Vector3.forward) / 2f + 0.5f;
		float num = Mathf.Lerp(0f - AEIPCNLMLBC, AEIPCNLMLBC, t) * 0.5f;
		float num2 = Mathf.Lerp(0f - AEIPCNLMLBC, AEIPCNLMLBC, t2) * 0.5f;
		return new Vector3(position.x + num, KDCPOHLFPOK, position.z + num2);
	}

	public static void JFNAIMBPNJP(string OGANFKFCCHH, Vector3 DFADCJIPDON, Action<Mesh> JJKNCOLEFOO)
	{
		ABBGFGHNHDK CS_0024_003C_003E8__locals4 = new ABBGFGHNHDK();
		CS_0024_003C_003E8__locals4.bounds = DFADCJIPDON;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		string text = OGANFKFCCHH.Replace("\\", "/");
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Mesh>(text + ".asset", (string path, UnityEngine.Object o, object userdata) =>
		{
			if (o != null)
			{
				Mesh mesh = o as Mesh;
				mesh.bounds = new Bounds(Vector3.zero, CS_0024_003C_003E8__locals4.bounds);
				CS_0024_003C_003E8__locals4.callback?.Invoke(mesh);
			}
		});
	}
}

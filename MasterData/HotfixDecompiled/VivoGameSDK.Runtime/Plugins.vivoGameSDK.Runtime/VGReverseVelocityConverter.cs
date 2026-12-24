namespace Plugins.vivoGameSDK.Runtime
{
	public class VGReverseVelocityConverter : MonoBehaviour
	{
		private static readonly object _lock = new object();

		private static volatile VGReverseVelocityConverter _instance;

		[Header("Shader References")]
		[SerializeField]
		private ComputeShader shaderAsset;

		private ComputeShader cs;

		private int kernel;

		private bool isInitialized;

		public static VGReverseVelocityConverter Instance
		{
			get
			{
				if (_instance == null)
				{
					lock (_lock)
					{
						if (_instance == null)
						{
							_instance = new GameObject("VGReverseVelocityConverter").AddComponent<VGReverseVelocityConverter>();
						}
					}
				}
				return _instance;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void AutoInitialize()
		{
			_ = Instance;
		}

		private void Awake()
		{
			if (_instance != null && _instance != this)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			_instance = this;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			Initialize();
		}

		private void Initialize()
		{
			if (isInitialized)
			{
				return;
			}
			if (shaderAsset != null)
			{
				cs = shaderAsset;
			}
			else
			{
				LoadShaderAutomatically();
			}
			if (cs != null)
			{
				kernel = cs.FindKernel("CSMain");
				if (kernel >= 0)
				{
					isInitialized = true;
					UnityEngine.Debug.Log("VivoGameDemoLog: VGReverseVelocityConverter: Successfully initialized");
				}
				else
				{
					UnityEngine.Debug.LogError("VivoGameDemoLog: VGReverseVelocityConverter: Failed to find CSMain kernel in shader");
				}
			}
			else
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: VGReverseVelocityConverter: Shader not available, QV2 path does not require this converter");
			}
		}

		private void LoadShaderAutomatically()
		{
			cs = null;
		}

		public void Convert(RenderTexture curVelocity, RenderTexture curDepth, RenderTexture prevDepth, RenderTexture outReverse, float longJitter, float shortJitter, float prevLongJitter = 0f, float prevShortJitter = 0f)
		{
			if (!isInitialized || cs == null)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: VGReverseVelocityConverter: Not initialized or shader not loaded");
				return;
			}
			if (curVelocity == null || prevDepth == null || outReverse == null)
			{
				UnityEngine.Debug.LogWarning("VivoGameDemoLog: VGReverseVelocityConverter: Invalid render texture parameters");
				return;
			}
			cs.SetTexture(kernel, "_CurVelocityTex", curVelocity);
			cs.SetTexture(kernel, "_CurDepthTex", curDepth);
			cs.SetTexture(kernel, "_PrevDepthTex", prevDepth);
			cs.SetTexture(kernel, "_OutReverseVelocity", outReverse);
			cs.SetFloats("_TexSize", outReverse.width, outReverse.height);
			cs.SetFloats("_JitterCurPixels", longJitter, shortJitter);
			cs.SetFloats("_JitterPrevPixels", prevLongJitter, prevShortJitter);
			cs.SetInt("_ReverseDepth", 1);
			int threadGroupsX = Mathf.CeilToInt((float)outReverse.width / 8f);
			int threadGroupsY = Mathf.CeilToInt((float)outReverse.height / 8f);
			cs.Dispatch(kernel, threadGroupsX, threadGroupsY, 1);
		}
	}
}

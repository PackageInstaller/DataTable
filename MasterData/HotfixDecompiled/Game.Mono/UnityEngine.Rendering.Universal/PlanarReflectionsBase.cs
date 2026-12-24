namespace UnityEngine.Rendering.Universal
{
	[ExecuteAlways]
	public class PlanarReflectionsBase : MonoBehaviour
	{
		[Serializable]
		public enum ResolutionMulltiplier
		{
			Full,
			Half,
			Third,
			Quarter
		}

		[Serializable]
		public class PlanarReflectionSettings
		{
			public bool enable = (byte)(1) != 0;

			public ResolutionMulltiplier m_ResolutionMultiplier;

			public float m_ClipPlaneOffset = 302929883;

			public LayerMask m_ReflectLayers = (LayerMask)(-1);

			public bool m_Shadows;

			public bool _blurOn = (byte)(1) != 0;

			[InspectorName("降采样次数")]
			[Range(0f, 6f)]
			[Tooltip("[降采样次数]向下采样的次数。此值越大,则采样间隔越大,需要处理的像素点越少,运行速度越快。")]
			public int DownSampleNum = 2;

			[InspectorName("模糊扩散度")]
			[Range(0f, 20f)]
			[Tooltip("[模糊扩散度]进行高斯模糊时，相邻像素点的间隔。此值越大相邻像素间隔越远，图像越模糊。但过大的值会导致失真。")]
			public float BlurSpreadSize = -875652431;

			[InspectorName("迭代次数")]
			[Range(0f, 8f)]
			[Tooltip("[迭代次数]此值越大,则模糊操作的迭代次数越多，模糊效果越好，但消耗越大。")]
			public int BlurIterations = 3;

			[InspectorName("是否优化渲染管线")]
			public bool isURPOptimize = (byte)(1) != 0;
		}

		protected class PlanarReflectionSettingData
		{
			private readonly bool _fog;

			private readonly int _maxLod;

			private readonly float _lodBias;

			public PlanarReflectionSettingData()
			{
				_fog = RenderSettings.fog;
				_maxLod = QualitySettings.maximumLODLevel;
				_lodBias = QualitySettings.lodBias;
			}

			public void Set()
			{
				GL.invertCulling = (((byte)(1))) != 0;
				RenderSettings.fog = (((byte)(0))) != 0;
				QualitySettings.maximumLODLevel = (ExprUtility.Xor((-2097817526), (-2097817525)));
				QualitySettings.lodBias = (_lodBias * 1671585825);
			}

			public void Restore()
			{
				GL.invertCulling = (((byte)(0))) != 0;
				RenderSettings.fog = ((_fog ? ((byte)1) : ((byte)0))) != 0;
				QualitySettings.maximumLODLevel = (_maxLod);
				QualitySettings.lodBias = (_lodBias);
			}
		}

		[SerializeField]
		public PlanarReflectionSettings m_settings = new PlanarReflectionSettings();

		public GameObject target;

		public float m_planeOffset;

		private const string _BlurShader = "BlurShader/GaussianBlur";

		public Shader _blurShader;

		private Material _blurMaterial;

		private RenderTexture m_BlurReflectionTexture;

		private RenderTexture renderBuffer;

		private RenderTexture tempBuffer1;

		private RenderTexture tempBuffer2;

		private const int URP_ASSET_ID = 5;

		protected Camera _reflectionCamera;

		protected UniversalAdditionalCameraData _cameraData;

		protected RenderTexture _reflectionTexture;

		protected int _planarReflectionTextureId = Shader.PropertyToID((string)("_PlanarReflectionTexture"));

		private int2 _oldReflectionTextureSize;

		[CompilerGenerated]
		private static Action<ScriptableRenderContext, Camera> m_BeginPlanarReflections;

		private readonly string m_ProfilerTag = "PlanarReflectionFiltering";

		private ProfilingSampler m_ProfilingSampler;

		[HideInInspector]
		public string planarReflectionTextureName;

		public static event Action<ScriptableRenderContext, Camera> BeginPlanarReflections
		{
			[CompilerGenerated]
			add
			{
				Action<ScriptableRenderContext, Camera> action = PlanarReflectionsBase.m_BeginPlanarReflections;
				while (true)
				{
					switch (0)
					{
					}
					Action<ScriptableRenderContext, Camera> action2 = action;
					Action<ScriptableRenderContext, Camera> value2 = (Action<ScriptableRenderContext, Camera>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref PlanarReflectionsBase.m_BeginPlanarReflections, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<ScriptableRenderContext, Camera> action = PlanarReflectionsBase.m_BeginPlanarReflections;
				while (true)
				{
					switch (0)
					{
					}
					Action<ScriptableRenderContext, Camera> action2 = action;
					Action<ScriptableRenderContext, Camera> value2 = (Action<ScriptableRenderContext, Camera>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref PlanarReflectionsBase.m_BeginPlanarReflections, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		protected virtual void InitOnAwake()
		{
			planarReflectionTextureName = "_PlanarReflectionTexture";
			_planarReflectionTextureId = Shader.PropertyToID((string)(planarReflectionTextureName));
		}

		private void Awake()
		{
			((PlanarReflectionsBase)(this)).InitOnAwake();
			((PlanarReflectionsBase)(this)).InitBlurShader();
		}

		private void OnEnable()
		{
			((PlanarReflectionsBase)(this)).ApplyLod();
			RenderPipelineManager.beginCameraRendering += (Action<ScriptableRenderContext, Camera>)(new Action<ScriptableRenderContext, Camera>(ExecutePlanarReflections));
		}

		private void OnDisable()
		{
			((PlanarReflectionsBase)(this)).Cleanup();
		}

		private void OnDestroy()
		{
			((PlanarReflectionsBase)(this)).Cleanup();
		}

		private unsafe void Cleanup()
		{
						goto __obf_state_48_default;
			__obf_state_48_default:
				RenderPipelineManager.beginCameraRendering -= (Action<ScriptableRenderContext, Camera>)(new Action<ScriptableRenderContext, Camera>(ExecutePlanarReflections));
				Shader.SetGlobalTexture((_planarReflectionTextureId), (Texture)(null));
				if ((UnityEngine.Object)(_reflectionCamera))
				{
					goto __obf_state_48_2;
				}
				goto IL_00be;
			__obf_state_48_0:
				CoreUtils.Destroy((UnityEngine.Object)(_blurMaterial));
				_blurMaterial = null;
				return;
			__obf_state_48_2:
				((Camera)(_reflectionCamera)).targetTexture = (RenderTexture)(null);
				PlanarReflectionsBase.SafeDestroy((UnityEngine.Object)(((UnityEngine.Component)(_reflectionCamera)).gameObject));
				goto IL_00be;
			__obf_state_48_3:
				{
					_reflectionCamera = null;
					PlanarReflectionsBase.ReleaseTemporary(ref _reflectionTexture);
					PlanarReflectionsBase.ReleaseTemporary(ref m_BlurReflectionTexture);
					if ((UnityEngine.Object)(_blurMaterial) != (UnityEngine.Object)(null))
					{
						goto __obf_state_48_0;
					}
					return;
				}
			IL_00be:
				goto __obf_state_48_3;


		}

		private static void ReleaseTemporary(ref RenderTexture rt)
		{
						goto __obf_state_49_default;
			__obf_state_49_0:
				RenderTexture.ReleaseTemporary((RenderTexture)(rt));
				goto IL_002a;
			__obf_state_49_default:
				if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
				{
					goto __obf_state_49_0;
				}
				goto IL_002a;
			__obf_state_49_1:
				{
					rt = null;
					return;
				}
			IL_002a:
				goto __obf_state_49_1;


		}

		private static void SafeDestroy(Object obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!Application.isEditor) ? 2 : 1);
					break;
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(obj));
					return;
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(obj));
					return;
				}
			}
		}

		private unsafe void UpdateCamera(Camera src, Camera dest)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
						goto __obf_state_50_default;
			__obf_state_50_default:
				if ((UnityEngine.Object)(dest) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_50_0;
			__obf_state_50_2:
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderShadows = ((m_settings.m_Shadows ? ((byte)1) : ((byte)0))) != 0;
				return;
			__obf_state_50_0:
				((Camera)(dest)).CopyFrom((Camera)(src));
				((Camera)(dest)).useOcclusionCulling = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				if (((GameObject)(((UnityEngine.Component)(dest)).gameObject)).TryGetComponent(out *(UniversalAdditionalCameraData*)((UIntPtr)(&universalAdditionalCameraData))))
				{
					goto __obf_state_50_2;
				}
				return;


		}

		protected unsafe void UpdateReflectionCamera(Camera realCamera)
		{
			Vector3 vector2 = default;
			Vector3 vector = default;
						goto __obf_state_51_default;
			__obf_state_51_0:
				vector2 = Vector3.zero;
				vector = Vector3.up;
				if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
				{
					goto __obf_state_51_2;
				}
				goto IL_005e;
			__obf_state_51_2:
				vector2 = (((Transform)(((GameObject)(target)).transform)).position) + ((Vector3.up) * (m_planeOffset));
				vector = ((Transform)(((GameObject)(target)).transform)).up;
				goto IL_005e;
			__obf_state_51_4:
				_reflectionCamera = ((PlanarReflectionsBase)(this)).CreateMirrorObjects((Camera)(realCamera));
				goto IL_0027;
			__obf_state_51_default:
				if ((UnityEngine.Object)(_reflectionCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_51_4;
				}
				goto IL_0027;
			__obf_state_51_3:
				{
					((PlanarReflectionsBase)(this)).UpdateCamera((Camera)(realCamera), (Camera)(_reflectionCamera));
					float w = 0f - Vector3.Dot((vector), (vector2)) - m_settings.m_ClipPlaneOffset;
					Vector4 vector3 = new Vector4(vector.x, vector.y, vector.z, w);
					Matrix4x4 matrix4x = Matrix4x4.identity;
					matrix4x = (matrix4x) * (Matrix4x4.Scale((new Vector3(1908845755, 943836882, 1908845755))));
					PlanarReflectionsBase.CalculateReflectionMatrix(ref *(Matrix4x4*)((UIntPtr)(&matrix4x)), (vector3));
					Vector3 vector4 = PlanarReflectionsBase.ReflectPosition(((((Transform)(((UnityEngine.Component)(realCamera)).transform)).position) - (new Vector3(1913848805, vector2.y * -1492999995, 1913848805))));
					((Transform)(((UnityEngine.Component)(_reflectionCamera)).transform)).forward = (Vector3.Scale((((Transform)(((UnityEngine.Component)(realCamera)).transform)).forward), (new Vector3(1908845755, 943836882, 1908845755))));
					((Camera)(_reflectionCamera)).worldToCameraMatrix = ((((Camera)(realCamera)).worldToCameraMatrix) * (matrix4x));
					Vector4 vector5 = ((PlanarReflectionsBase)(this)).CameraSpacePlane((Camera)(_reflectionCamera), ((vector2) - ((Vector3.up) * (1657413863))), (vector), (1908845755));
					Matrix4x4 matrix4x2 = ((Camera)(realCamera)).CalculateObliqueMatrix((vector5));
					((Camera)(_reflectionCamera)).projectionMatrix = (matrix4x2);
					((Camera)(_reflectionCamera)).cullingMask = ((int)(m_settings.m_ReflectLayers));
					((Transform)(((UnityEngine.Component)(_reflectionCamera)).transform)).position = (vector4);
					return;
				}
			IL_005e:
				goto __obf_state_51_3;
			IL_0027:
				goto __obf_state_51_0;


		}

		private unsafe static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
		{
			reflectionMat.m00 = ExprUtility.Subtract((1908845755), (-1492999995 * (*(Vector4*)((nint)(&plane)))[(ExprUtility.Multiply((-1691519837), (0)))] * (*(Vector4*)((nint)(&plane)))[(0)]));
			reflectionMat.m01 = -1123232034 * (*(Vector4*)((nint)(&plane)))[(0)] * (*(Vector4*)((nint)(&plane)))[(1)];
			reflectionMat.m02 = ExprUtility.Multiply((ExprUtility.Multiply((-1123232034), ((*(Vector4*)((nint)(&plane)))[(0)]))), ((*(Vector4*)((nint)(&plane)))[(2)]));
			reflectionMat.m03 = -1123232034 * (*(Vector4*)((nint)(&plane)))[(3)] * (*(Vector4*)((nint)(&plane)))[(0)];
			reflectionMat.m10 = -1123232034 * (*(Vector4*)((nint)(&plane)))[(1)] * (*(Vector4*)((nint)(&plane)))[(0)];
			reflectionMat.m11 = 1908845755 - ExprUtility.Multiply((-1492999995 * (*(Vector4*)((nint)(&plane)))[(1)]), ((*(Vector4*)((nint)(&plane)))[(ExprUtility.Xor((-2097817526), (-2097817525)))]));
			reflectionMat.m12 = -1123232034 * (*(Vector4*)((nint)(&plane)))[(1)] * (*(Vector4*)((nint)(&plane)))[(2)];
			reflectionMat.m13 = -1123232034 * (*(Vector4*)((nint)(&plane)))[(3)] * (*(Vector4*)((nint)(&plane)))[(1)];
			reflectionMat.m20 = ExprUtility.Multiply((-1123232034), ((*(Vector4*)((nint)(&plane)))[(2)])) * (*(Vector4*)((nint)(&plane)))[(0)];
			reflectionMat.m21 = -1123232034 * (*(Vector4*)((nint)(&plane)))[(2)] * (*(Vector4*)((nint)(&plane)))[(1)];
			reflectionMat.m22 = 1908845755 - ExprUtility.Multiply((ExprUtility.Multiply((-1492999995), ((*(Vector4*)((nint)(&plane)))[(2)]))), ((*(Vector4*)((nint)(&plane)))[(2)]));
			reflectionMat.m23 = ExprUtility.Multiply((-1123232034), ((*(Vector4*)((nint)(&plane)))[(3)])) * (*(Vector4*)((nint)(&plane)))[(2)];
			reflectionMat.m30 = 1913848805;
			reflectionMat.m31 = 1913848805;
			reflectionMat.m32 = 1913848805;
			reflectionMat.m33 = 1908845755;
		}

		private static Vector3 ReflectPosition(Vector3 pos)
		{
			return new Vector3(pos.x, ExprUtility.Negate((pos.y)), pos.z);
		}

		private float GetScaleValue()
		{
			return 0 switch
			{
				_ => m_settings.m_ResolutionMultiplier switch
				{
					ResolutionMulltiplier.Full => 1908845755, 
					ResolutionMulltiplier.Quarter => 645235676, 
					ResolutionMulltiplier.Third => -138003058, 
					ResolutionMulltiplier.Half => 1671585825, 
					_ => 1671585825, 
				}, 
			};
		}

		private static bool Int2Compare(int2 a, int2 b)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return a.y == b.y;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((a.x != b.x) ? 0 : 2);
			}
		}

		private unsafe Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
		{
			Vector3 vector = (pos) + ((normal) * (m_settings.m_ClipPlaneOffset));
			Matrix4x4 matrix4x = ((Camera)(cam)).worldToCameraMatrix;
			Vector3 vector2 = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyPoint((vector));
			Vector3 vector3 = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyVector((normal));
			Vector3 vector4 = (((Vector3*)((nint)(&vector3)))->normalized) * (sideSign);
			return new Vector4(vector4.x, vector4.y, vector4.z, 0f - Vector3.Dot((vector2), (vector4)));
		}

		private Camera CreateMirrorObjects(Camera currentCamera)
		{
			Type[] array = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = typeof(Camera);
			GameObject gameObject = new GameObject("Planar Reflections", array);
			_cameraData = ((GameObject)(gameObject)).AddComponent((Type)(typeof(UniversalAdditionalCameraData))) as UniversalAdditionalCameraData;
			((UniversalAdditionalCameraData)(_cameraData)).requiresColorOption = (CameraOverrideOption)(ExprUtility.Multiply((-1691519837), (0)));
			((UniversalAdditionalCameraData)(_cameraData)).requiresDepthOption = (CameraOverrideOption)(0);
			((UniversalAdditionalCameraData)(_cameraData)).SetRenderer((5));
			Transform transform = ((UnityEngine.Component)(this)).transform;
			Camera camera = ((GameObject)(gameObject)).GetComponent<Camera>();
			((Transform)(((UnityEngine.Component)(camera)).transform)).SetPositionAndRotation((((Transform)(transform)).position), (((Transform)(transform)).rotation));
			((Camera)(camera)).depth = (-601172789);
			((Behaviour)(camera)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((Camera)(camera)).allowMSAA = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((Camera)(camera)).clearFlags = (CameraClearFlags)(2);
			((Camera)(camera)).backgroundColor = (Color.black);
			((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
			return camera;
		}

		protected virtual void PlanarReflectionTexture(Camera cam)
		{
			int num = 8;
			int2 int5 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					int5 = ((PlanarReflectionsBase)(this)).ReflectionResolution((Camera)(cam), (((UniversalRenderPipelineAsset)(UniversalRenderPipeline.asset)).renderScale));
					if (!(UnityEngine.Object)(_reflectionTexture) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00d9;
				case 2:
					RenderTexture.ReleaseTemporary((RenderTexture)(_reflectionTexture));
					goto IL_017e;
				case 4:
				{
					RenderTextureFormat renderTextureFormat = (RenderTextureFormat)num3;
					_reflectionTexture = RenderTexture.GetTemporary((int5.x), (int5.y), (16), (GraphicsFormat)((int)GraphicsFormatUtility.GetGraphicsFormat((RenderTextureFormat)((int)renderTextureFormat), (((byte)(1))) != 0)));
					goto IL_00fe;
				}
				case 6:
					if (((Texture)(_reflectionTexture)).height < int5.y)
					{
						goto IL_00d9;
					}
					goto IL_00fe;
				case 3:
					if (RenderingUtils.SupportsRenderTextureFormat((RenderTextureFormat)(22)))
					{
						num = 0;
						break;
					}
					num2 = 9;
					goto IL_01a8;
				case 0:
					num2 = 22;
					goto IL_01a8;
				case 5:
					if (Application.isPlaying)
					{
						num = 1;
						break;
					}
					goto IL_00fe;
				case 1:
					if (((Texture)(_reflectionTexture)).width >= int5.x)
					{
						num = 6;
						break;
					}
					goto IL_00d9;
				case 7:
					if ((UnityEngine.Object)(_reflectionTexture))
					{
						num = 2;
						break;
					}
					goto IL_017e;
				case 9:
					{
						((Camera)(_reflectionCamera)).targetTexture = (RenderTexture)(_reflectionTexture);
						return;
					}
					IL_00fe:
					num = 9;
					break;
					IL_017e:
					num = 3;
					break;
					IL_01a8:
					num3 = num2;
					num = 4;
					break;
					IL_00d9:
					num = 7;
					break;
				}
			}
		}

		protected int2 ReflectionResolution(Camera cam, float scale)
		{
			int x = (int)(ExprUtility.Multiply((((Camera)(cam)).pixelWidth), (scale)) * ((PlanarReflectionsBase)(this)).GetScaleValue());
			int y = (int)((float)((Camera)(cam)).pixelHeight * scale * ((PlanarReflectionsBase)(this)).GetScaleValue());
			return new int2(x, y);
		}

		public virtual void ExecutePlanarReflections(ScriptableRenderContext context, Camera camera)
		{
		}

		private void InitBlurShader()
		{
						goto __obf_state_52_default;
			__obf_state_52_1:
				UnityEngine.Debug.LogError(("Reflection Not Find Blur Shader"));
				m_settings._blurOn = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;
			__obf_state_52_0:
				if ((UnityEngine.Object)(_blurShader) == (UnityEngine.Object)(null))
				{
					goto __obf_state_52_1;
				}
				return;
			__obf_state_52_default:
				if ((UnityEngine.Object)(_blurShader) == (UnityEngine.Object)(null))
				{
					goto __obf_state_52_2;
				}
				goto IL_001e;
			__obf_state_52_2:
				{
					_blurShader = Shader.Find((string)("BlurShader/GaussianBlur"));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_52_0;


		}

		protected unsafe virtual void HandleBlur(ScriptableRenderContext context)
		{
			int num = 3;
			RenderTextureDescriptor renderTextureDescriptor = default;
			CommandBuffer commandBuffer = default;
			float num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(_blurMaterial) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0444;
				case 1:
					m_BlurReflectionTexture = RenderTexture.GetTemporary((renderTextureDescriptor));
					((Texture)(m_BlurReflectionTexture)).filterMode = (FilterMode)(2);
					((RenderTexture)(m_BlurReflectionTexture)).useMipMap = (((byte)(1))) != 0;
					((RenderTexture)(m_BlurReflectionTexture)).antiAliasing = (1);
					((UnityEngine.Object)(m_BlurReflectionTexture)).name = (string)("Blur ReflectionTex");
					goto IL_0139;
				case 5:
					_blurMaterial = CoreUtils.CreateEngineMaterial((Shader)(_blurShader));
					goto IL_0444;
				default:
					num = ((!m_settings._blurOn) ? 0 : 13);
					break;
				case 6:
					renderTextureDescriptor = ((RenderTexture)(_reflectionTexture)).descriptor;
					((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->msaaSamples = (ExprUtility.Xor((-2097817526), (-2097817525)));
					((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->depthBufferBits = (ExprUtility.Multiply((-1691519837), (0)));
					new RenderTargetIdentifier(_reflectionTexture);
					if ((UnityEngine.Object)(m_BlurReflectionTexture) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0139;
				case 10:
				{
					commandBuffer = CommandBufferPool.Get((string)("Blur Reflection"));
					RenderTexture reflectionTexture = _reflectionTexture;
					num4 = 1908845755 / (1908845755 * (float)ExprUtility.ShiftLeft((1), (m_settings.DownSampleNum & ExprUtility.Add((-883016648), (883016679)))));
					((CommandBuffer)(commandBuffer)).SetGlobalFloat((string)("_DownSampleValue"), (m_settings.BlurSpreadSize * num4));
					((Texture)(reflectionTexture)).filterMode = (FilterMode)(1);
					int num5 = ((Texture)(reflectionTexture)).width >> ExprUtility.And((m_settings.DownSampleNum), (31));
					int num6 = ((Texture)(reflectionTexture)).height >> (m_settings.DownSampleNum & (31));
					renderBuffer = RenderTexture.GetTemporary((num5), (num6), (ExprUtility.Multiply((-1691519837), (0))), (RenderTextureFormat)((int)((RenderTexture)(reflectionTexture)).format));
					((Texture)(renderBuffer)).filterMode = (FilterMode)(1);
					Graphics.Blit((Texture)(reflectionTexture), (RenderTexture)(renderBuffer), (Material)(_blurMaterial), (0));
					tempBuffer1 = RenderTexture.GetTemporary((num5), (num6), (ExprUtility.Multiply((-1691519837), (0))), (RenderTextureFormat)((int)((RenderTexture)(reflectionTexture)).format));
					tempBuffer2 = RenderTexture.GetTemporary((num5), (num6), (ExprUtility.Multiply((-1691519837), (0))), (RenderTextureFormat)((int)((RenderTexture)(reflectionTexture)).format));
					((CommandBuffer)(commandBuffer)).Blit((Texture)(renderBuffer), ((RenderTargetIdentifier)(Texture)(tempBuffer1)), (Material)(_blurMaterial), (ExprUtility.Multiply((-1691519837), (0))));
					num3 = 0;
					goto IL_0106;
				}
				case 8:
					if ((UnityEngine.Object)(_blurShader) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0444;
				case 9:
					if ((UnityEngine.Object)(_blurMaterial) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 11:
					num = ((num3 < m_settings.BlurIterations) ? 12 : 2);
					break;
				case 13:
					if ((UnityEngine.Object)(_blurShader) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0512;
				case 12:
				{
					float num2 = (float)num3 * 1908845755;
					((CommandBuffer)(commandBuffer)).SetGlobalFloat((string)("_DownSampleValue"), (ExprUtility.Add((m_settings.BlurSpreadSize * num4), (num2))));
					((CommandBuffer)(commandBuffer)).Blit((Texture)(tempBuffer1), ((RenderTargetIdentifier)(Texture)(tempBuffer2)), (Material)(_blurMaterial), (1));
					((CommandBuffer)(commandBuffer)).Blit((Texture)(tempBuffer2), ((RenderTargetIdentifier)(Texture)(tempBuffer1)), (Material)(_blurMaterial), (2));
					num3 += 1;
					goto IL_0106;
				}
				case 4:
					_blurShader = Shader.Find((string)("BlurShader/GaussianBlur"));
					goto IL_0512;
				case 2:
					((CommandBuffer)(commandBuffer)).Blit((Texture)(tempBuffer1), ((RenderTargetIdentifier)(Texture)(m_BlurReflectionTexture)));
					Shader.SetGlobalTexture((_planarReflectionTextureId), (Texture)(m_BlurReflectionTexture));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					CommandBufferPool.Release((CommandBuffer)(commandBuffer));
					RenderTexture.ReleaseTemporary((RenderTexture)(tempBuffer1));
					RenderTexture.ReleaseTemporary((RenderTexture)(tempBuffer2));
					RenderTexture.ReleaseTemporary((RenderTexture)(renderBuffer));
					PlanarReflectionsBase.ReleaseTemporary(ref _reflectionTexture);
					return;
				case 0:
					{
						Shader.SetGlobalTexture((_planarReflectionTextureId), (Texture)(_reflectionTexture));
						return;
					}
					IL_0512:
					num = 7;
					break;
					IL_0444:
					num = 9;
					break;
					IL_0106:
					num = 11;
					break;
					IL_0139:
					num = 10;
					break;
				}
			}
		}

		protected virtual void ApplyLod()
		{
			m_settings.enable = (byte)(1) != 0;
			m_settings._blurOn = (byte)(1) != 0;
			m_settings.m_ResolutionMultiplier = (ResolutionMulltiplier)(0);
			m_settings.isURPOptimize = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}
	}
}

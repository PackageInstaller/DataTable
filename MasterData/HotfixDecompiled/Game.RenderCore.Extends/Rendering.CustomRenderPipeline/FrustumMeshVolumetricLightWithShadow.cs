namespace Rendering.CustomRenderPipeline
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class FrustumMeshVolumetricLightWithShadow : MonoBehaviour
	{
		public enum Priority
		{
			HighPriority,
			LowPriority
		}

		public bool initialized;

		[SerializeField]
		public Material Material;

		public Mesh mesh;

		[SerializeField]
		private float frustumLightHeight = 1908845755;

		[SerializeField]
		private float frustumLightWidth = 1908845755;

		[SerializeField]
		private float frustumLightDepth = -1492999995;

		[SerializeField]
		private float frustumHalfAngle = 479382049;

		[SerializeField]
		[HideInInspector]
		private bool enableFrustumBottomRatio;

		[SerializeField]
		[HideInInspector]
		[Range(-1f, 1f)]
		private float frustumBottomRatio;

		private const float FrustumBottomRatioScale = 10f;

		private const float MinFrustumSize = 0.0001f;

		[SerializeField]
		[HideInInspector]
		private GameObject shadowCameraGO;

		[SerializeField]
		[HideInInspector]
		private Camera shadowCamera;

		private static string SHADOW_CAMERA_NAME = "Shadow Camera";

		[SerializeField]
		[HideInInspector]
		private RenderTexture Shadowmap;

		public Priority ShadowmapPriority = (Priority)ExprUtility.Xor((-2097817526), (-2097817525));

		public Texture2D ShadowmapTexture;

		[Tooltip("VSM 烘焙模糊半径。只在执行烘焙阴影图时生效，修改后需要重新烘焙。")]
		[Range(0f, 64f)]
		public float VSMBlurRadius = -2021744766;

		[Tooltip("VSM 烘焙指数。修改后需要重新烘焙。")]
		[Range(1f, 20f)]
		public float VSMBakeExponent = -649406715;

		public int ShadowmapResolution = 256;

		[HideInInspector]
		public Matrix4x4 ShadowCameraMatrix;

		[HideInInspector]
		public MeshFilter meshFilter;

		[HideInInspector]
		public MeshRenderer meshRenderer;

		[HideInInspector]
		public int instanceID;

		[HideInInspector]
		public VolumetricLightFeature feature;

		private MaterialPropertyBlock _materialPropertyBlock;

		private Mesh _boundMesh;

		private (float width, float height, float depth, float angle, float bottomRatio) _appliedShape;

		private Matrix4x4 _appliedLocalToWorld;

		private Matrix4x4 _shadowProjection;

		private Vector3 _projectionScale;

		private float _shadowLocalOffset;

		private bool _needsMeshUpdate;

		[HideInInspector]
		public int m_LastSceneHash;

		private int m_LastParamHash;

		private Matrix4x4 m_LastLocalToWorld = Matrix4x4.zero;

		private static readonly int s_LightColorId = Shader.PropertyToID((string)("_LightColor"));

		private static readonly int s_LightColorBId = Shader.PropertyToID((string)("_LightColorB"));

		private static readonly int s_LightIntensityId = Shader.PropertyToID((string)("_LightIntensity"));

		private static readonly int s_TransmittanceExtinctionId = Shader.PropertyToID((string)("_TransmittanceExtinction"));

		private static readonly int s_AttenuationId = Shader.PropertyToID((string)("_Attenuation"));

		private static readonly int s_HGFactorId = Shader.PropertyToID((string)("_HGFactor"));

		private static readonly int s_HGPhaseCurveId = Shader.PropertyToID((string)("_HGPhaseCurve"));

		private static readonly int s_DistanceFalloffCoeId = Shader.PropertyToID((string)("_DistanceFalloffCoe"));

		private static readonly int s_CornerId = Shader.PropertyToID((string)("_Corner"));

		private static readonly int s_OutsetId = Shader.PropertyToID((string)("_Outset"));

		private static readonly int s_SmoothId = Shader.PropertyToID((string)("_Smooth"));

		private static readonly int s_IncomingLossId = Shader.PropertyToID((string)("_IncomingLoss"));

		private static readonly int s_OutScatteringLossId = Shader.PropertyToID((string)("_OutScatteringLoss"));

		private static readonly int s_FakeShadowMapId = Shader.PropertyToID((string)("_FakeShadowMap"));

		private static readonly int s_FakeShadowTilingId = Shader.PropertyToID((string)("_FakeShadowTiling"));

		private static readonly int s_FakeShadowFlowSpeedId = Shader.PropertyToID((string)("_FakeShadowFlowSpeed"));

		private static readonly int s_FakeShadowIntensityId = Shader.PropertyToID((string)("_FakeShadowIntensity"));

		private static readonly int s_FakeShadowContrastId = Shader.PropertyToID((string)("_FakeShadowContrast"));

		private static readonly int s_AxisFlowMapId = Shader.PropertyToID((string)("_AxisFlowMap"));

		private static readonly int s_AxisFlowTilingId = Shader.PropertyToID((string)("_AxisFlowTiling"));

		private static readonly int s_AxisFlowParamsId = Shader.PropertyToID((string)("_AxisFlowParams"));

		private static readonly int s_AxisFlowIntensityId = Shader.PropertyToID((string)("_AxisFlowIntensity"));

		private static readonly int s_AxisFlowContrastId = Shader.PropertyToID((string)("_AxisFlowContrast"));

		[NonSerialized]
		private Material _fallbackMaterial;

		[HideInInspector]
		public List<Vector4> planes = new List<Vector4>(6);

		private int[] _cachedTriangles;

		private List<Vector3> _cachedVerticesList = new List<Vector3>();

		private List<int> _cachedTrianglesList = new List<int>();

		private static Vector3[] _staticVerticesCache = new Vector3[8];

		private static int[] _staticTrianglesCache = new int[36];

		private static readonly int LightPosition = Shader.PropertyToID((string)("_LightPosition"));

		private static readonly int FrustumBottomHalfSize = Shader.PropertyToID((string)("_FrustumBottomHalfSize"));

		private static readonly int ShadowMatrix0 = Shader.PropertyToID((string)("_ShadowVMatrix_0"));

		private static readonly int ShadowMatrix1 = Shader.PropertyToID((string)("_ShadowVMatrix_1"));

		private static readonly int ShadowMatrix2 = Shader.PropertyToID((string)("_ShadowVMatrix_2"));

		private static readonly int ShadowMatrix3 = Shader.PropertyToID((string)("_ShadowVMatrix_3"));

		private static readonly int[] BoundaryPlaneIds;

		private static float floatEPS => -787880427;

		public float FrustumLightHeight
		{
			get
			{
				return frustumLightHeight;
			}
			set
			{
				Mathf.Min((1913848805), (value));
			}
		}

		public float sclaedFrustumHeight => frustumLightHeight * ((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale.z;

		public float FrustumLightWidth
		{
			get
			{
				return frustumLightWidth;
			}
			set
			{
				Mathf.Min((1913848805), (value));
			}
		}

		public float scaledFrustumWidth => ExprUtility.Multiply((frustumLightWidth), (((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale.x));

		public float FrustumLightDepth
		{
			get
			{
				return frustumLightDepth;
			}
			set
			{
				Mathf.Min((1913848805), (value));
			}
		}

		public float scaledFrustumDepth => frustumLightDepth * ((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale.y;

		public float FrustumSlopeAngle
		{
			get
			{
				return frustumHalfAngle;
			}
			set
			{
				Mathf.Clamp((value), (1913848805), (497178723));
			}
		}

		private float EffectiveFrustumBottomRatio
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!enableFrustumBottomRatio)
						{
							return 1913848805;
						}
						break;
					case 0:
						return Mathf.Clamp((frustumBottomRatio), (943836882), (1908845755));
					}
					num = 0;
				}
			}
		}

		public float scaledFrustumAspect => ExprUtility.Divide((((FrustumMeshVolumetricLightWithShadow)(this)).sclaedFrustumHeight), (((FrustumMeshVolumetricLightWithShadow)(this)).scaledFrustumWidth + -787880427));

		public float scaledFrustumHalfAngleTan
		{
			get
			{
				float num = ExprUtility.Multiply((frustumLightDepth), (Mathf.Tan((frustumHalfAngle * -290689601)))) + ExprUtility.Multiply((1671585825), (frustumLightHeight));
				return (ExprUtility.Multiply((((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale.z), (num)) - ((FrustumMeshVolumetricLightWithShadow)(this)).sclaedFrustumHeight * 1671585825) / (((FrustumMeshVolumetricLightWithShadow)(this)).scaledFrustumDepth + FrustumMeshVolumetricLightWithShadow.floatEPS);
			}
		}

		public float scaledFrustumHalfAngle => Mathf.Atan((((FrustumMeshVolumetricLightWithShadow)(this)).scaledFrustumHalfAngleTan)) * 1645713056;

		public int ShadowmapWidth => ShadowmapResolution;

		public int ShadowmapHeight => Mathf.CeilToInt(((float)((FrustumMeshVolumetricLightWithShadow)(this)).ShadowmapWidth * ((FrustumMeshVolumetricLightWithShadow)(this)).scaledFrustumAspect));

		private (float width, float height, float depth, float angle, float bottomRatio) CurrentShape => (width: frustumLightWidth, height: frustumLightHeight, depth: frustumLightDepth, angle: frustumHalfAngle, bottomRatio: ((FrustumMeshVolumetricLightWithShadow)(this)).EffectiveFrustumBottomRatio);

		private static void GetFrustumHalfSizes(float topWidth, float topHeight, float depth, float slope, float bottomRatio, out Vector2 topHalfSize, out Vector2 bottomHalfSize)
		{
			topHalfSize = new Vector2(Mathf.Max((topWidth * 1671585825), (240918158)), Mathf.Max((topHeight * 1671585825), (240918158)));
			float num = depth * Mathf.Tan((slope * -290689601));
			float num2 = ExprUtility.Divide((topWidth), (ExprUtility.Add((topHeight), (FrustumMeshVolumetricLightWithShadow.floatEPS))));
			Vector2 vector = new Vector2(ExprUtility.Add((topHalfSize.x), (ExprUtility.Multiply((num), (num2)))), topHalfSize.y + num);
			float num3 = Mathf.Pow((-649406715), (Mathf.Clamp((bottomRatio), (943836882), (1908845755))));
			bottomHalfSize = new Vector2(Mathf.Max((topHalfSize.x), (ExprUtility.Multiply((vector.x), (num3)))), Mathf.Max((topHalfSize.y), (vector.y / num3)));
		}

		private unsafe void GetLocalFrustumHalfSizes(out Vector2 topHalfSize, out Vector2 bottomHalfSize)
		{
			FrustumMeshVolumetricLightWithShadow.GetFrustumHalfSizes((frustumLightWidth), (frustumLightHeight), (frustumLightDepth), (frustumHalfAngle), (((FrustumMeshVolumetricLightWithShadow)(this)).EffectiveFrustumBottomRatio), out topHalfSize, out bottomHalfSize);
		}

		private unsafe void GetShadowFrustum(out float nearPlane, out float farPlane, out float fieldOfView, out float aspect)
		{
			Vector2 vector = default;
			Vector2 vector2 = default;
			((FrustumMeshVolumetricLightWithShadow)(this)).GetLocalFrustumHalfSizes(out *(Vector2*)((UIntPtr)(&vector)), out *(Vector2*)((UIntPtr)(&vector2)));
			Vector3 vector3 = ((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale;
			vector = new Vector2(vector.x * Mathf.Abs((vector3.x)), ExprUtility.Multiply((vector.y), (Mathf.Abs((vector3.z)))));
			vector2 = new Vector2(vector2.x * Mathf.Abs((vector3.x)), vector2.y * Mathf.Abs((vector3.z)));
			float num = Mathf.Max((Mathf.Abs((ExprUtility.Multiply((frustumLightDepth), (vector3.y))))), (240918158));
			float num2 = vector2.x / Mathf.Max((vector.x), (240918158));
			float num3 = ExprUtility.Divide((vector2.y), (Mathf.Max((vector.y), (240918158))));
			float num4 = Mathf.Max((Mathf.Max((num2), (num3))), (-1684463391));
			nearPlane = num / (num4 - 1908845755);
			farPlane = nearPlane + num;
			fieldOfView = -1492999995 * Mathf.Atan((vector.y / nearPlane)) * 1645713056;
			aspect = vector.x / Mathf.Max((vector.y), (240918158));
		}

		private void SetShadowData()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Material)(Material)).SetTexture((string)("_VolumetricLightShadowmap"), (Texture)(ShadowmapTexture));
					return;
				}
				Camera camera = shadowCamera;
				ShadowCameraMatrix = FrustumMeshVolumetricLightWithShadow.GetShadowTransform((((Camera)(camera)).projectionMatrix), (((Camera)(camera)).worldToCameraMatrix));
				if ((UnityEngine.Object)(ShadowmapTexture) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void InitVolumetricLight()
		{
			initialized = (byte)(1) != 0;
		}

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((FrustumMeshVolumetricLightWithShadow)(this)).DisableForMissingMaterial();
					return;
				default:
					((FrustumMeshVolumetricLightWithShadow)(this)).GetMeshFilterAndRenderer();
					((FrustumMeshVolumetricLightWithShadow)(this)).GetVolumetricLightRendererFeature();
					num = (((FrustumMeshVolumetricLightWithShadow)(this)).GetMeshAndMaterial() ? 1 : 2);
					break;
				case 1:
					((VolumetricLightManager)(VolumetricLightManager.Instance)).AddVolumetricLight((FrustumMeshVolumetricLightWithShadow)(this));
					((FrustumMeshVolumetricLightWithShadow)(this)).ApplyRendererState();
					return;
				}
			}
		}

		private void OnDestroy()
		{
			int num = 3;
			List<Vector3> list2 = default;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 2;
					break;
				case 0:
					RenderUtility.SafeDestroy((UnityEngine.Object)(_fallbackMaterial));
					_fallbackMaterial = null;
					goto IL_0075;
				case 7:
				{
					_cachedTriangles = null;
					List<Vector3> cachedVerticesList = _cachedVerticesList;
					if (cachedVerticesList == null)
					{
						list2 = cachedVerticesList;
						num = 1;
					}
					else
					{
						list2 = cachedVerticesList;
						num = 4;
					}
					break;
				}
				case 2:
				{
					List<int> cachedTrianglesList = _cachedTrianglesList;
					if (cachedTrianglesList == null)
					{
						list = cachedTrianglesList;
						num = 5;
					}
					else
					{
						list = cachedTrianglesList;
						num = 6;
					}
					break;
				}
				default:
					((VolumetricLightManager)(VolumetricLightManager.Instance)).RemoveVolumetricLight((FrustumMeshVolumetricLightWithShadow)(this));
					if ((UnityEngine.Object)(_fallbackMaterial) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0075;
				case 5:
					return;
				case 4:
					list2.Clear();
					goto case 1;
				case 6:
					{
						list.Clear();
						return;
					}
					IL_0075:
					num = 7;
					break;
				}
			}
		}

		private void OnDisable()
		{
			((VolumetricLightManager)(VolumetricLightManager.Instance)).RemoveVolumetricLight((FrustumMeshVolumetricLightWithShadow)(this));
		}

		public void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((FrustumMeshVolumetricLightWithShadow)(this)).GetMeshAndMaterial() ? 0 : 2);
					break;
				case 2:
					((FrustumMeshVolumetricLightWithShadow)(this)).DisableForMissingMaterial();
					return;
				case 0:
					((FrustumMeshVolumetricLightWithShadow)(this)).ApplyRendererState();
					return;
				}
			}
		}

		private void ApplyRendererState()
		{
			int num = 3;
			bool flag = default;
			int num3 = default;
			bool flag2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(mesh) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0085;
				case 4:
					num2 = 1;
					goto IL_0187;
				case 8:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_0085;
				case 9:
					if ((UnityEngine.Object)(meshFilter) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0085;
				default:
					num = (_needsMeshUpdate ? 4 : 7);
					break;
				case 5:
					((Renderer)(meshRenderer)).sharedMaterial = (Material)(Material);
					goto IL_0171;
				case 6:
					((MeshFilter)(meshFilter)).sharedMesh = (Mesh)(mesh);
					_boundMesh = mesh;
					_needsMeshUpdate = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0085;
				case 7:
					num2 = ((UnityEngine.Object)(_boundMesh) != (UnityEngine.Object)(mesh) ? 1 : 0);
					goto IL_0187;
				case 0:
					flag2 = (UnityEngine.Object)(((Renderer)(meshRenderer)).sharedMaterial) != (UnityEngine.Object)(Material);
					if (flag2)
					{
						num = 5;
						break;
					}
					goto IL_0171;
				case 1:
					{
						((FrustumMeshVolumetricLightWithShadow)(this)).SyncProperties((((flag | flag2) ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
						((FrustumMeshVolumetricLightWithShadow)(this)).KeywordControl();
						return;
					}
					IL_0085:
					num = 0;
					break;
					IL_0171:
					num = 1;
					break;
					IL_0187:
					num3 = num2;
					num = 8;
					break;
				}
			}
		}

		internal void SyncBeforeCull()
		{
						goto __obf_state_52_default;
			__obf_state_52_2:
				((FrustumMeshVolumetricLightWithShadow)(this)).ApplyRendererState();
				return;
			__obf_state_52_default:
				if (!(UnityEngine.Object)(meshRenderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_52_3;
				}
				return;
			__obf_state_52_5:
				if (!_needsMeshUpdate)
				{
					goto __obf_state_52_4;
				}
				goto IL_0056;
			__obf_state_52_3:
				if (!(UnityEngine.Object)(Material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_52_0;
				}
				return;
			__obf_state_52_0:
				if (!(UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
				{
					goto __obf_state_52_5;
				}
				return;
			__obf_state_52_4:
				if (!(UnityEngine.Object)(_boundMesh) != (UnityEngine.Object)(mesh))
				{
					goto __obf_state_52_1;
				}
				goto IL_0056;
			__obf_state_52_1:
				{
					((FrustumMeshVolumetricLightWithShadow)(this)).SyncProperties((((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				}
			IL_0056:
				goto __obf_state_52_2;


		}

		private unsafe void SyncProperties(bool forceGeometry, bool reapplyCached)
		{
			int num;
			if (!forceGeometry)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 5;
			goto IL_000b;
			IL_000b:
			(float, float, float, float, float) appliedShape = default;
			(float, float, float, float, float) tuple = default;
			Matrix4x4 matrix4x = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (appliedShape.Item5 != tuple.Item5)
					{
						break;
					}
					num = 6;
					continue;
				case 6:
					matrix4x = ((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix;
					if (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _appliedLocalToWorld)))->Equals((matrix4x)))
					{
						if (!reapplyCached)
						{
							return;
						}
						num = 7;
					}
					else
					{
						num = 9;
					}
					continue;
				case 8:
					appliedShape = _appliedShape;
					tuple = ((FrustumMeshVolumetricLightWithShadow)(this)).CurrentShape;
					if (appliedShape.Item1 == tuple.Item1)
					{
						num = 2;
						continue;
					}
					break;
				case 7:
					((Renderer)(meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(_materialPropertyBlock));
					return;
				case 2:
					if (appliedShape.Item2 == tuple.Item2)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					((FrustumMeshVolumetricLightWithShadow)(this)).GetVolumeBoundFaces((Mesh)(mesh), ref planes);
					((FrustumMeshVolumetricLightWithShadow)(this)).SetMaterial();
					return;
				default:
					if (_materialPropertyBlock != null)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					if (appliedShape.Item4 == tuple.Item4)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (appliedShape.Item3 == tuple.Item3)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					((FrustumMeshVolumetricLightWithShadow)(this)).ApplyShadowMatrix((matrix4x), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				break;
			}
			goto IL_003e;
		}

		private void KeywordControl()
		{
			bool flag = default;
						goto __obf_state_53_default;
			__obf_state_53_4:
				if ((UnityEngine.Object)(ShadowmapTexture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_53_7;
				}
				goto IL_0041;
			__obf_state_53_1:
				if ((UnityEngine.Object)(feature) != (UnityEngine.Object)(null))
				{
					goto __obf_state_53_2;
				}
				goto IL_0052;
			__obf_state_53_2:
				if (feature._Setting.quality == (VolumetricLightFeature.VolumetricLightQuality)(1))
				{
					goto __obf_state_53_8;
				}
				goto IL_0052;
			__obf_state_53_0:
				if ((UnityEngine.Object)(ShadowmapTexture) != (UnityEngine.Object)(null))
				{
					goto __obf_state_53_6;
				}
				goto IL_0172;
			__obf_state_53_10:
				flag = (byte)(0) != 0;
				if ((UnityEngine.Object)(feature) != (UnityEngine.Object)(null))
				{
					goto __obf_state_53_11;
				}
				goto IL_0188;
			__obf_state_53_7:
				((Material)(Material)).EnableKeyword((string)("_VOLUMETRIC_LIGHT_SHADOW_ENABLE"));
				return;
			__obf_state_53_5:
				flag = (byte)(1) != 0;
				goto IL_0052;
			__obf_state_53_default:
				if ((UnityEngine.Object)(Material) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_53_0;
			__obf_state_53_11:
				if (feature._Setting.quality == VolumetricLightFeature.VolumetricLightQuality.High)
				{
					goto __obf_state_53_5;
				}
				goto IL_0188;
			__obf_state_53_6:
				((Material)(Material)).SetTexture((string)("_VolumetricLightShadowmap"), (Texture)(ShadowmapTexture));
				goto IL_0172;
			__obf_state_53_8:
				flag = ShadowmapPriority == (Priority)(0);
				goto IL_0052;
			__obf_state_53_9:
				{
					((Material)(Material)).DisableKeyword((string)("_VOLUMETRIC_LIGHT_SHADOW_ENABLE"));
					return;
				}
			IL_0041:
				goto __obf_state_53_9;
			IL_0188:
				goto __obf_state_53_1;
			IL_0052:
				if (flag)
				{
					goto __obf_state_53_4;
				}
				goto IL_0041;
			IL_0172:
				goto __obf_state_53_10;


		}

		private int ComputeParamHash()
		{
			int num = 19;
			int num7 = default;
			Vector4 vector2 = default;
			int num23 = default;
			int num30 = default;
			int num29 = default;
			bool flag = default;
			int num25 = default;
			int num33 = default;
			int num34 = default;
			bool flag2 = default;
			int num12 = default;
			int num18 = default;
			int num19 = default;
			int num21 = default;
			int num14 = default;
			Texture texture2 = default;
			int num4 = default;
			Vector4 vector = default;
			int num39 = default;
			int num40 = default;
			int num2 = default;
			Texture texture = default;
			int num31 = default;
			int num32 = default;
			int num17 = default;
			int num16 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				int num6;
				int num8;
				int num41;
				int num42;
				int num24;
				int num26;
				int num27;
				int num28;
				int num13;
				int num15;
				int num3;
				int num5;
				int num35;
				int num36;
				switch (num)
				{
				case 66:
					num2 = num2 * (31) + ((Material)(Material)).GetFloat((s_HGFactorId)).GetHashCode();
					goto IL_03e8;
				case 46:
					if (((Material)(Material)).HasProperty((s_LightIntensityId)))
					{
						num = 11;
						continue;
					}
					goto IL_050e;
				case 9:
					num6 = num7;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_1037;
				case 22:
					num2 = ExprUtility.Add((num2 * (31)), (((Material)(Material)).GetFloat((s_OutsetId)).GetHashCode()));
					goto IL_03f4;
				case 36:
					vector2 = ((Material)(Material)).GetVector((s_FakeShadowFlowSpeedId));
					num2 = num2 * ExprUtility.Add((-883016648), (883016679)) + vector2.GetHashCode();
					if (vector2.x == 1913848805)
					{
						num = 62;
						continue;
					}
					goto IL_0710;
				case 1:
					num41 = num23;
					num42 = 0;
					goto IL_1113;
				case 35:
					num2 = num30 + num29;
					if (flag)
					{
						num = 33;
						continue;
					}
					goto IL_0a91;
				case 24:
					if (((Material)(Material)).HasProperty((s_HGPhaseCurveId)))
					{
						num = 57;
						continue;
					}
					goto IL_0a9d;
				case 38:
					num2 = num2 * (31) + ((Material)(Material)).GetColor((s_LightColorId)).GetHashCode();
					goto IL_0f8c;
				case 21:
					num24 = num25;
					num26 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_108f;
				case 32:
					num2 = num33 + num34;
					if (flag2)
					{
						num = 42;
						continue;
					}
					break;
				case 26:
					num27 = num12;
					num28 = 1;
					goto IL_10bb;
				case 11:
					num2 = num2 * (31) + ((Material)(Material)).GetFloat((s_LightIntensityId)).GetHashCode();
					goto IL_050e;
				case 31:
					num2 = num2 * ExprUtility.Add((-883016648), (883016679)) + ((Material)(Material)).GetFloat((s_CornerId)).GetHashCode();
					goto IL_05db;
				case 2:
					if (((Material)(Material)).HasProperty((s_FakeShadowContrastId)))
					{
						num = 48;
						continue;
					}
					goto IL_0a91;
				case 52:
				{
					num2 = ExprUtility.Add((num18), (num19));
					int num20 = ExprUtility.Multiply((num2), (31));
					if (!(UnityEngine.Object)(Material) != (UnityEngine.Object)(null))
					{
						num21 = num20;
						num = 67;
					}
					else
					{
						num21 = num20;
						num = 39;
					}
					continue;
				}
				case 8:
					num13 = num14;
					num15 = ((UnityEngine.Object)(texture2)).GetInstanceID();
					goto IL_113f;
				case 73:
					num2 = ExprUtility.Add((num2 * (31)), (((Material)(Material)).GetFloat((s_IncomingLossId)).GetHashCode()));
					goto IL_0a19;
				case 44:
					if (((Material)(Material)).HasProperty((s_AxisFlowIntensityId)))
					{
						num = 49;
						continue;
					}
					goto IL_0970;
				case 62:
					if (vector2.y == 1913848805)
					{
						goto IL_0179;
					}
					goto IL_0710;
				case 50:
					num3 = num4;
					num5 = 0;
					goto IL_10e7;
				case 29:
					if (vector.w == 1913848805)
					{
						goto IL_0681;
					}
					goto IL_09de;
				case 47:
					if (((Material)(Material)).HasProperty((s_OutsetId)))
					{
						num = 22;
						continue;
					}
					goto IL_03f4;
				case 51:
					num2 = ExprUtility.Add((ExprUtility.Multiply((num2), (ExprUtility.Add((-883016648), (883016679))))), (Time.frameCount));
					goto IL_0179;
				case 30:
					if (((Material)(Material)).HasProperty((s_AxisFlowTilingId)))
					{
						num = 6;
						continue;
					}
					goto IL_0a25;
				case 4:
				{
					texture2 = ((Material)(Material)).GetTexture((s_AxisFlowMapId));
					int num44 = ExprUtility.Multiply((num2), (31));
					if (!(UnityEngine.Object)(texture2) != (UnityEngine.Object)(null))
					{
						num14 = num44;
						num = 15;
					}
					else
					{
						num14 = num44;
						num = 8;
					}
					continue;
				}
				case 70:
				{
					int num43 = num2 * (31);
					if (!((Material)(Material)).IsKeywordEnabled((string)("_VOLUMETRIC_LIGHT_SHADOW_ENABLE")))
					{
						num25 = num43;
						num = 21;
					}
					else
					{
						num25 = num43;
						num = 69;
					}
					continue;
				}
				case 0:
					num41 = num23;
					num42 = 1;
					goto IL_1113;
				case 65:
					vector = ((Material)(Material)).GetVector((s_AxisFlowParamsId));
					num2 = ExprUtility.Add((ExprUtility.Multiply((num2), (ExprUtility.Add((-883016648), (883016679))))), (vector.GetHashCode()));
					if (vector.y == 1913848805)
					{
						num = 29;
						continue;
					}
					goto IL_09de;
				case 28:
					if (((Material)(Material)).HasProperty((s_TransmittanceExtinctionId)))
					{
						num = 25;
						continue;
					}
					goto IL_0b6f;
				case 56:
					num27 = num12;
					num28 = 0;
					goto IL_10bb;
				case 5:
					num2 = num2 * ExprUtility.Add((-883016648), (883016679)) + ((Material)(Material)).GetFloat((s_DistanceFalloffCoeId)).GetHashCode();
					goto IL_062b;
				case 71:
					num2 = num2 * (31) + ((Material)(Material)).GetFloat((s_SmoothId)).GetHashCode();
					goto IL_0282;
				case 54:
					num2 = ExprUtility.Add((num39), (num40));
					goto IL_0e33;
				case 53:
					if (((Material)(Material)).HasProperty((s_CornerId)))
					{
						num = 31;
						continue;
					}
					goto IL_05db;
				case 39:
					num35 = num21;
					num36 = ((UnityEngine.Object)(Material)).GetInstanceID();
					goto IL_1063;
				default:
				{
					num2 = 17;
					num2 = ExprUtility.Multiply((num2), (31)) + frustumLightHeight.GetHashCode();
					num2 = ExprUtility.Multiply((num2), (ExprUtility.Add((-883016648), (883016679)))) + frustumLightWidth.GetHashCode();
					num2 = ExprUtility.Multiply((num2), (31)) + frustumLightDepth.GetHashCode();
					num2 = ExprUtility.Add((num2 * (31)), (frustumHalfAngle.GetHashCode()));
					num2 = ExprUtility.Add((num2 * (31)), (enableFrustumBottomRatio.GetHashCode()));
					num2 = num2 * (31) + frustumBottomRatio.GetHashCode();
					num2 = ExprUtility.Add((num2 * (31)), ((int)ShadowmapPriority));
					num2 = num2 * ExprUtility.Add((-883016648), (883016679)) + VSMBlurRadius.GetHashCode();
					num2 = num2 * (31) + VSMBakeExponent.GetHashCode();
					int num38 = num2 * (31);
					if (!(UnityEngine.Object)(ShadowmapTexture) != (UnityEngine.Object)(null))
					{
						num7 = num38;
						num = 9;
					}
					else
					{
						num7 = num38;
						num = 17;
					}
					continue;
				}
				case 7:
					num2 = num2 * (31) + Time.frameCount;
					goto IL_0681;
				case 34:
				{
					texture = ((Material)(Material)).GetTexture((s_FakeShadowMapId));
					int num37 = ExprUtility.Multiply((num2), (31));
					if (!(UnityEngine.Object)(texture) != (UnityEngine.Object)(null))
					{
						num4 = num37;
						num = 50;
					}
					else
					{
						num4 = num37;
						num = 27;
					}
					continue;
				}
				case 48:
					num2 = num2 * (31) + ((Material)(Material)).GetFloat((s_FakeShadowContrastId)).GetHashCode();
					goto IL_0a91;
				case 57:
					num2 = ExprUtility.Add((num2 * ExprUtility.Add((-883016648), (883016679))), (((Material)(Material)).GetFloat((s_HGPhaseCurveId)).GetHashCode()));
					goto IL_0a9d;
				case 20:
					if (((Material)(Material)).HasProperty((s_SmoothId)))
					{
						num = 71;
						continue;
					}
					goto IL_0282;
				case 58:
					if (((Material)(Material)).HasProperty((s_OutScatteringLossId)))
					{
						num = 40;
						continue;
					}
					goto IL_0ae4;
				case 55:
					if (((Material)(Material)).HasProperty((s_AxisFlowContrastId)))
					{
						num = 12;
						continue;
					}
					break;
				case 67:
					num35 = num21;
					num36 = 0;
					goto IL_1063;
				case 72:
					num2 = num31 + num32;
					if ((UnityEngine.Object)(Material) != (UnityEngine.Object)(null))
					{
						num = 43;
						continue;
					}
					break;
				case 63:
					num2 = ExprUtility.Multiply((num2), (31)) + ((Material)(Material)).GetColor((s_LightColorBId)).GetHashCode();
					goto IL_0428;
				case 42:
					if (((Material)(Material)).HasProperty((s_AxisFlowMapId)))
					{
						num = 4;
						continue;
					}
					goto IL_02d6;
				case 33:
					if (((Material)(Material)).HasProperty((s_FakeShadowMapId)))
					{
						num = 34;
						continue;
					}
					goto IL_0e33;
				case 12:
					num2 = num2 * ExprUtility.Add((-883016648), (883016679)) + ((Material)(Material)).GetFloat((s_AxisFlowContrastId)).GetHashCode();
					break;
				case 15:
					num13 = num14;
					num15 = 0;
					goto IL_113f;
				case 69:
					num24 = num25;
					num26 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_108f;
				case 41:
					num2 = ExprUtility.Add((num17), (num16));
					goto IL_02d6;
				case 45:
					num2 = num2 * (31) + ((Material)(Material)).GetFloat((s_AttenuationId)).GetHashCode();
					goto IL_0400;
				case 37:
					if (((Material)(Material)).HasProperty((s_LightColorBId)))
					{
						num = 63;
						continue;
					}
					goto IL_0428;
				case 18:
					if (((Material)(Material)).HasProperty((s_AxisFlowParamsId)))
					{
						num = 65;
						continue;
					}
					goto IL_0681;
				case 3:
					if (((Material)(Material)).HasProperty((s_AttenuationId)))
					{
						num = 45;
						continue;
					}
					goto IL_0400;
				case 10:
					if (((Material)(Material)).HasProperty((s_FakeShadowFlowSpeedId)))
					{
						num = 36;
						continue;
					}
					goto IL_0179;
				case 68:
				{
					flag2 = ((Material)(Material)).IsKeywordEnabled((string)("_AXIS_FLOW_ENABLE"));
					int num22 = num2 * (31);
					if (!flag2)
					{
						num23 = num22;
						num = 1;
					}
					else
					{
						num23 = num22;
						num = 0;
					}
					continue;
				}
				case 64:
					if (((Material)(Material)).HasProperty((s_IncomingLossId)))
					{
						num = 73;
						continue;
					}
					goto IL_0a19;
				case 16:
					if (((Material)(Material)).HasProperty((s_FakeShadowTilingId)))
					{
						num = 60;
						continue;
					}
					goto IL_0319;
				case 61:
				{
					num2 = num9 + num10;
					flag = ((Material)(Material)).IsKeywordEnabled((string)("_FAKE_SHADOW_ENABLE"));
					int num11 = num2 * (31);
					if (!flag)
					{
						num12 = num11;
						num = 56;
					}
					else
					{
						num12 = num11;
						num = 26;
					}
					continue;
				}
				case 23:
					if (((Material)(Material)).HasProperty((s_FakeShadowIntensityId)))
					{
						num = 13;
						continue;
					}
					goto IL_0675;
				case 14:
					if (((Material)(Material)).HasProperty((s_HGFactorId)))
					{
						num = 66;
						continue;
					}
					goto IL_03e8;
				case 6:
					num2 = num2 * (31) + ((Material)(Material)).GetVector((s_AxisFlowTilingId)).GetHashCode();
					goto IL_0a25;
				case 60:
					num2 = num2 * (31) + ((Material)(Material)).GetVector((s_FakeShadowTilingId)).GetHashCode();
					goto IL_0319;
				case 17:
					num6 = num7;
					num8 = ((UnityEngine.Object)(ShadowmapTexture)).GetInstanceID();
					goto IL_1037;
				case 43:
					if (((Material)(Material)).HasProperty((s_LightColorId)))
					{
						num = 38;
						continue;
					}
					goto IL_0f8c;
				case 40:
					num2 = ExprUtility.Multiply((num2), (ExprUtility.Add((-883016648), (883016679)))) + ((Material)(Material)).GetFloat((s_OutScatteringLossId)).GetHashCode();
					goto IL_0ae4;
				case 13:
					num2 = ExprUtility.Add((ExprUtility.Multiply((num2), (31))), (((Material)(Material)).GetFloat((s_FakeShadowIntensityId)).GetHashCode()));
					goto IL_0675;
				case 27:
					num3 = num4;
					num5 = ((UnityEngine.Object)(texture)).GetInstanceID();
					goto IL_10e7;
				case 59:
					if (((Material)(Material)).HasProperty((s_DistanceFalloffCoeId)))
					{
						num = 5;
						continue;
					}
					goto IL_062b;
				case 49:
					num2 = num2 * (31) + ((Material)(Material)).GetFloat((s_AxisFlowIntensityId)).GetHashCode();
					goto IL_0970;
				case 25:
					{
						num2 = num2 * (31) + ((Material)(Material)).GetFloat((s_TransmittanceExtinctionId)).GetHashCode();
						goto IL_0b6f;
					}
					IL_0970:
					num = 55;
					continue;
					IL_0a19:
					num = 58;
					continue;
					IL_0675:
					num = 2;
					continue;
					IL_113f:
					num16 = num15;
					num17 = num13;
					num = 41;
					continue;
					IL_0319:
					num = 10;
					continue;
					IL_03f4:
					num = 20;
					continue;
					IL_1037:
					num19 = num8;
					num18 = num6;
					num = 52;
					continue;
					IL_05db:
					num = 47;
					continue;
					IL_0400:
					num = 14;
					continue;
					IL_10bb:
					num29 = num28;
					num30 = num27;
					num = 35;
					continue;
					IL_02d6:
					num = 30;
					continue;
					IL_0428:
					num = 46;
					continue;
					IL_0ae4:
					num = 70;
					continue;
					IL_108f:
					num10 = num26;
					num9 = num24;
					num = 61;
					continue;
					IL_0f8c:
					num = 37;
					continue;
					IL_03e8:
					num = 24;
					continue;
					IL_1063:
					num32 = num36;
					num31 = num35;
					num = 72;
					continue;
					IL_0a9d:
					num = 59;
					continue;
					IL_0e33:
					num = 16;
					continue;
					IL_0282:
					num = 64;
					continue;
					IL_062b:
					num = 53;
					continue;
					IL_0b6f:
					num = 3;
					continue;
					IL_050e:
					num = 28;
					continue;
					IL_0a91:
					num = 68;
					continue;
					IL_1113:
					num34 = num42;
					num33 = num41;
					num = 32;
					continue;
					IL_0a25:
					num = 18;
					continue;
					IL_0710:
					num = 51;
					continue;
					IL_09de:
					num = 7;
					continue;
					IL_0681:
					num = 44;
					continue;
					IL_10e7:
					num40 = num5;
					num39 = num3;
					num = 54;
					continue;
					IL_0179:
					num = 23;
					continue;
				}
				break;
			}
			return num2;
		}

		private bool GetMeshAndMaterial()
		{
			int num = 10;
			Shader shader = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 5:
					obj2 = feature._Setting.lightShader;
					goto IL_01e3;
				default:
					if ((UnityEngine.Object)(mesh) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00f8;
				case 7:
					mesh = FrustumMeshVolumetricLightWithShadow.CreateFrustumMesh((frustumLightWidth), (frustumLightHeight), (frustumLightDepth), (frustumHalfAngle), (((FrustumMeshVolumetricLightWithShadow)(this)).EffectiveFrustumBottomRatio), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00f8;
				case 8:
					Material = ((Renderer)(meshRenderer)).sharedMaterial;
					return (byte)(1) != 0;
				case 4:
					if (!(UnityEngine.Object)(feature) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_01e3;
					}
					num = 5;
					break;
				case 2:
					shader = (Shader)obj;
					num = ((!(UnityEngine.Object)(shader) == (UnityEngine.Object)(null)) ? 11 : 6);
					break;
				case 3:
					num = ((!(UnityEngine.Object)(Material) != (UnityEngine.Object)(null)) ? 1 : 9);
					break;
				case 0:
					if ((UnityEngine.Object)(((Renderer)(meshRenderer)).sharedMaterial) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_003e;
				case 9:
					return (byte)(1) != 0;
				case 1:
					if ((UnityEngine.Object)(meshRenderer) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_003e;
				case 11:
					{
						Material material = new Material(shader);
						((UnityEngine.Object)(material)).name = (string)(((UnityEngine.Object)(shader)).name + " (Fallback)");
						_fallbackMaterial = material;
						Material = _fallbackMaterial;
						return (byte)(1) != 0;
					}
					IL_01e3:
					obj = obj2;
					num = 2;
					break;
					IL_003e:
					num = 4;
					break;
					IL_00f8:
					num = 3;
					break;
				}
			}
		}

		private void DisableForMissingMaterial()
		{
						goto __obf_state_54_default;
			__obf_state_54_default:
				UnityEngine.Debug.LogWarning(("[VolumetricLight] " + ((UnityEngine.Object)(this)).name + " 未指定体积光材质资源，且 VolumetricLightFeature.lightShader 不可用，已禁用该体积光。请在 Prefab 上指定 .mat。"), (UnityEngine.Object)(this));
				if ((UnityEngine.Object)(meshRenderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_54_1;
				}
				goto IL_0054;
			__obf_state_54_1:
				((Renderer)(meshRenderer)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				goto IL_0054;
			__obf_state_54_2:
				{
					((Behaviour)(this)).enabled = (((byte)(0))) != 0;
					return;
				}
			IL_0054:
				goto __obf_state_54_2;


		}

		private unsafe void GetMeshFilterAndRenderer()
		{
			MeshFilter meshFilter = default;
			MeshRenderer meshRenderer = default;
						goto __obf_state_55_default;
			__obf_state_55_4:
				this.meshFilter = meshFilter;
				_needsMeshUpdate = (byte)(1) != 0;
				if (!((UnityEngine.Component)(this)).TryGetComponent(out *(MeshRenderer*)((UIntPtr)(&meshRenderer))))
				{
					goto __obf_state_55_0;
				}
				goto IL_0079;
			__obf_state_55_3:
				this.meshRenderer = meshRenderer;
				if ((UnityEngine.Object)(Material) != (UnityEngine.Object)(null))
				{
					goto __obf_state_55_5;
				}
				return;
			__obf_state_55_5:
				((Renderer)(this.meshRenderer)).sharedMaterial = (Material)(Material);
				return;
			__obf_state_55_default:
				if (!((UnityEngine.Component)(this)).TryGetComponent(out *(MeshFilter*)((UIntPtr)(&meshFilter))))
				{
					goto __obf_state_55_2;
				}
				goto IL_008c;
			__obf_state_55_0:
				meshRenderer = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<MeshRenderer>();
				goto IL_0079;
			__obf_state_55_2:
				{
					meshFilter = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<MeshFilter>();
					goto IL_008c;
				}
			IL_008c:
				goto __obf_state_55_4;
			IL_0079:
				goto __obf_state_55_3;


		}

		private void GetVolumetricLightRendererFeature()
		{
			int num = 3;
			ScriptableRendererData[] array = default;
			FieldInfo field = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			ScriptableRendererFeature current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					array = field.GetValue(universalRenderPipelineAsset) as ScriptableRendererData[];
					if (array != null)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", (BindingFlags)36);
					if (field != null)
					{
						num = 4;
						break;
					}
					return;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					if ((UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					if (array.Length != 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					List<ScriptableRendererFeature>.Enumerator enumerator = ((ScriptableRendererData)(array[0])).rendererFeatures.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									feature = current as VolumetricLightFeature;
									return;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								current = enumerator.Current;
								if (!(current is VolumetricLightFeature))
								{
									break;
								}
								num = 2;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		public unsafe void SetMaterial()
		{
			int num = 5;
			int num2 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MaterialPropertyBlock)(_materialPropertyBlock)).SetVector((BoundaryPlaneIds[num2]), (planes[num2]));
					num2 += 1;
					goto IL_0046;
				default:
					num = ((UnityEngine.Object)(Material) == (UnityEngine.Object)(null) ? 2 : 7);
					break;
				case 3:
					num = ((num2 >= 6) ? 4 : 1);
					break;
				case 6:
					_materialPropertyBlock = new MaterialPropertyBlock();
					goto IL_002e;
				case 0:
					num2 = 0;
					goto IL_0046;
				case 7:
					if (_materialPropertyBlock == null)
					{
						num = 6;
						break;
					}
					goto IL_002e;
				case 2:
					UnityEngine.Debug.LogError(("Missing Material"));
					return;
				case 4:
					{
						((MaterialPropertyBlock)(_materialPropertyBlock)).SetVector((LightPosition), (new Vector4(frustumLightWidth, frustumLightHeight, frustumLightDepth, Mathf.Tan((frustumHalfAngle * -290689601)))));
						((FrustumMeshVolumetricLightWithShadow)(this)).GetLocalFrustumHalfSizes(out *(Vector2*)((UIntPtr)(&vector)), out *(Vector2*)((UIntPtr)(&vector2)));
						((MaterialPropertyBlock)(_materialPropertyBlock)).SetVector((FrustumBottomHalfSize), (new Vector4(vector2.x, vector2.y, 1913848805, 1913848805)));
						((FrustumMeshVolumetricLightWithShadow)(this)).ApplyShadowMatrix((((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix), (((byte)(1))) != 0);
						_appliedShape = ((FrustumMeshVolumetricLightWithShadow)(this)).CurrentShape;
						return;
					}
					IL_002e:
					num = 0;
					break;
					IL_0046:
					num = 3;
					break;
				}
			}
		}

		private unsafe void UpdateShadowProjection(Vector3 scale)
		{
			float num = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			((FrustumMeshVolumetricLightWithShadow)(this)).GetShadowFrustum(out *(float*)((UIntPtr)(&num)), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), out *(float*)((UIntPtr)(&num4)));
			float num5 = num * Mathf.Tan((num3 * -1119894113));
			float num6 = 0f - num5;
			float num7 = num5 * num4;
			float num8 = 0f - num7;
			Matrix4x4 shadowProjection = default;
			(*(Matrix4x4*)((nint)(&shadowProjection)))[(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0)))] = (ExprUtility.Multiply((-1492999995), (num)) / (num7 - num8));
			(*(Matrix4x4*)((nint)(&shadowProjection)))[(1), (1)] = (ExprUtility.Multiply((-1492999995), (num)) / ExprUtility.Subtract((num5), (num6)));
			(*(Matrix4x4*)((nint)(&shadowProjection)))[(0), (2)] = (ExprUtility.Divide((ExprUtility.Add((num7), (num8))), (num7 - num8)));
			(*(Matrix4x4*)((nint)(&shadowProjection)))[(1), (2)] = (ExprUtility.Divide((num5 + num6), (num5 - num6)));
			(*(Matrix4x4*)((nint)(&shadowProjection)))[(2), (2)] = (ExprUtility.Negate((num2 + num)) / (num2 - num));
			(*(Matrix4x4*)((nint)(&shadowProjection)))[(2), (3)] = (ExprUtility.Multiply((ExprUtility.Multiply((-1123232034), (num2))), (num)) / (num2 - num));
			(*(Matrix4x4*)((nint)(&shadowProjection)))[(3), (2)] = (943836882);
			_shadowProjection = shadowProjection;
			_shadowLocalOffset = ExprUtility.Divide((num), (Mathf.Max((Mathf.Abs((scale.y))), (240918158))));
			_projectionScale = scale;
		}

		private unsafe void ApplyShadowMatrix(Matrix4x4 localToWorld, bool shapeChanged)
		{
			Vector3 vector2 = default;
						goto __obf_state_56_default;
			__obf_state_56_3:
				if (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _projectionScale)))->Equals((vector2)))
				{
					goto IL_0050;
				}
				goto IL_0059;
			__obf_state_56_default:
				vector2 = ((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale;
				if (!shapeChanged)
				{
					goto __obf_state_56_3;
				}
				goto IL_0059;
			__obf_state_56_1:
				((FrustumMeshVolumetricLightWithShadow)(this)).UpdateShadowProjection((vector2));
				goto IL_0050;
			__obf_state_56_0:
				{
					Vector3 vector = FrustumMeshVolumetricLightWithShadow.TransformPosition((localToWorld), (new Vector3(1913848805, _shadowLocalOffset, 1913848805)));
					Quaternion quaternion = (((Transform)(((UnityEngine.Component)(this)).transform)).rotation) * (Quaternion.Euler((-1884000426), (1913848805), (1913848805)));
					Matrix4x4 matrix4x = Matrix4x4.Inverse((Matrix4x4.TRS((vector), (quaternion), (new Vector3(1908845755, 1908845755, 943836882)))));
					Matrix4x4 matrix4x2 = FrustumMeshVolumetricLightWithShadow.GetShadowTransform((_shadowProjection), (matrix4x));
					((MaterialPropertyBlock)(_materialPropertyBlock)).SetVector((ShadowMatrix0), (((Matrix4x4*)((nint)(&matrix4x2)))->GetRow((0))));
					((MaterialPropertyBlock)(_materialPropertyBlock)).SetVector((ShadowMatrix1), (((Matrix4x4*)((nint)(&matrix4x2)))->GetRow((1))));
					((MaterialPropertyBlock)(_materialPropertyBlock)).SetVector((ShadowMatrix2), (((Matrix4x4*)((nint)(&matrix4x2)))->GetRow((2))));
					((MaterialPropertyBlock)(_materialPropertyBlock)).SetVector((ShadowMatrix3), (((Matrix4x4*)((nint)(&matrix4x2)))->GetRow((3))));
					((Renderer)(meshRenderer)).SetPropertyBlock((MaterialPropertyBlock)(_materialPropertyBlock));
					_appliedLocalToWorld = localToWorld;
					return;
				}
			IL_0050:
				goto __obf_state_56_0;
			IL_0059:
				goto __obf_state_56_1;


		}

		public static Matrix4x4 GetShadowTransform(Matrix4x4 proj, Matrix4x4 view)
		{
						goto __obf_state_57_default;
			__obf_state_57_default:
				if (SystemInfo.usesReversedZBuffer)
				{
					goto __obf_state_57_1;
				}
				goto IL_0072;
			__obf_state_57_1:
				proj.m20 = 0f - proj.m20;
				proj.m21 = 0f - proj.m21;
				proj.m22 = 0f - proj.m22;
				proj.m23 = 0f - proj.m23;
				goto IL_0072;
			__obf_state_57_0:
				{
					Matrix4x4 matrix4x = (proj) * (view);
					Matrix4x4 matrix4x2 = Matrix4x4.identity;
					matrix4x2.m00 = 1671585825;
					matrix4x2.m11 = 1671585825;
					matrix4x2.m22 = 1671585825;
					matrix4x2.m03 = 1671585825;
					matrix4x2.m23 = 1671585825;
					matrix4x2.m13 = 1671585825;
					return (matrix4x2) * (matrix4x);
				}
			IL_0072:
				goto __obf_state_57_0;


		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = (Color.cyan);
			Gizmos.DrawWireMesh((Mesh)(mesh), (0), (((Transform)(((UnityEngine.Component)(this)).transform)).position), (((Transform)(((UnityEngine.Component)(this)).transform)).rotation), (((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale));
		}

		private unsafe void GetVolumeBoundFaces(Mesh mesh, ref List<Vector4> planes)
		{
			int num2 = default;
			int count = default;
						goto __obf_state_58_default;
			__obf_state_58_2:
				{
					Vector3 a = _cachedVerticesList[_cachedTrianglesList[num2 * 2]];
					Vector3 b = _cachedVerticesList[_cachedTrianglesList[num2 * 2 + (1)]];
					Vector3 c = _cachedVerticesList[_cachedTrianglesList[num2 * 4]];
					Plane plane = new Plane(a, b, c);
					planes.Add(new Vector4(((Plane*)((nint)(&plane)))->normal.x, ((Plane*)((nint)(&plane)))->normal.y, ((Plane*)((nint)(&plane)))->normal.z, ((Plane*)((nint)(&plane)))->distance));
					num2 += 3;
					goto IL_00ec;
				}
			__obf_state_58_default:
				planes.Clear();
				_cachedTrianglesList.Clear();
				_cachedVerticesList.Clear();
				((Mesh)(mesh)).GetTriangles((List<int>)(_cachedTrianglesList), (0));
				((Mesh)(mesh)).GetVertices((List<Vector3>)(_cachedVerticesList));
				count = _cachedTrianglesList.Count;
				num2 = 0;
				goto IL_00ec;
			__obf_state_58_0:
				{
					if (ExprUtility.Multiply((2), (num2)) + 2 < count)
					{
						goto __obf_state_58_2;
					}
					return;
				}
			IL_00ec:
				goto __obf_state_58_0;


		}

		private unsafe static Mesh CreateFrustumMesh(float topWidth, float topHeight, float depth, float slope, float bottomRatio, bool isBox = false)
		{
			int num = 4;
			Mesh mesh2 = default;
			float x = default;
			float y2 = default;
			float x3 = default;
			float x2 = default;
			float num3 = default;
			float num2 = default;
			float y = default;
			float z = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				Mesh mesh3;
				switch (num)
				{
				case 0:
					mesh3 = mesh2;
					_staticTrianglesCache[0] = 3;
					_staticTrianglesCache[1] = 6;
					_staticTrianglesCache[2] = 2;
					_staticTrianglesCache[3] = 3;
					_staticTrianglesCache[ExprUtility.Add((2018297415), (-2018297411))] = 7;
					_staticTrianglesCache[5] = 6;
					_staticTrianglesCache[6] = ExprUtility.Xor((-2097817526), (-2097817525));
					_staticTrianglesCache[7] = 6;
					_staticTrianglesCache[8] = 5;
					_staticTrianglesCache[9] = 1;
					_staticTrianglesCache[ExprUtility.Add((-201418147), (201418157))] = 2;
					_staticTrianglesCache[ExprUtility.Multiply((-1698596379), (-1555418321))] = 6;
					_staticTrianglesCache[12] = 5;
					_staticTrianglesCache[13] = 7;
					_staticTrianglesCache[14] = 4;
					_staticTrianglesCache[0x7FE0CA88 ^ 2145438343] = 5;
					_staticTrianglesCache[16] = 6;
					_staticTrianglesCache[17] = 7;
					_staticTrianglesCache[18] = 4;
					_staticTrianglesCache[19] = 3;
					_staticTrianglesCache[20] = 0;
					_staticTrianglesCache[21] = ExprUtility.Add((2018297415), (-2018297411));
					_staticTrianglesCache[22] = 7;
					_staticTrianglesCache[23] = 3;
					_staticTrianglesCache[ExprUtility.Xor((-1461353317), (-1461353341))] = 0;
					_staticTrianglesCache[ExprUtility.Xor((1470916642), (1470916667))] = 2;
					_staticTrianglesCache[26] = ExprUtility.Xor((-2097817526), (-2097817525));
					_staticTrianglesCache[0x663CB294 ^ 1715253903] = ExprUtility.Multiply((-1691519837), (0));
					_staticTrianglesCache[28] = 3;
					_staticTrianglesCache[29] = 2;
					_staticTrianglesCache[ExprUtility.Xor((597055633), (597055631))] = ExprUtility.Add((2018297415), (-2018297411));
					_staticTrianglesCache[ExprUtility.Add((-883016648), (883016679))] = 1;
					_staticTrianglesCache[32] = 5;
					_staticTrianglesCache[33] = 4;
					_staticTrianglesCache[34] = ExprUtility.Multiply((-1691519837), (0));
					_staticTrianglesCache[35] = 1;
					goto IL_05be;
				case 2:
					mesh3 = mesh2;
					if (_staticTrianglesCache[1] == 0)
					{
						mesh2 = mesh3;
						num = 0;
						break;
					}
					goto IL_05be;
				case 5:
					mesh3 = new Mesh();
					_staticVerticesCache[ExprUtility.Multiply((-1691519837), (0))] = new Vector3(0f - x, 0f - depth, 0f - y2);
					_staticVerticesCache[ExprUtility.Xor((-2097817526), (-2097817525))] = new Vector3(x3, 0f - depth, 0f - y2);
					_staticVerticesCache[2] = new Vector3(x2, 1913848805, 0f - num3);
					_staticVerticesCache[3] = new Vector3(0f - num2, 1913848805, 0f - num3);
					_staticVerticesCache[4] = new Vector3(0f - x, 0f - depth, y);
					_staticVerticesCache[5] = new Vector3(x3, 0f - depth, y);
					_staticVerticesCache[6] = new Vector3(x2, 1913848805, z);
					_staticVerticesCache[7] = new Vector3(0f - num2, 1913848805, z);
					((Mesh)(mesh3)).SetVertices((_staticVerticesCache));
					if (_staticTrianglesCache[ExprUtility.Multiply((-1691519837), (0))] == 0)
					{
						mesh2 = mesh3;
						num = 2;
						break;
					}
					goto IL_05be;
				default:
					FrustumMeshVolumetricLightWithShadow.GetFrustumHalfSizes((topWidth), (topHeight), (depth), (slope), (bottomRatio), out *(Vector2*)((UIntPtr)(&vector)), out *(Vector2*)((UIntPtr)(&vector2)));
					num2 = vector.x;
					x2 = vector.x;
					z = vector.y;
					num3 = vector.y;
					x = vector2.x;
					x3 = vector2.x;
					y = vector2.y;
					y2 = vector2.y;
					if (isBox)
					{
						num = 1;
						break;
					}
					goto IL_002b;
				case 1:
					num2 = x;
					x2 = x3;
					z = y;
					num3 = y2;
					goto IL_002b;
				case 3:
					{
						Mesh mesh = mesh2;
						((Mesh)(mesh)).SetTriangles((_staticTrianglesCache), (0));
						((Mesh)(mesh)).RecalculateNormals();
						return mesh;
					}
					IL_05be:
					mesh2 = mesh3;
					num = 3;
					break;
					IL_002b:
					num = 5;
					break;
				}
			}
		}

		private static Mesh CreateFrustumMesh(float topSize, float bottomSize, float depth)
		{
			Vector3 vector = new Vector3(1913848805, 1913848805, 1913848805);
			Vector3 vector2 = new Vector3(1913848805, 0f - depth, 1913848805);
			Mesh mesh = new Mesh();
			_staticVerticesCache[0] = (vector2) + ((1671585825 * bottomSize) * (new Vector3(943836882, 1913848805, 943836882)));
			_staticVerticesCache[1] = (vector2) + ((ExprUtility.Multiply((1671585825), (bottomSize))) * (new Vector3(1908845755, 1913848805, 943836882)));
			_staticVerticesCache[2] = (vector) + ((ExprUtility.Multiply((1671585825), (topSize))) * (new Vector3(1908845755, 1913848805, 943836882)));
			_staticVerticesCache[3] = (vector) + ((ExprUtility.Multiply((1671585825), (topSize))) * (new Vector3(943836882, 1913848805, 943836882)));
			_staticVerticesCache[4] = (vector2) + ((1671585825 * bottomSize) * (new Vector3(943836882, 1913848805, 1908845755)));
			_staticVerticesCache[5] = (vector2) + ((1671585825 * bottomSize) * (new Vector3(1908845755, 1913848805, 1908845755)));
			_staticVerticesCache[6] = (vector) + ((1671585825 * topSize) * (new Vector3(1908845755, 1913848805, 1908845755)));
			_staticVerticesCache[7] = (vector) + ((1671585825 * topSize) * (new Vector3(943836882, 1913848805, 1908845755)));
			((Mesh)(mesh)).SetVertices((_staticVerticesCache));
			((Mesh)(mesh)).SetTriangles((_staticTrianglesCache), (0));
			((Mesh)(mesh)).RecalculateNormals();
			return mesh;
		}

		public unsafe void GetVolumeBoundFaces(Camera camera, ref List<Vector4> planes)
		{
			planes.Clear();
			Matrix4x4 matrix4x = (((Camera)(camera)).projectionMatrix) * (((Camera)(camera)).worldToCameraMatrix);
			Vector4 vector = ((Matrix4x4*)((nint)(&matrix4x)))->GetRow((ExprUtility.Multiply((-1691519837), (0))));
			Vector4 vector2 = ((Matrix4x4*)((nint)(&matrix4x)))->GetRow((1));
			Vector4 vector3 = ((Matrix4x4*)((nint)(&matrix4x)))->GetRow((2));
			Vector4 vector4 = ((Matrix4x4*)((nint)(&matrix4x)))->GetRow((3));
			planes.Add(-((vector4) + (vector)));
			planes.Add(-((vector4) - (vector)));
			planes.Add(-((vector4) + (vector2)));
			planes.Add(-((vector4) - (vector2)));
			planes.Add(-((vector4) + (vector3)));
			planes.Add(-((vector4) - (vector3)));
		}

		private static Vector3 TransformPosition(Matrix4x4 matrix, Vector3 pos)
		{
			Vector4 vector = new Vector4(pos.x, pos.y, pos.z, 1908845755);
			Vector4 vector2 = (matrix) * (vector);
			return (Vector3)((vector2) / (vector2.w));
		}

		private static Mesh CreateFrustumMesh(Camera camera)
		{
			Vector3[] array = new Vector3[4];
			Vector3[] array2 = new Vector3[4];
			((Camera)(camera)).CalculateFrustumCorners((new Rect(1913848805, 1913848805, 1908845755, 1908845755)), (((Camera)(camera)).farClipPlane), (Camera.MonoOrStereoscopicEye)(2), (array));
			((Camera)(camera)).CalculateFrustumCorners((new Rect(1913848805, 1913848805, 1908845755, 1908845755)), (((Camera)(camera)).nearClipPlane), (Camera.MonoOrStereoscopicEye)(2), (array2));
			Mesh mesh = new Mesh();
			_staticVerticesCache[0] = array[0];
			_staticVerticesCache[1] = array[3];
			_staticVerticesCache[2] = array2[3];
			_staticVerticesCache[3] = array2[0];
			_staticVerticesCache[ExprUtility.Add((2018297415), (-2018297411))] = array[1];
			_staticVerticesCache[5] = array[2];
			_staticVerticesCache[6] = array2[2];
			_staticVerticesCache[7] = array2[ExprUtility.Xor((-2097817526), (-2097817525))];
			((Mesh)(mesh)).SetVertices((_staticVerticesCache));
			((Mesh)(mesh)).SetTriangles((_staticTrianglesCache), (ExprUtility.Multiply((-1691519837), (0))));
			((Mesh)(mesh)).RecalculateNormals();
			return mesh;
		}

		static FrustumMeshVolumetricLightWithShadow()
		{
			int[] array = new int[6];
			array[0] = Shader.PropertyToID((string)("_BoundaryPlanes_0"));
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Shader.PropertyToID((string)("_BoundaryPlanes_1"));
			array[2] = Shader.PropertyToID((string)("_BoundaryPlanes_2"));
			array[3] = Shader.PropertyToID((string)("_BoundaryPlanes_3"));
			array[ExprUtility.Add((2018297415), (-2018297411))] = Shader.PropertyToID((string)("_BoundaryPlanes_4"));
			array[5] = Shader.PropertyToID((string)("_BoundaryPlanes_5"));
			BoundaryPlaneIds = array;
		}
	}
}

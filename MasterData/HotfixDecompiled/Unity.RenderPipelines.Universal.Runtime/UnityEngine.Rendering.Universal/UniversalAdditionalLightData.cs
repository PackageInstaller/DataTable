namespace UnityEngine.Rendering.Universal
{
	[RequireComponent(typeof(Light))]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class UniversalAdditionalLightData : MonoBehaviour, ISerializationCallbackReceiver, IAdditionalData
	{
		public enum LightShape : uint
		{
			Point,
			SpotSoftEdge,
			SpotHardEdge,
			SpotHardEdgeSingle,
			AreaHardEdge,
			UniformBox,
			UniformSphere,
			SpotTruncated,
			SpotTruncatedSoftEdge
		}

		[SerializeField]
		public CullingLayerEnum CullingMask;

		[SerializeField]
		public uint m_CullingMask = 1u;

		[SerializeField]
		private EffectTypeEnum lightEffectType;

		[SerializeField]
		[Range(0f, 1f)]
		private float addLightInt = 0.2f;

		[SerializeField]
		[Range(0f, 1f)]
		private float addLightSoftAmount = 0.2f;

		[SerializeField]
		private bool addLight360SDF;

		[SerializeField]
		private Vector3 faceAddLightDir = new Vector3(0f, 0f, 0f);

		[Range(0f, 1f)]
		[SerializeField]
		private float addLightRimInt;

		[SerializeField]
		private bool overrideCharacterLightBlendMode;

		[SerializeField]
		private AddLightBlendMode characterLightBlendMode;

		[SerializeField]
		public EnvLightTypeEnum envType;

		[Range(0f, 1f)]
		[SerializeField]
		public float lightRadius;

		[SerializeField]
		[Range(0f, 1f)]
		public float lightLength;

		[SerializeField]
		public Vector3 capsulelightPos1 = Vector3.zero;

		[Range(0f, 5f)]
		[SerializeField]
		private float pointLightSourceRadius;

		[Range(0f, 5f)]
		[SerializeField]
		private float pointLightSoftSourceRadius;

		[SerializeField]
		private bool disableRealtimeDiffuse;

		[SerializeField]
		private AdditionalLightBudgetPriority budgetPriority = AdditionalLightBudgetPriority.Medium;

		[SerializeField]
		private bool enableLightScattering;

		[Range(0.0001f, 100f)]
		[SerializeField]
		private float lightScatteringCoe = 100f;

		[SerializeField]
		[Range(0.001f, 100f)]
		private float lightScatteringIntensity = 30f;

		[Range(0f, 1f)]
		[SerializeField]
		private float lightScatteringSpotEdgeSoften = 0.5f;

		[SerializeField]
		private bool lightScatteringCopyFromLight = true;

		[Min(0f)]
		[SerializeField]
		private float lightScatteringRange = 1f;

		[SerializeField]
		private Color lightScatteringColor = Color.white;

		[SerializeField]
		[Range(1f, 179f)]
		private float lightScatteringSpotAngle = 30f;

		[SerializeField]
		[Range(0f, 179f)]
		private float lightScatteringInnerSpotAngle = 21.802f;

		[SerializeField]
		private bool lightScatteringGradientEnable;

		[SerializeField]
		private Color lightScatteringEdgeColor = Color.white;

		[Range(0.1f, 8f)]
		[SerializeField]
		private float lightScatteringGradientPower = 1f;

		[SerializeField]
		private int m_Version = 3;

		[Tooltip("Controls if light Shadow Bias parameters use pipeline settings.")]
		[SerializeField]
		private bool m_UsePipelineSettings = true;

		public static readonly int AdditionalLightsShadowResolutionTierCustom = -1;

		public static readonly int AdditionalLightsShadowResolutionTierLow = 0;

		public static readonly int AdditionalLightsShadowResolutionTierMedium = 1;

		public static readonly int AdditionalLightsShadowResolutionTierHigh = 2;

		public static readonly int AdditionalLightsShadowDefaultResolutionTier = AdditionalLightsShadowResolutionTierHigh;

		public static readonly int AdditionalLightsShadowDefaultCustomResolution = 128;

		public static readonly int AdditionalLightsShadowMinimumResolution = 128;

		[SerializeField]
		[Tooltip("Controls if light shadow resolution uses pipeline settings.")]
		private int m_AdditionalLightsShadowResolutionTier = AdditionalLightsShadowDefaultResolutionTier;

		[SerializeField]
		[Obsolete("This is obsolete, please use m_RenderingLayerMask instead.", false)]
		private LightLayerEnum m_LightLayerMask = LightLayerEnum.LightLayerDefault;

		[SerializeField]
		private uint m_RenderingLayers = 1u;

		[SerializeField]
		private bool m_CustomShadowLayers;

		[SerializeField]
		private LightLayerEnum m_ShadowLayerMask = LightLayerEnum.LightLayerDefault;

		[SerializeField]
		private uint m_ShadowRenderingLayers = 1u;

		[SerializeField]
		private Vector2 m_LightCookieSize = Vector2.one;

		[SerializeField]
		private Vector2 m_LightCookieOffset = Vector2.zero;

		[SerializeField]
		private SoftShadowQuality m_SoftShadowQuality;

		public float PointLightSourceRadius
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2387))
				{
					return WrappersManagerImpl.GetPatch(2387).__Gen_Wrap_7(this);
				}
				return pointLightSourceRadius;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2388))
				{
					WrappersManagerImpl.GetPatch(2388).__Gen_Wrap_13(this, value);
				}
				else
				{
					pointLightSourceRadius = Mathf.Max(0f, value);
				}
			}
		}

		public float PointLightSoftSourceRadius
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2389))
				{
					return WrappersManagerImpl.GetPatch(2389).__Gen_Wrap_7(this);
				}
				return pointLightSoftSourceRadius;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2390))
				{
					WrappersManagerImpl.GetPatch(2390).__Gen_Wrap_13(this, value);
				}
				else
				{
					pointLightSoftSourceRadius = Mathf.Max(0f, value);
				}
			}
		}

		public bool DisableRealtimeDiffuse
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2391))
				{
					return WrappersManagerImpl.GetPatch(2391).__Gen_Wrap_0(this);
				}
				return disableRealtimeDiffuse;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2392))
				{
					WrappersManagerImpl.GetPatch(2392).__Gen_Wrap_30(this, value);
				}
				else
				{
					disableRealtimeDiffuse = value;
				}
			}
		}

		public AdditionalLightBudgetPriority BudgetPriority
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2310))
				{
					return WrappersManagerImpl.GetPatch(2310).__Gen_Wrap_768(this);
				}
				return budgetPriority;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2393))
				{
					WrappersManagerImpl.GetPatch(2393).__Gen_Wrap_789(this, value);
				}
				else
				{
					budgetPriority = value;
				}
			}
		}

		public bool LightScatteringEnable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2394))
				{
					return WrappersManagerImpl.GetPatch(2394).__Gen_Wrap_0(this);
				}
				return enableLightScattering;
			}
		}

		public float LightScatteringCoe
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2395))
				{
					return WrappersManagerImpl.GetPatch(2395).__Gen_Wrap_7(this);
				}
				return lightScatteringCoe;
			}
		}

		public EffectTypeEnum LightEffectType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2416))
				{
					return WrappersManagerImpl.GetPatch(2416).__Gen_Wrap_798(this);
				}
				return lightEffectType;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2417))
				{
					WrappersManagerImpl.GetPatch(2417).__Gen_Wrap_799(this, value);
				}
				else
				{
					lightEffectType = value;
				}
			}
		}

		public EnvLightTypeEnum EnvType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2418))
				{
					return WrappersManagerImpl.GetPatch(2418).__Gen_Wrap_800(this);
				}
				return envType;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2419))
				{
					WrappersManagerImpl.GetPatch(2419).__Gen_Wrap_801(this, value);
				}
				else
				{
					envType = value;
				}
			}
		}

		public CullingLayerEnum CullingLayer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2420))
				{
					return WrappersManagerImpl.GetPatch(2420).__Gen_Wrap_802(this);
				}
				return CullingMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2421))
				{
					WrappersManagerImpl.GetPatch(2421).__Gen_Wrap_803(this, value);
				}
				else
				{
					CullingMask = value;
				}
			}
		}

		public uint CullingLayerVal
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2422))
				{
					return WrappersManagerImpl.GetPatch(2422).__Gen_Wrap_289(this);
				}
				return m_CullingMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2423))
				{
					WrappersManagerImpl.GetPatch(2423).__Gen_Wrap_449(this, value);
				}
				else
				{
					m_CullingMask = value;
				}
			}
		}

		public float AddLightInt
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2425))
				{
					return WrappersManagerImpl.GetPatch(2425).__Gen_Wrap_7(this);
				}
				return addLightInt;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2426))
				{
					WrappersManagerImpl.GetPatch(2426).__Gen_Wrap_13(this, value);
				}
				else
				{
					addLightInt = value;
				}
			}
		}

		public float AddLightRimInt
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2427))
				{
					return WrappersManagerImpl.GetPatch(2427).__Gen_Wrap_7(this);
				}
				return addLightRimInt;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2428))
				{
					WrappersManagerImpl.GetPatch(2428).__Gen_Wrap_13(this, value);
				}
				else
				{
					addLightRimInt = value;
				}
			}
		}

		public bool OverrideCharacterLightBlendMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2429))
				{
					return WrappersManagerImpl.GetPatch(2429).__Gen_Wrap_0(this);
				}
				return overrideCharacterLightBlendMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2430))
				{
					WrappersManagerImpl.GetPatch(2430).__Gen_Wrap_30(this, value);
				}
				else
				{
					overrideCharacterLightBlendMode = value;
				}
			}
		}

		public AddLightBlendMode CharacterLightBlendMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2431))
				{
					return WrappersManagerImpl.GetPatch(2431).__Gen_Wrap_804(this);
				}
				return characterLightBlendMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2432))
				{
					WrappersManagerImpl.GetPatch(2432).__Gen_Wrap_805(this, value);
				}
				else
				{
					characterLightBlendMode = value;
				}
			}
		}

		public float AddLightSoftAmount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2433))
				{
					return WrappersManagerImpl.GetPatch(2433).__Gen_Wrap_7(this);
				}
				return addLightSoftAmount;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2434))
				{
					WrappersManagerImpl.GetPatch(2434).__Gen_Wrap_13(this, value);
				}
				else
				{
					addLightSoftAmount = value;
				}
			}
		}

		public bool AddLight360SDF
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2435))
				{
					return WrappersManagerImpl.GetPatch(2435).__Gen_Wrap_0(this);
				}
				return addLight360SDF;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2436))
				{
					WrappersManagerImpl.GetPatch(2436).__Gen_Wrap_30(this, value);
				}
				else
				{
					addLight360SDF = value;
				}
			}
		}

		public Vector3 FaceAddLightDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2437))
				{
					return WrappersManagerImpl.GetPatch(2437).__Gen_Wrap_251(this);
				}
				return EulerToDir(faceAddLightDir);
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2439))
				{
					WrappersManagerImpl.GetPatch(2439).__Gen_Wrap_400(this, value);
				}
				else
				{
					faceAddLightDir = DirToEuler(value);
				}
			}
		}

		internal int version
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2441))
				{
					return WrappersManagerImpl.GetPatch(2441).__Gen_Wrap_12(this);
				}
				return m_Version;
			}
		}

		public bool usePipelineSettings
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2442))
				{
					return WrappersManagerImpl.GetPatch(2442).__Gen_Wrap_0(this);
				}
				return m_UsePipelineSettings;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2443))
				{
					WrappersManagerImpl.GetPatch(2443).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_UsePipelineSettings = value;
				}
			}
		}

		public int additionalLightsShadowResolutionTier
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2444))
				{
					return WrappersManagerImpl.GetPatch(2444).__Gen_Wrap_12(this);
				}
				return m_AdditionalLightsShadowResolutionTier;
			}
		}

		[Obsolete("This is obsolete, please use renderingLayerMask instead.", false)]
		public LightLayerEnum lightLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2445))
				{
					return WrappersManagerImpl.GetPatch(2445).__Gen_Wrap_806(this);
				}
				return m_LightLayerMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2446))
				{
					WrappersManagerImpl.GetPatch(2446).__Gen_Wrap_807(this, value);
				}
				else
				{
					m_LightLayerMask = value;
				}
			}
		}

		public uint renderingLayers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2447))
				{
					return WrappersManagerImpl.GetPatch(2447).__Gen_Wrap_289(this);
				}
				return m_RenderingLayers;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2448))
				{
					WrappersManagerImpl.GetPatch(2448).__Gen_Wrap_449(this, value);
				}
				else
				{
					m_RenderingLayers = value;
				}
			}
		}

		public bool customShadowLayers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2449))
				{
					return WrappersManagerImpl.GetPatch(2449).__Gen_Wrap_0(this);
				}
				return m_CustomShadowLayers;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2450))
				{
					WrappersManagerImpl.GetPatch(2450).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_CustomShadowLayers = value;
				}
			}
		}

		[Obsolete("This is obsolete, please use shadowRenderingLayerMask instead.", false)]
		public LightLayerEnum shadowLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2451))
				{
					return WrappersManagerImpl.GetPatch(2451).__Gen_Wrap_806(this);
				}
				return m_ShadowLayerMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2452))
				{
					WrappersManagerImpl.GetPatch(2452).__Gen_Wrap_807(this, value);
				}
				else
				{
					m_ShadowLayerMask = value;
				}
			}
		}

		public uint shadowRenderingLayers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2453))
				{
					return WrappersManagerImpl.GetPatch(2453).__Gen_Wrap_289(this);
				}
				return m_ShadowRenderingLayers;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2454))
				{
					WrappersManagerImpl.GetPatch(2454).__Gen_Wrap_449(this, value);
				}
				else
				{
					m_ShadowRenderingLayers = value;
				}
			}
		}

		[Tooltip("Controls the size of the cookie mask currently assigned to the light.")]
		public Vector2 lightCookieSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1771))
				{
					return WrappersManagerImpl.GetPatch(1771).__Gen_Wrap_26(this);
				}
				return m_LightCookieSize;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2455))
				{
					WrappersManagerImpl.GetPatch(2455).__Gen_Wrap_27(this, value);
				}
				else
				{
					m_LightCookieSize = value;
				}
			}
		}

		[Tooltip("Controls the offset of the cookie mask currently assigned to the light.")]
		public Vector2 lightCookieOffset
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1772))
				{
					return WrappersManagerImpl.GetPatch(1772).__Gen_Wrap_26(this);
				}
				return m_LightCookieOffset;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2456))
				{
					WrappersManagerImpl.GetPatch(2456).__Gen_Wrap_27(this, value);
				}
				else
				{
					m_LightCookieOffset = value;
				}
			}
		}

		[Tooltip("Controls the filtering quality of soft shadows. Higher quality has lower performance.")]
		public SoftShadowQuality softShadowQuality
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2264))
				{
					return WrappersManagerImpl.GetPatch(2264).__Gen_Wrap_401(this);
				}
				return m_SoftShadowQuality;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2457))
				{
					WrappersManagerImpl.GetPatch(2457).__Gen_Wrap_402(this, value);
				}
				else
				{
					m_SoftShadowQuality = value;
				}
			}
		}

		public void GetLightScatteringData(Light pLight, out LightScatteringData data)
		{
			if (WrappersManagerImpl.IsPatched(2396))
			{
				WrappersManagerImpl.GetPatch(2396).__Gen_Wrap_797(this, pLight, out data);
				return;
			}
			data = default;
			if (!(pLight == null))
			{
				data.Type = pLight.type switch
				{
					LightType.Point => 0f, 
					LightType.Spot => 1f, 
					_ => 0f, 
				};
				if (lightScatteringCopyFromLight)
				{
					data.Color = (pLight.useColorTemperature ? (pLight.color * pLight.intensity * Mathf.CorrelatedColorTemperatureToRGB(pLight.colorTemperature)) : (pLight.color * pLight.intensity));
					data.Range = pLight.range;
				}
				else
				{
					data.Color = lightScatteringColor;
					data.Range = lightScatteringRange;
				}
				data.ScatteringCoe = LightScatteringCoe * 0.0001f;
				data.ScatteringIntensity = lightScatteringIntensity * 0.001f;
				data.SpotEdgeSoften = lightScatteringSpotEdgeSoften;
				data.EdgeColor = (lightScatteringGradientEnable ? lightScatteringEdgeColor : data.Color);
				data.GradientPower = (lightScatteringGradientEnable ? lightScatteringGradientPower : 1f);
				float num = (lightScatteringCopyFromLight ? pLight.spotAngle : lightScatteringSpotAngle);
				float num2 = (lightScatteringCopyFromLight ? pLight.innerSpotAngle : lightScatteringInnerSpotAngle);
				Vector4 primaryAngle = default;
				primaryAngle.x = num * (MathF.PI / 180f);
				primaryAngle.y = Mathf.Sin(primaryAngle.x * 0.5f);
				primaryAngle.z = Mathf.Cos(primaryAngle.x * 0.5f);
				primaryAngle.w = Mathf.Tan(primaryAngle.x);
				data.PrimaryAngle = primaryAngle;
				Vector4 secondaryAngle = default;
				secondaryAngle.x = num2 * (MathF.PI / 180f);
				secondaryAngle.y = Mathf.Sin(secondaryAngle.x * 0.5f);
				secondaryAngle.z = Mathf.Cos(secondaryAngle.x * 0.5f);
				secondaryAngle.w = Mathf.Tan(secondaryAngle.x);
				data.SecondaryAngle = secondaryAngle;
				Transform transform = pLight.transform;
				data.Origin = transform.position;
				data.Right = transform.right;
				data.Up = transform.up;
				data.Forward = transform.forward;
				data.BoundingOrigin = transform.position;
				data.BoundingRadius = data.Range;
				data.Rect = Vector2.one;
			}
		}

		public uint GetCullingMaskVal()
		{
			if (WrappersManagerImpl.IsPatched(2424))
			{
				return WrappersManagerImpl.GetPatch(2424).__Gen_Wrap_289(this);
			}
			return (uint)CullingMask;
		}

		public Vector3 EulerToDir(Vector3 rotation)
		{
			if (WrappersManagerImpl.IsPatched(2438))
			{
				return WrappersManagerImpl.GetPatch(2438).__Gen_Wrap_59(this, rotation);
			}
			return Quaternion.Euler(rotation) * Vector3.forward * -1f;
		}

		public Vector3 DirToEuler(Vector3 direction)
		{
			if (WrappersManagerImpl.IsPatched(2440))
			{
				return WrappersManagerImpl.GetPatch(2440).__Gen_Wrap_59(this, direction);
			}
			if (direction == Vector3.zero)
			{
				return Vector3.zero;
			}
			return Quaternion.LookRotation(-direction).eulerAngles;
		}

		public void OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(2458))
			{
				WrappersManagerImpl.GetPatch(2458).__Gen_Wrap_1(this);
			}
		}

		public void OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(2459))
			{
				WrappersManagerImpl.GetPatch(2459).__Gen_Wrap_1(this);
				return;
			}
			if (m_Version < 2)
			{
				m_RenderingLayers = (uint)m_LightLayerMask;
				m_ShadowRenderingLayers = (uint)m_ShadowLayerMask;
				m_Version = 2;
			}
			if (m_Version < 3)
			{
				m_SoftShadowQuality = (SoftShadowQuality)Math.Clamp((int)(m_SoftShadowQuality + 1), 0, 3);
				m_Version = 3;
			}
		}
	}
}

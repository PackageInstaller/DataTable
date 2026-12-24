namespace UnityEngine.Rendering.Universal
{
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/index.html?subfolder=/manual/2DLightProperties.html")]
	[AddComponentMenu("Rendering/2D/Light 2D")]
	[MovedFrom("UnityEngine.Experimental.Rendering.Universal")]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	public sealed class Light2D : Light2DBase, ISerializationCallbackReceiver
	{
		public enum DeprecatedLightType
		{
			Parametric
		}

		public enum LightType
		{
			Parametric,
			Freeform,
			Sprite,
			Point,
			Global
		}

		public enum NormalMapQuality
		{
			Disabled = 2,
			Fast = 0,
			Accurate = 1
		}

		public enum OverlapOperation
		{
			Additive,
			AlphaBlend
		}

		private enum ComponentVersions
		{
			Version_Unserialized,
			Version_1
		}

		private const ComponentVersions k_CurrentComponentVersion = ComponentVersions.Version_1;

		[SerializeField]
		private ComponentVersions m_ComponentVersion;

		[SerializeField]
		[NotKeyable]
		private LightType m_LightType = LightType.Point;

		[FormerlySerializedAs("m_LightOperationIndex")]
		[SerializeField]
		private int m_BlendStyleIndex;

		[SerializeField]
		private float m_FalloffIntensity = 0.5f;

		[ColorUsage(true)]
		[SerializeField]
		private Color m_Color = Color.white;

		[SerializeField]
		private float m_Intensity = 1f;

		[SerializeField]
		[FormerlySerializedAs("m_LightVolumeOpacity")]
		private float m_LightVolumeIntensity = 1f;

		[SerializeField]
		private bool m_LightVolumeIntensityEnabled;

		[SerializeField]
		private int[] m_ApplyToSortingLayers;

		[SerializeField]
		[Reload("Textures/2D/Sparkle.png", ReloadAttribute.Package.Root)]
		private Sprite m_LightCookieSprite;

		[FormerlySerializedAs("m_LightCookieSprite")]
		[SerializeField]
		private Sprite m_DeprecatedPointLightCookieSprite;

		[SerializeField]
		private int m_LightOrder;

		[SerializeField]
		private bool m_AlphaBlendOnOverlap;

		[SerializeField]
		private OverlapOperation m_OverlapOperation;

		[SerializeField]
		[FormerlySerializedAs("m_PointLightDistance")]
		private float m_NormalMapDistance = 3f;

		[NotKeyable]
		[SerializeField]
		[FormerlySerializedAs("m_PointLightQuality")]
		private NormalMapQuality m_NormalMapQuality = NormalMapQuality.Disabled;

		[SerializeField]
		private bool m_UseNormalMap;

		[SerializeField]
		private bool m_ShadowIntensityEnabled;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_ShadowIntensity = 0.75f;

		[SerializeField]
		private bool m_ShadowVolumeIntensityEnabled;

		[Range(0f, 1f)]
		[SerializeField]
		private float m_ShadowVolumeIntensity = 0.75f;

		private Mesh m_Mesh;

		[NonSerialized]
		private LightUtility.LightMeshVertex[] m_Vertices = new LightUtility.LightMeshVertex[1];

		[NonSerialized]
		private ushort[] m_Triangles = new ushort[1];

		private int m_PreviousLightCookieSprite;

		internal Vector3 m_CachedPosition;

		[SerializeField]
		private Bounds m_LocalBounds;

		internal bool forceUpdate;

		[SerializeField]
		private float m_PointLightInnerAngle = 360f;

		[SerializeField]
		private float m_PointLightOuterAngle = 360f;

		[SerializeField]
		private float m_PointLightInnerRadius;

		[SerializeField]
		private float m_PointLightOuterRadius = 1f;

		[SerializeField]
		private int m_ShapeLightParametricSides = 5;

		[SerializeField]
		private float m_ShapeLightParametricAngleOffset;

		[SerializeField]
		private float m_ShapeLightParametricRadius = 1f;

		[SerializeField]
		private float m_ShapeLightFalloffSize = 0.5f;

		[SerializeField]
		private Vector2 m_ShapeLightFalloffOffset = Vector2.zero;

		[SerializeField]
		private Vector3[] m_ShapePath;

		private float m_PreviousShapeLightFalloffSize = -1f;

		private int m_PreviousShapeLightParametricSides = -1;

		private float m_PreviousShapeLightParametricAngleOffset = -1f;

		private float m_PreviousShapeLightParametricRadius = -1f;

		private int m_PreviousShapePathHash = -1;

		private LightType m_PreviousLightType;

		internal LightUtility.LightMeshVertex[] vertices
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(460))
				{
					return WrappersManagerImpl.GetPatch(460).__Gen_Wrap_177(this);
				}
				return m_Vertices;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(461))
				{
					WrappersManagerImpl.GetPatch(461).__Gen_Wrap_38(this, value);
				}
				else
				{
					m_Vertices = value;
				}
			}
		}

		internal ushort[] indices
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(462))
				{
					return WrappersManagerImpl.GetPatch(462).__Gen_Wrap_178(this);
				}
				return m_Triangles;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(463))
				{
					WrappersManagerImpl.GetPatch(463).__Gen_Wrap_38(this, value);
				}
				else
				{
					m_Triangles = value;
				}
			}
		}

		internal int[] affectedSortingLayers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(464))
				{
					return WrappersManagerImpl.GetPatch(464).__Gen_Wrap_179(this);
				}
				return m_ApplyToSortingLayers;
			}
		}

		private int lightCookieSpriteInstanceID
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(465))
				{
					return WrappersManagerImpl.GetPatch(465).__Gen_Wrap_12(this);
				}
				return m_LightCookieSprite?.GetInstanceID() ?? 0;
			}
		}

		internal BoundingSphere boundingSphere { get; private set; }

		internal Mesh lightMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(466))
				{
					return WrappersManagerImpl.GetPatch(466).__Gen_Wrap_180(this);
				}
				if (null == m_Mesh)
				{
					m_Mesh = new Mesh();
				}
				return m_Mesh;
			}
		}

		internal bool hasCachedMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(467))
				{
					return WrappersManagerImpl.GetPatch(467).__Gen_Wrap_0(this);
				}
				if (vertices.Length > 1)
				{
					return indices.Length > 1;
				}
				return false;
			}
		}

		public LightType lightType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(468))
				{
					return WrappersManagerImpl.GetPatch(468).__Gen_Wrap_181(this);
				}
				return m_LightType;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(469))
				{
					WrappersManagerImpl.GetPatch(469).__Gen_Wrap_231(this, value);
					return;
				}
				if (m_LightType != value)
				{
					UpdateMesh();
				}
				m_LightType = value;
				Light2DManager.ErrorIfDuplicateGlobalLight(this);
			}
		}

		public int blendStyleIndex
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(528))
				{
					return WrappersManagerImpl.GetPatch(528).__Gen_Wrap_12(this);
				}
				return m_BlendStyleIndex;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(532))
				{
					WrappersManagerImpl.GetPatch(532).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_BlendStyleIndex = value;
				}
			}
		}

		public float shadowIntensity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(533))
				{
					return WrappersManagerImpl.GetPatch(533).__Gen_Wrap_7(this);
				}
				return m_ShadowIntensity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(534))
				{
					WrappersManagerImpl.GetPatch(534).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_ShadowIntensity = Mathf.Clamp01(value);
				}
			}
		}

		public bool shadowsEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(535))
				{
					return WrappersManagerImpl.GetPatch(535).__Gen_Wrap_0(this);
				}
				return m_ShadowIntensityEnabled;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(536))
				{
					WrappersManagerImpl.GetPatch(536).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_ShadowIntensityEnabled = value;
				}
			}
		}

		public float shadowVolumeIntensity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(537))
				{
					return WrappersManagerImpl.GetPatch(537).__Gen_Wrap_7(this);
				}
				return m_ShadowVolumeIntensity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(538))
				{
					WrappersManagerImpl.GetPatch(538).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_ShadowVolumeIntensity = Mathf.Clamp01(value);
				}
			}
		}

		public bool volumetricShadowsEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(539))
				{
					return WrappersManagerImpl.GetPatch(539).__Gen_Wrap_0(this);
				}
				return m_ShadowVolumeIntensityEnabled;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(540))
				{
					WrappersManagerImpl.GetPatch(540).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_ShadowVolumeIntensityEnabled = value;
				}
			}
		}

		public Color color
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(541))
				{
					return WrappersManagerImpl.GetPatch(541).__Gen_Wrap_9(this);
				}
				return m_Color;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(542))
				{
					WrappersManagerImpl.GetPatch(542).__Gen_Wrap_232(this, value);
				}
				else
				{
					m_Color = value;
				}
			}
		}

		public float intensity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(543))
				{
					return WrappersManagerImpl.GetPatch(543).__Gen_Wrap_7(this);
				}
				return m_Intensity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(544))
				{
					WrappersManagerImpl.GetPatch(544).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_Intensity = value;
				}
			}
		}

		[Obsolete]
		public float volumeOpacity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(545))
				{
					return WrappersManagerImpl.GetPatch(545).__Gen_Wrap_7(this);
				}
				return m_LightVolumeIntensity;
			}
		}

		public float volumeIntensity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(546))
				{
					return WrappersManagerImpl.GetPatch(546).__Gen_Wrap_7(this);
				}
				return m_LightVolumeIntensity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(547))
				{
					WrappersManagerImpl.GetPatch(547).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_LightVolumeIntensity = value;
				}
			}
		}

		public bool volumeIntensityEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(548))
				{
					return WrappersManagerImpl.GetPatch(548).__Gen_Wrap_0(this);
				}
				return m_LightVolumeIntensityEnabled;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(549))
				{
					WrappersManagerImpl.GetPatch(549).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_LightVolumeIntensityEnabled = value;
				}
			}
		}

		public Sprite lightCookieSprite
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(550))
				{
					return WrappersManagerImpl.GetPatch(550).__Gen_Wrap_233(this);
				}
				if (m_LightType == LightType.Point)
				{
					return m_DeprecatedPointLightCookieSprite;
				}
				return m_LightCookieSprite;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(551))
				{
					WrappersManagerImpl.GetPatch(551).__Gen_Wrap_38(this, value);
				}
				else
				{
					m_LightCookieSprite = value;
				}
			}
		}

		public float falloffIntensity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(552))
				{
					return WrappersManagerImpl.GetPatch(552).__Gen_Wrap_7(this);
				}
				return m_FalloffIntensity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(553))
				{
					WrappersManagerImpl.GetPatch(553).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_FalloffIntensity = Mathf.Clamp(value, 0f, 1f);
				}
			}
		}

		[Obsolete]
		public bool alphaBlendOnOverlap
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(554))
				{
					return WrappersManagerImpl.GetPatch(554).__Gen_Wrap_0(this);
				}
				return m_OverlapOperation == OverlapOperation.AlphaBlend;
			}
		}

		public OverlapOperation overlapOperation
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(555))
				{
					return WrappersManagerImpl.GetPatch(555).__Gen_Wrap_234(this);
				}
				return m_OverlapOperation;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(556))
				{
					WrappersManagerImpl.GetPatch(556).__Gen_Wrap_235(this, value);
				}
				else
				{
					m_OverlapOperation = value;
				}
			}
		}

		public int lightOrder
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(557))
				{
					return WrappersManagerImpl.GetPatch(557).__Gen_Wrap_12(this);
				}
				return m_LightOrder;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(558))
				{
					WrappersManagerImpl.GetPatch(558).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_LightOrder = value;
				}
			}
		}

		public float normalMapDistance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(559))
				{
					return WrappersManagerImpl.GetPatch(559).__Gen_Wrap_7(this);
				}
				return m_NormalMapDistance;
			}
		}

		public NormalMapQuality normalMapQuality
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(560))
				{
					return WrappersManagerImpl.GetPatch(560).__Gen_Wrap_236(this);
				}
				return m_NormalMapQuality;
			}
		}

		public bool renderVolumetricShadows
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(561))
				{
					return WrappersManagerImpl.GetPatch(561).__Gen_Wrap_0(this);
				}
				if (volumetricShadowsEnabled)
				{
					return shadowVolumeIntensity > 0f;
				}
				return false;
			}
		}

		public float pointLightInnerAngle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(577))
				{
					return WrappersManagerImpl.GetPatch(577).__Gen_Wrap_7(this);
				}
				return m_PointLightInnerAngle;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(578))
				{
					WrappersManagerImpl.GetPatch(578).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_PointLightInnerAngle = value;
				}
			}
		}

		public float pointLightOuterAngle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(579))
				{
					return WrappersManagerImpl.GetPatch(579).__Gen_Wrap_7(this);
				}
				return m_PointLightOuterAngle;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(580))
				{
					WrappersManagerImpl.GetPatch(580).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_PointLightOuterAngle = value;
				}
			}
		}

		public float pointLightInnerRadius
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(581))
				{
					return WrappersManagerImpl.GetPatch(581).__Gen_Wrap_7(this);
				}
				return m_PointLightInnerRadius;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(582))
				{
					WrappersManagerImpl.GetPatch(582).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_PointLightInnerRadius = value;
				}
			}
		}

		public float pointLightOuterRadius
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(583))
				{
					return WrappersManagerImpl.GetPatch(583).__Gen_Wrap_7(this);
				}
				return m_PointLightOuterRadius;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(584))
				{
					WrappersManagerImpl.GetPatch(584).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_PointLightOuterRadius = value;
				}
			}
		}

		[Obsolete("pointLightDistance has been changed to normalMapDistance", true)]
		public float pointLightDistance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(585))
				{
					return WrappersManagerImpl.GetPatch(585).__Gen_Wrap_7(this);
				}
				return m_NormalMapDistance;
			}
		}

		[Obsolete("pointLightQuality has been changed to normalMapQuality", true)]
		public NormalMapQuality pointLightQuality
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(586))
				{
					return WrappersManagerImpl.GetPatch(586).__Gen_Wrap_236(this);
				}
				return m_NormalMapQuality;
			}
		}

		internal bool isPointLight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(567))
				{
					return WrappersManagerImpl.GetPatch(567).__Gen_Wrap_0(this);
				}
				return m_LightType == LightType.Point;
			}
		}

		public int shapeLightParametricSides
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(587))
				{
					return WrappersManagerImpl.GetPatch(587).__Gen_Wrap_12(this);
				}
				return m_ShapeLightParametricSides;
			}
		}

		public float shapeLightParametricAngleOffset
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(588))
				{
					return WrappersManagerImpl.GetPatch(588).__Gen_Wrap_7(this);
				}
				return m_ShapeLightParametricAngleOffset;
			}
		}

		public float shapeLightParametricRadius
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(589))
				{
					return WrappersManagerImpl.GetPatch(589).__Gen_Wrap_7(this);
				}
				return m_ShapeLightParametricRadius;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(590))
				{
					WrappersManagerImpl.GetPatch(590).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_ShapeLightParametricRadius = value;
				}
			}
		}

		public float shapeLightFalloffSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(591))
				{
					return WrappersManagerImpl.GetPatch(591).__Gen_Wrap_7(this);
				}
				return m_ShapeLightFalloffSize;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(592))
				{
					WrappersManagerImpl.GetPatch(592).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_ShapeLightFalloffSize = Mathf.Max(0f, value);
				}
			}
		}

		public Vector3[] shapePath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(471))
				{
					return WrappersManagerImpl.GetPatch(471).__Gen_Wrap_182(this);
				}
				return m_ShapePath;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(593))
				{
					WrappersManagerImpl.GetPatch(593).__Gen_Wrap_38(this, value);
				}
				else
				{
					m_ShapePath = value;
				}
			}
		}

		internal void MarkForUpdate()
		{
			if (WrappersManagerImpl.IsPatched(562))
			{
				WrappersManagerImpl.GetPatch(562).__Gen_Wrap_1(this);
			}
			else
			{
				forceUpdate = true;
			}
		}

		internal void CacheValues()
		{
			if (WrappersManagerImpl.IsPatched(563))
			{
				WrappersManagerImpl.GetPatch(563).__Gen_Wrap_1(this);
			}
			else
			{
				m_CachedPosition = transform.position;
			}
		}

		internal int GetTopMostLitLayer()
		{
			if (WrappersManagerImpl.IsPatched(564))
			{
				return WrappersManagerImpl.GetPatch(564).__Gen_Wrap_12(this);
			}
			int result = int.MinValue;
			int num = 0;
			SortingLayer[] cachedSortingLayer = Light2DManager.GetCachedSortingLayer();
			for (int i = 0; i < m_ApplyToSortingLayers.Length; i++)
			{
				for (int num2 = cachedSortingLayer.Length - 1; num2 >= num; num2--)
				{
					if (cachedSortingLayer[num2].id == m_ApplyToSortingLayers[i])
					{
						result = cachedSortingLayer[num2].value;
						num = num2;
					}
				}
			}
			return result;
		}

		internal Bounds UpdateSpriteMesh()
		{
			if (WrappersManagerImpl.IsPatched(525))
			{
				return WrappersManagerImpl.GetPatch(525).__Gen_Wrap_228(this);
			}
			if (m_LightCookieSprite == null && (m_Vertices.Length != 1 || m_Triangles.Length != 1))
			{
				m_Vertices = new LightUtility.LightMeshVertex[1];
				m_Triangles = new ushort[1];
			}
			return LightUtility.GenerateSpriteMesh(this, m_LightCookieSprite);
		}

		internal void UpdateMesh(bool forceUpdate = false)
		{
			if (WrappersManagerImpl.IsPatched(470))
			{
				WrappersManagerImpl.GetPatch(470).__Gen_Wrap_30(this, forceUpdate);
				return;
			}
			int shapePathHash = LightUtility.GetShapePathHash(shapePath);
			bool flag = LightUtility.CheckForChange(m_ShapeLightFalloffSize, ref m_PreviousShapeLightFalloffSize);
			bool flag2 = LightUtility.CheckForChange(m_ShapeLightParametricRadius, ref m_PreviousShapeLightParametricRadius);
			bool flag3 = LightUtility.CheckForChange(m_ShapeLightParametricSides, ref m_PreviousShapeLightParametricSides);
			bool flag4 = LightUtility.CheckForChange(m_ShapeLightParametricAngleOffset, ref m_PreviousShapeLightParametricAngleOffset);
			bool flag5 = LightUtility.CheckForChange(lightCookieSpriteInstanceID, ref m_PreviousLightCookieSprite);
			bool flag6 = LightUtility.CheckForChange(shapePathHash, ref m_PreviousShapePathHash);
			bool flag7 = LightUtility.CheckForChange(m_LightType, ref m_PreviousLightType);
			if (flag | flag2 | flag3 | flag4 | flag5 | flag6 | flag7 | forceUpdate)
			{
				switch (m_LightType)
				{
				case LightType.Freeform:
					m_LocalBounds = LightUtility.GenerateShapeMesh(this, m_ShapePath, m_ShapeLightFalloffSize);
					break;
				case LightType.Parametric:
					m_LocalBounds = LightUtility.GenerateParametricMesh(this, m_ShapeLightParametricRadius, m_ShapeLightFalloffSize, m_ShapeLightParametricAngleOffset, m_ShapeLightParametricSides);
					break;
				case LightType.Sprite:
					m_LocalBounds = UpdateSpriteMesh();
					break;
				case LightType.Point:
					m_LocalBounds = LightUtility.GenerateParametricMesh(this, 1.412135f, 0f, 0f, 4);
					break;
				}
			}
		}

		internal void UpdateBoundingSphere()
		{
			if (WrappersManagerImpl.IsPatched(566))
			{
				WrappersManagerImpl.GetPatch(566).__Gen_Wrap_1(this);
				return;
			}
			if (isPointLight)
			{
				boundingSphere = new BoundingSphere(transform.position, m_PointLightOuterRadius);
				return;
			}
			Vector3 vector = transform.TransformPoint(Vector3.Max(m_LocalBounds.max, m_LocalBounds.max + (Vector3)m_ShapeLightFalloffOffset));
			Vector3 vector2 = transform.TransformPoint(Vector3.Min(m_LocalBounds.min, m_LocalBounds.min + (Vector3)m_ShapeLightFalloffOffset));
			Vector3 vector3 = 0.5f * (vector + vector2);
			float rad = Vector3.Magnitude(vector - vector3);
			boundingSphere = new BoundingSphere(vector3, rad);
		}

		internal bool IsLitLayer(int layer)
		{
			if (WrappersManagerImpl.IsPatched(531))
			{
				return WrappersManagerImpl.GetPatch(531).__Gen_Wrap_229(this, layer);
			}
			if (m_ApplyToSortingLayers == null)
			{
				return false;
			}
			for (int i = 0; i < m_ApplyToSortingLayers.Length; i++)
			{
				if (m_ApplyToSortingLayers[i] == layer)
				{
					return true;
				}
			}
			return false;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(569))
			{
				WrappersManagerImpl.GetPatch(569).__Gen_Wrap_1(this);
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(570))
			{
				WrappersManagerImpl.GetPatch(570).__Gen_Wrap_1(this);
				return;
			}
			m_PreviousLightCookieSprite = lightCookieSpriteInstanceID;
			Light2DManager.RegisterLight(this);
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(572))
			{
				WrappersManagerImpl.GetPatch(572).__Gen_Wrap_1(this);
			}
			else
			{
				Light2DManager.DeregisterLight(this);
			}
		}

		private void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(574))
			{
				WrappersManagerImpl.GetPatch(574).__Gen_Wrap_1(this);
			}
			else if (m_LightType != LightType.Global)
			{
				UpdateMesh(forceUpdate);
				UpdateBoundingSphere();
				forceUpdate = false;
			}
		}

		public void OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(575))
			{
				WrappersManagerImpl.GetPatch(575).__Gen_Wrap_1(this);
			}
			else
			{
				m_ComponentVersion = ComponentVersions.Version_1;
			}
		}

		public void OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(576))
			{
				WrappersManagerImpl.GetPatch(576).__Gen_Wrap_1(this);
			}
			else if (m_ComponentVersion == ComponentVersions.Version_Unserialized)
			{
				m_ShadowVolumeIntensityEnabled = m_ShadowVolumeIntensity > 0f;
				m_ShadowIntensityEnabled = m_ShadowIntensity > 0f;
				m_LightVolumeIntensityEnabled = m_LightVolumeIntensity > 0f;
				m_NormalMapQuality = ((!m_UseNormalMap) ? NormalMapQuality.Disabled : m_NormalMapQuality);
				m_OverlapOperation = (m_AlphaBlendOnOverlap ? OverlapOperation.AlphaBlend : m_OverlapOperation);
				m_ComponentVersion = ComponentVersions.Version_1;
			}
		}

		public void SetShapePath(Vector3[] path)
		{
			if (WrappersManagerImpl.IsPatched(594))
			{
				WrappersManagerImpl.GetPatch(594).__Gen_Wrap_38(this, path);
			}
			else
			{
				m_ShapePath = path;
			}
		}
	}
}

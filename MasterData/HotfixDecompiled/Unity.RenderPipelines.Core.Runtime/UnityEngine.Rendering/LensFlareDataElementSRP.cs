namespace UnityEngine.Rendering
{
	[Serializable]
	public sealed class LensFlareDataElementSRP
	{
		public bool visible;

		public float position;

		public Vector2 positionOffset;

		public float angularOffset;

		public Vector2 translationScale;

		[FormerlySerializedAs("localIntensity")]
		[SerializeField]
		[Min(0f)]
		private float m_LocalIntensity;

		public Texture lensFlareTexture;

		public float uniformScale;

		public Vector2 sizeXY;

		public bool allowMultipleElement;

		[FormerlySerializedAs("count")]
		[SerializeField]
		[Min(1f)]
		private int m_Count;

		public bool preserveAspectRatio;

		public float rotation;

		public Color tint;

		public SRPLensFlareBlendMode blendMode;

		public bool autoRotate;

		public SRPLensFlareType flareType;

		public bool modulateByLightColor;

		[SerializeField]
		private bool isFoldOpened;

		public SRPLensFlareDistribution distribution;

		public float lengthSpread;

		public AnimationCurve positionCurve;

		public AnimationCurve scaleCurve;

		public int seed;

		public Gradient colorGradient;

		[SerializeField]
		[FormerlySerializedAs("intensityVariation")]
		[Range(0f, 1f)]
		private float m_IntensityVariation;

		public Vector2 positionVariation;

		public float scaleVariation;

		public float rotationVariation;

		public bool enableRadialDistortion;

		public Vector2 targetSizeDistortion;

		public AnimationCurve distortionCurve;

		public bool distortionRelativeToCenter;

		[Range(0f, 1f)]
		[SerializeField]
		[FormerlySerializedAs("fallOff")]
		private float m_FallOff;

		[SerializeField]
		[FormerlySerializedAs("edgeOffset")]
		[Range(0f, 1f)]
		private float m_EdgeOffset;

		[Min(3f)]
		[SerializeField]
		[FormerlySerializedAs("sideCount")]
		private int m_SideCount;

		[FormerlySerializedAs("sdfRoundness")]
		[SerializeField]
		[Range(0f, 1f)]
		private float m_SdfRoundness;

		public bool inverseSDF;

		public float uniformAngle;

		public AnimationCurve uniformAngleCurve;

		public float localIntensity
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1230))
				{
					return WrappersManagerImpl.GetPatch(1230).__Gen_Wrap_0(this);
				}
				return m_LocalIntensity;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1231))
				{
					WrappersManagerImpl.GetPatch(1231).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_LocalIntensity = Mathf.Max(0f, value);
				}
			}
		}

		public int count
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1232))
				{
					return WrappersManagerImpl.GetPatch(1232).__Gen_Wrap_18(this);
				}
				return m_Count;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1233))
				{
					WrappersManagerImpl.GetPatch(1233).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_Count = Mathf.Max(1, value);
				}
			}
		}

		public float intensityVariation
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1234))
				{
					return WrappersManagerImpl.GetPatch(1234).__Gen_Wrap_0(this);
				}
				return m_IntensityVariation;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1235))
				{
					WrappersManagerImpl.GetPatch(1235).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_IntensityVariation = Mathf.Max(0f, value);
				}
			}
		}

		public float fallOff
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1236))
				{
					return WrappersManagerImpl.GetPatch(1236).__Gen_Wrap_0(this);
				}
				return m_FallOff;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1237))
				{
					WrappersManagerImpl.GetPatch(1237).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_FallOff = Mathf.Clamp01(value);
				}
			}
		}

		public float edgeOffset
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1238))
				{
					return WrappersManagerImpl.GetPatch(1238).__Gen_Wrap_0(this);
				}
				return m_EdgeOffset;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1239))
				{
					WrappersManagerImpl.GetPatch(1239).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_EdgeOffset = Mathf.Clamp01(value);
				}
			}
		}

		public int sideCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1240))
				{
					return WrappersManagerImpl.GetPatch(1240).__Gen_Wrap_18(this);
				}
				return m_SideCount;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1241))
				{
					WrappersManagerImpl.GetPatch(1241).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_SideCount = Mathf.Max(3, value);
				}
			}
		}

		public float sdfRoundness
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1242))
				{
					return WrappersManagerImpl.GetPatch(1242).__Gen_Wrap_0(this);
				}
				return m_SdfRoundness;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1243))
				{
					WrappersManagerImpl.GetPatch(1243).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_SdfRoundness = Mathf.Clamp01(value);
				}
			}
		}

		public LensFlareDataElementSRP()
		{
			visible = true;
			localIntensity = 1f;
			position = 0f;
			positionOffset = new Vector2(0f, 0f);
			angularOffset = 0f;
			translationScale = new Vector2(1f, 1f);
			lensFlareTexture = null;
			uniformScale = 1f;
			sizeXY = Vector2.one;
			allowMultipleElement = false;
			count = 5;
			rotation = 0f;
			tint = new Color(1f, 1f, 1f, 0.5f);
			blendMode = SRPLensFlareBlendMode.Additive;
			autoRotate = false;
			isFoldOpened = true;
			flareType = SRPLensFlareType.Circle;
			distribution = SRPLensFlareDistribution.Uniform;
			lengthSpread = 1f;
			colorGradient = new Gradient();
			colorGradient.SetKeys(new GradientColorKey[2]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			}, new GradientAlphaKey[2]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(1f, 1f)
			});
			positionCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, -1f));
			scaleCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
			uniformAngleCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));
			seed = 0;
			intensityVariation = 0.75f;
			positionVariation = new Vector2(1f, 0f);
			scaleVariation = 1f;
			rotationVariation = 180f;
			enableRadialDistortion = false;
			targetSizeDistortion = Vector2.one;
			distortionCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, -1f));
			distortionRelativeToCenter = false;
			fallOff = 1f;
			edgeOffset = 0.1f;
			sdfRoundness = 0f;
			sideCount = 6;
			inverseSDF = false;
		}
	}
}

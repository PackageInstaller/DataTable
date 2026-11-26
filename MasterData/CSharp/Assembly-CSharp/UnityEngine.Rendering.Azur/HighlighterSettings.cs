using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class HighlighterSettings
{
	[Serializable]
	public class OverlaySettings
	{
		[NonSerialized]
		private HighlighterSettings highlighterSettings;

		[SerializeField]
		private Color color = Color.cyan;

		[SerializeField]
		private bool useTexture;

		[SerializeField]
		private Texture2D texture;

		[Range(0f, 1f)]
		[SerializeField]
		private float background;

		[SerializeField]
		private float tilling = 60f;

		[Range(0f, 180f)]
		[SerializeField]
		private float rotation;

		public Color Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public bool UseTexture
		{
			get
			{
				return useTexture;
			}
			set
			{
				useTexture = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public Texture2D Texture
		{
			get
			{
				return texture;
			}
			set
			{
				texture = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public float Background
		{
			get
			{
				return background;
			}
			set
			{
				background = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public float Tilling
		{
			get
			{
				return tilling;
			}
			set
			{
				tilling = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public float Rotation
		{
			get
			{
				return rotation;
			}
			set
			{
				rotation = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public OverlaySettings(HighlighterSettings highlighterSettings)
		{
			this.highlighterSettings = highlighterSettings;
		}

		public void SetMaterialProperties(string type)
		{
			highlighterSettings.overlayMaterial.SetColor("_OverlayColor" + type, Color);
			highlighterSettings.overlayMaterial.SetFloat("_OverlayBackground" + type, Background);
			highlighterSettings.overlayMaterial.SetInt("_OverlayUseTex" + type, UseTexture ? 1 : 0);
			highlighterSettings.overlayMaterial.SetTexture("_OverlayTex" + type, Texture);
			highlighterSettings.overlayMaterial.SetFloat("_OverlayTilling" + type, Tilling);
			highlighterSettings.overlayMaterial.SetFloat("_OverlayRotation" + type, Rotation);
		}
	}

	[Serializable]
	public class InnerGlowSettings
	{
		[NonSerialized]
		private HighlighterSettings highlighterSettings;

		[Tooltip("Color of the inner glow.")]
		[SerializeField]
		[ColorUsage(true, true)]
		private Color color = Color.cyan;

		[Tooltip("Power of the rim used for inner glow.")]
		[Range(0f, 7f)]
		[SerializeField]
		private float power = 4f;

		public Color Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public float Power
		{
			get
			{
				return power;
			}
			set
			{
				power = value;
				highlighterSettings.SetOverlayMaterialProperties();
			}
		}

		public InnerGlowSettings(HighlighterSettings highlighterSettings)
		{
			this.highlighterSettings = highlighterSettings;
		}

		public void SetMaterialProperties(string type)
		{
			highlighterSettings.overlayMaterial.SetColor("_RimColor" + type, Color);
			highlighterSettings.overlayMaterial.SetFloat("_RimPower" + type, Power);
		}
	}

	[Serializable]
	public class MeshOutlineSettings
	{
		[NonSerialized]
		private HighlighterSettings highlighterSettings;

		[ColorUsage(true, true)]
		[SerializeField]
		private Color color = Color.white;

		public Color Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
				highlighterSettings.SetMeshOutlineMaterialProperties();
			}
		}

		public MeshOutlineSettings(HighlighterSettings highlighterSettings)
		{
			this.highlighterSettings = highlighterSettings;
		}

		public void SetMaterialProperties(string type)
		{
			highlighterSettings.meshOutlineMaterial.SetColor("_Color" + type, Color);
		}
	}

	[SerializeField]
	[Tooltip("A type of masking for highlighter.")]
	private DepthMask depthMask;

	[Range(0.05f, 1f)]
	[SerializeField]
	private float infoRenderScale = 1f;

	[SerializeField]
	[Range(0.1f, 20f)]
	private float cameraDistanceMultiplier = 1f;

	private float cameraObjectDistace;

	[SerializeField]
	private bool useMeshOutline = true;

	[SerializeField]
	private bool useSingleMeshOutline = true;

	[SerializeField]
	private MeshOutlineSettings meshOutlineFront;

	[SerializeField]
	private MeshOutlineSettings meshOutlineBack;

	[Range(0f, 0.1f)]
	[SerializeField]
	private float meshOutlineThickness = 0.05f;

	[Range(0f, 1f)]
	[SerializeField]
	private float meshOutlineAdaptiveThickness;

	[SerializeField]
	private bool useOverlay;

	[SerializeField]
	private bool useSingleOverlay = true;

	[SerializeField]
	private OverlaySettings overlayFront;

	[SerializeField]
	private OverlaySettings overlayBack;

	private Vector4 renderingBounds;

	public float RenderingBoundsSizeIncrease = 0.2f;

	public bool RenderingBoundsDistanceFix;

	[Range(-2f, 2f)]
	public float RenderingBoundsMaxDistanceFix = 1f;

	[Range(-2f, 2f)]
	public float RenderingBoundsMinDistanceFix;

	private Material alphaBlitMaterial;

	private Material blurMaterial;

	private Material meshOutlineMaterial;

	private Material overlayMaterial;

	public DepthMask DepthMask
	{
		get
		{
			return depthMask;
		}
		set
		{
			depthMask = value;
			OcclusionOutlineHighter.HighlightersNeedReset();
		}
	}

	public float InfoRenderScale
	{
		get
		{
			return infoRenderScale;
		}
		set
		{
			infoRenderScale = value;
			OcclusionOutlineHighter.HighlightersNeedReset();
		}
	}

	public float CameraDistanceMultiplier
	{
		get
		{
			return cameraDistanceMultiplier;
		}
		set
		{
			cameraDistanceMultiplier = value;
		}
	}

	public float CameraObjectDistace
	{
		get
		{
			return cameraObjectDistace;
		}
		set
		{
			cameraObjectDistace = value;
		}
	}

	public bool UseMeshOutline
	{
		get
		{
			return useMeshOutline;
		}
		set
		{
			useMeshOutline = value;
			overlayMaterial.SetInt("_UseMeshOutline", useMeshOutline ? 1 : 0);
		}
	}

	public bool UseSingleMeshOutline
	{
		get
		{
			return useSingleMeshOutline;
		}
		set
		{
			useSingleMeshOutline = value;
			SetMeshOutlineMaterialProperties();
		}
	}

	public MeshOutlineSettings MeshOutlineFront
	{
		get
		{
			return meshOutlineFront;
		}
		set
		{
			meshOutlineFront = value;
			SetMeshOutlineMaterialProperties();
		}
	}

	public MeshOutlineSettings MeshOutlineBack
	{
		get
		{
			return meshOutlineBack;
		}
		set
		{
			meshOutlineBack = value;
			SetMeshOutlineMaterialProperties();
		}
	}

	public float MeshOutlineThickness
	{
		get
		{
			return meshOutlineThickness;
		}
		set
		{
			meshOutlineThickness = value;
			SetMeshOutlineMaterialProperties();
		}
	}

	public float MeshOutlineAdaptiveThickness
	{
		get
		{
			return meshOutlineAdaptiveThickness;
		}
		set
		{
			meshOutlineAdaptiveThickness = value;
			SetMeshOutlineMaterialProperties();
		}
	}

	public bool UseOverlay
	{
		get
		{
			return useOverlay;
		}
		set
		{
			useOverlay = value;
			SetOverlayMaterialProperties();
		}
	}

	public bool UseSingleOverlay
	{
		get
		{
			return useSingleOverlay;
		}
		set
		{
			useSingleOverlay = value;
			SetOverlayMaterialProperties();
		}
	}

	public OverlaySettings OverlayFront
	{
		get
		{
			return overlayFront;
		}
		set
		{
			overlayFront = value;
			SetOverlayMaterialProperties();
		}
	}

	public OverlaySettings OverlayBack
	{
		get
		{
			return overlayBack;
		}
		set
		{
			overlayBack = value;
			SetOverlayMaterialProperties();
		}
	}

	public Vector4 RenderingBounds => renderingBounds;

	public HighlighterSettings()
	{
		overlayBack = new OverlaySettings(this);
		overlayFront = new OverlaySettings(this);
		meshOutlineBack = new MeshOutlineSettings(this);
		meshOutlineFront = new MeshOutlineSettings(this);
	}

	public bool IsAnyOverlayUsed()
	{
		if (useOverlay)
		{
			return true;
		}
		if (useMeshOutline)
		{
			return true;
		}
		return false;
	}

	public void SetRenderBoundsValues(Vector4 renderingBounds)
	{
		this.renderingBounds = renderingBounds;
		if ((bool)blurMaterial)
		{
			blurMaterial.SetVector("_RenderingBounds", renderingBounds);
		}
		if ((bool)alphaBlitMaterial)
		{
			alphaBlitMaterial.SetVector("_RenderingBounds", renderingBounds);
		}
		if ((bool)overlayMaterial)
		{
			overlayMaterial.SetVector("_RenderingBounds", renderingBounds);
		}
	}

	public void SetMeshOutlineMaterialProperties(Material material = null)
	{
		if ((bool)material)
		{
			meshOutlineMaterial = material;
		}
		if (meshOutlineMaterial == null)
		{
			return;
		}
		if (depthMask == DepthMask.Both)
		{
			if (useSingleMeshOutline)
			{
				meshOutlineFront.SetMaterialProperties("Front");
				meshOutlineFront.SetMaterialProperties("Back");
			}
			else
			{
				meshOutlineFront.SetMaterialProperties("Front");
				meshOutlineBack.SetMaterialProperties("Back");
			}
		}
		else
		{
			meshOutlineFront.SetMaterialProperties("Front");
			meshOutlineFront.SetMaterialProperties("Back");
		}
		meshOutlineMaterial.SetFloat("_AdaptiveThickness", meshOutlineAdaptiveThickness);
		meshOutlineMaterial.SetFloat("_Thickness", meshOutlineThickness);
	}

	public void SetOverlayMaterialProperties(Material material = null)
	{
		if ((bool)material)
		{
			overlayMaterial = material;
		}
		if (!(overlayMaterial == null))
		{
			overlayMaterial.SetInt("_DepthMask", (int)depthMask);
			overlayMaterial.SetInt("_UseMeshOutline", useMeshOutline ? 1 : 0);
			if (useOverlay)
			{
				overlayMaterial.EnableKeyword("_OVERLAY");
			}
			else
			{
				overlayMaterial.DisableKeyword("_OVERLAY");
			}
			overlayMaterial.SetInt("_UseSingleOverlay", useSingleOverlay ? 1 : 0);
			overlayFront.SetMaterialProperties("Front");
			overlayBack.SetMaterialProperties("Back");
		}
	}
}

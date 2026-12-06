using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[ReloadGroup]
[ExcludeFromPreset]
[MovedFrom("UnityEngine.Rendering.LWRP")]
public class ForwardRendererData : ScriptableRendererData
{
	[Serializable]
	[ReloadGroup]
	public sealed class ShaderResources
	{
		[Reload("Shaders/Utils/Blit.shader", ReloadAttribute.Package.Root)]
		public Shader blitPS;

		[Reload("Shaders/Utils/BlitNoAlpha.shader", ReloadAttribute.Package.Root)]
		public Shader blitNoAlphaPS;

		[Reload("Shaders/Utils/TransparentBlit.shader", ReloadAttribute.Package.Root)]
		public Shader TransparentBlitPS;

		[Reload("Shaders/Utils/CameraAttachmentBlit.shader", ReloadAttribute.Package.Root)]
		public Shader CameraAttachmentBlitPS;

		[Reload("Shaders/Utils/ClearMRTColor.shader", ReloadAttribute.Package.Root)]
		public Shader ClearMrtColorPS;

		[Reload("Shaders/Utils/CopyDepth.shader", ReloadAttribute.Package.Root)]
		public Shader copyDepthPS;

		[Reload("Shaders/Utils/ScreenSpaceShadows.shader", ReloadAttribute.Package.Root)]
		public Shader screenSpaceShadowPS;

		[Reload("Shaders/Utils/Sampling.shader", ReloadAttribute.Package.Root)]
		public Shader samplingPS;

		[Reload("Shaders/Utils/FallbackError.shader", ReloadAttribute.Package.Root)]
		public Shader fallbackErrorPS;

		[Reload("Shaders/PostProcessing/GaussianBlurShader.shader", ReloadAttribute.Package.Root)]
		public Shader gaussianBlurShader;

		[Reload("Shaders/Utils/ContourBlitDepth.shader", ReloadAttribute.Package.Root)]
		public Shader contourBlitShader;

		[Reload("Shaders/PostProcessing/DepthScan.shader", ReloadAttribute.Package.Root)]
		public Shader depthScanShader;

		[Reload("Shaders/PostProcessing/CameraMotionVectorsShader.shader", ReloadAttribute.Package.Root)]
		public Shader cameraMotionVectorsShader;

		[Reload("Shaders/PostProcessing/TemporalAntiAliasing.shader", ReloadAttribute.Package.Root)]
		public Shader temporalAntiAliasingShader;

		[Reload("Shaders/Utils/Resolve.shader", ReloadAttribute.Package.Root)]
		public Shader resolveShader;

		[Reload("Shaders/PostProcessing/FogOfWar.shader", ReloadAttribute.Package.Root)]
		public Shader fogOfWarShader;

		[Reload("Shaders/Utils/RenderIDMask.shader", ReloadAttribute.Package.Root)]
		public Shader IDMaskShader;

		[Reload("Shaders/Utils/CharacterRimLight.shader", ReloadAttribute.Package.Root)]
		public Shader CharacterRimLightShader;

		[Reload("Shaders/Utils/ScreenSpaceOutline.shader", ReloadAttribute.Package.Root)]
		public Shader screenSpaceOutlineSystemShader;

		[Reload("Shaders/PostProcessing/DarKovFOWMask.shader", ReloadAttribute.Package.Root)]
		public Shader darKovFogOfWarShader;

		public ShaderResources()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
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

	public enum OffScreenDrawBehavior
	{
		None = 0,
		DrawRenderFeature = 1,
		DrawDefaultPass = 2,
		All = -1
	}

	public PostProcessData postProcessData;

	public ShaderResources shaders;

	[SerializeField]
	private LayerMask m_OpaqueLayerMask = -1;

	[SerializeField]
	private LayerMask m_TransparentLayerMask = -1;

	[SerializeField]
	private StencilStateData m_DefaultStencilState = new StencilStateData();

	[SerializeField]
	private bool m_ShadowTransparentReceive = true;

	[SerializeField]
	private OffScreenDrawBehavior m_OffscreenDrawBehavior = OffScreenDrawBehavior.All;

	[SerializeField]
	private bool m_MultiRenderTarget;

	[SerializeField]
	private bool m_MultiRenderSubpass;

	[SerializeField]
	private bool m_MobileTarget;

	public LayerMask opaqueLayerMask
	{
		get
		{
			return m_OpaqueLayerMask;
		}
		set
		{
			SetDirty();
			m_OpaqueLayerMask = value;
		}
	}

	public LayerMask transparentLayerMask
	{
		get
		{
			return m_TransparentLayerMask;
		}
		set
		{
			SetDirty();
			m_TransparentLayerMask = value;
		}
	}

	public StencilStateData defaultStencilState
	{
		get
		{
			return m_DefaultStencilState;
		}
		set
		{
			SetDirty();
			m_DefaultStencilState = value;
		}
	}

	public bool shadowTransparentReceive
	{
		get
		{
			return m_ShadowTransparentReceive;
		}
		set
		{
			SetDirty();
			m_ShadowTransparentReceive = value;
		}
	}

	public bool MultiRenderTarget
	{
		get
		{
			return m_MultiRenderTarget;
		}
		set
		{
			SetDirty();
			m_MultiRenderTarget = value;
		}
	}

	public bool MultiRenderSubpass
	{
		get
		{
			return m_MultiRenderSubpass;
		}
		set
		{
			SetDirty();
			m_MultiRenderSubpass = value;
		}
	}

	public bool MobileTarget
	{
		get
		{
			return m_MobileTarget;
		}
		set
		{
			SetDirty();
			m_MobileTarget = value;
		}
	}

	public OffScreenDrawBehavior offscreenDrawBehavior
	{
		get
		{
			return m_OffscreenDrawBehavior;
		}
		set
		{
			SetDirty();
			m_OffscreenDrawBehavior = value;
		}
	}

	protected override ScriptableRenderer Create()
	{
		return new ForwardRenderer(this);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		_ = shaders;
	}
}

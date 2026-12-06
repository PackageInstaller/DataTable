using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvRenderTextureSpace")]
public class AdvRenderTextureSpace : MonoBehaviour
{
	public RenderTexture RenderTexture { get; private set; }

	private Camera RenderCamera { get; set; }

	private Canvas Canvas { get; set; }

	private CanvasScaler CanvasScaler { get; set; }

	public GameObject RenderRoot { get; private set; }

	internal AdvRenderTextureSetting Setting { get; private set; }

	public AdvRenderTextureMode RenderTextureType => Setting.RenderTextureType;

	internal void Init(AdvGraphicInfo graphic, float pixelsToUnits)
	{
		Setting = graphic.RenderTextureSetting;
		RenderCamera = GetComponent<Camera>();
		CreateTexture();
		CreateRoot(graphic, pixelsToUnits);
	}

	private void OnDestroy()
	{
		if ((bool)RenderTexture)
		{
			RenderTexture.Release();
			Object.Destroy(RenderTexture);
		}
	}

	private void CreateCamera(float pixelsToUnits)
	{
		RenderCamera = gameObject.AddComponent<Camera>();
		RenderCamera.gameObject.layer = gameObject.layer;
		RenderCamera.cullingMask = 1 << gameObject.layer;
		RenderCamera.depth = -100f;
		RenderCamera.clearFlags = CameraClearFlags.Color;
		RenderCamera.backgroundColor = ((RenderTextureType == AdvRenderTextureMode.Image) ? new Color(0f, 0f, 0f, 1f) : new Color(0f, 0f, 0f, 0f));
		RenderCamera.orthographic = true;
		RenderCamera.orthographicSize = Setting.RenderTextureSize.y / pixelsToUnits / 2f / Setting.RenderTextureScale;
		UniversalAdditionalCameraData universalAdditionalCameraData = RenderCamera.GetComponent<UniversalAdditionalCameraData>();
		if (universalAdditionalCameraData == null)
		{
			universalAdditionalCameraData = RenderCamera.gameObject.AddComponent<UniversalAdditionalCameraData>();
		}
		universalAdditionalCameraData.renderType = CameraRenderType.Base;
		universalAdditionalCameraData.SetRenderer("GFRenderPipelineAsset_UI_Renderer");
		universalAdditionalCameraData.requiresColorTexture = false;
		universalAdditionalCameraData.requiresDepthTexture = false;
	}

	private void CreateTexture()
	{
		int width = (int)Setting.RenderTextureSize.x;
		int height = (int)Setting.RenderTextureSize.y;
		RenderTexture = new RenderTexture(width, height, 16, RenderTextureFormat.ARGB32);
		RenderCamera.targetTexture = RenderTexture;
	}

	private void CreateRoot(AdvGraphicInfo graphic, float pixelsToUnits)
	{
		if (graphic.IsUguiComponentType)
		{
			CreateCanvas();
			return;
		}
		RenderRoot = LHNGKALMHLN.NPABFKHHAAJ(RenderCamera.transform, "Root");
		RenderRoot.transform.localPosition = Setting.RenderTextureOffset / pixelsToUnits;
		RenderRoot.transform.localScale = graphic.Scale / pixelsToUnits;
	}

	private void CreateCanvas()
	{
		GameObject gameObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
		LHNGKALMHLN.LNILLCFJMOJ(RenderCamera.transform, gameObject);
		Canvas = gameObject.GetComponent<Canvas>();
		Canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
		RenderCamera.nearClipPlane = -1f;
		Canvas.renderMode = RenderMode.ScreenSpaceCamera;
		Canvas.worldCamera = RenderCamera;
		CanvasScaler = Canvas.gameObject.AddComponent<CanvasScaler>();
		CanvasScaler.referenceResolution = Setting.RenderTextureSize;
		CanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
		CanvasScaler.scaleFactor = Setting.RenderTextureScale;
		CanvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
		RenderRoot = LHNGKALMHLN.DOGLFBDIPAA<RectTransform>(Canvas.transform, "Root").gameObject;
	}

	private void Update()
	{
		if (!RenderTexture.IsCreated())
		{
			RenderTexture.Create();
		}
	}

	public AdvRenderTextureSpace()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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

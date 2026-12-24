namespace UnityEngine
{
	[NativeClass("UI::Canvas")]
	[NativeHeader("Modules/UI/UIStructs.h")]
	[RequireComponent(typeof(RectTransform))]
	[NativeHeader("Modules/UI/Canvas.h")]
	[NativeHeader("Modules/UI/CanvasManager.h")]
	public sealed class Canvas : Behaviour
	{
		public delegate void WillRenderCanvases();

		public extern RenderMode renderMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool isRootCanvas
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public Rect pixelRect
		{
			get
			{
				get_pixelRect_Injected(out var ret);
				return ret;
			}
		}

		public extern float scaleFactor
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float referencePixelsPerUnit
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool overridePixelPerfect
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool vertexColorAlwaysGammaSpace
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool pixelPerfect
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float planeDistance
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int renderOrder
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern bool overrideSorting
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int sortingOrder
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int targetDisplay
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int sortingLayerID
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int cachedSortingLayerValue
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern AdditionalCanvasShaderChannels additionalShaderChannels
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern string sortingLayerName
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern Canvas rootCanvas
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public Vector2 renderingDisplaySize
		{
			get
			{
				get_renderingDisplaySize_Injected(out var ret);
				return ret;
			}
		}

		public extern StandaloneRenderResize updateRectTransformForStandalone
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		internal static Action<int> externBeginRenderOverlays { get; set; }

		internal static Action<int, int> externRenderOverlaysBefore { get; set; }

		internal static Action<int> externEndRenderOverlays { get; set; }

		[NativeProperty("Camera", false, TargetType.Function)]
		public extern Camera worldCamera
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeProperty("SortingBucketNormalizedSize", false, TargetType.Function)]
		public extern float normalizedSortingGridSize
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[Obsolete("Setting normalizedSize via a int is not supported. Please use normalizedSortingGridSize", false)]
		[NativeProperty("SortingBucketNormalizedSize", false, TargetType.Function)]
		public extern int sortingGridNormalizedSize
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public static event WillRenderCanvases preWillRenderCanvases;

		public static event WillRenderCanvases willRenderCanvases;

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("UI::CanvasManager::SetExternalCanvasEnabled")]
		internal static extern void SetExternalCanvasEnabled(bool enabled);

		[MethodImpl((MethodImplOptions)4096)]
		[Obsolete("Shared default material now used for text and general UI elements, call Canvas.GetDefaultCanvasMaterial()", false)]
		[FreeFunction("UI::GetDefaultUIMaterial")]
		public static extern Material GetDefaultCanvasTextMaterial();

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("UI::GetDefaultUIMaterial")]
		public static extern Material GetDefaultCanvasMaterial();

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("UI::GetETC1SupportedCanvasMaterial")]
		public static extern Material GetETC1SupportedCanvasMaterial();

		[MethodImpl((MethodImplOptions)4096)]
		internal extern void UpdateCanvasRectTransform(bool alignWithCamera);

		public static void ForceUpdateCanvases()
		{
			SendPreWillRenderCanvases();
			SendWillRenderCanvases();
		}

		[RequiredByNativeCode]
		private static void SendPreWillRenderCanvases()
		{
			preWillRenderCanvases?.Invoke();
		}

		[RequiredByNativeCode]
		private static void SendWillRenderCanvases()
		{
			willRenderCanvases?.Invoke();
		}

		[RequiredByNativeCode]
		private static void BeginRenderExtraOverlays(int displayIndex)
		{
			externBeginRenderOverlays?.Invoke(displayIndex);
		}

		[RequiredByNativeCode]
		private static void RenderExtraOverlaysBefore(int displayIndex, int sortingOrder)
		{
			externRenderOverlaysBefore?.Invoke(displayIndex, sortingOrder);
		}

		[RequiredByNativeCode]
		private static void EndRenderExtraOverlays(int displayIndex)
		{
			externEndRenderOverlays?.Invoke(displayIndex);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_pixelRect_Injected(out Rect ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_renderingDisplaySize_Injected(out Vector2 ret);
	}
}

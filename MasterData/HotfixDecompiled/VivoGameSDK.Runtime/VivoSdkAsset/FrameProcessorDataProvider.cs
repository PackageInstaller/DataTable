namespace VivoSdkAsset
{
	public class FrameProcessorDataProvider : IFrameProcessorDataProvider
	{
		private static bool _reflectionResolved;

		private static PropertyInfo _separateUIRTProperty;

		private static PropertyInfo _backgroundRTProperty;

		public long UITextureHandle
		{
			get
			{
				ResolveReflection();
				return GetNativeHandle(_separateUIRTProperty);
			}
		}

		public long ColorTextureHandle
		{
			get
			{
				ResolveReflection();
				return GetNativeHandle(_backgroundRTProperty);
			}
		}

		private static void ResolveReflection()
		{
			if (!_reflectionResolved)
			{
				_reflectionResolved = true;
				Type type = Type.GetType("VGame.Rendering.SeparateUIFeature, Game.RenderCore.Runtime");
				if (type != null)
				{
					_separateUIRTProperty = type.GetProperty("SeparateUIRT", BindingFlags.Static | BindingFlags.Public);
					_backgroundRTProperty = type.GetProperty("BackgroundRT", BindingFlags.Static | BindingFlags.Public);
				}
			}
		}

		private static long GetNativeHandle(PropertyInfo prop)
		{
			if (prop == null)
			{
				return 0L;
			}
			RenderTexture renderTexture = prop.GetValue(null) as RenderTexture;
			if (renderTexture == null || !renderTexture.IsCreated())
			{
				return 0L;
			}
			return renderTexture.GetNativeTexturePtr().ToInt64();
		}
	}
}

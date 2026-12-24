namespace UnityEngine.Rendering.Universal
{
	public static class PostProcessUtils
	{
		private static class ShaderConstants
		{
			public static readonly int _Grain_Texture = Shader.PropertyToID("_Grain_Texture");

			public static readonly int _Grain_Params = Shader.PropertyToID("_Grain_Params");

			public static readonly int _Grain_TilingParams = Shader.PropertyToID("_Grain_TilingParams");

			public static readonly int _BlueNoise_Texture = Shader.PropertyToID("_BlueNoise_Texture");

			public static readonly int _Dithering_Params = Shader.PropertyToID("_Dithering_Params");

			public static readonly int _SourceSize = Shader.PropertyToID("_SourceSize");
		}

		[Obsolete("This method is obsolete. Use ConfigureDithering override that takes camera pixel width and height instead.")]
		[IDTag(1)]
		public static int ConfigureDithering(PostProcessData data, int index, Camera camera, Material material)
		{
			if (WrappersManagerImpl.IsPatched(2092))
			{
				return WrappersManagerImpl.GetPatch(2092).__Gen_Wrap_679(data, index, camera, material);
			}
			return ConfigureDithering(data, index, camera.pixelWidth, camera.pixelHeight, material);
		}

		[IDTag(0)]
		public static int ConfigureDithering(PostProcessData data, int index, int cameraPixelWidth, int cameraPixelHeight, Material material)
		{
			if (WrappersManagerImpl.IsPatched(1952))
			{
				return WrappersManagerImpl.GetPatch(1952).__Gen_Wrap_623(data, index, cameraPixelWidth, cameraPixelHeight, material);
			}
			Texture2D[] blueNoise16LTex = data.textures.blueNoise16LTex;
			if (blueNoise16LTex == null || blueNoise16LTex.Length == 0)
			{
				return 0;
			}
			if (++index >= blueNoise16LTex.Length)
			{
				index = 0;
			}
			Random.State state = Random.state;
			Random.InitState(Time.frameCount);
			float value = Random.value;
			float value2 = Random.value;
			Random.state = state;
			Texture2D texture2D = blueNoise16LTex[index];
			material.SetTexture(ShaderConstants._BlueNoise_Texture, texture2D);
			material.SetVector(ShaderConstants._Dithering_Params, new Vector4((float)cameraPixelWidth / (float)texture2D.width, (float)cameraPixelHeight / (float)texture2D.height, value, value2));
			return index;
		}

		[Obsolete("This method is obsolete. Use ConfigureFilmGrain override that takes camera pixel width and height instead.")]
		[IDTag(1)]
		public static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, Camera camera, Material material)
		{
			if (WrappersManagerImpl.IsPatched(2093))
			{
				WrappersManagerImpl.GetPatch(2093).__Gen_Wrap_282(data, settings, camera, material);
			}
			else
			{
				ConfigureFilmGrain(data, settings, camera.pixelWidth, camera.pixelHeight, material);
			}
		}

		[IDTag(0)]
		public static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, int cameraPixelWidth, int cameraPixelHeight, Material material)
		{
			if (WrappersManagerImpl.IsPatched(1950))
			{
				WrappersManagerImpl.GetPatch(1950).__Gen_Wrap_621(data, settings, cameraPixelWidth, cameraPixelHeight, material);
				return;
			}
			Texture texture = settings.texture.value;
			if (settings.type.value != FilmGrainLookup.Custom && settings.type.value != FilmGrainLookup.Improve)
			{
				if (data.textures.filmGrainTex != null && data.textures.filmGrainTex.Length > (int)settings.type.value)
				{
					texture = data.textures.filmGrainTex[(int)settings.type.value];
				}
			}
			else if (settings.type.value == FilmGrainLookup.Improve && texture == null && data.textures.filmGrainTex != null && data.textures.filmGrainTex.Length != 0)
			{
				texture = data.textures.filmGrainTex[data.textures.filmGrainTex.Length - 1];
			}
			Random.State state = Random.state;
			Random.InitState(Time.frameCount);
			float value = Random.value;
			float value2 = Random.value;
			Random.state = state;
			Vector4 value3 = ((texture == null) ? Vector4.zero : new Vector4((float)cameraPixelWidth / (float)texture.width, (float)cameraPixelHeight / (float)texture.height, value, value2));
			material.SetTexture(ShaderConstants._Grain_Texture, texture);
			if (settings.type.value == FilmGrainLookup.Improve)
			{
				material.SetVector(ShaderConstants._Grain_Params, new Vector3(settings.intensity.value * 4f, settings.response.value, settings.colorLevel.value));
			}
			else
			{
				material.SetVector(ShaderConstants._Grain_Params, new Vector2(settings.intensity.value * 4f, settings.response.value));
			}
			material.SetVector(ShaderConstants._Grain_TilingParams, value3);
		}

		internal static void SetSourceSize(CommandBuffer cmd, RenderTextureDescriptor desc)
		{
			if (WrappersManagerImpl.IsPatched(1948))
			{
				WrappersManagerImpl.GetPatch(1948).__Gen_Wrap_49(cmd, desc);
				return;
			}
			float num = desc.width;
			float num2 = desc.height;
			if (desc.useDynamicScale)
			{
				num *= ScalableBufferManager.widthScaleFactor;
				num2 *= ScalableBufferManager.heightScaleFactor;
			}
			cmd.SetGlobalVector(ShaderConstants._SourceSize, new Vector4(num, num2, 1f / num, 1f / num2));
		}
	}
}

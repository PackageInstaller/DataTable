namespace CriWare.CriMana.Detail
{
	public static class AutoResisterRendererResourceFactories
	{
		[Preserve]
		[RendererResourceFactoryPriority(7000)]
		public class RendererResourceFactoryAndroidH264Rgb : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				bool num = movieInfo.codecType == CodecType.H264 && !CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID();
				bool flag = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Vulkan;
				if (!(num & flag))
				{
					return null;
				}
				return new RendererResourceAndroidH264Rgb(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[RendererResourceFactoryPriority(5050)]
		[Preserve]
		public class RendererResourceFactoryAndroidSofdecPrimeYuv : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				bool num = movieInfo.codecType == CodecType.SofdecPrime || movieInfo.codecType == CodecType.VP9 || movieInfo.codecType == CodecType.AV1 || (CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID() && movieInfo.codecType == CodecType.H264);
				bool flag = false;
				if (!(num & flag))
				{
					return null;
				}
				return new RendererResourceAndroidSofdecPrimeYuv(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[RendererResourceFactoryPriority(5060)]
		[Preserve]
		public class RendererResourceFactoryAndroidSofdecPrimeYuvLegacyGles2 : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				if (!CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID() || movieInfo.codecType != CodecType.H264)
				{
					return null;
				}
				return new RendererResourceAndroidSofdecPrimeYuvLegacyGles2(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[RendererResourceFactoryPriority(10000)]
		[Preserve]
		public class RendererResourceFactorySofdecPrimeYuvRawData : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				if (!((movieInfo.codecType == CodecType.SofdecPrime) | (movieInfo.codecType == CodecType.VP9 || movieInfo.codecType == CodecType.AV1)))
				{
					return null;
				}
				return new RendererResourceSofdecPrimeYuvRawData(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		public static void InvokeAutoRegister()
		{
			Type[] nestedTypes = typeof(AutoResisterRendererResourceFactories).GetNestedTypes(BindingFlags.Public);
			foreach (Type type in nestedTypes)
			{
				if (!type.IsSubclassOf(typeof(RendererResourceFactory)))
				{
					UnityEngine.Debug.LogError("[CRIWARE] internal logic error. " + type.Name + " is required to be a subclass of RendererResourceFactory.");
					continue;
				}
				RendererResourceFactoryPriorityAttribute rendererResourceFactoryPriorityAttribute = (RendererResourceFactoryPriorityAttribute)Attribute.GetCustomAttribute(type, typeof(RendererResourceFactoryPriorityAttribute));
				if (rendererResourceFactoryPriorityAttribute == null)
				{
					UnityEngine.Debug.LogError("[CRIWARE] internal logic error. need priority attribute. (" + type.Name + ")");
				}
				else
				{
					RendererResourceFactory.RegisterFactory((RendererResourceFactory)Activator.CreateInstance(type), rendererResourceFactoryPriorityAttribute.priority);
				}
			}
		}
	}
}

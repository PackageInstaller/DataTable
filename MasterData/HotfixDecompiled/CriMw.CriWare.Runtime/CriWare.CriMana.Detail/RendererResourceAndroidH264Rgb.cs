namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidH264Rgb : RendererResource
	{
		private struct NativeTexture
		{
			public uint nativePtrRGB;

			public uint nativePtrA;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
			public float[] texCoords;
		}

		private const int RenderEventAction_ATTACH = 769;

		private int playerId;

		private int width;

		private int height;

		private int dispWidth;

		private int dispHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private Vector4 movieTextureST = new Vector4(1f, -1f, 0f, 1f);

		private Vector4 alphaTextureST = Vector4.zero;

		private Texture2D[] textures;

		private IntPtr[] nativePtrs = new IntPtr[1];

		private bool needsUpdateTexture;

		private bool needsToDetachInitTexture;

		private bool areTexturesUpdated;

		private bool isStoppingForSeek;

		private bool isStartTriggered = true;

		private uint nativeTextureId;

		public RendererResourceAndroidH264Rgb(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			this.playerId = playerId;
			width = (int)movieInfo.width;
			height = (int)movieInfo.height;
			dispWidth = (int)movieInfo.dispWidth;
			dispHeight = (int)movieInfo.dispHeight;
			hasAlpha = movieInfo.hasAlpha;
			if (hasAlpha)
			{
				alphaWidth = RendererResource.Ceiling32(RendererResource.Ceiling16(RendererResource.CeilingWith(width, 8)));
				alphaHeight = RendererResource.CeilingWith(height, 16);
			}
			base.additive = additive;
			useUserShader = userShader != null;
			if (userShader != null)
			{
				shader = userShader;
				return;
			}
			string name = "CriMana/AndroidH264Rgb";
			shader = Shader.Find(name);
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			Texture[] array = textures;
			RendererResource.DisposeTextures(array);
			textures = null;
		}

		public override bool IsPrepared()
		{
			return true;
		}

		public override bool ContinuePreparing()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			bool flag = playerId == this.playerId;
			bool flag2 = movieInfo.codecType == CodecType.H264;
			bool flag3 = width == (int)movieInfo.width && height == (int)movieInfo.height;
			bool flag4 = hasAlpha == movieInfo.hasAlpha;
			bool flag5 = base.additive == additive;
			bool flag6 = !useUserShader || userShader == shader;
			return flag & flag2 & flag3 & flag4 & flag5 & flag6;
		}

		public override bool OnPlayerStopForSeek()
		{
			if (textures == null)
			{
				return true;
			}
			isStoppingForSeek = true;
			isStartTriggered = false;
			return true;
		}

		public override void OnPlayerStart()
		{
			isStartTriggered = true;
		}

		public override bool ShouldSkipDestroyOnStopForSeek()
		{
			return true;
		}

		private void forceUpdateMaterialTextures(Texture[] newTextures)
		{
			if (currentMaterial != null)
			{
				currentMaterial.mainTexture = newTextures[0];
				currentMaterial.SetTexture("_TextureRGB", newTextures[0]);
				if (hasAlpha)
				{
					currentMaterial.SetTexture("_TextureA", newTextures[1]);
				}
			}
		}

		public override void AttachToPlayer(int playerId)
		{
			if (!isStoppingForSeek)
			{
				nativeTextureId = uint.MaxValue;
			}
			criManaUnityPlayer_MediaCodecAttachTexture_ANDROID(playerId, nativeTextureId);
			needsToDetachInitTexture = true;
		}

		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop)
		{
			if (needsToDetachInitTexture)
			{
				needsToDetachInitTexture = false;
				criManaUnityPlayer_MediaCodecDetachTexture_ANDROID(playerId, uint.MaxValue);
			}
			bool flag = RendererResource.CRIWARE0FCB001A(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag && !frameDrop)
			{
				needsUpdateTexture = true;
			}
			return flag;
		}

		public override bool UpdateMaterial(Material material)
		{
			if (!areTexturesUpdated)
			{
				return false;
			}
			if (currentMaterial != material)
			{
				currentMaterial = material;
				SetupStaticMaterialProperties();
			}
			if (material == null)
			{
				return false;
			}
			if (textures != null)
			{
				material.mainTexture = textures[0];
				material.SetTexture("_TextureRGB", textures[0]);
				if (hasAlpha && textures[1] != null)
				{
					material.SetTexture("_TextureA", textures[1]);
				}
			}
			material.SetVector("_MovieTexture_ST", movieTextureST);
			if (hasAlpha)
			{
				material.SetVector("_AlphaTexture_ST", alphaTextureST);
			}
			return true;
		}

		private void UpdateMovieTextureST(float[] texCoords, float dispWidth, float dispHeight)
		{
			movieTextureST.x = texCoords[0];
			movieTextureST.y = texCoords[1];
			movieTextureST.z = texCoords[2];
			movieTextureST.w = texCoords[3];
			float x = ((dispWidth != (float)alphaWidth) ? ((dispWidth - 0.5f) / (float)alphaWidth) : 1f);
			float num = ((dispHeight != (float)alphaHeight) ? ((dispHeight - 0.5f) / (float)alphaHeight) : 1f);
			alphaTextureST.x = x;
			alphaTextureST.y = 0f - num;
			alphaTextureST.z = 0f;
			alphaTextureST.w = num;
		}

		public override void UpdateTextures()
		{
			if (!needsUpdateTexture)
			{
				return;
			}
			int num_textures = ((!hasAlpha) ? 1 : 2);
			nativePtrs[0] = IntPtr.Zero;
			bool flag = RendererResource.CRIWAREDE9CC21F(playerId, num_textures, nativePtrs);
			areTexturesUpdated |= flag;
			if (!flag || !(nativePtrs[0] != IntPtr.Zero) || !isStartTriggered)
			{
				return;
			}
			needsUpdateTexture = false;
			NativeTexture nativeTexture = (NativeTexture)Marshal.PtrToStructure(nativePtrs[0], typeof(NativeTexture));
			if (textures == null)
			{
				textures = new Texture2D[2];
				textures[0] = Texture2D.CreateExternalTexture(width, height, TextureFormat.ARGB32, mipChain: false, linear: false, new IntPtr(nativeTexture.nativePtrRGB));
				textures[0].wrapMode = TextureWrapMode.Clamp;
				if (hasAlpha)
				{
					TextureFormat format = TextureFormat.R8;
					textures[1] = Texture2D.CreateExternalTexture(alphaWidth, alphaHeight, format, mipChain: false, linear: false, new IntPtr(nativeTexture.nativePtrA));
					textures[1].wrapMode = TextureWrapMode.Clamp;
				}
				if (currentMaterial != null)
				{
					Texture[] newTextures = textures;
					forceUpdateMaterialTextures(newTextures);
				}
				nativeTextureId = nativeTexture.nativePtrRGB;
			}
			else
			{
				textures[0].UpdateExternalTexture(new IntPtr(nativeTexture.nativePtrRGB));
				if (hasAlpha)
				{
					textures[1].UpdateExternalTexture(new IntPtr(nativeTexture.nativePtrA));
				}
			}
			UpdateMovieTextureST(nativeTexture.texCoords, dispWidth, dispHeight);
			isStoppingForSeek = false;
		}

		public static bool IsSupported()
		{
			if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan)
			{
				UnityEngine.Debug.Log("[CRIWARE] Another RendererResource will be used for Vulkan. Please use CriManaPlugin.IsCodecSupported instead.");
				return true;
			}
			if (!criManaUnity_IsMediaCodecSupported_ANDROID((int)SystemInfo.graphicsDeviceType))
			{
				UnityEngine.Debug.Log("[CRIWARE] criManaUnity_IsMediaCodecSupported_ANDROID returned false.");
				return false;
			}
			if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES2)
			{
				return true;
			}
			Shader shader = Shader.Find("CriMana/AndroidH264DummySupportCheck");
			if (!shader.isSupported)
			{
				return false;
			}
			RenderTexture active = RenderTexture.active;
			Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, mipChain: false);
			RenderTexture renderTexture = new RenderTexture(1, 1, 0);
			renderTexture.Create();
			Material material = new Material(shader);
			Graphics.Blit(texture2D, renderTexture, material, 0);
			RenderTexture.active = renderTexture;
			texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
			texture2D.Apply();
			Color pixel = texture2D.GetPixel(0, 0);
			bool result = pixel.r == 1f && pixel.g == 1f && pixel.b == 1f;
			RenderTexture.active = active;
			UnityEngine.Object.Destroy(material);
			UnityEngine.Object.Destroy(texture2D);
			UnityEngine.Object.Destroy(renderTexture);
			return result;
		}

		[DllImport("cri_ware_unity")]
		private static extern bool criManaUnity_IsMediaCodecSupported_ANDROID(int device_type);

		[DllImport("cri_ware_unity")]
		private static extern uint criManaUnity_MediaCodecCreateTexture_ANDROID();

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnity_MediaCodecDeleteTexture_ANDROID(uint oes_texture);

		[DllImport("cri_ware_unity")]
		private static extern bool criManaUnityPlayer_MediaCodecAttachTexture_ANDROID(int player_id, uint oes_texture);

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnityPlayer_MediaCodecDetachTexture_ANDROID(int player_id, uint oes_texture);
	}
}

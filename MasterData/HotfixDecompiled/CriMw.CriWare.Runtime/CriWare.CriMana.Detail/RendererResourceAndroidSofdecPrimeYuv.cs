namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidSofdecPrimeYuv : RendererResource
	{
		private int width;

		private int height;

		private int chromaWidth;

		private int chromaHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private CodecType codecType;

		private const TextureFormat format = TextureFormat.R8;

		private const TextureFormat formatUV = TextureFormat.RG16;

		private Vector4 movieTextureST = Vector4.zero;

		private Vector4 movieChromaTextureST = Vector4.zero;

		private Vector4 movieAlphaTextureST = Vector4.zero;

		private Texture2D[] textures;

		private int numImages = -1;

		private int numImagesForYUV = -1;

		private IntPtr[] nativePtrs = new IntPtr[4];

		private RenderTexture[] renderTextures;

		private int playerID;

		private bool areTexturesUpdated;

		private bool isFrameUpdated;

		private bool isStoppingForSeek;

		private bool isStartTriggered = true;

		public RendererResourceAndroidSofdecPrimeYuv(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			CalculateTextureSize(ref width, ref height, (int)movieInfo.width, (int)movieInfo.height, movieInfo.codecType, isChroma: false);
			CalculateTextureSize(ref chromaWidth, ref chromaHeight, (int)movieInfo.width, (int)movieInfo.height, movieInfo.codecType, isChroma: true);
			base.additive = additive;
			hasAlpha = movieInfo.hasAlpha;
			useUserShader = userShader != null;
			codecType = movieInfo.codecType;
			if (userShader != null)
			{
				shader = userShader;
			}
			else
			{
				string name = "CriMana/AndroidSofdecPrimeYuv";
				shader = Shader.Find(name);
			}
			if (hasAlpha)
			{
				CalculateTextureSize(ref alphaWidth, ref alphaHeight, (int)movieInfo.width, (int)movieInfo.height, movieInfo.alphaCodecType, isChroma: false);
			}
			UpdateMovieTextureST(movieInfo.dispWidth, movieInfo.dispHeight);
			nativePtrs = new IntPtr[4];
			playerID = playerId;
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			Texture[] array = textures;
			RendererResource.DisposeTextures(array);
			array = renderTextures;
			RendererResource.DisposeTextures(array);
			textures = null;
			renderTextures = null;
		}

		public override bool IsPrepared()
		{
			if (areTexturesUpdated)
			{
				return isFrameUpdated;
			}
			return false;
		}

		public override bool ContinuePreparing()
		{
			return true;
		}

		public override bool IsSuitable(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			int w = 0;
			int h = 0;
			CalculateTextureSize(ref w, ref h, (int)movieInfo.width, (int)movieInfo.height, movieInfo.codecType, isChroma: false);
			bool flag = movieInfo.codecType == codecType;
			bool flag2 = width == w && height == h;
			bool flag3 = hasAlpha == movieInfo.hasAlpha;
			bool flag4 = base.additive == additive;
			bool flag5 = !useUserShader || userShader == shader;
			return flag & flag2 & flag3 & flag4 & flag5;
		}

		public override bool OnPlayerStopForSeek()
		{
			isStoppingForSeek = true;
			isStartTriggered = false;
			if (renderTextures != null || textures == null || textures[0] == null)
			{
				return true;
			}
			renderTextures = new RenderTexture[hasAlpha ? 4 : 3];
			for (int i = 0; i < renderTextures.Length; i++)
			{
				Texture2D texture2D = textures[i];
				RenderTexture renderTexture = new RenderTexture(texture2D.width, texture2D.height, 0, RenderTextureFormat.R8);
				renderTexture.Create();
				Graphics.Blit(texture2D, renderTexture);
				renderTextures[i] = renderTexture;
			}
			Texture[] newTextures = renderTextures;
			forceUpdateMaterialTextures(newTextures);
			newTextures = textures;
			RendererResource.DisposeTextures(newTextures);
			return true;
		}

		public override void OnPlayerStart()
		{
			isStartTriggered = true;
		}

		private void forceUpdateMaterialTextures(Texture[] newTextures)
		{
			if (currentMaterial != null)
			{
				currentMaterial.SetTexture("_TextureY", newTextures[0]);
				currentMaterial.SetTexture("_TextureU", newTextures[1]);
				currentMaterial.SetTexture("_TextureV", newTextures[2]);
				if (hasAlpha)
				{
					currentMaterial.SetTexture("_TextureA", newTextures[3]);
				}
			}
		}

		public override void AttachToPlayer(int playerId)
		{
			Texture[] array = textures;
			RendererResource.DisposeTextures(array);
			areTexturesUpdated = false;
			isFrameUpdated = false;
		}

		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop)
		{
			bool flag = RendererResource.CRIWARE0FCB001A(playerId, 4, null, frameInfo, ref frameDrop);
			if (flag && !frameDrop)
			{
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
			}
			isFrameUpdated |= flag;
			if (isFrameUpdated)
			{
				numImages = (int)frameInfo.numImages;
				numImagesForYUV = (hasAlpha ? (numImages - 1) : numImages);
			}
			return flag;
		}

		public override bool UpdateMaterial(Material material)
		{
			if (areTexturesUpdated)
			{
				if (textures != null && textures[0] != null)
				{
					if (currentMaterial != material)
					{
						currentMaterial = material;
						SetupStaticMaterialProperties();
						if (material == null)
						{
							return false;
						}
						if (numImagesForYUV == 3)
						{
							material.DisableKeyword("CRI_UV_FORMAT");
						}
						else
						{
							material.EnableKeyword("CRI_UV_FORMAT");
						}
					}
					material.SetVector("_MovieTexture_ST", movieTextureST);
					material.SetVector("_MovieChromaTexture_ST", movieChromaTextureST);
					if (!isStoppingForSeek)
					{
						material.SetTexture("_TextureY", textures[0]);
						if (numImagesForYUV == 3)
						{
							material.SetTexture("_TextureU", textures[1]);
							material.SetTexture("_TextureV", textures[2]);
						}
						else
						{
							material.SetTexture("_TextureUV", textures[1]);
						}
						if (hasAlpha)
						{
							material.SetVector("_MovieAlphaTexture_ST", movieAlphaTextureST);
							material.SetTexture("_TextureA", textures[numImages - 1]);
						}
						Texture[] array = renderTextures;
						RendererResource.DisposeTextures(array);
						renderTextures = null;
					}
				}
				return true;
			}
			return renderTextures != null;
		}

		private void UpdateMovieTextureST(uint dispWidth, uint dispHeight)
		{
			float x = ((dispWidth != width) ? ((float)(dispWidth - 1) / (float)width) : 1f);
			float num = ((dispHeight != height) ? ((float)(dispHeight - 1) / (float)height) : 1f);
			movieTextureST.x = x;
			movieTextureST.y = 0f - num;
			movieTextureST.z = 0f;
			movieTextureST.w = num;
			x = ((dispWidth != chromaWidth * 2) ? ((float)(dispWidth / 2 - 1) / (float)(chromaWidth * 2) * 2f) : 1f);
			num = ((dispHeight != chromaHeight * 2) ? ((float)(dispHeight / 2 - 1) / (float)(chromaHeight * 2) * 2f) : 1f);
			movieChromaTextureST.x = x;
			movieChromaTextureST.y = 0f - num;
			movieChromaTextureST.z = 0f;
			movieChromaTextureST.w = num;
			if (hasAlpha)
			{
				x = ((dispWidth != alphaWidth) ? ((float)(dispWidth - 1) / (float)alphaWidth) : 1f);
				num = ((dispHeight != alphaHeight) ? ((float)(dispHeight - 1) / (float)alphaHeight) : 1f);
				movieAlphaTextureST.x = x;
				movieAlphaTextureST.y = 0f - num;
				movieAlphaTextureST.z = 0f;
				movieAlphaTextureST.w = num;
			}
		}

		public override void UpdateTextures()
		{
			nativePtrs[0] = IntPtr.Zero;
			bool flag = RendererResource.CRIWAREDE9CC21F(playerID, numImages, nativePtrs);
			areTexturesUpdated |= flag;
			if (!flag || !(nativePtrs[0] != IntPtr.Zero) || !isStartTriggered)
			{
				return;
			}
			if (textures == null || textures[0] == null)
			{
				textures = new Texture2D[numImages];
				textures[0] = Texture2D.CreateExternalTexture(width, height, TextureFormat.R8, mipChain: false, linear: false, nativePtrs[0]);
				textures[0].wrapMode = TextureWrapMode.Clamp;
				if (numImagesForYUV == 3)
				{
					textures[1] = Texture2D.CreateExternalTexture(chromaWidth, chromaHeight, TextureFormat.R8, mipChain: false, linear: false, nativePtrs[1]);
					textures[1].wrapMode = TextureWrapMode.Clamp;
					textures[2] = Texture2D.CreateExternalTexture(chromaWidth, chromaHeight, TextureFormat.R8, mipChain: false, linear: false, nativePtrs[2]);
					textures[2].wrapMode = TextureWrapMode.Clamp;
				}
				else
				{
					textures[1] = Texture2D.CreateExternalTexture(chromaWidth, chromaHeight, TextureFormat.RG16, mipChain: false, linear: false, nativePtrs[1]);
					textures[1].wrapMode = TextureWrapMode.Clamp;
				}
				if (hasAlpha)
				{
					textures[numImages - 1] = Texture2D.CreateExternalTexture(alphaWidth, alphaHeight, TextureFormat.R8, mipChain: false, linear: false, nativePtrs[numImages - 1]);
					textures[numImages - 1].wrapMode = TextureWrapMode.Clamp;
				}
			}
			else
			{
				for (int i = 0; i < numImages; i++)
				{
					textures[i].UpdateExternalTexture(nativePtrs[i]);
				}
			}
			isStoppingForSeek = false;
		}

		private static void CalculateTextureSize(ref int w, ref int h, int videoWidth, int videoHeight, CodecType type, bool isChroma)
		{
			switch (type)
			{
			case CodecType.SofdecPrime:
				if (!isChroma)
				{
					w = RendererResource.Ceiling32(RendererResource.Ceiling16(RendererResource.CeilingWith(videoWidth, 8)));
					h = RendererResource.CeilingWith(videoHeight, 8);
				}
				else
				{
					w = RendererResource.Ceiling32(RendererResource.Ceiling16(RendererResource.CeilingWith(videoWidth, 8)) / 2);
					h = RendererResource.CeilingWith(videoHeight, 8) / 2;
				}
				break;
			case CodecType.VP9:
				if (!isChroma)
				{
					w = RendererResource.CeilingWith(RendererResource.CeilingWith(videoWidth, 2), 8);
					h = RendererResource.CeilingWith(videoHeight, 2);
				}
				else
				{
					w = RendererResource.CeilingWith(RendererResource.CeilingWith(videoWidth, 2) / 2, 8);
					h = RendererResource.CeilingWith(videoHeight, 2) / 2;
				}
				break;
			case CodecType.AV1:
				if (!isChroma)
				{
					w = RendererResource.CeilingWith(RendererResource.CeilingWith(videoWidth, 2), 128);
					if (w % 1024 == 0)
					{
						w += 64;
					}
					h = RendererResource.CeilingWith(videoHeight, 2);
				}
				else
				{
					w = RendererResource.CeilingWith(RendererResource.CeilingWith(videoWidth, 2) / 2, 128);
					if (w % 1024 == 0)
					{
						w += 64;
					}
					h = RendererResource.CeilingWith(videoHeight, 2) / 2;
				}
				break;
			case CodecType.H264:
				if (!isChroma)
				{
					w = RendererResource.Ceiling16(RendererResource.Ceiling16(RendererResource.CeilingWith(videoWidth, 8)));
					h = RendererResource.CeilingWith(videoHeight, 8);
				}
				else
				{
					w = RendererResource.Ceiling16(RendererResource.Ceiling16(RendererResource.CeilingWith(videoWidth, 8)) / 2);
					h = RendererResource.CeilingWith(videoHeight, 8) / 2;
				}
				break;
			}
		}
	}
}

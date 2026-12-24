namespace CriWare.CriMana.Detail
{
	public class RendererResourceAndroidSofdecPrimeYuvLegacyGles2 : RendererResource
	{
		private int width;

		private int height;

		private int chromaWidth;

		private int chromaHeight;

		private int alphaWidth;

		private int alphaHeight;

		private bool useUserShader;

		private CodecType codecType;

		private int movieWidth;

		private int movieHeight;

		private const TextureFormat format = TextureFormat.R8;

		private const TextureFormat formatUV = TextureFormat.RG16;

		private Vector4 movieTextureST = Vector4.zero;

		private Vector4 movieChromaTextureST = Vector4.zero;

		private Vector4 movieAlphaTextureST = Vector4.zero;

		private Texture2D[][] textures;

		private RenderTexture[] renderTextures;

		private IntPtr[][] nativeTextures;

		private int numImages = -1;

		private int numImagesForYUV = -1;

		private int numTextureSets = 1;

		private int currentTextureSet;

		private int drawTextureSet = -1;

		private int playerID;

		private bool isStoppingForSeek;

		public RendererResourceAndroidSofdecPrimeYuvLegacyGles2(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			hasAlpha = movieInfo.hasAlpha;
			base.additive = additive;
			useUserShader = userShader != null;
			movieWidth = (int)movieInfo.width;
			movieHeight = (int)movieInfo.height;
			if (userShader != null)
			{
				shader = userShader;
			}
			else
			{
				string name = "CriMana/AndroidSofdecPrimeYuvLegacy";
				shader = Shader.Find(name);
			}
			textures = new Texture2D[numTextureSets][];
			for (int i = 0; i < numTextureSets; i++)
			{
				textures[i] = new Texture2D[4];
				for (int j = 0; j < 4; j++)
				{
					textures[i][j] = null;
				}
			}
			nativeTextures = new IntPtr[numTextureSets][];
			for (int k = 0; k < numTextureSets; k++)
			{
				nativeTextures[k] = new IntPtr[4];
				for (int l = 0; l < 4; l++)
				{
					nativeTextures[k][l] = IntPtr.Zero;
				}
			}
			codecType = movieInfo.codecType;
			playerID = playerId;
		}

		protected override void OnDisposeManaged()
		{
		}

		protected override void OnDisposeUnmanaged()
		{
			RendererResource.CRIWARE384BDD92(playerID, 0, null);
			for (int i = 0; i < numTextureSets; i++)
			{
				Texture[] array = textures[i];
				RendererResource.DisposeTextures(array);
			}
			textures = null;
			nativeTextures = null;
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
			bool flag = movieInfo.codecType == codecType;
			bool flag2 = movieWidth == (int)movieInfo.width && movieHeight == (int)movieInfo.height;
			bool flag3 = hasAlpha == movieInfo.hasAlpha;
			bool flag4 = base.additive == additive;
			bool flag5 = !useUserShader || userShader == shader;
			return flag & flag2 & flag3 & flag4 & flag5;
		}

		public override bool OnPlayerStopForSeek()
		{
			isStoppingForSeek = drawTextureSet >= 0;
			return true;
		}

		public override void AttachToPlayer(int playerId)
		{
			RendererResource.CRIWAREB54A7904(playerID, 0, new IntPtr[1]);
			drawTextureSet = -1;
		}

		public override bool UpdateFrame(int playerId, FrameInfo frameInfo, ref bool frameDrop)
		{
			bool flag = RendererResource.CRIWARE0FCB001A(playerId, 0, null, frameInfo, ref frameDrop);
			if (flag && !frameDrop)
			{
				drawTextureSet = currentTextureSet;
				currentTextureSet = (currentTextureSet + 1) % numTextureSets;
				isStoppingForSeek = false;
			}
			if (flag && textures[0][0] == null)
			{
				numImages = (int)frameInfo.numImages;
				numImagesForYUV = (hasAlpha ? (numImages - 1) : numImages);
				CalculateTextureSize(ref width, ref height, (int)frameInfo.width, (int)frameInfo.height, codecType, isChroma: false);
				CalculateTextureSize(ref chromaWidth, ref chromaHeight, (int)frameInfo.width, (int)frameInfo.height, codecType, isChroma: true);
				if (hasAlpha)
				{
					CalculateTextureSize(ref alphaWidth, ref alphaHeight, (int)frameInfo.width, (int)frameInfo.height, CodecType.SofdecPrime, isChroma: false);
				}
				UpdateMovieTextureST(frameInfo.dispWidth, frameInfo.dispHeight);
				for (int i = 0; i < numTextureSets; i++)
				{
					textures[i][0] = new Texture2D(width, height, TextureFormat.R8, mipChain: false, linear: true);
					textures[i][0].wrapMode = TextureWrapMode.Clamp;
					if (numImagesForYUV == 3)
					{
						textures[i][1] = new Texture2D(chromaWidth, chromaHeight, TextureFormat.R8, mipChain: false, linear: true);
						textures[i][1].wrapMode = TextureWrapMode.Clamp;
						textures[i][2] = new Texture2D(chromaWidth, chromaHeight, TextureFormat.R8, mipChain: false, linear: true);
						textures[i][2].wrapMode = TextureWrapMode.Clamp;
					}
					else
					{
						textures[i][1] = new Texture2D(chromaWidth, chromaHeight, TextureFormat.RG16, mipChain: false, linear: true);
						textures[i][1].wrapMode = TextureWrapMode.Clamp;
					}
					for (int j = 0; j < numImagesForYUV; j++)
					{
						nativeTextures[i][j] = textures[i][j].GetNativeTexturePtr();
					}
					if (hasAlpha)
					{
						textures[i][numImages - 1] = new Texture2D(alphaWidth, alphaHeight, TextureFormat.R8, mipChain: false, linear: true);
						textures[i][numImages - 1].wrapMode = TextureWrapMode.Clamp;
						nativeTextures[i][numImages - 1] = textures[i][numImages - 1].GetNativeTexturePtr();
					}
				}
			}
			return flag;
		}

		public override bool UpdateMaterial(Material material)
		{
			if (isStoppingForSeek)
			{
				return true;
			}
			if (drawTextureSet < 0)
			{
				return false;
			}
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
			material.SetTexture("_TextureY", textures[drawTextureSet][0]);
			if (numImagesForYUV == 3)
			{
				material.SetTexture("_TextureU", textures[drawTextureSet][1]);
				material.SetTexture("_TextureV", textures[drawTextureSet][2]);
			}
			else
			{
				material.SetTexture("_TextureUV", textures[drawTextureSet][1]);
			}
			if (hasAlpha)
			{
				material.SetVector("_MovieAlphaTexture_ST", movieAlphaTextureST);
				material.SetTexture("_TextureA", textures[drawTextureSet][numImages - 1]);
			}
			return true;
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
			if (drawTextureSet >= 0)
			{
				RendererResource.CRIWAREDE9CC21F(playerID, numImages, nativeTextures[drawTextureSet]);
			}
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
					h = RendererResource.CeilingWith(RendererResource.CeilingWith(videoHeight, 2), 8);
				}
				else
				{
					w = RendererResource.CeilingWith(RendererResource.CeilingWith(videoWidth, 2) / 2, 8);
					h = RendererResource.CeilingWith(RendererResource.CeilingWith(videoHeight, 2) / 2, 8);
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
					w = RendererResource.CeilingWith(videoWidth, 8);
					h = RendererResource.CeilingWith(videoHeight, 8);
				}
				else
				{
					w = RendererResource.CeilingWith(RendererResource.CeilingWith(videoWidth, 2) / 2, 8);
					h = RendererResource.CeilingWith(RendererResource.CeilingWith(videoHeight, 2) / 2, 8);
				}
				break;
			}
		}
	}
}

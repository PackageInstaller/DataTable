namespace UnityEngine.Rendering
{
	public class Texture2DAtlas
	{
		private enum BlitType
		{
			Default,
			CubeTo2DOctahedral,
			SingleChannel,
			CubeTo2DOctahedralSingleChannel
		}

		private protected const int kGPUTexInvalid = 0;

		private protected const int kGPUTexValidMip0 = 1;

		private protected const int kGPUTexValidMipAll = 2;

		private protected RTHandle m_AtlasTexture;

		private protected int m_Width;

		private protected int m_Height;

		private protected GraphicsFormat m_Format;

		private protected bool m_UseMipMaps;

		private bool m_IsAtlasTextureOwner;

		private AtlasAllocator m_AtlasAllocator;

		private Dictionary<int, (Vector4 scaleOffset, Vector2Int size)> m_AllocationCache = new Dictionary<int, (Vector4, Vector2Int)>();

		private Dictionary<int, int> m_IsGPUTextureUpToDate = new Dictionary<int, int>();

		private Dictionary<int, int> m_TextureHashes = new Dictionary<int, int>();

		private static readonly Vector4 fullScaleOffset = new Vector4(1f, 1f, 0f, 0f);

		private static readonly int s_MaxMipLevelPadding = 10;

		public static int maxMipLevelPadding
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1358))
				{
					return WrappersManagerImpl.GetPatch(1358).__Gen_Wrap_25();
				}
				return s_MaxMipLevelPadding;
			}
		}

		public RTHandle AtlasTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1359))
				{
					return WrappersManagerImpl.GetPatch(1359).__Gen_Wrap_448(this);
				}
				return m_AtlasTexture;
			}
		}

		public Texture2DAtlas(int width, int height, GraphicsFormat format, FilterMode filterMode = FilterMode.Point, bool powerOfTwoPadding = false, string name = "", bool useMipMap = true)
		{
			m_Width = width;
			m_Height = height;
			m_Format = format;
			m_UseMipMaps = useMipMap;
			m_AtlasTexture = RTHandles.Alloc(m_Width, m_Height, 1, DepthBits.None, m_Format, filterMode, TextureWrapMode.Clamp, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap, autoGenerateMips: false, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, VRTextureUsage.None, name);
			m_IsAtlasTextureOwner = true;
			int num = ((!useMipMap) ? 1 : GetTextureMipmapCount(m_Width, m_Height));
			for (int i = 0; i < num; i++)
			{
				Graphics.SetRenderTarget(m_AtlasTexture, i);
				GL.Clear(clearDepth: false, clearColor: true, Color.clear);
			}
			m_AtlasAllocator = new AtlasAllocator(width, height, powerOfTwoPadding);
		}

		public void Release()
		{
			if (WrappersManagerImpl.IsPatched(1360))
			{
				WrappersManagerImpl.GetPatch(1360).__Gen_Wrap_12(this);
				return;
			}
			ResetAllocator();
			if (m_IsAtlasTextureOwner)
			{
				RTHandles.Release(m_AtlasTexture);
			}
		}

		public void ResetAllocator()
		{
			if (WrappersManagerImpl.IsPatched(1317))
			{
				WrappersManagerImpl.GetPatch(1317).__Gen_Wrap_12(this);
				return;
			}
			m_AtlasAllocator.Reset();
			m_AllocationCache.Clear();
			m_IsGPUTextureUpToDate.Clear();
		}

		public void ClearTarget(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1361))
			{
				WrappersManagerImpl.GetPatch(1361).__Gen_Wrap_7(this, cmd);
				return;
			}
			int num = ((!m_UseMipMaps) ? 1 : GetTextureMipmapCount(m_Width, m_Height));
			for (int i = 0; i < num; i++)
			{
				cmd.SetRenderTarget(m_AtlasTexture, i);
				Blitter.BlitQuad(cmd, Texture2D.blackTexture, fullScaleOffset, fullScaleOffset, i, bilinear: true);
			}
			m_IsGPUTextureUpToDate.Clear();
		}

		private protected int GetTextureMipmapCount(int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1280))
			{
				return WrappersManagerImpl.GetPatch(1280).__Gen_Wrap_306(this, width, height);
			}
			if (!m_UseMipMaps)
			{
				return 1;
			}
			return Mathf.FloorToInt(Mathf.Log(Mathf.Max(width, height), 2f)) + 1;
		}

		private protected bool Is2D(Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1287))
			{
				return WrappersManagerImpl.GetPatch(1287).__Gen_Wrap_60(this, texture);
			}
			RenderTexture renderTexture = texture as RenderTexture;
			if (!(texture is Texture2D))
			{
				if ((object)renderTexture == null)
				{
					return false;
				}
				return renderTexture.dimension == TextureDimension.Tex2D;
			}
			return true;
		}

		private protected bool IsSingleChannelBlit(Texture source, Texture destination)
		{
			if (WrappersManagerImpl.IsPatched(1300))
			{
				return WrappersManagerImpl.GetPatch(1300).__Gen_Wrap_334(this, source, destination);
			}
			uint componentCount = GraphicsFormatUtility.GetComponentCount(source.graphicsFormat);
			uint componentCount2 = GraphicsFormatUtility.GetComponentCount(destination.graphicsFormat);
			if (componentCount == 1 || componentCount2 == 1)
			{
				if (componentCount != componentCount2)
				{
					return true;
				}
				int num = (1 << (int)(GraphicsFormatUtility.GetSwizzleA(source.graphicsFormat) & (FormatSwizzle)7) << 24) | (1 << (int)(GraphicsFormatUtility.GetSwizzleB(source.graphicsFormat) & (FormatSwizzle)7) << 16) | (1 << (int)(GraphicsFormatUtility.GetSwizzleG(source.graphicsFormat) & (FormatSwizzle)7) << 8) | (1 << (int)(GraphicsFormatUtility.GetSwizzleR(source.graphicsFormat) & (FormatSwizzle)7));
				int num2 = (1 << (int)(GraphicsFormatUtility.GetSwizzleA(destination.graphicsFormat) & (FormatSwizzle)7) << 24) | (1 << (int)(GraphicsFormatUtility.GetSwizzleB(destination.graphicsFormat) & (FormatSwizzle)7) << 16) | (1 << (int)(GraphicsFormatUtility.GetSwizzleG(destination.graphicsFormat) & (FormatSwizzle)7) << 8) | (1 << (int)(GraphicsFormatUtility.GetSwizzleR(destination.graphicsFormat) & (FormatSwizzle)7));
				if (num != num2)
				{
					return true;
				}
			}
			return false;
		}

		private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType)
		{
			if (WrappersManagerImpl.IsPatched(1301))
			{
				WrappersManagerImpl.GetPatch(1301).__Gen_Wrap_423(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, blitType);
				return;
			}
			int num = GetTextureMipmapCount(texture.width, texture.height);
			if (!blitMips)
			{
				num = 1;
			}
			for (int i = 0; i < num; i++)
			{
				cmd.SetRenderTarget(m_AtlasTexture, i);
				switch (blitType)
				{
				case BlitType.Default:
					Blitter.BlitQuad(cmd, texture, sourceScaleOffset, scaleOffset, i, bilinear: true);
					break;
				case BlitType.CubeTo2DOctahedral:
					Blitter.BlitCubeToOctahedral2DQuad(cmd, texture, scaleOffset, i);
					break;
				case BlitType.SingleChannel:
					Blitter.BlitQuadSingleChannel(cmd, texture, sourceScaleOffset, scaleOffset, i);
					break;
				case BlitType.CubeTo2DOctahedralSingleChannel:
					Blitter.BlitCubeToOctahedral2DQuadSingleChannel(cmd, texture, scaleOffset, i);
					break;
				}
			}
		}

		private protected void MarkGPUTextureValid(int instanceId, bool mipAreValid = false)
		{
			if (WrappersManagerImpl.IsPatched(1288))
			{
				WrappersManagerImpl.GetPatch(1288).__Gen_Wrap_245(this, instanceId, mipAreValid);
			}
			else
			{
				m_IsGPUTextureUpToDate[instanceId] = ((!mipAreValid) ? 1 : 2);
			}
		}

		private protected void MarkGPUTextureInvalid(int instanceId)
		{
			if (WrappersManagerImpl.IsPatched(1298))
			{
				WrappersManagerImpl.GetPatch(1298).__Gen_Wrap_53(this, instanceId);
			}
			else
			{
				m_IsGPUTextureUpToDate[instanceId] = 0;
			}
		}

		public virtual void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1299))
			{
				WrappersManagerImpl.GetPatch(1299).__Gen_Wrap_416(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
			}
			else if (Is2D(texture))
			{
				BlitType blitType = BlitType.Default;
				if (IsSingleChannelBlit(texture, m_AtlasTexture.m_RT))
				{
					blitType = BlitType.SingleChannel;
				}
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, blitType);
				int num = ((overrideInstanceID != -1) ? overrideInstanceID : GetTextureID(texture));
				MarkGPUTextureValid(num, blitMips);
				m_TextureHashes[num] = CoreUtils.GetTextureHash(texture);
			}
		}

		public virtual void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1362))
			{
				WrappersManagerImpl.GetPatch(1362).__Gen_Wrap_416(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
			}
			else
			{
				BlitTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
			}
		}

		public virtual void BlitCubeTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1307))
			{
				WrappersManagerImpl.GetPatch(1307).__Gen_Wrap_424(this, cmd, scaleOffset, texture, blitMips, overrideInstanceID);
			}
			else if (texture.dimension == TextureDimension.Cube)
			{
				BlitType blitType = BlitType.CubeTo2DOctahedral;
				if (IsSingleChannelBlit(texture, m_AtlasTexture.m_RT))
				{
					blitType = BlitType.CubeTo2DOctahedralSingleChannel;
				}
				Blit2DTexture(cmd, scaleOffset, texture, new Vector4(1f, 1f, 0f, 0f), blitMips, blitType);
				int num = ((overrideInstanceID != -1) ? overrideInstanceID : GetTextureID(texture));
				MarkGPUTextureValid(num, blitMips);
				m_TextureHashes[num] = CoreUtils.GetTextureHash(texture);
			}
		}

		public virtual bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1293))
			{
				return WrappersManagerImpl.GetPatch(1293).__Gen_Wrap_425(this, cmd, ref scaleOffset, texture, width, height, overrideInstanceID);
			}
			int num = ((overrideInstanceID != -1) ? overrideInstanceID : GetTextureID(texture));
			bool flag = AllocateTextureWithoutBlit(num, width, height, ref scaleOffset);
			if (flag)
			{
				if (Is2D(texture))
				{
					BlitTexture(cmd, scaleOffset, texture, fullScaleOffset);
				}
				else
				{
					BlitCubeTexture2D(cmd, scaleOffset, texture);
				}
				MarkGPUTextureValid(num, mipAreValid: true);
				m_TextureHashes[num] = CoreUtils.GetTextureHash(texture);
			}
			return flag;
		}

		[IDTag(1)]
		public bool AllocateTextureWithoutBlit(Texture texture, int width, int height, ref Vector4 scaleOffset)
		{
			if (WrappersManagerImpl.IsPatched(1363))
			{
				return WrappersManagerImpl.GetPatch(1363).__Gen_Wrap_452(this, texture, width, height, ref scaleOffset);
			}
			return AllocateTextureWithoutBlit(texture.GetInstanceID(), width, height, ref scaleOffset);
		}

		[IDTag(0)]
		public virtual bool AllocateTextureWithoutBlit(int instanceId, int width, int height, ref Vector4 scaleOffset)
		{
			if (WrappersManagerImpl.IsPatched(1295))
			{
				return WrappersManagerImpl.GetPatch(1295).__Gen_Wrap_419(this, instanceId, width, height, ref scaleOffset);
			}
			scaleOffset = Vector4.zero;
			if (m_AtlasAllocator.Allocate(ref scaleOffset, width, height))
			{
				scaleOffset.Scale(new Vector4(1f / (float)m_Width, 1f / (float)m_Height, 1f / (float)m_Width, 1f / (float)m_Height));
				m_AllocationCache[instanceId] = (scaleOffset, new Vector2Int(width, height));
				MarkGPUTextureInvalid(instanceId);
				m_TextureHashes[instanceId] = -1;
				return true;
			}
			return false;
		}

		private protected int GetTextureHash(Texture textureA, Texture textureB)
		{
			if (WrappersManagerImpl.IsPatched(1364))
			{
				return WrappersManagerImpl.GetPatch(1364).__Gen_Wrap_430(this, textureA, textureB);
			}
			return CoreUtils.GetTextureHash(textureA) + 23 * CoreUtils.GetTextureHash(textureB);
		}

		[IDTag(0)]
		public int GetTextureID(Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1294))
			{
				return WrappersManagerImpl.GetPatch(1294).__Gen_Wrap_106(this, texture);
			}
			return texture.GetInstanceID();
		}

		[IDTag(1)]
		public int GetTextureID(Texture textureA, Texture textureB)
		{
			if (WrappersManagerImpl.IsPatched(1315))
			{
				return WrappersManagerImpl.GetPatch(1315).__Gen_Wrap_430(this, textureA, textureB);
			}
			return GetTextureID(textureA) + 23 * GetTextureID(textureB);
		}

		[IDTag(1)]
		public bool IsCached(out Vector4 scaleOffset, Texture textureA, Texture textureB)
		{
			if (WrappersManagerImpl.IsPatched(1365))
			{
				return WrappersManagerImpl.GetPatch(1365).__Gen_Wrap_453(this, out scaleOffset, textureA, textureB);
			}
			return IsCached(out scaleOffset, GetTextureID(textureA, textureB));
		}

		[IDTag(2)]
		public bool IsCached(out Vector4 scaleOffset, Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1366))
			{
				return WrappersManagerImpl.GetPatch(1366).__Gen_Wrap_454(this, out scaleOffset, texture);
			}
			return IsCached(out scaleOffset, GetTextureID(texture));
		}

		[IDTag(0)]
		public bool IsCached(out Vector4 scaleOffset, int id)
		{
			if (WrappersManagerImpl.IsPatched(1313))
			{
				return WrappersManagerImpl.GetPatch(1313).__Gen_Wrap_427(this, out scaleOffset, id);
			}
			bool result = m_AllocationCache.TryGetValue(id, out (Vector4, Vector2Int) value);
			(scaleOffset, _) = value;
			return result;
		}

		internal Vector2Int GetCachedTextureSize(int id)
		{
			if (WrappersManagerImpl.IsPatched(1312))
			{
				return WrappersManagerImpl.GetPatch(1312).__Gen_Wrap_426(this, id);
			}
			m_AllocationCache.TryGetValue(id, out (Vector4, Vector2Int) value);
			return value.Item2;
		}

		[IDTag(0)]
		public virtual bool NeedsUpdate(Texture texture, bool needMips = false)
		{
			if (WrappersManagerImpl.IsPatched(1367))
			{
				return WrappersManagerImpl.GetPatch(1367).__Gen_Wrap_346(this, texture, needMips);
			}
			RenderTexture renderTexture = texture as RenderTexture;
			int textureID = GetTextureID(texture);
			int textureHash = CoreUtils.GetTextureHash(texture);
			if (renderTexture != null)
			{
				if (m_IsGPUTextureUpToDate.TryGetValue(textureID, out var value))
				{
					if (renderTexture.updateCount != value)
					{
						m_IsGPUTextureUpToDate[textureID] = (int)renderTexture.updateCount;
						return true;
					}
				}
				else
				{
					m_IsGPUTextureUpToDate[textureID] = (int)renderTexture.updateCount;
				}
			}
			else
			{
				if (m_TextureHashes.TryGetValue(textureID, out var value2) && value2 != textureHash)
				{
					m_TextureHashes[textureID] = textureHash;
					return true;
				}
				if (m_IsGPUTextureUpToDate.TryGetValue(textureID, out var value3))
				{
					if (value3 != 0)
					{
						if (needMips)
						{
							return value3 == 1;
						}
						return false;
					}
					return true;
				}
			}
			return false;
		}

		[IDTag(1)]
		public virtual bool NeedsUpdate(Texture textureA, Texture textureB, bool needMips = false)
		{
			if (WrappersManagerImpl.IsPatched(1368))
			{
				return WrappersManagerImpl.GetPatch(1368).__Gen_Wrap_455(this, textureA, textureB, needMips);
			}
			RenderTexture renderTexture = textureA as RenderTexture;
			RenderTexture renderTexture2 = textureB as RenderTexture;
			int textureID = GetTextureID(textureA, textureB);
			int textureHash = GetTextureHash(textureA, textureB);
			if (renderTexture != null || renderTexture2 != null)
			{
				if (m_IsGPUTextureUpToDate.TryGetValue(textureID, out var value))
				{
					if (renderTexture != null && renderTexture2 != null && Math.Min(renderTexture.updateCount, renderTexture2.updateCount) != value)
					{
						m_IsGPUTextureUpToDate[textureID] = (int)Math.Min(renderTexture.updateCount, renderTexture2.updateCount);
						return true;
					}
					if (renderTexture != null && renderTexture.updateCount != value)
					{
						m_IsGPUTextureUpToDate[textureID] = (int)renderTexture.updateCount;
						return true;
					}
					if (renderTexture2 != null && renderTexture2.updateCount != value)
					{
						m_IsGPUTextureUpToDate[textureID] = (int)renderTexture2.updateCount;
						return true;
					}
				}
				else
				{
					m_IsGPUTextureUpToDate[textureID] = textureHash;
				}
			}
			else
			{
				if (m_TextureHashes.TryGetValue(textureID, out var value2) && value2 != textureHash)
				{
					m_TextureHashes[textureID] = textureID;
					return true;
				}
				if (m_IsGPUTextureUpToDate.TryGetValue(textureID, out var value3))
				{
					if (value3 != 0)
					{
						if (needMips)
						{
							return value3 == 1;
						}
						return false;
					}
					return true;
				}
			}
			return false;
		}

		public virtual bool AddTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1369))
			{
				return WrappersManagerImpl.GetPatch(1369).__Gen_Wrap_456(this, cmd, ref scaleOffset, texture);
			}
			if (IsCached(out scaleOffset, texture))
			{
				return true;
			}
			return AllocateTexture(cmd, ref scaleOffset, texture, texture.width, texture.height);
		}

		[IDTag(0)]
		public virtual bool UpdateTexture(CommandBuffer cmd, Texture oldTexture, Texture newTexture, ref Vector4 scaleOffset, Vector4 sourceScaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			if (WrappersManagerImpl.IsPatched(1370))
			{
				return WrappersManagerImpl.GetPatch(1370).__Gen_Wrap_457(this, cmd, oldTexture, newTexture, ref scaleOffset, sourceScaleOffset, updateIfNeeded, blitMips);
			}
			if (IsCached(out scaleOffset, oldTexture))
			{
				if (updateIfNeeded && NeedsUpdate(newTexture))
				{
					if (Is2D(newTexture))
					{
						BlitTexture(cmd, scaleOffset, newTexture, sourceScaleOffset, blitMips);
					}
					else
					{
						BlitCubeTexture2D(cmd, scaleOffset, newTexture, blitMips);
					}
					MarkGPUTextureValid(GetTextureID(newTexture), blitMips);
				}
				return true;
			}
			return AllocateTexture(cmd, ref scaleOffset, newTexture, newTexture.width, newTexture.height);
		}

		[IDTag(1)]
		public virtual bool UpdateTexture(CommandBuffer cmd, Texture texture, ref Vector4 scaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			if (WrappersManagerImpl.IsPatched(1371))
			{
				return WrappersManagerImpl.GetPatch(1371).__Gen_Wrap_458(this, cmd, texture, ref scaleOffset, updateIfNeeded, blitMips);
			}
			return UpdateTexture(cmd, texture, texture, ref scaleOffset, fullScaleOffset, updateIfNeeded, blitMips);
		}

		internal bool EnsureTextureSlot(out bool isUploadNeeded, ref Vector4 scaleBias, int key, int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1372))
			{
				return WrappersManagerImpl.GetPatch(1372).__Gen_Wrap_459(this, out isUploadNeeded, ref scaleBias, key, width, height);
			}
			isUploadNeeded = false;
			if (m_AllocationCache.TryGetValue(key, out (Vector4, Vector2Int) value))
			{
				(scaleBias, _) = value;
				return true;
			}
			if (!m_AtlasAllocator.Allocate(ref scaleBias, width, height))
			{
				return false;
			}
			isUploadNeeded = true;
			scaleBias.Scale(new Vector4(1f / (float)m_Width, 1f / (float)m_Height, 1f / (float)m_Width, 1f / (float)m_Height));
			m_AllocationCache.Add(key, (scaleBias, new Vector2Int(width, height)));
			return true;
		}
	}
}

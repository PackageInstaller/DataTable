namespace UnityEngine.Rendering
{
	public class PowerOfTwoTextureAtlas : Texture2DAtlas
	{
		private enum BlitType
		{
			Padding,
			PaddingMultiply,
			OctahedralPadding,
			OctahedralPaddingMultiply
		}

		private readonly int m_MipPadding;

		private const float k_MipmapFactorApprox = 1.33f;

		private Dictionary<int, Vector2Int> m_RequestedTextures = new Dictionary<int, Vector2Int>();

		public int mipPadding
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1273))
				{
					return WrappersManagerImpl.GetPatch(1273).__Gen_Wrap_18(this);
				}
				return m_MipPadding;
			}
		}

		public PowerOfTwoTextureAtlas(int size, int mipPadding, GraphicsFormat format, FilterMode filterMode = FilterMode.Point, string name = "", bool useMipMap = true)
			: base(size, size, format, filterMode, powerOfTwoPadding: true, name, useMipMap)
		{
			m_MipPadding = mipPadding;
			_ = size & (size - 1);
		}

		private int GetTexturePadding()
		{
			if (WrappersManagerImpl.IsPatched(1274))
			{
				return WrappersManagerImpl.GetPatch(1274).__Gen_Wrap_18(this);
			}
			return (int)Mathf.Pow(2f, m_MipPadding) * 2;
		}

		[IDTag(1)]
		public Vector4 GetPayloadScaleOffset(Texture texture, in Vector4 scaleOffset)
		{
			if (WrappersManagerImpl.IsPatched(1275))
			{
				return WrappersManagerImpl.GetPatch(1275).__Gen_Wrap_412(this, texture, ref scaleOffset);
			}
			int texturePadding = GetTexturePadding();
			Vector2 paddingSize = Vector2.one * texturePadding;
			return GetPayloadScaleOffset(GetPowerOfTwoTextureSize(texture), in paddingSize, in scaleOffset);
		}

		[IDTag(0)]
		public static Vector4 GetPayloadScaleOffset(in Vector2 textureSize, in Vector2 paddingSize, in Vector4 scaleOffset)
		{
			if (WrappersManagerImpl.IsPatched(1278))
			{
				return WrappersManagerImpl.GetPatch(1278).__Gen_Wrap_411(ref textureSize, ref paddingSize, ref scaleOffset);
			}
			Vector2 vector = new Vector2(scaleOffset.x, scaleOffset.y);
			Vector2 vector2 = new Vector2(scaleOffset.z, scaleOffset.w);
			Vector2 vector3 = (textureSize + paddingSize) / textureSize;
			Vector2 vector4 = paddingSize / 2f / (textureSize + paddingSize);
			Vector2 vector5 = vector / vector3;
			Vector2 vector6 = vector2 + vector * vector4;
			return new Vector4(vector5.x, vector5.y, vector6.x, vector6.y);
		}

		private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType)
		{
			if (WrappersManagerImpl.IsPatched(1279))
			{
				WrappersManagerImpl.GetPatch(1279).__Gen_Wrap_415(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, blitType);
				return;
			}
			int num = GetTextureMipmapCount(texture.width, texture.height);
			int texturePadding = GetTexturePadding();
			Vector2 powerOfTwoTextureSize = GetPowerOfTwoTextureSize(texture);
			bool bilinear = texture.filterMode != FilterMode.Point;
			if (!blitMips)
			{
				num = 1;
			}
			using (new ProfilingScope(cmd, ProfilingSampler.Get(CoreProfileId.BlitTextureInPotAtlas)))
			{
				for (int i = 0; i < num; i++)
				{
					cmd.SetRenderTarget(m_AtlasTexture, i);
					switch (blitType)
					{
					case BlitType.Padding:
						Blitter.BlitQuadWithPadding(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, i, bilinear, texturePadding);
						break;
					case BlitType.PaddingMultiply:
						Blitter.BlitQuadWithPaddingMultiply(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, i, bilinear, texturePadding);
						break;
					case BlitType.OctahedralPadding:
						Blitter.BlitOctahedralWithPadding(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, i, bilinear, texturePadding);
						break;
					case BlitType.OctahedralPaddingMultiply:
						Blitter.BlitOctahedralWithPaddingMultiply(cmd, texture, powerOfTwoTextureSize, sourceScaleOffset, scaleOffset, i, bilinear, texturePadding);
						break;
					}
				}
			}
		}

		public override void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1286))
			{
				WrappersManagerImpl.GetPatch(1286).__Gen_Wrap_416(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
			}
			else if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.Padding);
				MarkGPUTextureValid((overrideInstanceID != -1) ? overrideInstanceID : texture.GetInstanceID(), blitMips);
			}
		}

		public void BlitTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1289))
			{
				WrappersManagerImpl.GetPatch(1289).__Gen_Wrap_416(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
			}
			else if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.PaddingMultiply);
				MarkGPUTextureValid((overrideInstanceID != -1) ? overrideInstanceID : texture.GetInstanceID(), blitMips);
			}
		}

		public override void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1290))
			{
				WrappersManagerImpl.GetPatch(1290).__Gen_Wrap_416(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
			}
			else if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.OctahedralPadding);
				MarkGPUTextureValid((overrideInstanceID != -1) ? overrideInstanceID : texture.GetInstanceID(), blitMips);
			}
		}

		public void BlitOctahedralTextureMultiply(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1291))
			{
				WrappersManagerImpl.GetPatch(1291).__Gen_Wrap_416(this, cmd, scaleOffset, texture, sourceScaleOffset, blitMips, overrideInstanceID);
			}
			else if (Is2D(texture))
			{
				Blit2DTexture(cmd, scaleOffset, texture, sourceScaleOffset, blitMips, BlitType.OctahedralPaddingMultiply);
				MarkGPUTextureValid((overrideInstanceID != -1) ? overrideInstanceID : texture.GetInstanceID(), blitMips);
			}
		}

		private void TextureSizeToPowerOfTwo(Texture texture, ref int width, ref int height)
		{
			if (WrappersManagerImpl.IsPatched(1277))
			{
				WrappersManagerImpl.GetPatch(1277).__Gen_Wrap_409(this, texture, ref width, ref height);
				return;
			}
			width = Mathf.NextPowerOfTwo(width);
			height = Mathf.NextPowerOfTwo(height);
		}

		private Vector2 GetPowerOfTwoTextureSize(Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1276))
			{
				return WrappersManagerImpl.GetPatch(1276).__Gen_Wrap_410(this, texture);
			}
			int width = texture.width;
			int height = texture.height;
			TextureSizeToPowerOfTwo(texture, ref width, ref height);
			return new Vector2(width, height);
		}

		public override bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID = -1)
		{
			if (WrappersManagerImpl.IsPatched(1292))
			{
				return WrappersManagerImpl.GetPatch(1292).__Gen_Wrap_425(this, cmd, ref scaleOffset, texture, width, height, overrideInstanceID);
			}
			if (height != width)
			{
				Debug.LogError("Can't place " + texture?.ToString() + " in the atlas " + m_AtlasTexture.name + ": Only squared texture are allowed in this atlas.");
				return false;
			}
			TextureSizeToPowerOfTwo(texture, ref height, ref width);
			return base.AllocateTexture(cmd, ref scaleOffset, texture, width, height);
		}

		public void ResetRequestedTexture()
		{
			if (WrappersManagerImpl.IsPatched(1308))
			{
				WrappersManagerImpl.GetPatch(1308).__Gen_Wrap_12(this);
			}
			else
			{
				m_RequestedTextures.Clear();
			}
		}

		[IDTag(2)]
		public bool ReserveSpace(Texture texture)
		{
			if (WrappersManagerImpl.IsPatched(1309))
			{
				return WrappersManagerImpl.GetPatch(1309).__Gen_Wrap_60(this, texture);
			}
			return ReserveSpace(texture, texture.width, texture.height);
		}

		[IDTag(1)]
		public bool ReserveSpace(Texture texture, int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1310))
			{
				return WrappersManagerImpl.GetPatch(1310).__Gen_Wrap_429(this, texture, width, height);
			}
			return ReserveSpace(GetTextureID(texture), width, height);
		}

		[IDTag(3)]
		public bool ReserveSpace(Texture textureA, Texture textureB, int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1314))
			{
				return WrappersManagerImpl.GetPatch(1314).__Gen_Wrap_431(this, textureA, textureB, width, height);
			}
			return ReserveSpace(GetTextureID(textureA, textureB), width, height);
		}

		[IDTag(0)]
		private bool ReserveSpace(int id, int width, int height)
		{
			if (WrappersManagerImpl.IsPatched(1311))
			{
				return WrappersManagerImpl.GetPatch(1311).__Gen_Wrap_428(this, id, width, height);
			}
			m_RequestedTextures[id] = new Vector2Int(width, height);
			Vector2Int cachedTextureSize = GetCachedTextureSize(id);
			if (!IsCached(out var _, id) || cachedTextureSize.x != width || cachedTextureSize.y != height)
			{
				Vector4 scaleOffset2 = Vector4.zero;
				if (!AllocateTextureWithoutBlit(id, width, height, ref scaleOffset2))
				{
					return false;
				}
			}
			return true;
		}

		public bool RelayoutEntries()
		{
			if (WrappersManagerImpl.IsPatched(1316))
			{
				return WrappersManagerImpl.GetPatch(1316).__Gen_Wrap_17(this);
			}
			List<(int, Vector2Int)> list = new List<(int, Vector2Int)>();
			foreach (KeyValuePair<int, Vector2Int> requestedTexture in m_RequestedTextures)
			{
				list.Add((requestedTexture.Key, requestedTexture.Value));
			}
			ResetAllocator();
			list.Sort(((int instanceId, Vector2Int size) c1, (int instanceId, Vector2Int size) c2) => c2.size.magnitude.CompareTo(c1.size.magnitude));
			bool flag = true;
			Vector4 scaleOffset = Vector4.zero;
			foreach (var item3 in list)
			{
				bool flag2 = flag;
				int item = item3.Item1;
				Vector2Int item2 = item3.Item2;
				int x = item2.x;
				item2 = item3.Item2;
				flag = flag2 & AllocateTextureWithoutBlit(item, x, item2.y, ref scaleOffset);
			}
			return flag;
		}

		public static long GetApproxCacheSizeInByte(int nbElement, int resolution, bool hasMipmap, GraphicsFormat format)
		{
			if (WrappersManagerImpl.IsPatched(1323))
			{
				return WrappersManagerImpl.GetPatch(1323).__Gen_Wrap_434(nbElement, resolution, hasMipmap, format);
			}
			return (long)((double)(nbElement * resolution * resolution) * (double)((hasMipmap ? 1.33f : 1f) * (float)GraphicsFormatUtility.GetBlockSize(format)));
		}

		public static int GetMaxCacheSizeForWeightInByte(int weight, bool hasMipmap, GraphicsFormat format)
		{
			if (WrappersManagerImpl.IsPatched(1324))
			{
				return WrappersManagerImpl.GetPatch(1324).__Gen_Wrap_435(weight, hasMipmap, format);
			}
			float num = (float)GraphicsFormatUtility.GetBlockSize(format) * (hasMipmap ? 1.33f : 1f);
			return CoreUtils.PreviousPowerOfTwo((int)Mathf.Sqrt((float)weight / num));
		}

		public void <>iFixBaseProxy_BlitTexture(CommandBuffer P0, Vector4 P1, Texture P2, Vector4 P3, bool P4, int P5)
		{
			base.BlitTexture(P0, P1, P2, P3, P4, P5);
		}

		public void <>iFixBaseProxy_BlitOctahedralTexture(CommandBuffer P0, Vector4 P1, Texture P2, Vector4 P3, bool P4, int P5)
		{
			base.BlitOctahedralTexture(P0, P1, P2, P3, P4, P5);
		}

		public bool <>iFixBaseProxy_AllocateTexture(CommandBuffer P0, ref Vector4 P1, Texture P2, int P3, int P4, int P5)
		{
			return base.AllocateTexture(P0, ref P1, P2, P3, P4, P5);
		}
	}
}

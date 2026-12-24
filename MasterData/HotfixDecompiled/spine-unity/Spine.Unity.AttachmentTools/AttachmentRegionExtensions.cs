namespace Spine.Unity.AttachmentTools
{
	public static class AttachmentRegionExtensions
	{
		public static RegionAttachment ToRegionAttachment(this Sprite sprite, Material material, float rotation = 0f)
		{
			return sprite.ToRegionAttachment(material.ToSpineAtlasPage(), rotation);
		}

		public static RegionAttachment ToRegionAttachment(this Sprite sprite, AtlasPage page, float rotation = 0f)
		{
			if (sprite == null)
			{
				throw new ArgumentNullException("sprite");
			}
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			return sprite.ToAtlasRegion(page).ToRegionAttachment(scale: 1f / sprite.pixelsPerUnit, attachmentName: sprite.name, rotation: rotation);
		}

		public static RegionAttachment ToRegionAttachmentWithNewPMATexture(this Sprite sprite, Shader shader, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipmaps = false, Material materialPropertySource = null, float rotation = 0f)
		{
			if (sprite == null)
			{
				throw new ArgumentNullException("sprite");
			}
			if (shader == null)
			{
				throw new ArgumentNullException("shader");
			}
			return sprite.ToAtlasRegionWithNewPMATexture(shader, textureFormat, mipmaps, materialPropertySource).ToRegionAttachment(scale: 1f / sprite.pixelsPerUnit, attachmentName: sprite.name, rotation: rotation);
		}

		public static RegionAttachment ToRegionAttachmentWithNewPMATexture(this Sprite sprite, Material materialPropertySource, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipmaps = false, float rotation = 0f)
		{
			return sprite.ToRegionAttachmentWithNewPMATexture(materialPropertySource.shader, textureFormat, mipmaps, materialPropertySource, rotation);
		}

		public static RegionAttachment ToRegionAttachment(this AtlasRegion region, string attachmentName, float scale = 0.01f, float rotation = 0f)
		{
			if (string.IsNullOrEmpty(attachmentName))
			{
				throw new ArgumentException("attachmentName can't be null or empty.", "attachmentName");
			}
			if (region == null)
			{
				throw new ArgumentNullException("region");
			}
			Sequence sequence = new Sequence(1, pathSuffix: false);
			sequence.Regions[0] = region;
			RegionAttachment regionAttachment = new RegionAttachment(attachmentName, sequence);
			regionAttachment.Path = region.name;
			regionAttachment.ScaleX = 1f;
			regionAttachment.ScaleY = 1f;
			regionAttachment.Rotation = rotation;
			regionAttachment.SetColor(Color.white);
			regionAttachment.Width = (float)region.originalWidth * scale;
			regionAttachment.Height = (float)region.originalHeight * scale;
			regionAttachment.SetColor(Color.white);
			regionAttachment.UpdateSequence();
			return regionAttachment;
		}

		public static void SetScale(this RegionAttachment regionAttachment, Vector2 scale)
		{
			regionAttachment.ScaleX = scale.x;
			regionAttachment.ScaleY = scale.y;
		}

		public static void SetScale(this RegionAttachment regionAttachment, float x, float y)
		{
			regionAttachment.ScaleX = x;
			regionAttachment.ScaleY = y;
		}

		public static void SetPositionOffset(this RegionAttachment regionAttachment, Vector2 offset)
		{
			regionAttachment.X = offset.x;
			regionAttachment.Y = offset.y;
		}

		public static void SetPositionOffset(this RegionAttachment regionAttachment, float x, float y)
		{
			regionAttachment.X = x;
			regionAttachment.Y = y;
		}

		public static void SetRotation(this RegionAttachment regionAttachment, float rotation)
		{
			regionAttachment.Rotation = rotation;
		}

		public static void SetRegion(this Attachment attachment, Sprite sprite, Material sourceMaterial, bool premultiplyAlpha = true, bool useOriginalRegionSize = false, bool pivotShiftsMeshUVCoords = true, bool useOriginalRegionScale = false, TextureFormat pmaTextureFormat = TextureFormat.RGBA32, bool pmaMipmaps = false)
		{
			AtlasRegion atlasRegion = (premultiplyAlpha ? sprite.ToAtlasRegionWithNewPMATexture(sourceMaterial, pmaTextureFormat, pmaMipmaps) : sprite.ToAtlasRegion(new Material(sourceMaterial)
			{
				mainTexture = sprite.texture
			}));
			if (!pivotShiftsMeshUVCoords && attachment is MeshAttachment)
			{
				atlasRegion.offsetX = 0f;
				atlasRegion.offsetY = 0f;
			}
			float scale = 1f / sprite.pixelsPerUnit;
			if (useOriginalRegionScale && attachment is RegionAttachment regionAttachment)
			{
				TextureRegion region = regionAttachment.Sequence.GetRegion(0);
				scale = regionAttachment.Width / (float)region.OriginalWidth;
			}
			attachment.SetRegion(atlasRegion, useOriginalRegionSize, scale);
		}

		public static void SetRegion(this Attachment attachment, AtlasRegion atlasRegion, bool useOriginalRegionSize = false, float scale = 0.01f)
		{
			if (attachment is RegionAttachment regionAttachment)
			{
				regionAttachment.Sequence.Regions[0] = atlasRegion;
				if (!useOriginalRegionSize)
				{
					regionAttachment.Width = (float)atlasRegion.width * scale;
					regionAttachment.Height = (float)atlasRegion.height * scale;
				}
				regionAttachment.UpdateSequence();
			}
			else if (attachment is MeshAttachment meshAttachment)
			{
				meshAttachment.Sequence.Regions[0] = atlasRegion;
				meshAttachment.UpdateSequence();
			}
		}
	}
}

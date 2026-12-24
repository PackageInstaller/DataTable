namespace Spine
{
	public class AtlasAttachmentLoader : AttachmentLoader
	{
		private Atlas[] atlasArray;

		public bool allowMissingRegions;

		public AtlasAttachmentLoader(params Atlas[] atlasArray)
			: this(allowMissingRegions: false, atlasArray)
		{
		}

		public AtlasAttachmentLoader(bool allowMissingRegions, params Atlas[] atlasArray)
		{
			if (atlasArray == null)
			{
				throw new ArgumentNullException("atlas", "atlas array cannot be null.");
			}
			this.atlasArray = atlasArray;
			this.allowMissingRegions = allowMissingRegions;
		}

		protected void FindRegions(string name, string basePath, Sequence sequence)
		{
			TextureRegion[] regions = sequence.Regions;
			int i = 0;
			for (int num = regions.Length; i < num; i++)
			{
				regions[i] = FindRegion(name, sequence.GetPath(basePath, i));
			}
		}

		protected AtlasRegion FindRegion(string name, string path)
		{
			for (int i = 0; i < atlasArray.Length; i++)
			{
				AtlasRegion atlasRegion = atlasArray[i].FindRegion(path);
				if (atlasRegion != null)
				{
					return atlasRegion;
				}
			}
			if (!allowMissingRegions)
			{
				throw new ArgumentException($"Region not found in atlas: {path} (attachment: {name})");
			}
			return null;
		}

		public RegionAttachment NewRegionAttachment(Skin skin, string placeholder, string name, string path, Sequence sequence)
		{
			FindRegions(name, path, sequence);
			return new RegionAttachment(name, sequence);
		}

		public MeshAttachment NewMeshAttachment(Skin skin, string placeholder, string name, string path, Sequence sequence)
		{
			FindRegions(name, path, sequence);
			return new MeshAttachment(name, sequence);
		}

		public BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string placeholder, string name)
		{
			return new BoundingBoxAttachment(name);
		}

		public PathAttachment NewPathAttachment(Skin skin, string placeholder, string name)
		{
			return new PathAttachment(name);
		}

		public PointAttachment NewPointAttachment(Skin skin, string placeholder, string name)
		{
			return new PointAttachment(name);
		}

		public ClippingAttachment NewClippingAttachment(Skin skin, string placeholder, string name)
		{
			return new ClippingAttachment(name);
		}
	}
}

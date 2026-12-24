namespace Spine.Unity
{
	public class RegionlessAttachmentLoader : AttachmentLoader
	{
		private static AtlasRegion emptyRegion;

		private static AtlasRegion EmptyRegion
		{
			get
			{
				if (emptyRegion == null)
				{
					Shader shader = Shader.Find("Spine/Special/HiddenPass");
					if (shader == null)
					{
						UnityEngine.Debug.LogError("Shader \"Spine/Special/HiddenPass\" not found while loading SkeletonDataAsset with 0 Atlas Assets. Please add this shader to Project Settings - Graphics - Always Included Shaders, or make sure your SkeletonDataAssets all have an AtlasAsset assigned.");
					}
					emptyRegion = new AtlasRegion
					{
						name = "Empty AtlasRegion",
						page = new AtlasPage
						{
							name = "Empty AtlasPage",
							rendererObject = new Material(shader)
							{
								name = "NoRender Material"
							}
						}
					};
				}
				return emptyRegion;
			}
		}

		public RegionAttachment NewRegionAttachment(Skin skin, string placeholder, string name, string path, Sequence sequence)
		{
			return new RegionAttachment(name, new Sequence(1, pathSuffix: false));
		}

		public MeshAttachment NewMeshAttachment(Skin skin, string placeholder, string name, string path, Sequence sequence)
		{
			return new MeshAttachment(name, new Sequence(1, pathSuffix: false));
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

namespace Spine
{
	public interface AttachmentLoader
	{
		RegionAttachment NewRegionAttachment(Skin skin, string placeholder, string name, string path, Sequence sequence);

		MeshAttachment NewMeshAttachment(Skin skin, string placeholder, string name, string path, Sequence sequence);

		BoundingBoxAttachment NewBoundingBoxAttachment(Skin skin, string placeholder, string name);

		PathAttachment NewPathAttachment(Skin skin, string placeholder, string name);

		PointAttachment NewPointAttachment(Skin skin, string placeholder, string name);

		ClippingAttachment NewClippingAttachment(Skin skin, string placeholder, string name);
	}
}

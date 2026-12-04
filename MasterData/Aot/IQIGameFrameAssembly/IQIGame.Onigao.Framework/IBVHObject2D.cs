namespace IQIGame.Onigao.Framework;

public interface IBVHObject2D
{
	BVHBounds2D bvhBounds { get; set; }

	uint bvhQueryId { get; set; }
}

namespace IQIGame.Onigao.Logic;

public interface IFixedBVHObject2D
{
	FixedBVHBounds2D bvhBounds { get; set; }

	uint bvhQueryId { get; set; }
}

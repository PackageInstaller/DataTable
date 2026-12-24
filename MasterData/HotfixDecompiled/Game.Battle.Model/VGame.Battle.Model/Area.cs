namespace VGame.Battle.Model
{
	public interface Area
	{
		int sceneId { get; }

		bool Contains(FP x, FP z, FP y = default(FP));
	}
}

namespace Lens.Framework.UI;

public class StaggeredGridViewInitParam
{
	public float mDistanceForRecycle0 = 300f;

	public float mDistanceForNew0 = 200f;

	public float mDistanceForRecycle1 = 300f;

	public float mDistanceForNew1 = 200f;

	public float mItemDefaultWithPaddingSize = 100f;

	public static StaggeredGridViewInitParam CopyDefaultInitParam()
	{
		return new StaggeredGridViewInitParam();
	}
}

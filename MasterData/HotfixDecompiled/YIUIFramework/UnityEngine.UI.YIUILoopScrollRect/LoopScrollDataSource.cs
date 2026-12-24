namespace UnityEngine.UI.YIUILoopScrollRect
{
	public interface LoopScrollDataSource
	{
		void ProvideData(Transform transform, int idx);

		void ReleaseData(Transform transform)
		{
		}
	}
}

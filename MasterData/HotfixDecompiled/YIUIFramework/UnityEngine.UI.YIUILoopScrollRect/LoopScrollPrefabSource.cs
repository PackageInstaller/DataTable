namespace UnityEngine.UI.YIUILoopScrollRect
{
	public interface LoopScrollPrefabSource
	{
		GameObject GetObject(int index);

		void ReturnObject(Transform trans);
	}
}

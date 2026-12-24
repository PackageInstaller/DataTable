namespace VGame.Mono
{
	public class ComponentPoolManager<T> where T : UnityEngine.Component, IComponentPoolable
	{
		private static Dictionary<string, ComponentPool<T>> itemPoolDic = new Dictionary<string, ComponentPool<T>>();

		public static ComponentPool<T> GetItemPool(string assPath, Transform parent, int defaultCout = 10, int maxCount = 1000)
		{
			if (!itemPoolDic.ContainsKey(assPath))
			{
				itemPoolDic[assPath] = new ComponentPool<T>(assPath, parent, defaultCout, maxCount);
			}
			return itemPoolDic[assPath];
		}

		public static void Destroy()
		{
			foreach (ComponentPool<T> value in itemPoolDic.Values)
			{
				value.Destroy();
			}
			itemPoolDic.Clear();
		}
	}
}

namespace YIUIFramework
{
	public class UIBasePoolManager<T> where T : UIBase, IUIBasePoolable
	{
		private static Dictionary<string, UIBasePool<T>> itemPoolDic = new Dictionary<string, UIBasePool<T>>();

		public static UIBasePool<T> GetUIBasePool(string assPath, Transform parent, bool collectionCheck = true, int defaultCout = 1, int maxCount = 100)
		{
			if (!itemPoolDic.ContainsKey(assPath))
			{
				itemPoolDic[assPath] = new UIBasePool<T>(parent, assPath, collectionCheck, defaultCout, maxCount);
			}
			return itemPoolDic[assPath];
		}

		public static UIBasePool<T> GetUIBasePool(Transform parent, bool collectionCheck = true, int defaultCout = 1, int maxCount = 100)
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<T>();
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			return GetUIBasePool(bindVoByType.Value.ResLoadPath, parent, collectionCheck, defaultCout, maxCount);
		}

		public static void Release(string assPath, T item)
		{
			if (!itemPoolDic.ContainsKey(assPath))
			{
				if ((bool)item.OwnerGameObject)
				{
					UnityEngine.Object.Destroy(item.OwnerGameObject);
				}
			}
			else
			{
				itemPoolDic[assPath].Release(item);
			}
		}

		public static void Release(T item)
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<T>();
			if (bindVoByType.HasValue)
			{
				Release(bindVoByType.Value.ResLoadPath, item);
			}
		}

		public static void Destroy()
		{
			foreach (UIBasePool<T> value in itemPoolDic.Values)
			{
				value.Destroy();
			}
			itemPoolDic.Clear();
		}
	}
}

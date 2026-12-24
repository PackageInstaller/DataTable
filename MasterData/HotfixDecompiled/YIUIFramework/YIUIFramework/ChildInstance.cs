namespace YIUIFramework
{
	public class ChildInstance<Key, Parent> where Parent : class
	{
		private static Dictionary<Key, Parent> childDic { get; set; } = new Dictionary<Key, Parent>();

		public static Parent Get(Key key)
		{
			if (!childDic.ContainsKey(key))
			{
				childDic[key] = HandleQueryCommon<Key, Parent>.CreateNew(key);
			}
			return childDic[key];
		}

		public void Clear()
		{
			childDic.Clear();
		}
	}
}

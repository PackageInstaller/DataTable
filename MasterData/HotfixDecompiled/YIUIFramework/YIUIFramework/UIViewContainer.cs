namespace YIUIFramework
{
	public static class UIViewContainer<Key, Vaule> where Vaule : UIBase
	{
		private static Dictionary<Key, Vaule> Container = new Dictionary<Key, Vaule>();

		public static Vaule GetView(Key key)
		{
			if (!Container.ContainsKey(key))
			{
				return null;
			}
			return Container[key];
		}

		public static void SetView(Key key, Vaule vaule)
		{
			Container[key] = vaule;
		}

		public static void Remove(Key key)
		{
			Container.Remove(key);
		}

		public static void Clear()
		{
			Container.Clear();
		}
	}
}

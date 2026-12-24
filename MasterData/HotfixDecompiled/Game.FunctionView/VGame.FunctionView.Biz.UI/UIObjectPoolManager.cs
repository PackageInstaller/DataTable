namespace VGame.FunctionView.Biz.UI
{
	public static class UIObjectPoolManager
	{
		private static Dictionary<string, Queue<IRecycleUI>> dict = new Dictionary<string, Queue<IRecycleUI>>();

		public static T Get<T>(string key) where T : UIBase
		{
			return CreateItem<T>(key);
		}

		public static void Push(string key, IRecycleUI ui)
		{
		}

		private static T CreateItem<T>(string assPath) where T : UIBase
		{
			return YIUIFactory.CreateCommon<T>(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(assPath)));
		}
	}
}

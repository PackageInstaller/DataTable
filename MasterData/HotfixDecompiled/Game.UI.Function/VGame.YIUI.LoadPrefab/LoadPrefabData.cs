namespace VGame.YIUI.LoadPrefab
{
	public class LoadPrefabData
	{
		public RectTransform Position;

		public List<string> DependentItems;

		public string ContentPrefabPath;

		public System.Type UIType;

		public Action<object> SetupUIAction;

		public Action<object> OnOpenAction;
	}
}

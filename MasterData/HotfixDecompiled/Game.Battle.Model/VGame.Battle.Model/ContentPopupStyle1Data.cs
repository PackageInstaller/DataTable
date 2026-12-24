namespace VGame.Battle.Model
{
	public class ContentPopupStyle1Data : PopupDataBase
	{
		public List<string> DependentItems;

		public string ContentPrefabPath;

		public System.Type UIType;

		public Action<object> SetupUIAction;

		public Func<MessageBoxStyle, Func<ETTask>, ETTask> Callback;
	}
}

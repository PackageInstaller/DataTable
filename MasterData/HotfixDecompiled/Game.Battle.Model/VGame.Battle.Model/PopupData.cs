namespace VGame.Battle.Model
{
	public class PopupData : PopupDataBase
	{
		public List<string> DependentItems;

		public string ContentPrefabPath;

		public System.Type UIType;

		public string ContentText;

		public string ContentText2;

		public Action<object> SetupUIAction;

		public Func<MessageBoxStyle, Func<ETTask>, ETTask> Callback;

		public int ConfirmCutDownTime;

		public bool CloseOnClickBackground;
	}
}

namespace VGame.Battle.Model
{
	public class ShopPopupData
	{
		public List<ChessSaveInfo> buyList;

		public List<ChessSaveInfo> sellList;

		public int cost;

		public int totolPT;

		public string CancelText;

		public System.Action CancelCallback;

		public string ConfirmText;

		public System.Action ConfirmCallback;

		public TeamSaveData savedata;

		public Func<bool> CheckFunc;
	}
}

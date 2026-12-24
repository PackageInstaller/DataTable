namespace VGame.Model.FacePopup
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class FacePopupComponent : Entity, IAwake, IReset
	{
		public List<FacePopupQueueItem> PendingQueue = new List<FacePopupQueueItem>();

		public object CurrentPopup;

		public List<object> CurrentThemePopups = new List<object>();

		public int CurrentThemeIndex;

		public bool IsShowing;

		public bool IsProcessingQueue;

		public System.Action OnPopupClosed;

		public Action<object> OnJumpTriggered;

		public int LobbyLastOperationGuideID = -1;

		public Dictionary<int, FacePhoto> PhotoMap = new Dictionary<int, FacePhoto>();

		public PopupViewData CurrentPopupViewData;
	}
}

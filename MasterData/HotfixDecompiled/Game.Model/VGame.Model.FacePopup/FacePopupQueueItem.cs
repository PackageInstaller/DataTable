namespace VGame.Model.FacePopup
{
	public class FacePopupQueueItem
	{
		public int Id { get; set; }

		public int GroupId { get; set; }

		public int Priority { get; set; }

		public bool ForceShow { get; set; }

		public int ThemeIndex { get; set; }

		public int TotalInTheme { get; set; }

		public Type DataType { get; set; }

		public object Data { get; set; }

		public static FacePopupQueueItem Create(OperationPopupData data)
		{
			if (data == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				FacePopupQueueItem facePopupQueueItem = new FacePopupQueueItem();
				((FacePopupQueueItem)(facePopupQueueItem)).Id = (((OperationPopupData)(data)).Id);
				((FacePopupQueueItem)(facePopupQueueItem)).GroupId = (((OperationPopupData)(data)).GroupId);
				((FacePopupQueueItem)(facePopupQueueItem)).Priority = (((OperationPopupData)(data)).Priority);
				((FacePopupQueueItem)(facePopupQueueItem)).ForceShow = ((((OperationPopupData)(data)).ForceShow ? ((byte)1) : ((byte)0))) != 0;
				((FacePopupQueueItem)(facePopupQueueItem)).ThemeIndex = (((OperationPopupData)(data)).ThemeIndex);
				((FacePopupQueueItem)(facePopupQueueItem)).TotalInTheme = (((OperationPopupData)(data)).TotalInTheme);
				((FacePopupQueueItem)(facePopupQueueItem)).DataType = (Type)(typeof(OperationPopupData));
				((FacePopupQueueItem)(facePopupQueueItem)).Data = (data);
				return facePopupQueueItem;
			}
			}
		}

		public static FacePopupQueueItem Create(ActivityPopupData data)
		{
			if (data == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				FacePopupQueueItem facePopupQueueItem = new FacePopupQueueItem();
				((FacePopupQueueItem)(facePopupQueueItem)).Id = (((ActivityPopupData)(data)).Id);
				((FacePopupQueueItem)(facePopupQueueItem)).GroupId = (((ActivityPopupData)(data)).GroupId);
				((FacePopupQueueItem)(facePopupQueueItem)).Priority = (((ActivityPopupData)(data)).Priority);
				((FacePopupQueueItem)(facePopupQueueItem)).ForceShow = ((((ActivityPopupData)(data)).ForceShow ? ((byte)1) : ((byte)0))) != 0;
				((FacePopupQueueItem)(facePopupQueueItem)).ThemeIndex = (((ActivityPopupData)(data)).ThemeIndex);
				((FacePopupQueueItem)(facePopupQueueItem)).TotalInTheme = (((ActivityPopupData)(data)).TotalInTheme);
				((FacePopupQueueItem)(facePopupQueueItem)).DataType = (Type)(typeof(ActivityPopupData));
				((FacePopupQueueItem)(facePopupQueueItem)).Data = (data);
				return facePopupQueueItem;
			}
			}
		}

		public T GetData<T>() where T : class
		{
			return ((FacePopupQueueItem)(this)).Data as T;
		}

		public bool IsLastInTheme()
		{
			return ((((FacePopupQueueItem)(this)).ThemeIndex < ((FacePopupQueueItem)(this)).TotalInTheme) ? 1 : 0) == 0;
		}

		public bool IsFirstInTheme()
		{
			return ((((FacePopupQueueItem)(this)).ThemeIndex > (1)) ? 1 : 0) == 0;
		}
	}
}

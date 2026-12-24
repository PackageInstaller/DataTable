namespace VGame.Model.FacePopup
{
	public class OperationPopupData
	{
		public int MainHeadingId;

		public int ExplanatoryTextId;

		public int NumTextId;

		public int Id { get; set; }

		public int GroupId { get; set; }

		public string ImagePath { get; set; }

		public int Priority { get; set; }

		public bool ForceShow { get; set; }

		public int ThemeIndex { get; set; }

		public int TotalInTheme { get; set; }

		public void ParseFromConfig(FacePhoto config, int themeIndex = 1, int totalInTheme = 1)
		{
			((OperationPopupData)(this)).Id = (((FacePhoto)(config)).ID);
			((OperationPopupData)(this)).GroupId = (((FacePhoto)(config)).GroupID);
			((OperationPopupData)(this)).ImagePath = (string)(((FacePhoto)(config)).Canshu);
			MainHeadingId = ((FacePhoto)(config)).MainHeading;
			ExplanatoryTextId = ((FacePhoto)(config)).ExplanatoryTxt;
			NumTextId = ((FacePhoto)(config)).TxtNum;
			((OperationPopupData)(this)).ThemeIndex = (themeIndex);
			((OperationPopupData)(this)).TotalInTheme = (totalInTheme);
			((OperationPopupData)(this)).Priority = (((FacePhoto)(config)).Priority);
			((OperationPopupData)(this)).ForceShow = (((byte)(0))) != 0;
		}

		public bool IsLastInTheme()
		{
			return ((((OperationPopupData)(this)).ThemeIndex < ((OperationPopupData)(this)).TotalInTheme) ? 1 : 0) == 0;
		}

		public bool IsFirstInTheme()
		{
			return ((((OperationPopupData)(this)).ThemeIndex > (1)) ? 1 : 0) == 0;
		}
	}
}

namespace VGame.Battle.Model.EventDef
{
	[Serializable]
	public struct Evt_OpenPhoneNew
	{
		public int DirectoryId;

		public bool ShowSkip;

		public OpenPhoneExtentParams ExtentParams;

		public string PhotoTag;
	}
}

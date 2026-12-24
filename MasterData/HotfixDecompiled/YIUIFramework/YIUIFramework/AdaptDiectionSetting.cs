namespace YIUIFramework
{
	[Serializable]
	public class AdaptDiectionSetting
	{
		public AdaptDiectionInfo Top = new AdaptDiectionInfo(isOn: false);

		public AdaptDiectionInfo Bottom = new AdaptDiectionInfo(isOn: false);

		public AdaptDiectionInfo Left = new AdaptDiectionInfo();

		public AdaptDiectionInfo Right = new AdaptDiectionInfo();
	}
}

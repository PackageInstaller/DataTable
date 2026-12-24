namespace YIUIFramework
{
	[Serializable]
	public class AdaptDiectionInfo
	{
		public bool IsOn = true;

		public float Offset;

		public AdaptDiectionInfo(bool isOn = true, float offset = 0f)
		{
			IsOn = isOn;
			Offset = offset;
		}
	}
}

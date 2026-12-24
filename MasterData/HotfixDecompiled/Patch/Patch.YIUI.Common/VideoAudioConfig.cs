namespace Patch.YIUI.Common
{
	[Serializable]
	public class VideoAudioConfig
	{
		[Tooltip("Sound Bank name (without .bnk suffix)")]
		public string soundBankName;

		[Tooltip("Wwise Event name")]
		public string eventName;
	}
}

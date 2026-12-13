namespace gcloud_voice;

public abstract class IGCloudVoice : IGCloudVoiceExtension
{
	public class GCloudVoice
	{
		private static IGCloudVoice instance;

		public static IGCloudVoice GetEngine()
		{
			if (instance == null)
			{
				instance = new GCloudVoiceEngine();
			}
			return instance;
		}
	}

	public abstract int SetAppInfo(string _1, string _1, string _1);

	public abstract int Init();

	public abstract int SetMode(GCloudVoiceMode _1);

	public abstract int Poll();

	public abstract int Pause();

	public abstract int Resume();

	public abstract int JoinTeamRoom(string _1, int _1);

	public abstract int JoinRangeRoom(string _1, int _1);

	public abstract int JoinNationalRoom(string _1, GCloudVoiceRole _1, int _1);

	public abstract int UpdateCoordinate(string _1, long _1, long _1, long _1, long _1);

	public abstract int ChangeRole(GCloudVoiceRole _1, string _1 = "");

	public abstract int OpenMic();

	public abstract int CloseMic();

	public abstract int OpenSpeaker();

	public abstract int CloseSpeaker();

	public abstract int QuitRoom(string _1, int _1);

	public abstract int ApplyMessageKey(int _1);

	public abstract int StartRecording(string _1);

	public abstract int StopRecording();

	public abstract int UploadRecordedFile(string _1, int _1);

	public abstract int DownloadRecordedFile(string _1, string _1, int _1);

	public abstract int PlayRecordedFile(string _1);

	public abstract int StopPlayFile();

	public abstract int SpeechToText(string _1, int _1 = 0, int _1 = 6000);

	public abstract int JoinTeamRoom(string _1, string _1, int _1, int _1);

	public abstract int JoinNationalRoom(string _1, string _1, int _1, GCloudVoiceRole _1, int _1);

	public abstract int ApplyMessageKey(string _1, int _1, int _1);

	public abstract int SpeechToText(string _1, string _1, int _1, int _1 = 0, int _1 = 6000);
}

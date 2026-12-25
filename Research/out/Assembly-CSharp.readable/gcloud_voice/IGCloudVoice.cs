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

	public abstract int SetAppInfo(string p1, string p2, string p3);

	public abstract int Init();

	public abstract int SetMode(GCloudVoiceMode p1);

	public abstract int Poll();

	public abstract int Pause();

	public abstract int Resume();

	public abstract int JoinTeamRoom(string p1, int p2);

	public abstract int JoinRangeRoom(string p1, int p2);

	public abstract int JoinNationalRoom(string p1, GCloudVoiceRole p2, int p3);

	public abstract int UpdateCoordinate(string p1, long p2, long p3, long p4, long p5);

	public abstract int ChangeRole(GCloudVoiceRole p1, string p2 = "");

	public abstract int OpenMic();

	public abstract int CloseMic();

	public abstract int OpenSpeaker();

	public abstract int CloseSpeaker();

	public abstract int QuitRoom(string p1, int p2);

	public abstract int ApplyMessageKey(int p1);

	public abstract int StartRecording(string p1);

	public abstract int StopRecording();

	public abstract int UploadRecordedFile(string p1, int p2);

	public abstract int DownloadRecordedFile(string p1, string p2, int p3);

	public abstract int PlayRecordedFile(string p1);

	public abstract int StopPlayFile();

	public abstract int SpeechToText(string p1, int p2 = 0, int p3 = 6000);

	public abstract int JoinTeamRoom(string p1, string p2, int p3, int p4);

	public abstract int JoinNationalRoom(string p1, string p2, int p3, GCloudVoiceRole p4, int p5);

	public abstract int ApplyMessageKey(string p1, int p2, int p3);

	public abstract int SpeechToText(string p1, string p2, int p3, int p4 = 0, int p5 = 6000);
}

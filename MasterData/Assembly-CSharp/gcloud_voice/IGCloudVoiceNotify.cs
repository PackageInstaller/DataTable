namespace gcloud_voice;

public abstract class IGCloudVoiceNotify
{
	public class WXMemberInfo
	{
		public int memberID;

		public string openID;

		public string info;
	}

	public delegate void JoinRoomCompleteHandler(GCloudVoiceCompleteCode p1, string p2, int p3);

	public delegate void MemberVoiceHandler(int[] p1, int p2);

	public delegate void RoomMemberVoiceHandler(string p1, int p2, int p3);

	public delegate void ChangeRoleCompleteHandler(GCloudVoiceCompleteCode p1, string p2, int p3, int p4);

	public delegate void StatusUpdateHandler(GCloudVoiceCompleteCode p1, string p2, int p3);

	public delegate void QuitRoomCompleteHandler(GCloudVoiceCompleteCode p1, string p2, int p3);

	public delegate void RoomMemberChangedCompleteHandler(GCloudVoiceCompleteCode p1, string p2, int p3, string p4);

	public delegate void ApplyMessageKeyCompleteHandler(GCloudVoiceCompleteCode p1);

	public delegate void UploadReccordFileCompleteHandler(GCloudVoiceCompleteCode p1, string p2, string p3);

	public delegate void DownloadRecordFileCompleteHandler(GCloudVoiceCompleteCode p1, string p2, string p3);

	public delegate void PlayRecordFilCompleteHandler(GCloudVoiceCompleteCode p1, string p2);

	public delegate void SpeechToTextHandler(GCloudVoiceCompleteCode p1, string p2, string p3);

	public delegate void StreamSpeechToTextHandler(GCloudVoiceCompleteCode p1, int p2, string p3, string p4);

	public delegate void EventUpdateHandler(GCloudVoiceEvent p1, string p2);

	public delegate void MuteSwitchResultHandler(int p1);

	public delegate void ReportPlayerHandler(GCloudVoiceCompleteCode p1, string p2);

	public delegate void SaveRecFileIndexHandler(GCloudVoiceCompleteCode p1, string p2, int p3);

	public delegate void SpeechTranslateHandler(GCloudVoiceCompleteCode p1, string p2, string p3, string p4, int p5);

	public delegate void TextToSpeechHandler(GCloudVoiceCompleteCode p1, string p2, SpeechLanguageType p3, string p4);

	public delegate void TextToStreamSpeechHandler(GCloudVoiceCompleteCode p1, string p2, int p3);

	public delegate void TextTranslateHandler(GCloudVoiceCompleteCode p1, SpeechLanguageType p2, string p3, SpeechLanguageType p4, string p5);

	public delegate void QueryUserInfoHandler(GCloudVoiceCompleteCode p1, string p2, WXMemberInfo p3);

	public delegate void WXMemberVoiceHandler(string p1, int[] p2, int p3);

	public delegate void QueryWXMembersHandler(GCloudVoiceCompleteCode p1, string p2, WXMemberInfo[] p3);

	public delegate void UpdateUserInfoHandler(GCloudVoiceCompleteCode p1, string p2, int p3);

	public delegate void UpdateMicLevelHandler(int p1);

	public delegate void RSTSHandler(GCloudVoiceCompleteCode p1, SpeechLanguageType p2, SpeechLanguageType p3, string p4, string p5, string p6, int p7);

	public delegate void EnableTranslateHandler(GCloudVoiceCompleteCode p1, string p2, RealTimeTranslateType p3);

	public delegate void RealTimeTranslateTextHandler(string p1, int p2, string p3, int p4, string p5);

	public delegate void EnableMagicVoiceHandler(GCloudVoiceCompleteCode p1, string p2, string p3, bool p4);

	public delegate void EnableRecvMagicVoiceHandler(GCloudVoiceCompleteCode p1, string p2, bool p3);

	public abstract event JoinRoomCompleteHandler OnJoinRoomComplete;

	public abstract event MemberVoiceHandler OnMemberVoice;

	public abstract event RoomMemberVoiceHandler OnRoomMemberVoice;

	public abstract event ChangeRoleCompleteHandler OnRoleChangeComplete;

	public abstract event StatusUpdateHandler OnStatusUpdate;

	public abstract event QuitRoomCompleteHandler OnQuitRoomComplete;

	public abstract event ApplyMessageKeyCompleteHandler OnApplyMessageKeyComplete;

	public abstract event UploadReccordFileCompleteHandler OnUploadReccordFileComplete;

	public abstract event DownloadRecordFileCompleteHandler OnDownloadRecordFileComplete;

	public abstract event PlayRecordFilCompleteHandler OnPlayRecordFilComplete;

	public abstract event SpeechToTextHandler OnSpeechToText;

	public abstract event StreamSpeechToTextHandler OnStreamSpeechToText;

	public abstract event EventUpdateHandler OnEvent;

	public abstract event MuteSwitchResultHandler OnMuteSwitchState;

	public abstract event ReportPlayerHandler OnReportPlayer;

	public abstract event SaveRecFileIndexHandler OnSaveRecFileIndex;

	public abstract event RoomMemberChangedCompleteHandler OnRoomMemberInfo;

	public abstract event SpeechTranslateHandler OnSpeechTranslate;

	public abstract event TextToSpeechHandler OnTextToSpeech;

	public abstract event TextToStreamSpeechHandler OnTextToStreamSpeech;

	public abstract event TextTranslateHandler OnTextTranslate;

	public abstract event RSTSHandler OnRSTS;

	public abstract event EnableTranslateHandler OnEnableTranslate;

	public abstract event RealTimeTranslateTextHandler OnRealTimeTranslateText;

	public abstract event QueryUserInfoHandler OnQueryUserInfo;

	public abstract event WXMemberVoiceHandler OnWXMemberVoice;

	public abstract event QueryWXMembersHandler OnQueryWXMembers;

	public abstract event UpdateUserInfoHandler OnUpdateUserInfo;

	public abstract event UpdateMicLevelHandler OnUpdateMicLevel;

	public abstract event EnableMagicVoiceHandler OnEnableMagicVoice;

	public abstract event EnableRecvMagicVoiceHandler OnEnableRecvMagicVoice;
}

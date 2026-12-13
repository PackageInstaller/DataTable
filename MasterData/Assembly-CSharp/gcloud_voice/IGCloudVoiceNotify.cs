namespace gcloud_voice;

public abstract class IGCloudVoiceNotify
{
	public class WXMemberInfo
	{
		public int memberID;

		public string openID;

		public string info;
	}

	public delegate void JoinRoomCompleteHandler(GCloudVoiceCompleteCode _1, string _1, int _1);

	public delegate void MemberVoiceHandler(int[] _1, int _1);

	public delegate void RoomMemberVoiceHandler(string _1, int _1, int _1);

	public delegate void ChangeRoleCompleteHandler(GCloudVoiceCompleteCode _1, string _1, int _1, int _1);

	public delegate void StatusUpdateHandler(GCloudVoiceCompleteCode _1, string _1, int _1);

	public delegate void QuitRoomCompleteHandler(GCloudVoiceCompleteCode _1, string _1, int _1);

	public delegate void RoomMemberChangedCompleteHandler(GCloudVoiceCompleteCode _1, string _1, int _1, string _1);

	public delegate void ApplyMessageKeyCompleteHandler(GCloudVoiceCompleteCode _1);

	public delegate void UploadReccordFileCompleteHandler(GCloudVoiceCompleteCode _1, string _1, string _1);

	public delegate void DownloadRecordFileCompleteHandler(GCloudVoiceCompleteCode _1, string _1, string _1);

	public delegate void PlayRecordFilCompleteHandler(GCloudVoiceCompleteCode _1, string _1);

	public delegate void SpeechToTextHandler(GCloudVoiceCompleteCode _1, string _1, string _1);

	public delegate void StreamSpeechToTextHandler(GCloudVoiceCompleteCode _1, int _1, string _1, string _1);

	public delegate void EventUpdateHandler(GCloudVoiceEvent _1, string _1);

	public delegate void MuteSwitchResultHandler(int _1);

	public delegate void ReportPlayerHandler(GCloudVoiceCompleteCode _1, string _1);

	public delegate void SaveRecFileIndexHandler(GCloudVoiceCompleteCode _1, string _1, int _1);

	public delegate void SpeechTranslateHandler(GCloudVoiceCompleteCode _1, string _1, string _1, string _1, int _1);

	public delegate void TextToSpeechHandler(GCloudVoiceCompleteCode _1, string _1, SpeechLanguageType _1, string _1);

	public delegate void TextToStreamSpeechHandler(GCloudVoiceCompleteCode _1, string _1, int _1);

	public delegate void TextTranslateHandler(GCloudVoiceCompleteCode _1, SpeechLanguageType _1, string _1, SpeechLanguageType _1, string _1);

	public delegate void QueryUserInfoHandler(GCloudVoiceCompleteCode _1, string _1, WXMemberInfo _1);

	public delegate void WXMemberVoiceHandler(string _1, int[] _1, int _1);

	public delegate void QueryWXMembersHandler(GCloudVoiceCompleteCode _1, string _1, WXMemberInfo[] _1);

	public delegate void UpdateUserInfoHandler(GCloudVoiceCompleteCode _1, string _1, int _1);

	public delegate void UpdateMicLevelHandler(int _1);

	public delegate void RSTSHandler(GCloudVoiceCompleteCode _1, SpeechLanguageType _1, SpeechLanguageType _1, string _1, string _1, string _1, int _1);

	public delegate void EnableTranslateHandler(GCloudVoiceCompleteCode _1, string _1, RealTimeTranslateType _1);

	public delegate void RealTimeTranslateTextHandler(string _1, int _1, string _1, int _1, string _1);

	public delegate void EnableMagicVoiceHandler(GCloudVoiceCompleteCode _1, string _1, string _1, bool _1);

	public delegate void EnableRecvMagicVoiceHandler(GCloudVoiceCompleteCode _1, string _1, bool _1);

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

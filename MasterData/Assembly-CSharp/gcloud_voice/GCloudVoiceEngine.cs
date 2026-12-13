using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace gcloud_voice;

public class GCloudVoiceEngine : IGCloudVoice
{
	private enum NoticeMessageType
	{
		MSG_ON_JOINROOM_COMPLETE = 1,
		MSG_ON_QUITROOM_COMPLETE,
		MSG_ON_UPLOADFILE_COMPLETE,
		MSG_ON_DOWNFILE_COMPLETE,
		MSG_ON_MEMBER_VOICE,
		MSG_ON_APPLY_AUKEY_COMPLETE,
		MSG_ON_PLAYFILE_COMPLETE,
		MSG_ON_SPEECH_TO_TEXT,
		MSG_ON_ROOM_OFFLINE,
		MSG_ON_STREAM_SPEECH_TO_TEXT,
		MSG_ON_ROLE_CHANGED,
		MSG_ON_EVENT_NOTIFY,
		MSG_ON_MUTE_STATE,
		MSG_ON_REPORT_PLAYER,
		MSG_ON_CHECK_REPORTED,
		MSG_ON_UPLOAD_SAVEDATA_COMPLETE,
		MSG_ON_DOWNLOAD_SAVEDATA_COMPLETE,
		MSG_ON_SYNCHROMEMINFO_NOTIFY,
		MSG_ON_SPEECH_TRANSLATE,
		MSG_ON_RSTS,
		MSG_ON_TTS,
		MSG_ON_TTT,
		MSG_ON_QUERY_WX_MEMBERS,
		MSG_ON_QUERY_USER_INFO,
		MSG_ON_WX_MEMBER_VOICE,
		MSG_ON_UPLOAD_USER_INFO,
		MSG_ON_REPORT_KEY_WORDS,
		MSG_ON_ENABLE_TRANSLATE,
		MSG_ON_DEVICE_NOTIFY,
		MSG_ON_UPDATE_MIC_LEVEL,
		MSG_ON_ENABLE_MAGIC_VOICE,
		MSG_ON_TRANSLATE_TEXT,
		MSG_ON_TTS_STREAM,
		MSG_ON_ENABLE_RECV_MAGIC_VOICE
	}

	public class NoticeMessage
	{
		public int what;

		public int intArg1;

		public int intArg2;

		public string strArg;

		public byte[] custom;

		public int datalen;

		public NoticeMessage()
		{
			what = -1;
			intArg1 = 0;
			intArg2 = 0;
			strArg = "";
			datalen = 0;
			custom = new byte[2048];
		}

		public void clear()
		{
			what = -1;
			intArg1 = 0;
			intArg2 = 0;
			strArg = "";
			datalen = 0;
		}
	}

	public const string LibName = "GCloudVoice";

	private static bool bInit = false;

	private static bool bIsSetAppInfo = false;

	private static bool bPrintLog = true;

	private int pollBufLen = 2048;

	private byte[] pollBuf;

	private NoticeMessage pollMsg;

	private int[] memberVoice;

	private byte[] roomNameBuf;

	private int membersBufLen = 3072;

	private byte[] membersBuf;

	private static readonly object lockObj = new object();

	private Dictionary<string, int> dRoomName = new Dictionary<string, int>();

	private static int micCount = 0;

	private static int spkCount = 0;

	public override event JoinRoomCompleteHandler OnJoinRoomComplete;

	public override event MemberVoiceHandler OnMemberVoice;

	public override event RoomMemberVoiceHandler OnRoomMemberVoice;

	public override event ChangeRoleCompleteHandler OnRoleChangeComplete;

	public override event StatusUpdateHandler OnStatusUpdate;

	public override event QuitRoomCompleteHandler OnQuitRoomComplete;

	public override event ApplyMessageKeyCompleteHandler OnApplyMessageKeyComplete;

	public override event UploadReccordFileCompleteHandler OnUploadReccordFileComplete;

	public override event DownloadRecordFileCompleteHandler OnDownloadRecordFileComplete;

	public override event PlayRecordFilCompleteHandler OnPlayRecordFilComplete;

	public override event SpeechToTextHandler OnSpeechToText;

	public override event StreamSpeechToTextHandler OnStreamSpeechToText;

	public override event EventUpdateHandler OnEvent;

	public override event MuteSwitchResultHandler OnMuteSwitchState;

	public override event ReportPlayerHandler OnReportPlayer;

	public override event SaveRecFileIndexHandler OnSaveRecFileIndex;

	public override event RoomMemberChangedCompleteHandler OnRoomMemberInfo;

	public override event SpeechTranslateHandler OnSpeechTranslate;

	public override event TextTranslateHandler OnTextTranslate;

	public override event TextToSpeechHandler OnTextToSpeech;

	public override event TextToStreamSpeechHandler OnTextToStreamSpeech;

	public override event RSTSHandler OnRSTS;

	public override event EnableTranslateHandler OnEnableTranslate;

	public override event RealTimeTranslateTextHandler OnRealTimeTranslateText;

	public override event QueryUserInfoHandler OnQueryUserInfo;

	public override event WXMemberVoiceHandler OnWXMemberVoice;

	public override event QueryWXMembersHandler OnQueryWXMembers;

	public override event UpdateUserInfoHandler OnUpdateUserInfo;

	public override event UpdateMicLevelHandler OnUpdateMicLevel;

	public override event EnableMagicVoiceHandler OnEnableMagicVoice;

	public override event EnableRecvMagicVoiceHandler OnEnableRecvMagicVoice;

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_CreateInstance();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetServerInfo([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetAppInfo([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_Init();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetMode(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_Poll(byte[] _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_Pause();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_Resume();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinTeamRoom([MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinRangeRoom([MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinNationalRoom([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_ChangeRole(int _1, [MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_QuitRoom([MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinTeamRoom_Scenes([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinRangeRoom_Scenes([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinNationalRoom_Scenes([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_QuitRoom_Scenes([MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_OpenMic();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_CloseMic();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_OpenSpeaker();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_CloseSpeaker();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableRoomMicrophone([MarshalAs(UnmanagedType.LPArray)] string _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableRoomSpeaker([MarshalAs(UnmanagedType.LPArray)] string _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableMultiRoom(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_UpdateCoordinate([MarshalAs(UnmanagedType.LPArray)] string _1, long _1, long _1, long _1, long _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_ApplyMessageKey(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StartRecording([MarshalAs(UnmanagedType.LPArray)] string _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StopRecording();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_UploadRecordedFile([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_DownloadRecordedFile([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_PlayRecordedFile([MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StopPlayFile();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SpeechToText([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_ForbidMemberVoice(int _1, bool _1, [MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableLog(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetDataFree(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetMicLevel(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetSpeakerLevel();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetSpeakerVolume(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_TestMic();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetFileParam([MarshalAs(UnmanagedType.LPArray)] string _1, int[] _1, float[] _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_invoke(uint _1, uint _1, uint _1, [MarshalAs(UnmanagedType.LPArray)] uint[] _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinNationalRoom_Token([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_JoinTeamRoom_Token([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_ApplyMessageKey_Token([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SpeechToText_Token([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableSpeakerOn(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetMicVol(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr GCloudVoice_GetInstance();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetVoiceEffects(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_IsSpeaking();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableReverb(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetReverbMode(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetVoiceIdentify();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetBGMPath([MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StartBGMPlay();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StopBGMPlay();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_PauseBGMPlay();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_ResumeBGMPlay();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetBGMPlayState();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetBGMVol(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableNativeBGMPlay(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetBitRate(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetAudioDeviceConnectionState();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableBluetoothSCO(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_CheckDeviceMuteState();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetAudience([MarshalAs(UnmanagedType.LPArray)] int[] _1, int _1, [MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetMicState();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetSpeakerState();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetMuteResult();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetReportBufferTime(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetReportedPlayerInfo([MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPStr)] string[] _1, int[] _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_ReportPlayer([MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPStr)] string[] _1, int _1, [MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableCivilVoice(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StartSaveVoice();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StopSaveVoice();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetRecSaveTs(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetPlayFileIndex([MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StartPlaySaveVoiceTs(int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_StopPlaySaveVoice();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_DelAllSaveVoiceFile([MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetRoomMembers([MarshalAs(UnmanagedType.LPArray)] string _1, byte[] _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SpeechTranslate([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_TextTranslate([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_TextToSpeech([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_RSTSStartRecording(int _1, int[] _1, int _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_RSTSStopRecording();

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableWXMiniApp([MarshalAs(UnmanagedType.LPArray)] string _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_QueryWXMembers([MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_QueryUserInfo([MarshalAs(UnmanagedType.LPArray)] string _1, int _1, [MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_UpdateSelfInfo([MarshalAs(UnmanagedType.LPArray)] string _1, string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetCivilBinPath([MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetPlayerVolume([MarshalAs(UnmanagedType.LPArray)] string _1, uint _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_GetPlayerVolume([MarshalAs(UnmanagedType.LPArray)] string _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableKeyWordsDetect(bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableTranslate([MarshalAs(UnmanagedType.LPArray)] string _1, bool _1, int _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableMagicVoice([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_EnableRecvMagicVoice([MarshalAs(UnmanagedType.LPArray)] string _1, bool _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_SetReporterInfoForAbord([MarshalAs(UnmanagedType.LPArray)] int[] _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_TextToStreamSpeechStart([MarshalAs(UnmanagedType.LPArray)] string _1, [MarshalAs(UnmanagedType.LPArray)] string _1, int _1);

	[DllImport("GCloudVoice", CallingConvention = CallingConvention.Cdecl)]
	private static extern int GCloudVoice_TextToStreamSpeechStop();

	public GCloudVoiceEngine()
	{
		if (GCloudVoice_CreateInstance() != 0)
		{
			PrintLog("Create GCloudVoiceInstance failed!");
		}
		pollBuf = new byte[pollBufLen];
		pollMsg = new NoticeMessage();
		roomNameBuf = new byte[256];
		memberVoice = new int[1024];
		membersBuf = new byte[membersBufLen];
	}

	public static void PrintLog(object _1)
	{
		if (_1 != null && bPrintLog)
		{
			Debug.Log(_1);
		}
	}

	public override int SetAppInfo(string _1, string _1, string _1)
	{
		int num = GCloudVoice_SetAppInfo(_1, _1, _1);
		if (num == 0)
		{
			bIsSetAppInfo = true;
		}
		return num;
	}

	public override int SetServerInfo(string _1, string _1 = "")
	{
		return GCloudVoice_SetServerInfo(_1, _1);
	}

	public override int Init()
	{
		if (!bIsSetAppInfo)
		{
			PrintLog("please set appinfo first");
			return 4098;
		}
		if (!bInit)
		{
			int num = GCloudVoice_Init();
			if (num != 0)
			{
				PrintLog("Init GCloudVoice failed!");
				return num;
			}
			bInit = true;
		}
		return 0;
	}

	public override int SetMode(GCloudVoiceMode _1)
	{
		PrintLog("GCloudVoice_C# API: _SetMode");
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SetMode((int)_1);
	}

	public NoticeMessage NoticeMessage_ParseFrom(byte[] _1, int _1)
	{
		int num = 0;
		if (_1 - num < 4)
		{
			PrintLog("notifymsg,parse error, buf small then sizeof(int)");
			return null;
		}
		pollMsg.what = BitConverter.ToInt32(_1, num);
		num += 4;
		pollMsg.intArg1 = BitConverter.ToInt32(_1, num);
		num += 4;
		pollMsg.intArg2 = BitConverter.ToInt32(_1, num);
		num += 4;
		int num2 = BitConverter.ToInt32(_1, num);
		num += 4;
		if (num2 == 0)
		{
			pollMsg.strArg = "";
		}
		else
		{
			byte[] array = new byte[num2];
			Array.Copy(_1, num, array, 0, num2);
			pollMsg.strArg = Encoding.Default.GetString(array);
		}
		num += num2;
		pollMsg.datalen = BitConverter.ToInt32(_1, num);
		num += 4;
		if (pollMsg.datalen > 0)
		{
			Array.Copy(_1, num, pollMsg.custom, 0, pollMsg.datalen);
		}
		return pollMsg;
	}

	public override int Poll()
	{
		int num = GCloudVoice_Poll(pollBuf, pollBufLen);
		switch (num)
		{
		case 4108:
			return 0;
		default:
			return num;
		case 0:
		{
			pollMsg.clear();
			NoticeMessage noticeMessage = NoticeMessage_ParseFrom(pollBuf, pollBufLen);
			if (noticeMessage == null)
			{
				return 4107;
			}
			switch (noticeMessage.what)
			{
			case 1:
				if (!dRoomName.ContainsKey(noticeMessage.strArg))
				{
					PrintLog("add roomname:" + noticeMessage.strArg);
					dRoomName.Add(noticeMessage.strArg, 1);
				}
				if (OnJoinRoomComplete != null)
				{
					PrintLog("c# poll callback OnJoinRoomComplete not null");
					OnJoinRoomComplete((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, noticeMessage.intArg2);
				}
				break;
			case 2:
				if (dRoomName.ContainsKey(noticeMessage.strArg))
				{
					PrintLog("remove roomname:" + noticeMessage.strArg);
					dRoomName.Remove(noticeMessage.strArg);
				}
				if (dRoomName.Count == 0)
				{
					lock (lockObj)
					{
					}
					micCount = 0;
					spkCount = 0;
					PrintLog("no rooms, reset miccount spkcount");
				}
				if (OnQuitRoomComplete != null)
				{
					OnQuitRoomComplete((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, noticeMessage.intArg2);
				}
				break;
			case 6:
				if (OnApplyMessageKeyComplete != null)
				{
					OnApplyMessageKeyComplete((GCloudVoiceCompleteCode)noticeMessage.intArg1);
				}
				break;
			case 3:
				if (OnUploadReccordFileComplete != null)
				{
					OnUploadReccordFileComplete((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, (noticeMessage.custom != null) ? Encoding.Default.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "");
				}
				break;
			case 4:
				if (OnDownloadRecordFileComplete != null)
				{
					OnDownloadRecordFileComplete((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, (noticeMessage.custom != null) ? Encoding.Default.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "");
				}
				break;
			case 7:
				if (OnPlayRecordFilComplete != null)
				{
					OnPlayRecordFilComplete((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg);
				}
				break;
			case 8:
				if (OnSpeechToText != null)
				{
					OnSpeechToText((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, (noticeMessage.custom != null) ? Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "");
				}
				break;
			case 10:
				if (OnStreamSpeechToText != null)
				{
					OnStreamSpeechToText((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.intArg2, (noticeMessage.custom != null) ? Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "", noticeMessage.strArg);
				}
				break;
			case 5:
			{
				Array.Clear(memberVoice, 0, memberVoice.Length);
				int intArg5 = noticeMessage.intArg1;
				if (noticeMessage.intArg2 == 1)
				{
					for (int j = 0; j < intArg5; j++)
					{
						memberVoice[2 * j] = BitConverter.ToInt32(pollMsg.custom, 2 * j * 4);
						memberVoice[2 * j + 1] = BitConverter.ToInt32(pollMsg.custom, (2 * j + 1) * 4);
					}
					if (OnMemberVoice != null)
					{
						OnMemberVoice(memberVoice, intArg5);
					}
				}
				else
				{
					if (noticeMessage.intArg2 != 3)
					{
						break;
					}
					string[] array8 = pollMsg.strArg.Split('$');
					int num6 = 0;
					for (int k = 0; k < array8.Length / 2; k++)
					{
						string text10 = array8[2 * k];
						int num7 = Convert.ToInt32(array8[2 * k + 1]);
						for (int l = 0; l < num7; l++)
						{
							int num8 = BitConverter.ToInt32(pollMsg.custom, 2 * num6 * 4);
							int num9 = BitConverter.ToInt32(pollMsg.custom, (2 * num6 + 1) * 4);
							num6++;
							if (OnRoomMemberVoice != null)
							{
								OnRoomMemberVoice(text10, num8, num9);
							}
						}
					}
				}
				break;
			}
			case 9:
				if (dRoomName.ContainsKey(noticeMessage.strArg))
				{
					PrintLog("remove offline roomname:" + noticeMessage.strArg);
					dRoomName.Remove(noticeMessage.strArg);
				}
				if (dRoomName.Count == 0)
				{
					lock (lockObj)
					{
					}
					micCount = 0;
					spkCount = 0;
					PrintLog("no rooms, reset miccount spkcount");
				}
				if (OnStatusUpdate != null)
				{
					OnStatusUpdate((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, noticeMessage.intArg2);
				}
				break;
			case 11:
				if (OnRoleChangeComplete != null)
				{
					OnRoleChangeComplete((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, noticeMessage.intArg2, noticeMessage.custom[0]);
				}
				break;
			case 12:
				if (OnEvent != null)
				{
					OnEvent((GCloudVoiceEvent)noticeMessage.intArg1, noticeMessage.strArg);
				}
				break;
			case 13:
				if (OnMuteSwitchState != null)
				{
					OnMuteSwitchState(noticeMessage.intArg1);
				}
				break;
			case 14:
				if (OnReportPlayer != null)
				{
					OnReportPlayer((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg);
				}
				break;
			case 16:
				if (OnSaveRecFileIndex != null)
				{
					OnSaveRecFileIndex((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, noticeMessage.intArg2);
				}
				break;
			case 18:
				if (OnRoomMemberInfo != null)
				{
					OnRoomMemberInfo((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, noticeMessage.intArg2, (noticeMessage.custom != null) ? Encoding.Default.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "");
				}
				break;
			case 19:
			{
				if (OnSpeechTranslate == null)
				{
					break;
				}
				string text = "";
				string text2 = "";
				int num2 = 0;
				if (noticeMessage.custom != null)
				{
					string[] array = Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen).Split('|');
					if (array.Length >= 3)
					{
						num2 = Convert.ToInt32(array[0]);
						text2 = array[1];
						text = array[2];
					}
				}
				OnSpeechTranslate((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, text, text2, num2);
				break;
			}
			case 21:
			{
				if (OnTextToSpeech == null)
				{
					break;
				}
				string text8 = "";
				SpeechLanguageType speechLanguageType5 = SpeechLanguageType.SPEECH_LANGUAGE_ZH;
				if (noticeMessage.custom != null)
				{
					string[] array6 = Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen).Split('|');
					if (array6.Length >= 2)
					{
						speechLanguageType5 = (SpeechLanguageType)Convert.ToInt32(array6[0]);
						text8 = array6[1];
					}
				}
				OnTextToSpeech((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, speechLanguageType5, text8);
				break;
			}
			case 33:
				if (OnTextToStreamSpeech != null)
				{
					OnTextToStreamSpeech((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, noticeMessage.intArg2);
				}
				break;
			case 22:
			{
				if (OnTextTranslate == null)
				{
					break;
				}
				SpeechLanguageType speechLanguageType3 = SpeechLanguageType.SPEECH_LANGUAGE_ZH;
				SpeechLanguageType speechLanguageType4 = SpeechLanguageType.SPEECH_LANGUAGE_ZH;
				string strArg2 = noticeMessage.strArg;
				string text7 = "";
				if (noticeMessage.custom != null)
				{
					string[] array4 = Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen).Split('|');
					if (array4.Length >= 3)
					{
						speechLanguageType3 = (SpeechLanguageType)Convert.ToInt32(array4[0]);
						speechLanguageType4 = (SpeechLanguageType)Convert.ToInt32(array4[1]);
						text7 = array4[2];
					}
				}
				OnTextTranslate((GCloudVoiceCompleteCode)noticeMessage.intArg1, speechLanguageType3, strArg2, speechLanguageType4, text7);
				break;
			}
			case 20:
			{
				if (OnRSTS == null)
				{
					break;
				}
				string text3 = "";
				string text4 = "";
				int num3 = 0;
				SpeechLanguageType speechLanguageType = SpeechLanguageType.SPEECH_LANGUAGE_ZH;
				SpeechLanguageType speechLanguageType2 = SpeechLanguageType.SPEECH_LANGUAGE_ZH;
				if (noticeMessage.custom != null)
				{
					string[] array2 = Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen).Split('|');
					if (array2.Length >= 5)
					{
						speechLanguageType = (SpeechLanguageType)Convert.ToInt32(array2[0]);
						speechLanguageType2 = (SpeechLanguageType)Convert.ToInt32(array2[1]);
						num3 = Convert.ToInt32(array2[2]);
						text4 = array2[3];
						text3 = array2[4];
					}
				}
				OnRSTS((GCloudVoiceCompleteCode)noticeMessage.intArg1, speechLanguageType, speechLanguageType2, noticeMessage.strArg, text3, text4, num3);
				break;
			}
			case 24:
				if (OnQueryUserInfo != null)
				{
					int intArg6 = noticeMessage.intArg1;
					string text11 = ((noticeMessage.custom != null) ? Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "");
					WXMemberInfo wXMemberInfo = Parse2MemberInfo(noticeMessage.strArg);
					OnQueryUserInfo((GCloudVoiceCompleteCode)intArg6, text11, wXMemberInfo);
				}
				break;
			case 23:
				if (OnQueryWXMembers != null)
				{
					int intArg4 = noticeMessage.intArg1;
					WXMemberInfo[] array7 = Parse2MemberInfos(noticeMessage.strArg);
					string text9 = ((noticeMessage.custom != null) ? Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "");
					OnQueryWXMembers((GCloudVoiceCompleteCode)intArg4, text9, array7);
				}
				break;
			case 26:
				if (OnUpdateUserInfo != null)
				{
					int intArg2 = noticeMessage.intArg1;
					int intArg3 = noticeMessage.intArg2;
					string strArg4 = noticeMessage.strArg;
					OnUpdateUserInfo((GCloudVoiceCompleteCode)intArg2, strArg4, intArg3);
				}
				break;
			case 25:
			{
				if (OnWXMemberVoice == null)
				{
					break;
				}
				int intArg = noticeMessage.intArg1;
				string strArg3 = noticeMessage.strArg;
				int[] array5 = new int[intArg * 2];
				Array.Clear(array5, 0, intArg);
				if (noticeMessage.custom != null)
				{
					for (int i = 0; i < intArg; i++)
					{
						array5[2 * i] = BitConverter.ToInt16(noticeMessage.custom, 2 * i);
						array5[2 * i + 1] = 1;
					}
				}
				OnWXMemberVoice(strArg3, array5, intArg);
				break;
			}
			case 27:
				if (OnReportPlayer != null)
				{
					OnReportPlayer((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg);
				}
				break;
			case 30:
				if (OnUpdateMicLevel != null)
				{
					OnUpdateMicLevel(noticeMessage.intArg1);
				}
				break;
			case 28:
				if (OnEnableTranslate != null)
				{
					OnEnableTranslate((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, (RealTimeTranslateType)noticeMessage.intArg2);
				}
				break;
			case 32:
			{
				if (OnRealTimeTranslateText == null)
				{
					break;
				}
				string text5 = "";
				string text6 = "";
				string strArg = noticeMessage.strArg;
				int num4 = 0;
				int num5 = 0;
				if (noticeMessage.custom != null)
				{
					string[] array3 = Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen).Split('|');
					if (array3.Length >= 4)
					{
						num4 = Convert.ToInt32(array3[0]);
						num5 = Convert.ToInt32(array3[1]);
						text6 = array3[2];
						text5 = array3[3];
					}
				}
				OnRealTimeTranslateText(text5, num5, text6, num4, strArg);
				break;
			}
			case 31:
				if (OnEnableMagicVoice != null)
				{
					OnEnableMagicVoice((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, (noticeMessage.custom != null) ? Encoding.UTF8.GetString(noticeMessage.custom, 0, noticeMessage.datalen) : "", Convert.ToBoolean(noticeMessage.intArg2));
				}
				break;
			case 34:
				if (OnEnableRecvMagicVoice != null)
				{
					OnEnableRecvMagicVoice((GCloudVoiceCompleteCode)noticeMessage.intArg1, noticeMessage.strArg, Convert.ToBoolean(noticeMessage.intArg2));
				}
				break;
			}
			return 0;
		}
		}
	}

	public override int Pause()
	{
		PrintLog("GCloudVoice_C# API: _Pause");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_Pause();
		PrintLog("GCloudVoice_C# API: _Pause nRet=" + result);
		return result;
	}

	public override int Resume()
	{
		PrintLog("GCloudVoice_C# API: _Resume");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_Resume();
		PrintLog("GCloudVoice_C# API: _Resume nRet=" + result);
		return result;
	}

	public override int JoinTeamRoom(string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinTeamRoom");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinTeamRoom(_1, _1);
		PrintLog("GCloudVoice_C# API: JoinTeamRoom  nRet=" + result);
		return result;
	}

	public override int JoinRangeRoom(string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinRangeRoom");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinRangeRoom(_1, _1);
		PrintLog("GCloudVoice_C# API: JoinRangeRoom  nRet=" + result);
		return result;
	}

	public override int JoinTeamRoom(string _1, string _1, int _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinTeamRoom mstimeout:" + _1);
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinTeamRoom_Token(_1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: JoinTeamRoom  nRet=" + result);
		return result;
	}

	public override int JoinNationalRoom(string _1, GCloudVoiceRole _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinNationalRoom");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinNationalRoom(_1, (int)_1, _1);
		PrintLog("GCloudVoice_C# API: JoinNationalRoom  nRet=" + result);
		return result;
	}

	public override int ChangeRole(GCloudVoiceRole _1, string _1 = "")
	{
		PrintLog("GCloudVoice_C# API: ChangeRole");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_ChangeRole((int)_1, _1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_ChangeRole  nRet=" + result);
		return result;
	}

	public override int JoinNationalRoom(string _1, string _1, int _1, GCloudVoiceRole _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinNationalRoom");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinNationalRoom_Token(_1, (int)_1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: JoinNationalRoom  nRet=" + result);
		return result;
	}

	public override int QuitRoom(string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: QuitRoom");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_QuitRoom(_1, _1);
		PrintLog("GCloudVoice_C# API: QuitRoom  nRet=" + result);
		return result;
	}

	public override int JoinTeamRoom_Scenes(string _1, string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinTeamRoom_Scenes mstimeout:" + _1);
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinTeamRoom_Scenes(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: JoinTeamRoom_Scenes  nRet=" + result);
		return result;
	}

	public override int JoinRangeRoom_Scenes(string _1, string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinRangeRoom_Scenes mstimeout:" + _1);
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinRangeRoom_Scenes(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: JoinRangeRoom_Scenes  nRet=" + result);
		return result;
	}

	public override int JoinNationalRoom_Scenes(string _1, string _1, GCloudVoiceRole _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinNationalRoom_Scenes");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinNationalRoom_Scenes(_1, _1, (int)_1, _1);
		PrintLog("GCloudVoice_C# API: JoinNationalRoom_Scenes  nRet=" + result);
		return result;
	}

	public override int QuitRoom_Scenes(string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: QuitRoom_Scenes");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_QuitRoom_Scenes(_1, _1);
		PrintLog("GCloudVoice_C# API: QuitRoom_Scenes  nRet=" + result);
		return result;
	}

	public override int OpenMic()
	{
		PrintLog("GCloudVoice_C# API: OpenMic");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_OpenMic();
		PrintLog("GCloudVoice_C# API: OpenMic  nRet=" + result);
		return result;
	}

	public override int CloseMic()
	{
		PrintLog("GCloudVoice_C# API: CloseMic");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_CloseMic();
		PrintLog("GCloudVoice_C# API: CloseMic  nRet=" + result);
		return result;
	}

	public override int OpenSpeaker()
	{
		PrintLog("GCloudVoice_C# API: OpenSpeaker");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_OpenSpeaker();
		PrintLog("GCloudVoice_C# API: OpenSpeaker  nRet=" + result);
		return result;
	}

	public override int CloseSpeaker()
	{
		PrintLog("GCloudVoice_C# API: CloseSpeaker");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_CloseSpeaker();
		PrintLog("GCloudVoice_C# API: CloseSpeaker  nRet=" + result);
		return result;
	}

	public override int EnableRoomMicrophone(string _1, bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableRoomMicrophone");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableRoomMicrophone(_1, _1);
		PrintLog("GCloudVoice_C# API: EnableRoomMicrophone  nRet=" + result);
		return result;
	}

	public override int EnableRoomSpeaker(string _1, bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableRoomSpeaker");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableRoomSpeaker(_1, _1);
		PrintLog("GCloudVoice_C# API: EnableRoomSpeaker  nRet=" + result);
		return result;
	}

	public override int EnableMultiRoom(bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableMultiRoom");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableMultiRoom(_1);
		PrintLog("GCloudVoice_C# API: EnableMultiRoom  nRet=" + result);
		return result;
	}

	public override int UpdateCoordinate(string _1, long _1, long _1, long _1, long _1)
	{
		PrintLog("GCloudVoice_C# API: UpdateCoordinate");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_UpdateCoordinate(_1, _1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: UpdateCoordinate  nRet=" + result);
		return result;
	}

	public override int ApplyMessageKey(int _1)
	{
		PrintLog("GCloudVoice_C# API: ApplyMessageKey");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_ApplyMessageKey(_1);
		PrintLog("GCloudVoice_C# API: ApplyMessageKey  nRet=" + result);
		return result;
	}

	public override int ApplyMessageKey(string _1, int _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: ApplyMessageKey");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_ApplyMessageKey_Token(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: ApplyMessageKey  nRet=" + result);
		return result;
	}

	public override int StartRecording(string _1)
	{
		PrintLog("GCloudVoice_C# API: StartRecording");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_StartRecording(_1, _1: false);
		PrintLog("GCloudVoice_C# API: StartRecording  nRet=" + result);
		return result;
	}

	public override int StopRecording()
	{
		PrintLog("GCloudVoice_C# API: StopRecording");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_StopRecording();
		PrintLog("GCloudVoice_C# API: StopRecording  nRet=" + result);
		return result;
	}

	public override int UploadRecordedFile(string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: UploadRecordedFile");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_UploadRecordedFile(_1, _1, _1: false);
		PrintLog("GCloudVoice_C# API: UploadRecordedFile  nRet=" + result);
		return result;
	}

	public override int DownloadRecordedFile(string _1, string _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: DownloadRecordedFile");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_DownloadRecordedFile(_1, _1, _1, _1: false);
		PrintLog("GCloudVoice_C# API: DownloadRecordedFile  nRet=" + result);
		return result;
	}

	public override int UploadRecordedFile(string _1, int _1, bool _1)
	{
		PrintLog("GCloudVoice_C# API: UploadRecordedFile");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_UploadRecordedFile(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: UploadRecordedFile  nRet=" + result);
		return result;
	}

	public override int DownloadRecordedFile(string _1, string _1, int _1, bool _1)
	{
		PrintLog("GCloudVoice_C# API: DownloadRecordedFile");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_DownloadRecordedFile(_1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: DownloadRecordedFile  nRet=" + result);
		return result;
	}

	public override int PlayRecordedFile(string _1)
	{
		PrintLog("GCloudVoice_C# API: PlayRecordedFile");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_PlayRecordedFile(_1);
		PrintLog("GCloudVoice_C# API: PlayRecordedFile  nRet=" + result);
		return result;
	}

	public override int StopPlayFile()
	{
		PrintLog("GCloudVoice_C# API: StopPlayFile");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_StopPlayFile();
		PrintLog("GCloudVoice_C# API: StopPlayFile  nRet=" + result);
		return result;
	}

	public override int SpeechToText(string _1, int _1 = 0, int _1 = 6000)
	{
		PrintLog("GCloudVoice_C# API: SpeechToText");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SpeechToText(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: SpeechToText  nRet=" + result);
		return result;
	}

	public override int SpeechToText(string _1, string _1, int _1, int _1 = 0, int _1 = 6000)
	{
		PrintLog("GCloudVoice_C# API: SpeechToText");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SpeechToText_Token(_1, _1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: SpeechToText  nRet=" + result);
		return result;
	}

	public override int ForbidMemberVoice(int _1, bool _1, string _1 = "")
	{
		PrintLog("GCloudVoice_C# API: ForbidMemberVoice");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_ForbidMemberVoice(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: ForbidMemberVoice  nRet=" + result);
		return result;
	}

	public override int EnableLog(bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableLog");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableLog(_1);
		bPrintLog = _1;
		PrintLog("GCloudVoice_C# API: EnableLog  nRet=" + result);
		return result;
	}

	public override int SetDataFree(bool _1)
	{
		PrintLog("GCloudVoice_C# API: SetDataFree");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetDataFree(_1);
		PrintLog("GCloudVoice_C# API: SetDataFree  nRet=" + result);
		return result;
	}

	public override int GetMicLevel()
	{
		PrintLog("GCloudVoice_C# API: GetMicLevel");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_GetMicLevel(_1: true);
		PrintLog("GCloudVoice_C# API: GetMicLevel  nRet=" + result);
		return result;
	}

	public override int GetMicLevel(bool _1)
	{
		PrintLog("GCloudVoice_C# API: GetMicLevel");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_GetMicLevel(_1);
		PrintLog("GCloudVoice_C# API: GetMicLevel  nRet=" + result);
		return result;
	}

	public override int GetSpeakerLevel()
	{
		PrintLog("GCloudVoice_C# API: GetSpeakerLevel");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_GetSpeakerLevel();
		PrintLog("GCloudVoice_C# API: GetSpeakerLevel  nRet=" + result);
		return result;
	}

	public override int SetSpeakerVolume(int _1)
	{
		PrintLog("GCloudVoice_C# API: SetSpeakerVolume");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetSpeakerVolume(_1);
		PrintLog("GCloudVoice_C# API: SetSpeakerVolume  nRet=" + result);
		return result;
	}

	public override int TestMic()
	{
		PrintLog("GCloudVoice_C# API: TestMic");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_TestMic();
		PrintLog("GCloudVoice_C# API: TestMic  nRet=" + result);
		return result;
	}

	public override int GetFileParam(string _1, int[] _1, float[] _1)
	{
		PrintLog("GCloudVoice_C# API: GetFileParam");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_GetFileParam(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: GetFileParam  nRet=" + result);
		return result;
	}

	public override int invoke(uint _1, uint _1, uint _1, uint[] _1)
	{
		PrintLog("GCloudVoice_C# API: invoke");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_invoke(_1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: invoke  nRet=" + result);
		return result;
	}

	public override int EnableSpeakerOn(bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableSpeakerOn");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableSpeakerOn(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_EnableSpeakerOn  nRet=" + result);
		return result;
	}

	public override int SetMicVolume(int _1)
	{
		PrintLog("GCloudVoice_C# API: SetMicVol");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetMicVol(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_SetMicVol  nRet=" + result);
		return result;
	}

	public override int SetVoiceEffects(SoundEffects _1)
	{
		PrintLog("GCloudVoice_C# API: SetVoiceEffects");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetVoiceEffects((int)_1);
		PrintLog("GCloudVoice_C# API: SetVoiceEffects  nRet=" + result);
		return result;
	}

	public override int IsSpeaking()
	{
		if (!bInit)
		{
			return 0;
		}
		return GCloudVoice_IsSpeaking();
	}

	public override int EnableReverb(bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableReverb");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableReverb(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_EnableReverb  nRet=" + result);
		return result;
	}

	public override IntPtr GetExtensionPluginContext()
	{
		return GCloudVoice_GetInstance();
	}

	public override int SetReverbMode(int _1)
	{
		PrintLog("GCloudVoice_C# API: SetReverbMode");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetReverbMode(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_SetReverbMode  nRet=" + result);
		return result;
	}

	public override int GetVoiceIdentify()
	{
		PrintLog("GCloudVoice_C# API: GetVoiceIdentify");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_GetVoiceIdentify();
		PrintLog("GCloudVoice_C# API: GCloudVoice_GetVoiceIdentify nRet = " + result);
		return result;
	}

	public override int SetBGMPath(string _1)
	{
		PrintLog("GCloudVoice_C# API: SetBGMPath");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetBGMPath(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_SetBGMPath nRet = " + result);
		return result;
	}

	public override int StartBGMPlay()
	{
		PrintLog("GCloudVoice_C# API: StartBGMPlay");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_StartBGMPlay();
		PrintLog("GCloudVoice_C# API: GCloudVoice_StartBGMPlay nRet = " + result);
		return result;
	}

	public override int StopBGMPlay()
	{
		PrintLog("GCloudVoice_C# API: StopBGMPlay");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_StopBGMPlay();
		PrintLog("GCloudVoice_C# API: GCloudVoice_StopBGMPlay nRet = " + result);
		return result;
	}

	public override int PauseBGMPlay()
	{
		PrintLog("GCloudVoice_C# API: PauseBGMPlay");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_PauseBGMPlay();
		PrintLog("GCloudVoice_C# API: GCloudVoice_PauseBGMPlay nRet = " + result);
		return result;
	}

	public override int ResumeBGMPlay()
	{
		PrintLog("GCloudVoice_C# API: ResumeBGMPlay");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_ResumeBGMPlay();
		PrintLog("GCloudVoice_C# API: GCloudVoice_ResumeBGMPlay nRet = " + result);
		return result;
	}

	public override int SetBGMVol(int _1)
	{
		PrintLog("GCloudVoice_C# API: SetBGMVol");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetBGMVol(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_SetBGMVol nRet = " + result);
		return result;
	}

	public override int GetBGMPlayState()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_GetBGMPlayState();
	}

	public override int EnableNativeBGMPlay(bool _1)
	{
		PrintLog("GCloudVoice_C# API: GetVoiceIdentify");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableNativeBGMPlay(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_EnableNativeBGMPlay nRet = " + result);
		return result;
	}

	public override int SetBitRate(int _1)
	{
		PrintLog("GCloudVoice_C# API: SetBitRate");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetBitRate(_1);
		PrintLog("GCloudVoice_C# API: GCloudVoice_SetBitRate nRet = " + result);
		return result;
	}

	public override int getAudioDeviceConnectionState()
	{
		PrintLog("GCloudVoice_C# API: getAudioDeviceConnectionState");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_GetAudioDeviceConnectionState();
		PrintLog("GCloudVoice_C# API: getAudioDeviceConnectionState  nRet=" + result);
		return result;
	}

	public override void EnableBluetoothSCO(bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableBluetoothSCO");
		if (bInit)
		{
			GCloudVoice_EnableBluetoothSCO(_1);
		}
	}

	public override int CheckDeviceMuteState()
	{
		PrintLog("GCloudVoice_C# API: CheckDeviceMuteState");
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_CheckDeviceMuteState();
	}

	public override int SetAudience(int[] _1, string _1 = "")
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SetAudience(_1, _1.Length, _1);
	}

	public override int GetMicState()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_GetMicState();
	}

	public override int GetSpeakerState()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_GetSpeakerState();
	}

	public override int GetMuteResult()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_GetMuteResult();
	}

	public override int JoinTeamRoom_Token(string _1, string _1, int _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinTeamRoom_Token mstimeout:" + _1);
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinTeamRoom_Token(_1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: JoinTeamRoom_Token  nRet=" + result);
		return result;
	}

	public override int JoinNationalRoom_Token(string _1, string _1, int _1, GCloudVoiceRole _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: JoinNationalRoom_Token");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_JoinNationalRoom_Token(_1, (int)_1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: JoinNationalRoom_Token  nRet=" + result);
		return result;
	}

	public override int ApplyMessageKey_Token(string _1, int _1, int _1)
	{
		PrintLog("GCloudVoice_C# API: ApplyMessageKey_Token");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_ApplyMessageKey_Token(_1, _1, _1);
		PrintLog("GCloudVoice_C# API: ApplyMessageKey_Token  nRet=" + result);
		return result;
	}

	public override int SpeechToText_Token(string _1, string _1, int _1, int _1 = 0, int _1 = 6000)
	{
		PrintLog("GCloudVoice_C# API: SpeechToText_Token");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SpeechToText_Token(_1, _1, _1, _1, _1);
		PrintLog("GCloudVoice_C# API: SpeechToText_Token  nRet=" + result);
		return result;
	}

	public override int SetReportBufferTime(int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		GCloudVoice_SetReportBufferTime(_1);
		return 0;
	}

	public override int SetReportedPlayerInfo(string[] _1, int[] _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SetReportedPlayerInfo(_1, _1, _1);
	}

	public override int ReportPlayer(string[] _1, int _1, string _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_ReportPlayer(_1, _1, _1);
	}

	public override int GetRoomMembers(string _1, RoomMembers[] _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		if (_1 == null || _1 == -1)
		{
			return GCloudVoice_GetRoomMembers(_1, null, -1);
		}
		int num = GCloudVoice_GetRoomMembers(_1, membersBuf, membersBufLen);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		num2 = BitConverter.ToInt32(membersBuf, num3);
		num3 += 4;
		for (int i = 0; i < num && i < _1; i++)
		{
			if (num3 >= membersBufLen)
			{
				break;
			}
			if (num3 > num2)
			{
				break;
			}
			_1[i].memberid = BitConverter.ToInt32(membersBuf, num3);
			num3 += 4;
			num4 = BitConverter.ToInt32(membersBuf, num3);
			num3 += 4;
			_1[i].openid = Encoding.Default.GetString(membersBuf, num3, num4);
			num3 += num4;
		}
		return num;
	}

	public override int EnableCivilVoice(bool _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_EnableCivilVoice(_1);
	}

	public override int StartSaveVoice()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_StartSaveVoice();
	}

	public override int StopSaveVoice()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_StopSaveVoice();
	}

	public override int SetRecSaveTs(int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SetRecSaveTs(_1);
	}

	public override int SetPlayFileIndex(string _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SetPlayFileIndex(_1, _1);
	}

	public override int StartPlaySaveVoiceTs(int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_StartPlaySaveVoiceTs(_1);
	}

	public override int StopPlaySaveVoice()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_StopPlaySaveVoice();
	}

	public override int DelAllSaveVoiceFile(string _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_DelAllSaveVoiceFile(_1, _1);
	}

	public override int SpeechTranslate(string _1, SpeechLanguageType _1, SpeechLanguageType _1, SpeechTranslateType _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SpeechTranslate(_1, (int)_1, (int)_1, (int)_1, _1);
	}

	public override int TextToSpeech(string _1, SpeechLanguageType _1, STTVoiceType _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_TextToSpeech(_1, (int)_1, (int)_1, _1);
	}

	public override int TextTranslate(string _1, SpeechLanguageType _1, SpeechLanguageType _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_TextTranslate(_1, (int)_1, (int)_1, _1);
	}

	public override int RSTSStartRecording(SpeechLanguageType _1, SpeechLanguageType[] _1, int _1, SpeechTranslateType _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		int[] array = Array.ConvertAll(_1, (SpeechLanguageType result) => (int)result);
		return GCloudVoice_RSTSStartRecording((int)_1, array, _1, (int)_1, _1);
	}

	public override int RSTSStopRecording()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_RSTSStopRecording();
	}

	public override int EnableTranslate(string _1, bool _1, SpeechLanguageType _1, RealTimeTranslateType _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_EnableTranslate(_1, _1, (int)_1, (int)_1);
	}

	public override int EnableWXMiniApp(string _1, bool _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_EnableWXMiniApp(_1, _1);
	}

	public override int UpdateSelfInfo(string _1, string _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_UpdateSelfInfo(_1, _1);
	}

	public override int QueryWXMembers(string _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_QueryWXMembers(_1);
	}

	public override int QueryUserInfo(string _1, int _1, string _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_QueryUserInfo(_1, _1, _1);
	}

	public string ToBase64String(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return "";
		}
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(_1));
	}

	public string UnBase64String(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return "";
		}
		byte[] bytes = Convert.FromBase64String(_1);
		return Encoding.UTF8.GetString(bytes);
	}

	public WXMemberInfo[] Parse2MemberInfos(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		string[] array = _1.Split('$');
		int num = array.Length / 3;
		WXMemberInfo[] array2 = new WXMemberInfo[num];
		for (int i = 0; i < num; i++)
		{
			WXMemberInfo wXMemberInfo = new WXMemberInfo();
			wXMemberInfo.memberID = Convert.ToInt32(UnBase64String(array[3 * i]));
			wXMemberInfo.openID = UnBase64String(array[3 * i + 1]);
			wXMemberInfo.info = UnBase64String(array[3 * i + 2]);
			array2[i] = wXMemberInfo;
		}
		return array2;
	}

	public WXMemberInfo Parse2MemberInfo(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		string[] array = _1.Split('$');
		return new WXMemberInfo
		{
			memberID = Convert.ToInt32(UnBase64String(array[0])),
			openID = UnBase64String(array[1]),
			info = UnBase64String(array[2])
		};
	}

	public override int SetCivilBinPath(string _1)
	{
		PrintLog("GCloudVoice_C# API: SetCivilBinPath");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_SetCivilBinPath(_1);
		PrintLog("GCloudVoice_C# API: SetCivilBinPath nRet = " + result);
		return result;
	}

	public override int SetPlayerVolume(string _1, uint _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SetPlayerVolume(_1, _1);
	}

	public override int GetPlayerVolume(string _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_GetPlayerVolume(_1);
	}

	public override int EnableKeyWordsDetect(bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableKeyWordsDetect");
		if (!bInit)
		{
			return 4105;
		}
		int result = GCloudVoice_EnableKeyWordsDetect(_1);
		Debug.Log("GCloudVoice_C# API: EnableKeyWordsDetect nRet = " + result);
		return result;
	}

	public override int EnableMagicVoice(string _1, string _1, bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableMagicVoice");
		if (!bInit)
		{
			return 4105;
		}
		if (string.IsNullOrEmpty(_1) || string.IsNullOrEmpty(_1))
		{
			PrintLog("The parameter roomName or magicType is Null or empty.");
			return 4097;
		}
		int num = GCloudVoice_EnableMagicVoice(_1, _1, _1);
		PrintLog($"EnableMagicVoice roomName: {_1} enable: {_1} magicType: {_1} ret: {num}");
		return num;
	}

	public override int EnableRecvMagicVoice(string _1, bool _1)
	{
		PrintLog("GCloudVoice_C# API: EnableRecvMagicVoice");
		if (!bInit)
		{
			return 4105;
		}
		if (string.IsNullOrEmpty(_1))
		{
			PrintLog("The parameter roomName or magicType is Null or empty.");
			return 4097;
		}
		int num = GCloudVoice_EnableRecvMagicVoice(_1, _1);
		PrintLog($"EnableRecvMagicVoice roomName: {_1} enable: {_1}ret: {num}");
		return num;
	}

	public override int SetReporterInfoForAbord(int[] _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_SetReporterInfoForAbord(_1, _1);
	}

	public override int TextToStreamSpeechStart(string _1, string _1, int _1)
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_TextToStreamSpeechStart(_1, _1, _1);
	}

	public override int TextToStreamSpeechStop()
	{
		if (!bInit)
		{
			return 4105;
		}
		return GCloudVoice_TextToStreamSpeechStop();
	}

	public override int OpenMic_Count()
	{
		lock (lockObj)
		{
		}
		int num = 0;
		num = OpenMic();
		if (num == 0)
		{
			micCount++;
		}
		PrintLog("OpenMic_Count=" + micCount + "ret=" + num);
		return num;
	}

	public override int CloseMic_Count(bool _1 = false)
	{
		lock (lockObj)
		{
		}
		int result = 0;
		if (_1)
		{
			micCount = 0;
			result = CloseMic();
			PrintLog("force CloseMic_Count=" + micCount + "ret=" + result);
		}
		else
		{
			micCount--;
			if (micCount <= 0)
			{
				micCount = 0;
				result = CloseMic();
			}
			PrintLog("CloseMic_Count=" + micCount + "ret=" + result);
		}
		return result;
	}

	public override int OpenSpeaker_Count()
	{
		lock (lockObj)
		{
		}
		int num = 0;
		num = OpenSpeaker();
		if (num == 0)
		{
			spkCount++;
		}
		PrintLog("OpenSpeaker_Count=" + spkCount + "ret=" + num);
		return num;
	}

	public override int CloseSpeaker_Count(bool _1 = false)
	{
		lock (lockObj)
		{
		}
		int result = 0;
		if (_1)
		{
			spkCount = 0;
			result = CloseSpeaker();
			PrintLog("force CloseSpeaker_Count=" + spkCount + "ret=" + result);
		}
		else
		{
			spkCount--;
			if (spkCount <= 0)
			{
				spkCount = 0;
				result = CloseSpeaker();
			}
			PrintLog("CloseSpeaker_Count=" + spkCount + "ret=" + result);
		}
		return result;
	}
}

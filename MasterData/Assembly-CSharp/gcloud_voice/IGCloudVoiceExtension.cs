using System;

namespace gcloud_voice;

public abstract class IGCloudVoiceExtension : IGCloudVoiceNotify
{
	public abstract int JoinTeamRoom_Scenes(string _1, string _1, int _1);

	public abstract int JoinRangeRoom_Scenes(string _1, string _1, int _1);

	public abstract int JoinNationalRoom_Scenes(string _1, string _1, GCloudVoiceRole _1, int _1);

	public abstract int QuitRoom_Scenes(string _1, int _1);

	public abstract int EnableMultiRoom(bool _1);

	public abstract int EnableRoomMicrophone(string _1, bool _1);

	public abstract int EnableRoomSpeaker(string _1, bool _1);

	public abstract int SetBGMPath(string _1);

	public abstract int EnableNativeBGMPlay(bool _1);

	public abstract int StartBGMPlay();

	public abstract int SetBGMVol(int _1);

	public abstract int PauseBGMPlay();

	public abstract int ResumeBGMPlay();

	public abstract int GetBGMPlayState();

	public abstract int StopBGMPlay();

	public abstract int JoinTeamRoom_Token(string _1, string _1, int _1, int _1);

	public abstract int JoinNationalRoom_Token(string _1, string _1, int _1, GCloudVoiceRole _1, int _1);

	public abstract int ApplyMessageKey_Token(string _1, int _1, int _1);

	public abstract int SpeechToText_Token(string _1, string _1, int _1, int _1 = 0, int _1 = 6000);

	public abstract int EnableSpeakerOn(bool _1);

	public abstract int SetMicVolume(int _1);

	public abstract int SetSpeakerVolume(int _1);

	public abstract int GetMicLevel();

	public abstract int GetMicLevel(bool _1);

	public abstract int GetSpeakerLevel();

	public abstract int GetMicState();

	public abstract int GetSpeakerState();

	public abstract int TestMic();

	public abstract int IsSpeaking();

	public abstract void EnableBluetoothSCO(bool _1);

	public abstract int getAudioDeviceConnectionState();

	public abstract int CheckDeviceMuteState();

	public abstract int GetMuteResult();

	public abstract int SetVoiceEffects(SoundEffects _1);

	public abstract int EnableReverb(bool _1);

	public abstract int SetReverbMode(int _1);

	public abstract int GetVoiceIdentify();

	public abstract int SetServerInfo(string _1, string _1 = "");

	public abstract int SetBitRate(int _1);

	public abstract int SetDataFree(bool _1);

	public abstract int EnableLog(bool _1);

	public abstract int SetAudience(int[] _1, string _1 = "");

	public abstract int ForbidMemberVoice(int _1, bool _1, string _1 = "");

	public abstract int UploadRecordedFile(string _1, int _1, bool _1);

	public abstract int DownloadRecordedFile(string _1, string _1, int _1, bool _1);

	public abstract int GetFileParam(string _1, int[] _1, float[] _1);

	public abstract int SetReportBufferTime(int _1);

	public abstract int SetReportedPlayerInfo(string[] _1, int[] _1, int _1);

	public abstract int ReportPlayer(string[] _1, int _1, string _1);

	public abstract int GetRoomMembers(string _1, RoomMembers[] _1, int _1);

	public abstract int SpeechTranslate(string _1, SpeechLanguageType _1, SpeechLanguageType _1, SpeechTranslateType _1, int _1 = 10000);

	public abstract int TextToSpeech(string _1, SpeechLanguageType _1, STTVoiceType _1, int _1 = 10000);

	public abstract int TextTranslate(string _1, SpeechLanguageType _1, SpeechLanguageType _1, int _1 = 10000);

	public abstract int RSTSStartRecording(SpeechLanguageType _1, SpeechLanguageType[] _1, int _1, SpeechTranslateType _1, int _1 = 5000);

	public abstract int RSTSStopRecording();

	public abstract int EnableTranslate(string _1, bool _1, SpeechLanguageType _1, RealTimeTranslateType _1);

	public abstract int TextToStreamSpeechStart(string _1, string _1, int _1 = 10000);

	public abstract int TextToStreamSpeechStop();

	public abstract IntPtr GetExtensionPluginContext();

	public abstract int invoke(uint _1, uint _1, uint _1, uint[] _1);

	public abstract int StartSaveVoice();

	public abstract int StopSaveVoice();

	public abstract int SetRecSaveTs(int _1);

	public abstract int SetPlayFileIndex(string _1, int _1);

	public abstract int StartPlaySaveVoiceTs(int _1);

	public abstract int StopPlaySaveVoice();

	public abstract int DelAllSaveVoiceFile(string _1, int _1);

	public abstract int EnableCivilVoice(bool _1);

	public abstract int EnableWXMiniApp(string _1, bool _1);

	public abstract int QueryWXMembers(string _1);

	public abstract int QueryUserInfo(string _1, int _1, string _1);

	public abstract int UpdateSelfInfo(string _1, string _1);

	public abstract int SetCivilBinPath(string _1);

	public abstract int SetPlayerVolume(string _1, uint _1);

	public abstract int GetPlayerVolume(string _1);

	public abstract int EnableKeyWordsDetect(bool _1);

	public abstract int EnableMagicVoice(string _1, string _1, bool _1);

	public abstract int EnableRecvMagicVoice(string _1, bool _1);

	public abstract int SetReporterInfoForAbord(int[] _1, int _1);

	public abstract int OpenMic_Count();

	public abstract int CloseMic_Count(bool _1 = false);

	public abstract int OpenSpeaker_Count();

	public abstract int CloseSpeaker_Count(bool _1 = false);
}

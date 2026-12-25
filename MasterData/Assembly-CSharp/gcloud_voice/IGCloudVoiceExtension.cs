using System;

namespace gcloud_voice;

public abstract class IGCloudVoiceExtension : IGCloudVoiceNotify
{
	public abstract int JoinTeamRoom_Scenes(string p1, string p2, int p3);

	public abstract int JoinRangeRoom_Scenes(string p1, string p2, int p3);

	public abstract int JoinNationalRoom_Scenes(string p1, string p2, GCloudVoiceRole p3, int p4);

	public abstract int QuitRoom_Scenes(string p1, int p2);

	public abstract int EnableMultiRoom(bool p1);

	public abstract int EnableRoomMicrophone(string p1, bool p2);

	public abstract int EnableRoomSpeaker(string p1, bool p2);

	public abstract int SetBGMPath(string p1);

	public abstract int EnableNativeBGMPlay(bool p1);

	public abstract int StartBGMPlay();

	public abstract int SetBGMVol(int p1);

	public abstract int PauseBGMPlay();

	public abstract int ResumeBGMPlay();

	public abstract int GetBGMPlayState();

	public abstract int StopBGMPlay();

	public abstract int JoinTeamRoom_Token(string p1, string p2, int p3, int p4);

	public abstract int JoinNationalRoom_Token(string p1, string p2, int p3, GCloudVoiceRole p4, int p5);

	public abstract int ApplyMessageKey_Token(string p1, int p2, int p3);

	public abstract int SpeechToText_Token(string p1, string p2, int p3, int p4 = 0, int p5 = 6000);

	public abstract int EnableSpeakerOn(bool p1);

	public abstract int SetMicVolume(int p1);

	public abstract int SetSpeakerVolume(int p1);

	public abstract int GetMicLevel();

	public abstract int GetMicLevel(bool p1);

	public abstract int GetSpeakerLevel();

	public abstract int GetMicState();

	public abstract int GetSpeakerState();

	public abstract int TestMic();

	public abstract int IsSpeaking();

	public abstract void EnableBluetoothSCO(bool p1);

	public abstract int getAudioDeviceConnectionState();

	public abstract int CheckDeviceMuteState();

	public abstract int GetMuteResult();

	public abstract int SetVoiceEffects(SoundEffects p1);

	public abstract int EnableReverb(bool p1);

	public abstract int SetReverbMode(int p1);

	public abstract int GetVoiceIdentify();

	public abstract int SetServerInfo(string p1, string p2 = "");

	public abstract int SetBitRate(int p1);

	public abstract int SetDataFree(bool p1);

	public abstract int EnableLog(bool p1);

	public abstract int SetAudience(int[] p1, string p2 = "");

	public abstract int ForbidMemberVoice(int p1, bool p2, string p3 = "");

	public abstract int UploadRecordedFile(string p1, int p2, bool p3);

	public abstract int DownloadRecordedFile(string p1, string p2, int p3, bool p4);

	public abstract int GetFileParam(string p1, int[] p2, float[] p3);

	public abstract int SetReportBufferTime(int p1);

	public abstract int SetReportedPlayerInfo(string[] p1, int[] p2, int p3);

	public abstract int ReportPlayer(string[] p1, int p2, string p3);

	public abstract int GetRoomMembers(string p1, RoomMembers[] p2, int p3);

	public abstract int SpeechTranslate(string p1, SpeechLanguageType p2, SpeechLanguageType p3, SpeechTranslateType p4, int p5 = 10000);

	public abstract int TextToSpeech(string p1, SpeechLanguageType p2, STTVoiceType p3, int p4 = 10000);

	public abstract int TextTranslate(string p1, SpeechLanguageType p2, SpeechLanguageType p3, int p4 = 10000);

	public abstract int RSTSStartRecording(SpeechLanguageType p1, SpeechLanguageType[] p2, int p3, SpeechTranslateType p4, int p5 = 5000);

	public abstract int RSTSStopRecording();

	public abstract int EnableTranslate(string p1, bool p2, SpeechLanguageType p3, RealTimeTranslateType p4);

	public abstract int TextToStreamSpeechStart(string p1, string p2, int p3 = 10000);

	public abstract int TextToStreamSpeechStop();

	public abstract IntPtr GetExtensionPluginContext();

	public abstract int invoke(uint p1, uint p2, uint p3, uint[] p4);

	public abstract int StartSaveVoice();

	public abstract int StopSaveVoice();

	public abstract int SetRecSaveTs(int p1);

	public abstract int SetPlayFileIndex(string p1, int p2);

	public abstract int StartPlaySaveVoiceTs(int p1);

	public abstract int StopPlaySaveVoice();

	public abstract int DelAllSaveVoiceFile(string p1, int p2);

	public abstract int EnableCivilVoice(bool p1);

	public abstract int EnableWXMiniApp(string p1, bool p2);

	public abstract int QueryWXMembers(string p1);

	public abstract int QueryUserInfo(string p1, int p2, string p3);

	public abstract int UpdateSelfInfo(string p1, string p2);

	public abstract int SetCivilBinPath(string p1);

	public abstract int SetPlayerVolume(string p1, uint p2);

	public abstract int GetPlayerVolume(string p1);

	public abstract int EnableKeyWordsDetect(bool p1);

	public abstract int EnableMagicVoice(string p1, string p2, bool p3);

	public abstract int EnableRecvMagicVoice(string p1, bool p2);

	public abstract int SetReporterInfoForAbord(int[] p1, int p2);

	public abstract int OpenMic_Count();

	public abstract int CloseMic_Count(bool p1 = false);

	public abstract int OpenSpeaker_Count();

	public abstract int CloseSpeaker_Count(bool p1 = false);
}

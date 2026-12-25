using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using UnityEngine;
using gcloud_voice;

namespace BlackJack.ProjectU.SDK;

public class GVoiceProxy : MonoSingleton<GVoiceProxy>
{
	public enum E_STATE
	{
		E_NONE,
		E_INIT,
		E_APPLYKEY
	}

	private E_STATE meState;

	private IGCloudVoice mVoiceEngine;

	private string mRecordpath = "";

	private string mDownloadpath = "";

	private readonly string mAppId = "790172542";

	private readonly string mAppKey = "158824318ce47956dee6b327e72f2b7d";

	public event IGCloudVoiceNotify.ApplyMessageKeyCompleteHandler OnApplyMessageKeyCompleteEvent;

	public event IGCloudVoiceNotify.UploadReccordFileCompleteHandler OnUploadReccordFileCompleteEvent;

	public event IGCloudVoiceNotify.DownloadRecordFileCompleteHandler OnDownloadRecordFileCompleteEvent;

	public event IGCloudVoiceNotify.PlayRecordFilCompleteHandler OnPlayRecordFileCompleteEvent;

	public event IGCloudVoiceNotify.StreamSpeechToTextHandler OnStreamSpeechToTextEvent;

	protected override void Init()
	{
		mRecordpath = Application.dataPath + "/VoiceRecordFile.data";
		mDownloadpath = Application.dataPath + "/VoiceDownloadFile.data";
		base.Init();
	}

	protected override void UnInit()
	{
		if (meState != E_STATE.E_NONE)
		{
			mVoiceEngine.OnApplyMessageKeyComplete -= ApplyMessageKeyCompleteEventHandler;
			mVoiceEngine.OnUploadReccordFileComplete -= UploadReccordFileCompleteEventHandler;
			mVoiceEngine.OnDownloadRecordFileComplete -= DownloadRecordFileCompleteEventHandler;
			mVoiceEngine.OnPlayRecordFilComplete -= PlayRecordFileCompleteEventHandler;
			mVoiceEngine.OnStreamSpeechToText -= StreamSpeechToTextEventHandler;
		}
		base.UnInit();
	}

	private void Update()
	{
		if (mVoiceEngine != null)
		{
			Poll();
		}
	}

	private void OnApplicationPause(bool p1)
	{
		if (mVoiceEngine != null)
		{
			if (p1)
			{
				Pause();
			}
			else
			{
				Resume();
			}
		}
	}

	public void InitGVoice(string p1)
	{
		if (meState != E_STATE.E_NONE)
		{
			return;
		}
		mVoiceEngine = IGCloudVoice.GCloudVoice.GetEngine();
		mVoiceEngine.SetAppInfo(mAppId, mAppKey, p1);
		int num = mVoiceEngine.Init();
		if (num != 0)
		{
			Debug.Log("[GVoiceProxy] Init: " + num);
			return;
		}
		num = mVoiceEngine.SetMode(GCloudVoiceMode.RSTT);
		if (num != 0)
		{
			Debug.Log("[GVoiceProxy] SetMode: " + num);
			return;
		}
		mVoiceEngine.OnApplyMessageKeyComplete += ApplyMessageKeyCompleteEventHandler;
		mVoiceEngine.OnUploadReccordFileComplete += UploadReccordFileCompleteEventHandler;
		mVoiceEngine.OnDownloadRecordFileComplete += DownloadRecordFileCompleteEventHandler;
		mVoiceEngine.OnPlayRecordFilComplete += PlayRecordFileCompleteEventHandler;
		mVoiceEngine.OnStreamSpeechToText += StreamSpeechToTextEventHandler;
		meState = E_STATE.E_INIT;
	}

	public void Poll()
	{
		mVoiceEngine.Poll();
	}

	public int Pause()
	{
		return mVoiceEngine.Pause();
	}

	public int Resume()
	{
		return mVoiceEngine.Resume();
	}

	public int ApplyMessageKey()
	{
		return mVoiceEngine.ApplyMessageKey(18000);
	}

	public int Record(bool p1)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			if (p1)
			{
				return mVoiceEngine.StartRecording(mRecordpath);
			}
			return mVoiceEngine.StopRecording();
		}
		return 12291;
	}

	public int Play(bool p1, int p2 = 0)
	{
		return StartPlay(mDownloadpath, p1, p2);
	}

	public int StartPlay(string p1, bool p2, int p3 = 0)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			if (p2)
			{
				int num = mVoiceEngine.PlayRecordedFile(mDownloadpath);
				if (num == 0)
				{
					Singleton<SDKProxy>.Instance.Event("voiceplay", EventString(p3));
				}
				return num;
			}
			return mVoiceEngine.StopPlayFile();
		}
		return 12291;
	}

	public int Upload(int p1 = 0)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			int num = mVoiceEngine.UploadRecordedFile(mRecordpath, 18000);
			if (num == 0)
			{
				Singleton<SDKProxy>.Instance.Event("voicesent", EventString(p1));
			}
			return num;
		}
		return 12291;
	}

	public int Download(string p1)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			return mVoiceEngine.DownloadRecordedFile(p1, mDownloadpath, 18000);
		}
		return 12291;
	}

	public int Translate(string p1)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			Debug.Log("[GVoiceProxy] Translate: " + p1);
			return mVoiceEngine.SpeechToText(p1);
		}
		return 12291;
	}

	public int TestMic()
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			Debug.Log("[GVoiceProxy] TestMic");
			return mVoiceEngine.TestMic();
		}
		return 12291;
	}

	private string EventString(int p1)
	{
		JsonData jsonData = new JsonData();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int bornChannelId = LoginUITask.GetCurrentSelectServerInfo().m_bornChannelId;
		jsonData["RoleId"] = projectUPlayerContext.GamePlayer._0024qkD();
		jsonData["ServerId"] = bornChannelId.ToString();
		jsonData["chlid"] = p1.ToString();
		return jsonData.ToJson();
	}

	private void ApplyMessageKeyCompleteEventHandler(GCloudVoiceCompleteCode p1)
	{
		Debug.Log("[GVoiceProxy] ApplyMessageKeyCompleteEventHandler: " + p1);
		if (p1 == GCloudVoiceCompleteCode.GV_ON_MESSAGE_KEY_APPLIED_SUCC)
		{
			meState = E_STATE.E_APPLYKEY;
		}
		if (OnApplyMessageKeyCompleteEvent != null)
		{
			OnApplyMessageKeyCompleteEvent(p1);
		}
	}

	private void UploadReccordFileCompleteEventHandler(GCloudVoiceCompleteCode p1, string p2, string p3)
	{
		Debug.Log($"[GVoiceProxy] UploadReccordFileCompleteEventHandler: {p1}  {p2}  {p3}");
		if (OnUploadReccordFileCompleteEvent != null)
		{
			OnUploadReccordFileCompleteEvent(p1, p2, p3);
		}
	}

	private void DownloadRecordFileCompleteEventHandler(GCloudVoiceCompleteCode p1, string p2, string p3)
	{
		Debug.Log($"[GVoiceProxy] DownloadRecordFileCompleteEventHandler: {p1}  {p2}  {p3}");
		if (OnDownloadRecordFileCompleteEvent != null)
		{
			OnDownloadRecordFileCompleteEvent(p1, p2, p3);
		}
	}

	private void PlayRecordFileCompleteEventHandler(GCloudVoiceCompleteCode p1, string p2)
	{
		Debug.Log($"[GVoiceProxy] PlayRecordFileCompleteEventHandler: {p1}  {p2}");
		if (OnPlayRecordFileCompleteEvent != null)
		{
			OnPlayRecordFileCompleteEvent(p1, p2);
		}
	}

	private void StreamSpeechToTextEventHandler(GCloudVoiceCompleteCode p1, int p2, string p3, string p4)
	{
		Debug.Log($"[GVoiceProxy] SpeechToTextEventHandler: {p1}  {p4}  {p3}");
		if (OnStreamSpeechToTextEvent != null)
		{
			OnStreamSpeechToTextEvent(p1, p2, p3, p4);
		}
	}
}

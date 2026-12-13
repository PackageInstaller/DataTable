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
		mRecordpath = Application.persistentDataPath + "/VoiceRecordFile.data";
		mDownloadpath = Application.persistentDataPath + "/VoiceDownloadFile.data";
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

	private void OnApplicationPause(bool _1)
	{
		if (mVoiceEngine != null)
		{
			if (_1)
			{
				Pause();
			}
			else
			{
				Resume();
			}
		}
	}

	public void InitGVoice(string _1)
	{
		if (meState != E_STATE.E_NONE)
		{
			return;
		}
		mVoiceEngine = IGCloudVoice.GCloudVoice.GetEngine();
		mVoiceEngine.SetAppInfo(mAppId, mAppKey, _1);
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

	public int Record(bool _1)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			if (_1)
			{
				return mVoiceEngine.StartRecording(mRecordpath);
			}
			return mVoiceEngine.StopRecording();
		}
		return 12291;
	}

	public int Play(bool _1, int _1 = 0)
	{
		return StartPlay(mDownloadpath, _1, _1);
	}

	public int StartPlay(string _1, bool _1, int _1 = 0)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			if (_1)
			{
				int num = mVoiceEngine.PlayRecordedFile(mDownloadpath);
				if (num == 0)
				{
					Singleton<SDKProxy>.Instance.Event("voiceplay", EventString(_1));
				}
				return num;
			}
			return mVoiceEngine.StopPlayFile();
		}
		return 12291;
	}

	public int Upload(int _1 = 0)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			int num = mVoiceEngine.UploadRecordedFile(mRecordpath, 18000);
			if (num == 0)
			{
				Singleton<SDKProxy>.Instance.Event("voicesent", EventString(_1));
			}
			return num;
		}
		return 12291;
	}

	public int Download(string _1)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			return mVoiceEngine.DownloadRecordedFile(_1, mDownloadpath, 18000);
		}
		return 12291;
	}

	public int Translate(string _1)
	{
		if (meState == E_STATE.E_APPLYKEY)
		{
			Debug.Log("[GVoiceProxy] Translate: " + _1);
			return mVoiceEngine.SpeechToText(_1);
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

	private string EventString(int _1)
	{
		JsonData jsonData = new JsonData();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int bornChannelId = LoginUITask.GetCurrentSelectServerInfo().m_bornChannelId;
		jsonData["RoleId"] = projectUPlayerContext.GamePlayer._0024PeD();
		jsonData["ServerId"] = bornChannelId.ToString();
		jsonData["chlid"] = _1.ToString();
		return jsonData.ToJson();
	}

	private void ApplyMessageKeyCompleteEventHandler(GCloudVoiceCompleteCode _1)
	{
		Debug.Log("[GVoiceProxy] ApplyMessageKeyCompleteEventHandler: " + _1);
		if (_1 == GCloudVoiceCompleteCode.GV_ON_MESSAGE_KEY_APPLIED_SUCC)
		{
			meState = E_STATE.E_APPLYKEY;
		}
		if (OnApplyMessageKeyCompleteEvent != null)
		{
			OnApplyMessageKeyCompleteEvent(_1);
		}
	}

	private void UploadReccordFileCompleteEventHandler(GCloudVoiceCompleteCode _1, string _1, string _1)
	{
		Debug.Log($"[GVoiceProxy] UploadReccordFileCompleteEventHandler: {_1}  {_1}  {_1}");
		if (OnUploadReccordFileCompleteEvent != null)
		{
			OnUploadReccordFileCompleteEvent(_1, _1, _1);
		}
	}

	private void DownloadRecordFileCompleteEventHandler(GCloudVoiceCompleteCode _1, string _1, string _1)
	{
		Debug.Log($"[GVoiceProxy] DownloadRecordFileCompleteEventHandler: {_1}  {_1}  {_1}");
		if (OnDownloadRecordFileCompleteEvent != null)
		{
			OnDownloadRecordFileCompleteEvent(_1, _1, _1);
		}
	}

	private void PlayRecordFileCompleteEventHandler(GCloudVoiceCompleteCode _1, string _1)
	{
		Debug.Log($"[GVoiceProxy] PlayRecordFileCompleteEventHandler: {_1}  {_1}");
		if (OnPlayRecordFileCompleteEvent != null)
		{
			OnPlayRecordFileCompleteEvent(_1, _1);
		}
	}

	private void StreamSpeechToTextEventHandler(GCloudVoiceCompleteCode _1, int _1, string _1, string _1)
	{
		Debug.Log($"[GVoiceProxy] SpeechToTextEventHandler: {_1}  {_1}  {_1}");
		if (OnStreamSpeechToTextEvent != null)
		{
			OnStreamSpeechToTextEvent(_1, _1, _1, _1);
		}
	}
}

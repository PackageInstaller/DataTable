using Framework.Helper;
using Framework.Signal;
using GameData.Resources.Naninovel.CustomRes;
using GameLogic;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;
using UnityEngine.UI;

public class CUBacklogText : MonoBehaviour
{
	private ICharacterManager characterManager;

	public Text uiText_name;

	public Text uiText_message;

	public GameObject uiObj_btnVoice;

	public Image uiImage_voice;

	public Image uiImage_voicePlaying;

	private string _authorName;

	private string _relatedVoiceName = "";

	private uint _nowPlayingId;

	public string authorName
	{
		get
		{
			return _authorName;
		}
		set
		{
			SetNameColor(value);
		}
	}

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playBackLogVoice>(sig_Scenario__playBackLogVoice);
		Singleton<SignalManager>.Get().Subscribe<Signal_wwise__audioPlayEnd>(sig_wwise__audioPlayEnd);
		cuWwiseVoice.StopNowVoice();
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playBackLogVoice>(sig_Scenario__playBackLogVoice);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_wwise__audioPlayEnd>(sig_wwise__audioPlayEnd);
		stopPlaying();
	}

	private void SetNameColor(string authorId)
	{
		if (cuWwiseVoice.VoiceFullName.IsNullOrEmpty())
		{
			_relatedVoiceName = "";
		}
		else
		{
			_relatedVoiceName = cuWwiseVoice.VoiceFullName;
		}
		uiObj_btnVoice.SetActive(!_relatedVoiceName.IsNullOrEmpty());
		uiImage_voice.gameObject.SetActive(value: true);
		uiImage_voicePlaying.gameObject.SetActive(value: false);
		_nowPlayingId = 0u;
		characterManager = Engine.GetService<ICharacterManager>();
		characterManager.Configuration.GetMetadataOrDefault(authorId);
		uiText_name.color = NaniCharacterColor.GetPlayerColor(authorId);
		uiText_message.color = (authorId.IsNullOrEmpty() ? GLMisc.Color(146, 146, 146).Gamma() : Color.white);
		string rawName = MonoSingleton<CUDialogCustom>.Get().GetRawName();
		if (rawName != null)
		{
			uiText_name.text = rawName;
			MonoSingleton<CUDialogCustom>.Get().SetRawNameNull();
		}
	}

	public void CB_PlayAudio()
	{
		if (!_relatedVoiceName.IsNullOrEmpty())
		{
			if (_nowPlayingId != 0)
			{
				stopPlaying();
				return;
			}
			uiImage_voice.gameObject.SetActive(value: false);
			uiImage_voicePlaying.gameObject.SetActive(value: true);
			_nowPlayingId = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Voice/" + _relatedVoiceName);
			Singleton<SignalManager>.Get().Find<Signal_Scenario__playBackLogVoice>()?.Invoke(_relatedVoiceName);
		}
	}

	private void stopPlaying()
	{
		if (_nowPlayingId != 0)
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_stop(_nowPlayingId);
			}
			_nowPlayingId = 0u;
		}
		uiImage_voice.gameObject.SetActive(value: true);
		uiImage_voicePlaying.gameObject.SetActive(value: false);
	}

	private void sig_Scenario__playBackLogVoice(string voiceName)
	{
		if (voiceName != _relatedVoiceName)
		{
			stopPlaying();
		}
	}

	private void sig_wwise__audioPlayEnd(string eventName)
	{
		if (eventName == _relatedVoiceName)
		{
			_nowPlayingId = 0u;
			uiImage_voice.gameObject.SetActive(value: true);
			uiImage_voicePlaying.gameObject.SetActive(value: false);
		}
	}
}

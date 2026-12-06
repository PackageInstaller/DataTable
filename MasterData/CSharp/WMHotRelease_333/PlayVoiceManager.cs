using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class PlayVoiceManager
{
	private AudioSource _voiceAudio;

	private WMCallBackVoid _callBackVoid;

	private WwiseAudioMgr wMgr = new WwiseAudioMgr();

	public static bool IsVoiceClosing = !bool.Parse(Cookie.GetPublic("VoiceSet", "true"));

	private string _currentPlayVoiceId = string.Empty;

	private Dictionary<string, WwiseDicInit.SoundConfigXML> _SoundConfig = WwiseDicInit.configs;

	private static Dictionary<int, string> _wwiseVoiceBNKLoading = new Dictionary<int, string>();

	private static Dictionary<string, uint> _wwiseVoicePCKLoading = new Dictionary<string, uint>();

	private StringBuilder _sb = new StringBuilder();

	public PlayVoiceManager(AudioSource voiceAudio)
	{
		_voiceAudio = voiceAudio;
		_voiceAudio.volume = float.Parse(Cookie.GetPublic("VoiceVolume", "1"));
	}

	public string GetPlayingVoice()
	{
		return _currentPlayVoiceId;
	}

	public void PlayVoice(int cardId, string voiceId, WMCallBackVoid callBackVoid, int skinId = 1)
	{
		cardId = PlayVoiceUtil.TranslateId(cardId);
		if (IsVoiceClosing)
		{
			wMgr.wSetRTPC("Volume_Voice_RTPC", 0f);
		}
		else
		{
			wMgr.wSetRTPC("Volume_Voice_RTPC", float.Parse(Cookie.GetPublic("VoiceVolume", "1")));
		}
		_callBackVoid = callBackVoid;
		if (!LogicCache.DicCardVoiceByCardVoiceIdConfig.ContainsKey(cardId + "_" + voiceId))
		{
			EditorDebug.LogFormat("<卡牌{0}>没有{1}这条语音", cardId, voiceId);
			OnStop(isBack: true);
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardVoiceByCardVoiceIdConfig.get_Item(cardId + "_" + voiceId);
		_sb.Clear();
		_sb.Append("v_");
		_sb.Append(readOnlyDictionary.get_Item("voice_" + skinId));
		_sb.Append("_Play");
		string text = _sb.ToString();
		bool flag;
		if (!_SoundConfig.ContainsKey(text))
		{
			flag = false;
			EditorDebug.LogFormat("<{0}>没有这条语音", text);
			Debug.LogError($"<{text}>没有这条语音");
			OnStop(isBack: true);
			return;
		}
		flag = true;
		WwiseDicInit.SoundConfigXML soundConfigXML = _SoundConfig.get_Item(text);
		if (!_wwiseVoiceBNKLoading.ContainsKey(cardId))
		{
			string currentLanguage = AkSoundEngine.GetCurrentLanguage();
			string text2 = "v_" + cardId;
			string text3 = $"{currentLanguage}/{text2}.pck";
			if (_wwiseVoicePCKLoading.ContainsKey(text3))
			{
				return;
			}
			AKRESULT aKRESULT = AkSoundEngine.LoadFilePackage(text3, out var out_uPackageID);
			_wwiseVoicePCKLoading.Add(text3, out_uPackageID);
			AkBankManager.LoadBank(text2, decodeBank: false, saveDecodedBank: false);
			_wwiseVoiceBNKLoading.Add(cardId, text2);
		}
		wMgr.wPlayVoiceEvent(text);
		if (flag)
		{
			Cookie.SetPublic("MainSceneVoiceTime", ((!(soundConfigXML.Length > 3f)) ? 3f : soundConfigXML.Length).ToString());
		}
		else
		{
			Cookie.SetPublic("MainSceneVoiceTime", "10");
			EditorDebug.LogFormat("语音时长：{0}", 10);
		}
		_currentPlayVoiceId = voiceId;
		if (_callBackVoid != null)
		{
			GameAudioManger.Inst.StartCoroutine(VoiceStop());
		}
	}

	public void PlayVoiceByName(int cardId, string voiceName, WMCallBackVoid callBackVoid, WMCallBackFloat callBackFloat)
	{
		_callBackVoid = callBackVoid;
		if (!bool.Parse(Cookie.GetPublic("VoiceSet", "true")))
		{
		}
		if (!_wwiseVoiceBNKLoading.ContainsKey(cardId))
		{
			string currentLanguage = AkSoundEngine.GetCurrentLanguage();
			string text = "v_" + cardId;
			string text2 = $"{currentLanguage}/{text}.pck";
			if (_wwiseVoicePCKLoading.ContainsKey(text2))
			{
				return;
			}
			AKRESULT aKRESULT = AkSoundEngine.LoadFilePackage(text2, out var out_uPackageID);
			_wwiseVoicePCKLoading.Add(text2, out_uPackageID);
			AkBankManager.LoadBank(text, decodeBank: false, saveDecodedBank: false);
			_wwiseVoiceBNKLoading.Add(cardId, text);
		}
		string text3 = "v_" + voiceName + "_Play";
		wMgr.wPlaySoundEvent(text3, GameObject.Find("VoiceObj"));
		callBackFloat?.Invoke(_SoundConfig.get_Item(text3).Length);
		if (_callBackVoid != null)
		{
			GameAudioManger.Inst.StartCoroutine(VoiceStop());
		}
	}

	public void StopVoice(bool isBack)
	{
		if (_voiceAudio != null)
		{
			_voiceAudio.Stop();
		}
		GameAudioManger.Inst.StopAllCoroutines();
		OnStop(isBack);
		wMgr.wPlaySoundEvent("Volume_Voice_Stop");
		Clear();
		EditorDebug.Log("VOICE STOP");
	}

	public void SetVolume(float volume)
	{
		if (IsVoiceClosing)
		{
			wMgr.wSetRTPC("Volume_Voice_RTPC", 0f);
		}
		else
		{
			wMgr.wSetRTPC("Volume_Voice_RTPC", volume);
		}
	}

	private IEnumerator VoiceStop()
	{
		while (_voiceAudio.isPlaying)
		{
			yield return new WaitForFixedUpdate();
		}
		OnStop(isBack: true);
	}

	private void OnStop(bool isBack)
	{
		_currentPlayVoiceId = string.Empty;
		if (isBack && _callBackVoid != null)
		{
			_callBackVoid();
		}
		_callBackVoid = null;
	}

	public void ChangeVoiceLanguage(string LA = "Japanese")
	{
		Clear();
		AkSoundEngine.SetCurrentLanguage(LA);
	}

	public void Clear()
	{
		if (_wwiseVoiceBNKLoading == null)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item in _wwiseVoiceBNKLoading)
		{
			AkBankManager.UnloadBank(item.Value);
		}
		AkSoundEngine.UnloadAllFilePackages();
		_wwiseVoicePCKLoading.Clear();
		_wwiseVoiceBNKLoading.Clear();
	}

	public void OpenVoiceBT()
	{
		if (IsVoiceClosing)
		{
			IsVoiceClosing = false;
		}
		wMgr.wSetRTPC("Volume_Voice_RTPC", float.Parse(Cookie.GetPublic("VoiceVolume", "1")));
	}

	public void CloseVoiceBT()
	{
		if (!IsVoiceClosing)
		{
			IsVoiceClosing = true;
		}
		wMgr.wSetRTPC("Volume_Voice_RTPC", 0f);
	}
}

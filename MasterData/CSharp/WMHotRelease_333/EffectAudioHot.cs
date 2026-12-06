using System.Collections.Generic;

public class EffectAudioHot : HotBehaviour
{
	public const string DEFAULT_CARD_ID = "0";

	private const string TIMELINE_SUFFIX = " [Timeline]";

	private WwiseAudioMgr wMgr = new WwiseAudioMgr();

	public string cardId = "0";

	private bool isTimelineEffect;

	private string _keyForAudio;

	private bool _mute;

	private void OnEnable()
	{
		isTimelineEffect = IsTimelineEffet();
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			TriggerAudio();
		});
	}

	public void SetKeyForAudio(string key, string cardId)
	{
		_keyForAudio = key;
		cardId = PlayVoiceUtil.TranslateId(int.Parse(cardId)).ToString();
		this.cardId = cardId;
	}

	public void Mute()
	{
		_mute = true;
	}

	private void TriggerAudio()
	{
		if (_mute || gameObject == null || !gameObject.activeInHierarchy || (!isTimelineEffect && IsTimelineEffet()))
		{
			return;
		}
		if (string.IsNullOrEmpty(_keyForAudio))
		{
			_keyForAudio = gameObject.name.Replace(Define.CloneSuffix, string.Empty).Replace(" [Timeline]", string.Empty);
		}
		string text = cardId + "_" + _keyForAudio;
		if (!LogicCache.DicEffectAudio.ContainsKey(text))
		{
			if (WMUtilPlatform.IsEditor)
			{
				EditorDebug.LogWarning("t_effect_audio配置表中未配置这个特效的音效信息：", text);
			}
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicEffectAudio.get_Item(text);
		string audioName = readOnlyDictionary.get_Item("audio");
		string text2 = readOnlyDictionary.get_Item("delay");
		if (string.IsNullOrEmpty(text2) || text2 == "0")
		{
			wMgr.wPlaySoundEvent(audioName, gameObject);
			return;
		}
		WMTimer.Delay(float.Parse(text2), () =>
		{
			wMgr.wPlaySoundEvent(audioName, gameObject);
		});
	}

	private bool IsTimelineEffet()
	{
		return gameObject.name.EndsWith(" [Timeline]");
	}
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MusicSingleItemCtrl : HotBehaviour
{
	public Image BG;

	public GameObject SelectBG;

	public Image Playing;

	public Text Index;

	public Text Name;

	public Text Time;

	public RectTransform Progress;

	public Button SingleButton;

	private CallBackInt _callback;

	private bool _playing;

	private int _id;

	private float _length;

	private float _maxWidth = 1260f;

	private WwiseDicInit.SoundConfigXML _voice;

	private float _playTime;

	private Coroutine _bgmCor;

	public static MusicSingleItemCtrl Show(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FileScene/MusicSingleItem", -1, string.Empty).GetHotComponent<MusicSingleItemCtrl>();
	}

	private void OnDisable()
	{
		SingleButton.onClick.RemoveAllListeners();
	}

	public void Init(int id, int index, string name, float length, WwiseDicInit.SoundConfigXML voice, CallBackInt callback)
	{
		gameObject.SetActive(value: true);
		AkBankManager.LoadBank("avg", decodeBank: false, saveDecodedBank: false);
		_id = id;
		_voice = voice;
		_callback = callback;
		_length = length;
		SingleButton.onClick.AddListener(ChangePlayingState);
		WMResourcesHelper.LoadSpriteToImage(Playing, "FileScene", "ui-lsdc-2j-icon2");
		Playing.SetNativeSize();
		Index.text = index.ToString("000");
		Name.text = name;
		_playTime = 0f;
		Progress.sizeDelta = new Vector2(0f, Progress.sizeDelta.y);
		RefreshTime();
		if (index % 2 == 0)
		{
			WMResourcesHelper.LoadSpriteToImage(BG, "FileScene", "ui-lsdc-2j-fg1");
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(BG, "FileScene", "ui-lsdc-2j-fg2");
		}
		SelectBG.SetActive(value: false);
	}

	private void RefreshTime()
	{
		int num = ((_length - _playTime != 0f) ? Mathf.FloorToInt((_length - _playTime) / 60f) : 0);
		int num2 = ((_length - _playTime != 0f) ? Mathf.FloorToInt((_length - _playTime) % 60f) : 0);
		Time.text = num.ToString("00") + ":" + num2.ToString("00");
	}

	private void ChangePlayingState()
	{
		if (!_playing)
		{
			PlayVoice();
		}
		else
		{
			StopVoice();
		}
		if (_callback != null)
		{
			_callback(_id);
		}
	}

	private IEnumerator ShowLineAnimation()
	{
		while (_playTime <= _length)
		{
			Progress.sizeDelta = new Vector2(_playTime / _length * _maxWidth, Progress.sizeDelta.y);
			RefreshTime();
			yield return new WaitForSeconds(0.1f);
			_playTime += 0.1f;
		}
		_playTime = 0f;
		StopVoice();
		RefreshTime();
	}

	public void PlayVoice()
	{
		_playing = true;
		SelectBG.SetActive(value: true);
		WMResourcesHelper.LoadSpriteToImage(Playing, "FileScene", "ui-lsdc-2j-icon1");
		Playing.SetNativeSize();
		if (_playTime == 0f)
		{
			GameAudioManger.Inst.StopBGM();
			GameAudioManger.Inst.PlayStoryMusicEventByAction("play", _voice.BankNameForEvent);
		}
		else
		{
			GameAudioManger.Inst.ResumeBGN(_voice.BankNameForEvent + "_Resume");
		}
		if (_bgmCor != null)
		{
			StopCoroutine(_bgmCor);
			_bgmCor = null;
		}
		_bgmCor = StartCoroutine(ShowLineAnimation());
	}

	public void StopVoice()
	{
		_playing = false;
		GameAudioManger.Inst.PauseBGM(_voice.BankNameForEvent + "_Pause");
		WMResourcesHelper.LoadSpriteToImage(Playing, "FileScene", "ui-lsdc-2j-icon3");
		Playing.SetNativeSize();
		if (_bgmCor != null)
		{
			StopCoroutine(_bgmCor);
			_bgmCor = null;
		}
	}

	public void ChancleSelect()
	{
		StopVoice();
		SelectBG.SetActive(value: false);
		WMResourcesHelper.LoadSpriteToImage(Playing, "FileScene", "ui-lsdc-2j-icon2");
		Playing.SetNativeSize();
		_playTime = 0f;
		RefreshTime();
		Progress.sizeDelta = new Vector2(0f, Progress.sizeDelta.y);
	}

	public string GetName()
	{
		return Name.text;
	}
}

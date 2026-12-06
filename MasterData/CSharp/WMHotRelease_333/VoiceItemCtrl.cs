using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VoiceItemCtrl : HotBehaviour
{
	public Image Playing;

	public Image Play;

	public Text TitleTxt;

	public TextMeshProUGUI DescTxt;

	public GameObject LockObj;

	public Text LockTitle;

	public GameObject BlockClick;

	public Toggle CloseToggle;

	private float _hideHeight = 50f;

	private float _showHeight = 76f;

	private bool _playing;

	private bool _unlock;

	private int _syncValue;

	private int _elite;

	private Coroutine _tick;

	private AudioSource _source;

	private AudioClip _clip;

	private CallBackFloat _callBackFloat;

	private string _voiceName;

	private int _cardId;

	private WMTimer _wmTimer;

	private bool _isShowVoice;

	private int _waitTalkTime;

	private float _whitMaxTime;

	public static VoiceItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardFile/VoiceItem", -1, string.Empty).GetHotComponent<VoiceItemCtrl>();
	}

	public void Init(AudioSource source, int cardId, int index, string desc, string voice, string paras, ArmySoldier armySoldier, CallBackFloat callBackFloat)
	{
		_callBackFloat = callBackFloat;
		if (_tick == null)
		{
			_tick = StartCoroutine(Tick());
		}
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
		}
		if (string.IsNullOrEmpty(desc) || desc == "-")
		{
			gameObject.SetActive(value: false);
			return;
		}
		if ((armySoldier == ArmySoldier.RepairVehicle || armySoldier == ArmySoldier.AirTransport) && (index == 29 || index == 30))
		{
			index += 23;
			TitleTxt.text = Define.GetVoiceTitleName(index);
			LockTitle.text = Define.GetVoiceTitleName(index);
		}
		else
		{
			TitleTxt.text = Define.GetVoiceTitleName(index);
			LockTitle.text = Define.GetVoiceTitleName(index);
		}
		_cardId = cardId;
		_voiceName = voice;
		string text = desc;
		string text2 = CardFileDialogCtrl.CheckUnLock(cardId, paras);
		if (text2 != string.Empty)
		{
			text = "<color=#FAF7EF>" + text2 + "</color>";
			LockObj.gameObject.SetActive(value: true);
			Play.gameObject.SetActive(value: false);
			CloseToggle.enabled = false;
		}
		DescTxt.text = "<line-height=100%><voffset=1em>" + text;
		DescTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(DescTxt.GetComponent<RectTransform>().sizeDelta.x, DescTxt.preferredHeight + 1f);
		int num = 0;
		if (DescTxt.preferredHeight > 60f)
		{
			num = 10;
		}
		_showHeight += DescTxt.preferredHeight + (float)num;
		gameObject.GetComponent<Toggle>().onValueChanged.AddListener(ItemChange);
		gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(740f, _showHeight);
	}

	private void ChangePlayingState(bool playing)
	{
		if (playing)
		{
			PlayVoice();
		}
		else
		{
			StopVoice();
		}
	}

	public void ItemChange(bool isOn)
	{
		ChangePlayingState(isOn);
	}

	public void PlayVoice()
	{
		Playing.gameObject.SetActive(value: true);
		Play.gameObject.SetActive(value: false);
		if (!LockObj.gameObject.activeSelf)
		{
			GameAudioManger.Inst.PlayVoiceByName(_cardId, _voiceName, () =>
			{
			}, (float time) =>
			{
				_whitMaxTime = time;
				_isShowVoice = true;
			});
		}
	}

	public void StopVoice()
	{
		Playing.gameObject.SetActive(value: false);
		Play.gameObject.SetActive(value: true);
		GameAudioManger.Inst.StopVoice(isCallBack: false);
	}

	private IEnumerator Tick()
	{
		while (true)
		{
			if (_isShowVoice)
			{
				_waitTalkTime++;
				if ((float)_waitTalkTime > _whitMaxTime)
				{
					_waitTalkTime = 0;
					_isShowVoice = false;
					Playing.gameObject.SetActive(value: false);
					Play.gameObject.SetActive(value: true);
				}
			}
			yield return new WaitForSeconds(1f);
		}
	}
}

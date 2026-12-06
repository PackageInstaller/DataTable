using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;
using UnityEngine.Video;

public class UI_Register : UIBase
{
	private static readonly string _ANIM_STATE_GENDER = "Gender";

	private static readonly string _ANIM_STATE_START_REGISTER = "Start";

	private static readonly string _VIDEO_BEFORE_PATH = "Video/Register/name_before";

	private static readonly string _VIDEO_AFTER_MALE_PATH = "Video/Register/name_afterMale";

	private static readonly string _VIDEO_AFTER_FEMALE_PATH = "Video/Register/name_afterFemale";

	public GameObject uiObj_player;

	public GameObject uiObj_gender;

	public GameObject[] arrObj_active = new GameObject[2];

	public GameObject[] arrObj_inactive = new GameObject[2];

	public GameObject btn_skip;

	public TextAsset ta_before;

	public TextAsset ta_after;

	public UILabel uiLabel_context;

	[Header("CG")]
	public UITexture uiTexture_video;

	public GameObject uiObj_videoBefore;

	public GameObject uiObj_videoAfterMale;

	public GameObject uiObj_videoAfterFemale;

	public VideoPlayer uiVideo_before;

	public VideoPlayer uiVideo_afterMale;

	public VideoPlayer uiVideo_afterFemale;

	private Ctrl_Register _ctrl;

	private Coroutine _process;

	private bool _nameEnd;

	private bool _videoBeforeEnd;

	private bool _videoAfterEnd;

	private List<OpLine> _listLine = new List<OpLine>();

	private double _startTime;

	private int _opIndex;

	private OpLine _current;

	private VideoPlayer _currentVP;

	private bool _registerEnd;

	private WwiseAudioMgr _audio;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Register_RefreshGender>(CallBack_RefreshGender);
		Singleton<SignalManager>.Get().Subscribe<Signal_Register_ConfirmName>(CallBack_ConfirmName);
		Singleton<SignalManager>.Get().Subscribe<Signal_Register_SendName>(CallBack_SendName);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Register>();
		ShowPlayer(enabled: false);
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			_audio = MonoSingleton<WwiseAudioMgr>.Get();
		}
		_registerEnd = false;
		_videoBeforeEnd = false;
		_videoAfterEnd = false;
		GLMisc.SetActive(uiTexture_video.gameObject, in_enable: false);
		uiVideo_before.clip = Singleton<AssetsManager>.Get().Load<VideoClip>(_VIDEO_BEFORE_PATH);
		uiVideo_afterMale.clip = Singleton<AssetsManager>.Get().Load<VideoClip>(_VIDEO_AFTER_MALE_PATH);
		uiVideo_afterFemale.clip = Singleton<AssetsManager>.Get().Load<VideoClip>(_VIDEO_AFTER_FEMALE_PATH);
		uiObj_videoBefore.SetActive(value: false);
		uiObj_videoAfterMale.SetActive(value: false);
		uiObj_videoAfterFemale.SetActive(value: false);
		uiVideo_before.errorReceived += CallBack_videoErrorBefore;
		uiVideo_afterMale.errorReceived += CallBack_videoErrorAfter;
		uiVideo_afterFemale.errorReceived += CallBack_videoErrorAfter;
		GLMisc.SetActive(btn_skip, in_enable: false);
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		_process = StartCoroutine("Process");
		_audio.StopBGM();
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (_currentVP != null && _listLine != null && _listLine.Count > 0)
		{
			if (_currentVP.time - _startTime > (double)_current.delay && _opIndex < _listLine.Count)
			{
				_startTime += _current.delay;
				_current = _listLine.get_Item(_opIndex);
				ShowOpLine();
				_opIndex++;
			}
			else if (_currentVP.time - _startTime > (double)_current.duration)
			{
				HideOpLine();
			}
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Register_RefreshGender>(CallBack_RefreshGender);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Register_ConfirmName>(CallBack_ConfirmName);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Register_SendName>(CallBack_SendName);
		if (_process != null)
		{
			StopCoroutine(_process);
		}
		if (uiVideo_before.isPlaying)
		{
			uiVideo_before.Stop();
		}
		if (uiVideo_afterMale.isPlaying)
		{
			uiVideo_afterMale.Stop();
		}
		if (uiVideo_afterFemale.isPlaying)
		{
			uiVideo_afterFemale.Stop();
		}
		uiVideo_before.errorReceived -= CallBack_videoErrorBefore;
		uiVideo_afterMale.errorReceived -= CallBack_videoErrorAfter;
		uiVideo_afterFemale.errorReceived -= CallBack_videoErrorAfter;
		uiVideo_before.clip = null;
		uiVideo_afterMale.clip = null;
		uiVideo_afterFemale.clip = null;
		_listLine.Clear();
	}

	public void CB_ChooseGender0()
	{
		if (!_registerEnd)
		{
			_ctrl.RP_SetGender(0);
		}
	}

	public void CB_ChooseGender1()
	{
		if (!_registerEnd)
		{
			_ctrl.RP_SetGender(1);
		}
	}

	public void CB_ConfirmChooseGender()
	{
		if (!_registerEnd)
		{
			_ctrl.RP_OpenSetName();
		}
	}

	public void CB_SkipVideo()
	{
		uiObj_videoBefore.SetActive(value: false);
		uiObj_videoAfterMale.SetActive(value: false);
		uiObj_videoAfterFemale.SetActive(value: false);
		GLMisc.SetActive(uiTexture_video.gameObject, in_enable: false);
		ClearDelayFunc();
		if (uiVideo_before.isPlaying)
		{
			uiVideo_before.Stop();
		}
		if (uiVideo_afterMale.isPlaying)
		{
			uiVideo_afterMale.Stop();
		}
		if (uiVideo_afterFemale.isPlaying)
		{
			uiVideo_afterFemale.Stop();
		}
		_videoBeforeEnd = true;
		_videoAfterEnd = true;
	}

	private void CallBack_RefreshGender(int gender)
	{
		if (!_registerEnd)
		{
			SetSelectState(gender);
			SetAnimState(_ANIM_STATE_GENDER, gender);
		}
	}

	private void CallBack_ConfirmName(bool success)
	{
		if (!_registerEnd)
		{
			if (success)
			{
				_nameEnd = true;
			}
			else
			{
				SetAnimState("ChooseGender", val: true);
			}
		}
	}

	private void CallBack_SendName()
	{
		if (!_registerEnd)
		{
			SetAnimState("ChooseGender", val: false);
		}
	}

	private void PlayVideo(GameObject mo_obj, VideoPlayer mo_player)
	{
		if (mo_obj == null || mo_player == null)
		{
			return;
		}
		uiObj_videoBefore.SetActive(uiObj_videoBefore == mo_obj);
		uiObj_videoAfterMale.SetActive(uiObj_videoAfterMale == mo_obj);
		uiObj_videoAfterFemale.SetActive(uiObj_videoAfterFemale == mo_obj);
		GLMisc.SetActive(uiTexture_video.gameObject, in_enable: true);
		if (uiVideo_before.isPlaying && uiVideo_before != mo_player)
		{
			uiVideo_before.Stop();
		}
		if (uiVideo_afterMale.isPlaying && uiVideo_afterMale != mo_player)
		{
			uiVideo_afterMale.Stop();
		}
		if (uiVideo_afterFemale.isPlaying && uiVideo_afterFemale != mo_player)
		{
			uiVideo_afterFemale.Stop();
		}
		if (!mo_player.isPlaying)
		{
			mo_player.Play();
		}
		_currentVP = mo_player;
		if (uiVideo_before == mo_player)
		{
			_listLine.Clear();
			_opIndex = 0;
			_current = default;
			if (ta_before != null && !string.IsNullOrEmpty(ta_before.text))
			{
				string[] array = ta_before.text.Split(new string[3] { "\r", "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(';');
					if (array2.Length >= 3)
					{
						OpLine item = new OpLine
						{
							line = array2[0]
						};
						float.TryParse(array2[1], out item.duration);
						float.TryParse(array2[2], out item.delay);
						_listLine.Add(item);
					}
				}
			}
			_startTime = mo_player.time;
			DelayInvoke((float)mo_player.length, () =>
			{
				_videoBeforeEnd = true;
			});
		}
		else
		{
			if (!(uiVideo_afterMale == mo_player) && !(uiVideo_afterFemale == mo_player))
			{
				return;
			}
			_listLine.Clear();
			_opIndex = 0;
			_current = default;
			if (ta_after != null && !string.IsNullOrEmpty(ta_after.text))
			{
				string[] array3 = ta_after.text.Split(new string[3] { "\r", "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
				for (int num = 0; num < array3.Length; num++)
				{
					string[] array4 = array3[num].Split(';');
					if (array4.Length >= 3)
					{
						OpLine item2 = new OpLine
						{
							line = array4[0]
						};
						float.TryParse(array4[1], out item2.duration);
						float.TryParse(array4[2], out item2.delay);
						_listLine.Add(item2);
					}
				}
			}
			_startTime = mo_player.time;
			DelayInvoke((float)mo_player.length, () =>
			{
				_videoAfterEnd = true;
			});
		}
	}

	private void CallBack_videoErrorBefore(VideoPlayer source, string message)
	{
		Debug.LogError("video before fail: " + message);
		ClearDelayFunc();
		_videoBeforeEnd = true;
	}

	private void CallBack_videoErrorAfter(VideoPlayer source, string message)
	{
		Debug.LogError("video after fail: " + message);
		ClearDelayFunc();
		_videoAfterEnd = true;
	}

	private IEnumerator Process()
	{
		SSReport.pv_play(1);
		_videoBeforeEnd = false;
		PlayVideo(uiObj_videoBefore, uiVideo_before);
		GLMisc.SetActive(btn_skip, in_enable: true);
		yield return new WaitUntil(() => _videoBeforeEnd);
		GLMisc.SetActive(btn_skip, in_enable: false);
		SSReport.pv_play(2);
		GLMisc.SetActive(uiObj_videoBefore, in_enable: false);
		GLMisc.SetActive(uiTexture_video.gameObject, in_enable: false);
		GLMisc.SetActive(uiObj_gender, in_enable: true);
		_startTime = 0.0;
		_listLine.Clear();
		_opIndex = 0;
		_current = default;
		_currentVP = null;
		uiLabel_context.text = string.Empty;
		uiLabel_context.alpha = 0f;
		_nameEnd = false;
		SetAnimState(_ANIM_STATE_START_REGISTER, val: true);
		SetAnimState("ChooseGender", val: true);
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayBGM("Music/Music_Story_Tension");
		}
		ShowPlayer(enabled: true);
		_ctrl.RP_RequestGender();
		yield return new WaitForSeconds(0.5f);
		yield return new WaitUntil(() => _nameEnd);
		_registerEnd = true;
		ShowPlayer(enabled: false);
		GLMisc.SetActive(uiTexture_video.gameObject, in_enable: false);
		_videoAfterEnd = false;
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopBGM();
		}
		SSReport.pv_play(3);
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master == null)
		{
			_videoAfterEnd = true;
		}
		else
		{
			GLMisc.SetActive(btn_skip, in_enable: true);
			if (master.Sex == 1)
			{
				PlayVideo(uiObj_videoAfterMale, uiVideo_afterMale);
			}
			else
			{
				PlayVideo(uiObj_videoAfterFemale, uiVideo_afterFemale);
			}
		}
		yield return new WaitUntil(() => _videoAfterEnd);
		GLMisc.SetActive(btn_skip, in_enable: false);
		SSReport.pv_play(4);
		uiObj_videoAfterMale.SetActive(value: false);
		uiObj_videoAfterFemale.SetActive(value: false);
		GLMisc.SetActive(uiTexture_video.gameObject, in_enable: false);
		GLMisc.SetActive(uiObj_gender, in_enable: false);
		_startTime = 0.0;
		_listLine.Clear();
		_opIndex = 0;
		_current = default;
		_currentVP = null;
		uiLabel_context.text = string.Empty;
		uiLabel_context.alpha = 0f;
		_ctrl.RP_RegisterEnd();
	}

	private void ShowPlayer(bool enabled)
	{
		GLMisc.SetActive(uiObj_player, enabled);
	}

	private void SetSelectState(int gender)
	{
		for (int i = 0; i < arrObj_active.Length; i++)
		{
			GLMisc.SetActive(arrObj_active[i], i == gender && gender >= 0);
			GLMisc.SetActive(arrObj_inactive[i], i != gender && gender >= 0);
		}
	}

	private void ShowOpLine()
	{
		if (!string.IsNullOrEmpty(_current.line))
		{
			uiLabel_context.text = Localization.Get(_current.line);
			uiLabel_context.alpha = 0f;
			TweenAlpha.Begin(uiLabel_context.gameObject, 0.2f, 1f);
		}
	}

	private void HideOpLine()
	{
		uiLabel_context.text = string.Empty;
		uiLabel_context.alpha = 0f;
	}
}

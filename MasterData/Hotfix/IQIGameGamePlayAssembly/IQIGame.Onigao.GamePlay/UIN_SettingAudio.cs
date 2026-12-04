using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SettingAudio : UIBaseNode
{
	protected class UIB_UIN_SettingAudio
	{
		public ExSlider sliderRole { get; protected set; }

		public ExSlider sliderGame { get; protected set; }

		public ExSlider sliderBgm { get; protected set; }

		public ExText textGame { get; protected set; }

		public ExText textBgm { get; protected set; }

		public ExText textRole { get; protected set; }

		public ExToggle toggle_Bgm { get; protected set; }

		public ExToggle toggle_SoundEffects { get; protected set; }

		public ExToggle toggle_Voice { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExSlider>("sliderRole", out var value);
			sliderRole = value;
			__binding.TryGetVariableValue<ExSlider>("sliderGame", out var value2);
			sliderGame = value2;
			__binding.TryGetVariableValue<ExSlider>("sliderBgm", out var value3);
			sliderBgm = value3;
			__binding.TryGetVariableValue<ExText>("textGame", out var value4);
			textGame = value4;
			__binding.TryGetVariableValue<ExText>("textBgm", out var value5);
			textBgm = value5;
			__binding.TryGetVariableValue<ExText>("textRole", out var value6);
			textRole = value6;
			__binding.TryGetVariableValue<ExToggle>("toggle_Bgm", out var value7);
			toggle_Bgm = value7;
			__binding.TryGetVariableValue<ExToggle>("toggle_SoundEffects", out var value8);
			toggle_SoundEffects = value8;
			__binding.TryGetVariableValue<ExToggle>("toggle_Voice", out var value9);
			toggle_Voice = value9;
		}
	}

	private SettingAudioData data;

	private AudioPlayback audioPlayback;

	protected UIB_UIN_SettingAudio ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SettingAudio();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		Refresh();
	}

	protected override void OnHide()
	{
		StopTestAudio();
	}

	protected override void AddUGUIListener()
	{
		ui.sliderBgm.onValueChanged.AddListener(OnBgmChange);
		ui.sliderGame.onValueChanged.AddListener(OnGameChange);
		ui.sliderRole.onValueChanged.AddListener(OnRoleChange);
		ui.toggle_Bgm.onValueChanged.AddListener(OnToggleBgm);
		ui.toggle_SoundEffects.onValueChanged.AddListener(OnToggleSoulEffects);
		ui.toggle_Voice.onValueChanged.AddListener(OnToggleVoice);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		StopTestAudio();
	}

	private void Refresh()
	{
		data = GameDataCenter.PlayerData.setting.audioData;
		Show();
		ShowBgm();
		ShowGameSound();
		ShowRoleSound();
	}

	private void ShowBgm()
	{
		ShowSlider(ui.sliderBgm, data.bgm);
		RefreshBgmText();
	}

	private int ShowSlider(ExSlider slider, int value)
	{
		int num = Math.Clamp(value, 0, 100);
		slider.minValue = 0f;
		slider.maxValue = 100f;
		slider.value = num;
		return num;
	}

	private void ShowGameSound()
	{
		ShowSlider(ui.sliderGame, data.sfx);
		RefreshGameText();
	}

	private void ShowRoleSound()
	{
		ShowSlider(ui.sliderRole, data.voice);
		RefreshRoleText();
	}

	public void Save()
	{
		int sliderValue = GetSliderValue(ui.sliderBgm);
		int sliderValue2 = GetSliderValue(ui.sliderGame);
		int sliderValue3 = GetSliderValue(ui.sliderRole);
		int item = 0;
		data.Set(Tuple.Create(sliderValue, sliderValue2, sliderValue3, item));
		GameDataCenter.PlayerData.setting.SaveAudioData(data);
	}

	private int GetSliderValue(ExSlider slider)
	{
		return Math.Clamp((int)slider.value, 0, 100);
	}

	private void OnBgmChange(float value)
	{
		int num = (int)value;
		if (data.bgm != num)
		{
			data.bgm = num;
			SetVolume(AudioVolumeType.Bgm, num);
		}
		RefreshBgmText();
	}

	private void SetVolume(AudioVolumeType type, int value)
	{
		ManagerCenter.Audio.SetVolume(type, Mathf.Clamp01((float)value / 100f));
	}

	private void RefreshBgmText()
	{
		int sliderValue = GetSliderValue(ui.sliderBgm);
		ui.textBgm.text = sliderValue.ToString() ?? "";
		RefreshToggle(ui.toggle_Bgm, sliderValue);
	}

	private void OnGameChange(float value)
	{
		int num = (int)value;
		if (data.sfx != num)
		{
			data.sfx = num;
			SetVolume(AudioVolumeType.Sfx, num);
		}
		RefreshGameText();
	}

	private void RefreshGameText()
	{
		int sliderValue = GetSliderValue(ui.sliderGame);
		ui.textGame.text = sliderValue.ToString() ?? "";
		RefreshToggle(ui.toggle_SoundEffects, sliderValue);
	}

	private void OnRoleChange(float value)
	{
		int num = (int)value;
		if (data.voice != num)
		{
			data.voice = num;
			SetVolume(AudioVolumeType.Voice, num);
		}
		RefreshRoleText();
	}

	private void RefreshRoleText()
	{
		int sliderValue = GetSliderValue(ui.sliderRole);
		ui.textRole.text = sliderValue.ToString() ?? "";
		RefreshToggle(ui.toggle_Voice, sliderValue);
	}

	private void RefreshToggle(ExToggle toggle, int sliderValue)
	{
		bool flag = sliderValue > 0;
		toggle.SetIsOnWithoutNotify(flag);
		toggle.interactable = flag;
	}

	private void StopTestAudio()
	{
		if (audioPlayback != null)
		{
			ManagerCenter.Audio.StopAudioByBack(audioPlayback);
		}
		audioPlayback = null;
	}

	private void OnToggleVoice(bool isOn)
	{
		if (!isOn)
		{
			ui.sliderRole.value = 0f;
		}
	}

	private void OnToggleSoulEffects(bool isOn)
	{
		if (!isOn)
		{
			ui.sliderGame.value = 0f;
		}
	}

	private void OnToggleBgm(bool isOn)
	{
		if (!isOn)
		{
			ui.sliderBgm.value = 0f;
		}
	}
}

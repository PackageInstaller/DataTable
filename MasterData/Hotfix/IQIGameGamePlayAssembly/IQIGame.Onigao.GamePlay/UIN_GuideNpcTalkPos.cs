using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuideNpcTalkPos : UIBaseNode
{
	protected class UIB_UIN_GuideNpcTalkPos
	{
		public ExImage image { get; protected set; }

		public ExRawImage image_Icon { get; protected set; }

		public TypewriterText text_Talk { get; protected set; }

		public ExButton btn_Jump { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<TypewriterText>("text_Talk", out var value3);
			text_Talk = value3;
			__binding.TryGetVariableValue<ExButton>("btn_Jump", out var value4);
			btn_Jump = value4;
		}
	}

	private GuideStepNpcTalkTemplateData npcTalkData;

	private AudioPlayback voicePlayback;

	private AutoResetUniTaskCompletionSource showEndTask;

	private bool isShowEnd;

	private uint _delayHideTimer;

	protected UIB_UIN_GuideNpcTalkPos ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuideNpcTalkPos();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ui.text_Talk.UnRegisterOnContentComplete();
		StopVoice();
		StopHideTimer();
		if (showEndTask != null)
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = showEndTask;
			showEndTask = null;
			autoResetUniTaskCompletionSource.TrySetResult();
		}
	}

	protected override void AddUGUIListener()
	{
		ui.btn_Jump.onClick.AddListener(OnClickJumpBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		ui.text_Talk.OnUpdate(dt);
	}

	public async UniTask Show(GuideStepNpcTalkTemplateData data)
	{
		npcTalkData = data;
		Show();
		await ShowTalk();
	}

	private async UniTask ShowTalk()
	{
		if (npcTalkData.cvid != 0)
		{
			isShowEnd = false;
			CfgCV cfgCV = TableCenter.cv.Get(npcTalkData.cvid);
			string text = cfgCV.Text;
			PlayVoice(cfgCV.AudioID);
			LoadSpeakerIcon();
			SetTalkContent(text);
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = (showEndTask = AutoResetUniTaskCompletionSource.Create());
			ui.text_Talk.RegisterOnContentComplete(() =>
			{
				ShowContentComplete().Forget();
			});
			await autoResetUniTaskCompletionSource.Task;
		}
	}

	private void LoadSpeakerIcon()
	{
		CfgStoryNpc cfgStoryNpc = TableCenter.storyNpc.Get(npcTalkData.npcID);
		SetRawImageTexture(ui.image_Icon, cfgStoryNpc.HeadImage_fullPath);
	}

	private void PlayVoice(int voiceID)
	{
		if (voiceID != 0)
		{
			StopVoice();
			voicePlayback = ManagerCenter.Audio.PlayAudioById(voiceID);
			if (voicePlayback != null)
			{
				ObserveVoiceAsync(voicePlayback).Forget();
			}
		}
	}

	private async UniTask ObserveVoiceAsync(AudioPlayback playback)
	{
		try
		{
			await playback.ToUniTask();
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (voicePlayback == playback)
			{
				voicePlayback = null;
			}
		}
	}

	private void StopVoice()
	{
		AudioPlayback audioPlayback = voicePlayback;
		voicePlayback = null;
		if (audioPlayback != null)
		{
			ManagerCenter.Audio.StopAudioByBack(audioPlayback);
		}
	}

	private void SetTalkContent(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			ui.text_Talk.targetText = "";
		}
		else
		{
			if (GameDataCenter.PlayerData != null)
			{
				value = value.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
			}
			ui.text_Talk.targetText = value;
		}
		ui.text_Talk.Skip();
	}

	private void StopHideTimer()
	{
		if (_delayHideTimer != 0)
		{
			uint delayHideTimer = _delayHideTimer;
			_delayHideTimer = 0u;
			delayHideTimer.StopTimer();
		}
	}

	private async UniTask ShowContentComplete()
	{
		isShowEnd = true;
		StopHideTimer();
		try
		{
			_delayHideTimer = ManagerCenter.Timer.StartOneTimer(100f);
			await _delayHideTimer.AwaitTimer();
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (Exception)
		{
		}
		_delayHideTimer = 0u;
		base.Hide();
	}

	private void OnClickJumpBtn()
	{
		if (isShowEnd)
		{
			base.Hide();
			return;
		}
		ui.text_Talk.Skip();
		StopVoice();
	}
}

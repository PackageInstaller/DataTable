using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSItem : UIBaseNode
{
	protected class UIB_UIN_SMSItem
	{
		public GameObject left { get; protected set; }

		public GameObject right { get; protected set; }

		public ExImage leftHead { get; protected set; }

		public ExText leftText { get; protected set; }

		public ExImage rightHead { get; protected set; }

		public ExText rightText { get; protected set; }

		public ExButton leftVoiceButton { get; protected set; }

		public ExButton leftImageButton { get; protected set; }

		public ExButton rightImageButton { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("left", out var value);
			left = value;
			__binding.TryGetVariableValue<GameObject>("right", out var value2);
			right = value2;
			__binding.TryGetVariableValue<ExImage>("leftHead", out var value3);
			leftHead = value3;
			__binding.TryGetVariableValue<ExText>("leftText", out var value4);
			leftText = value4;
			__binding.TryGetVariableValue<ExImage>("rightHead", out var value5);
			rightHead = value5;
			__binding.TryGetVariableValue<ExText>("rightText", out var value6);
			rightText = value6;
			__binding.TryGetVariableValue<ExButton>("leftVoiceButton", out var value7);
			leftVoiceButton = value7;
			__binding.TryGetVariableValue<ExButton>("leftImageButton", out var value8);
			leftImageButton = value8;
			__binding.TryGetVariableValue<ExButton>("rightImageButton", out var value9);
			rightImageButton = value9;
		}
	}

	private int _audioId;

	private string _bigImagePath;

	private Action<string> _onImageClick;

	private AudioPlayback _voicePlayback;

	protected UIB_UIN_SMSItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		StopVoice();
	}

	protected override void AddUGUIListener()
	{
		ui.leftVoiceButton.onClick.AddListener(OnClickVoice);
		ui.leftImageButton.onClick.AddListener(OnClickImage);
		ui.rightImageButton.onClick.AddListener(OnClickImage);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		StopVoice();
	}

	public void SetData(int dialogCid, Action<string> onImageClick = null)
	{
		Show();
		StopVoice();
		_audioId = 0;
		_bigImagePath = null;
		_onImageClick = onImageClick;
		ui.leftVoiceButton.SetActive(isActive: false);
		ui.leftImageButton.SetActive(isActive: false);
		ui.rightImageButton.SetActive(isActive: false);
		ui.leftText.transform.parent.gameObject.SetActive(value: false);
		ui.rightText.transform.parent.gameObject.SetActive(value: false);
		CfgSMSDialog cfgSMSDialog = TableCenter.smsDialog.Get(dialogCid);
		if (cfgSMSDialog == null)
		{
			return;
		}
		if (cfgSMSDialog.CurrentPlayer == 0)
		{
			ui.left.SetActive(value: false);
			ui.right.SetActive(value: true);
			string text = cfgSMSDialog.Contents ?? string.Empty;
			if (GameDataCenter.PlayerData != null)
			{
				text = text.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
			}
			ui.rightText.text = text;
			ui.rightText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(text));
			CfgPlayerAvatar withoutError = TableCenter.playerAvatar.GetWithoutError(GameDataCenter.PlayerData.avatar);
			ui.rightHead.sprite = null;
			if (withoutError != null)
			{
				SetImageSprite(ui.rightHead, withoutError.Url_fullPath);
			}
			RefreshMedia(cfgSMSDialog, isLeft: false);
			return;
		}
		ui.left.SetActive(value: true);
		ui.right.SetActive(value: false);
		string text2 = cfgSMSDialog.Contents ?? string.Empty;
		if (GameDataCenter.PlayerData != null)
		{
			text2 = text2.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
		}
		ui.leftText.text = text2;
		ui.leftText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(text2));
		CfgSMSNpc cfgSMSNpc = TableCenter.smsNpc.Get(cfgSMSDialog.CurrentPlayer);
		if (cfgSMSNpc != null)
		{
			if (cfgSMSNpc.Type == 1)
			{
				GameDataCenter.PlayerData.soul.TryGetSoul(cfgSMSDialog.CurrentPlayer, out var soulData);
				CfgSoul cfgSoul = TableCenter.soul.Get(soulData.cid);
				int num = soulData.skinCid;
				if (num <= 0)
				{
					num = cfgSoul.DefaultSkin;
				}
				CfgSkin cfgSkin = TableCenter.skin.Get(num);
				SetImageSprite(ui.leftHead, cfgSkin.LittleStoryHeadIcon_fullPath);
			}
			else
			{
				SetImageSprite(ui.leftHead, cfgSMSNpc.HeadImage);
			}
		}
		RefreshMedia(cfgSMSDialog, isLeft: true);
	}

	private void RefreshMedia(CfgSMSDialog dialogCfg, bool isLeft)
	{
		_audioId = (isLeft ? dialogCfg.AudioID : 0);
		ui.leftVoiceButton.SetActive(isLeft && _audioId > 0);
		string text = null;
		if (!string.IsNullOrEmpty(dialogCfg.SmallImage))
		{
			text = dialogCfg.SmallImage_fullPath;
		}
		else if (!string.IsNullOrEmpty(dialogCfg.BigImage))
		{
			text = dialogCfg.BigImage_fullPath;
		}
		bool flag = !string.IsNullOrEmpty(dialogCfg.BigImage);
		_bigImagePath = (flag ? dialogCfg.BigImage_fullPath : null);
		ExButton exButton = (isLeft ? ui.leftImageButton : ui.rightImageButton);
		exButton.SetActive(!string.IsNullOrEmpty(text));
		exButton.enabled = flag;
		if (exButton.targetGraphic is ExImage img)
		{
			SetImageSprite(img, text);
		}
	}

	private void OnClickVoice()
	{
		if (_audioId > 0)
		{
			StopVoice();
			_voicePlayback = ManagerCenter.Audio.PlayAudioById(_audioId);
			if (_voicePlayback != null)
			{
				ObserveVoiceAsync(_voicePlayback).Forget();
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
			if (_voicePlayback == playback)
			{
				_voicePlayback = null;
			}
		}
	}

	private void StopVoice()
	{
		AudioPlayback voicePlayback = _voicePlayback;
		_voicePlayback = null;
		if (voicePlayback != null)
		{
			ManagerCenter.Audio.StopAudioByBack(voicePlayback);
		}
	}

	private void OnClickImage()
	{
		if (!string.IsNullOrEmpty(_bigImagePath))
		{
			_onImageClick?.Invoke(_bigImagePath);
		}
	}
}

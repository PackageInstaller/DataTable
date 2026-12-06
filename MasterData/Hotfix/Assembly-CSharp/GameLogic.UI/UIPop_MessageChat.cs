using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_MessageChat : UIBase
{
	public GameObject uiObj_closeMask;

	public UILabel uiLabel_chater;

	public UILabel uiLabel_brief;

	public GameObject uiObj_context;

	public UINode_messageContext uiNode_context;

	public UIGrid uiGrid_contextSelect;

	public Animation _animation_context;

	public GameObject uiObj_emo;

	public UINode_messageEmo uiNode_emo;

	public UIGrid uiGrid_emoSelect;

	public Animation _animation_emo;

	public UICtrl_MessageChatList uiCtrl_chatList;

	private Ctrl_Message _ctrl;

	private List<UINode_messageContext> _listContext = new List<UINode_messageContext>();

	private List<UINode_messageEmo> _listEmo = new List<UINode_messageEmo>();

	private bool _played;

	private bool _waitClick;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_EnableClose>(CallBack_EnableClose);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshChatInfo>(CallBack_RefreshChatInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshWaitData>(CallBack_RefreshWait);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshDialogData>(CallBack_RefreshDialog);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshSelectData>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshSystemData>(CallBack_RefreshSystem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_CleanUp>(CallBack_CleanUp);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Message>();
		GLMisc.StopSfxVoice();
		Singleton<PlayerManager>.Get().Master.ShowGirlSystem.Toggle = false;
		uiCtrl_chatList.ClearComponent();
		CallBack_RefreshSelect(null, init: true);
	}

	public override void RequestData()
	{
		base.RequestData();
		_played = false;
		_waitClick = true;
		_ctrl.RP_StartPlayCurrent();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		DelayInvoke(0.2f, null, () =>
		{
			if (!_played)
			{
				_played = true;
				Singleton<ShortMessageManager>.Get().StartPlayMessage();
			}
		});
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_EnableClose>(CallBack_EnableClose);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshChatInfo>(CallBack_RefreshChatInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshWaitData>(CallBack_RefreshWait);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshDialogData>(CallBack_RefreshDialog);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshSelectData>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshSystemData>(CallBack_RefreshSystem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_CleanUp>(CallBack_CleanUp);
		Singleton<ShortMessageManager>.Get().StopPlayMessage();
		Singleton<ShortMessageManager>.Get().IsIdle = true;
		uiCtrl_chatList.ClearComponent();
		_listContext.Clear();
		_listContext = null;
		_listEmo.Clear();
		_listEmo = null;
		Singleton<PlayerManager>.Get().Master.ShowGirlSystem.Toggle = true;
	}

	public override void CB_BottomBack()
	{
		if (!Singleton<ShortMessageManager>.Get().InEditor)
		{
			base.CB_BottomBack();
		}
	}

	public void CB_Click()
	{
		if (_waitClick)
		{
			_waitClick = false;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_SelectOption>()?.Invoke(Singleton<ShortMessageManager>.Get().StepId, MessageOptionType.Wait, 0);
		}
	}

	private void CallBack_EnableClose(bool enabled)
	{
		GLMisc.SetActive(uiObj_closeMask, enabled);
	}

	private void CallBack_RefreshChatInfo(GameData_CharacterSMSSender senderData)
	{
		if (senderData != null)
		{
			uiLabel_chater.text = senderData.name;
			uiLabel_brief.text = senderData.sign;
		}
	}

	private void CallBack_RefreshWait(MessageData_Wait messageData)
	{
		if (messageData != null && messageData.click != 0)
		{
			_waitClick = true;
		}
	}

	private void CallBack_RefreshDialog(MessageData_Dialog messageData, bool showAnim)
	{
		if (messageData != null)
		{
			uiCtrl_chatList.AddData(messageData, showAnim);
		}
	}

	private void CallBack_RefreshSelect(MessageData_SelectGroup messageData, bool init)
	{
		if (messageData == null)
		{
			if (GLMisc.GetActive(uiObj_context))
			{
				PlayNodeContextAnim(open: false);
			}
			if (GLMisc.GetActive(uiObj_emo))
			{
				PlayNodeEmoAnim(open: false);
			}
			if (init)
			{
				GLMisc.SetActive(uiObj_context, in_enable: false);
				GLMisc.SetActive(uiObj_emo, in_enable: false);
				uiCtrl_chatList.ResetSize(0);
				return;
			}
			_animation_context.Play("UIPop_MessageChat_spriteLine_Close");
			_animation_emo.Play("UIPop_MessageChat_spriteLine_Close2");
			DelayInvokeOnce(0.4f, null, () =>
			{
				GLMisc.SetActive(uiObj_context, in_enable: false);
				GLMisc.SetActive(uiObj_emo, in_enable: false);
				uiCtrl_chatList.ResetSize(0);
			});
		}
		else if (messageData.context != null && messageData.context.Length != 0)
		{
			GLMisc.SetActive(uiObj_context, in_enable: true);
			GLMisc.SetActive(uiObj_emo, in_enable: false);
			if (_listContext.Count < messageData.context.Length)
			{
				for (int num = 0; num < messageData.context.Length; num++)
				{
					if (num < _listContext.Count)
					{
						_listContext.get_Item(num).RefreshInfo(messageData.context[num], num);
						GLMisc.SetActive(_listContext.get_Item(num).gameObject, in_enable: true);
					}
					else
					{
						UINode_messageContext uINode_messageContext = GLMisc.Clone(uiNode_context.transform, uiGrid_contextSelect.transform).gameObject.SafeAddComponent<UINode_messageContext>();
						uINode_messageContext.RefreshInfo(messageData.context[num], num);
						_listContext.Add(uINode_messageContext);
					}
				}
			}
			else
			{
				for (int num2 = 0; num2 < _listContext.Count; num2++)
				{
					if (num2 < messageData.context.Length)
					{
						_listContext.get_Item(num2).RefreshInfo(messageData.context[num2], num2);
						GLMisc.SetActive(_listContext.get_Item(num2).gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(_listContext.get_Item(num2).gameObject, in_enable: false);
					}
				}
			}
			uiCtrl_chatList.ResetSize(1);
			uiGrid_contextSelect.Reposition();
			_animation_context.Play("UIPop_MessageChat_spriteLine_Open");
			PlayNodeContextAnim(open: true);
		}
		else
		{
			if (messageData.emo == null || messageData.emo.Length == 0)
			{
				return;
			}
			GLMisc.SetActive(uiObj_context, in_enable: false);
			GLMisc.SetActive(uiObj_emo, in_enable: true);
			if (_listEmo.Count < messageData.emo.Length)
			{
				for (int num3 = 0; num3 < messageData.emo.Length; num3++)
				{
					if (num3 < _listEmo.Count)
					{
						_listEmo.get_Item(num3).RefreshInfo(messageData.emo[num3], num3);
						GLMisc.SetActive(_listEmo.get_Item(num3).gameObject, in_enable: true);
					}
					else
					{
						UINode_messageEmo uINode_messageEmo = GLMisc.Clone(uiNode_emo.transform, uiGrid_emoSelect.transform).gameObject.SafeAddComponent<UINode_messageEmo>();
						uINode_messageEmo.RefreshInfo(messageData.emo[num3], num3);
						_listEmo.Add(uINode_messageEmo);
					}
				}
			}
			else
			{
				for (int num4 = 0; num4 < _listEmo.Count; num4++)
				{
					if (num4 < messageData.emo.Length)
					{
						_listEmo.get_Item(num4).RefreshInfo(messageData.emo[num4], num4);
						GLMisc.SetActive(_listEmo.get_Item(num4).gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(_listEmo.get_Item(num4).gameObject, in_enable: false);
					}
				}
			}
			uiCtrl_chatList.ResetSize(2);
			uiGrid_emoSelect.Reposition();
			GLMisc.PlayAnimation(_animation_emo.transform, "UIPop_MessageChat_spriteLine_Open2");
			PlayNodeEmoAnim(open: true);
		}
	}

	private void CallBack_RefreshSystem(MessageData_System messageData)
	{
		if (messageData != null)
		{
			uiCtrl_chatList.AddData(messageData);
		}
	}

	private void CallBack_CleanUp()
	{
		uiCtrl_chatList.ClearComponent();
		CallBack_RefreshSelect(null, init: true);
		uiCtrl_chatList.ResetDraggablePanelPosition();
	}

	private void PlayNodeContextAnim(bool open)
	{
		if (_listContext == null)
		{
			return;
		}
		for (int i = 0; i < _listContext.Count; i++)
		{
			if (open)
			{
				_listContext.get_Item(i).PlayOpenAnim();
			}
			else
			{
				_listContext.get_Item(i).PlayCloseAnim();
			}
		}
	}

	private void PlayNodeEmoAnim(bool open)
	{
		if (_listEmo == null)
		{
			return;
		}
		for (int i = 0; i < _listEmo.Count; i++)
		{
			if (open)
			{
				_listEmo.get_Item(i).PlayOpenAnim();
			}
			else
			{
				_listEmo.get_Item(i).PlayCloseAnim();
			}
		}
	}
}

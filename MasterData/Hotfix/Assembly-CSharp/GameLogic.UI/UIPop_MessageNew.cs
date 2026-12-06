using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_MessageNew : UIBase
{
	public UIGrid uiGrid_message;

	public Transform uiTrans_addto;

	private List<UIComponent_messageNew> _listMessage = new List<UIComponent_messageNew>();

	private Ctrl_Message _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MessageNew_RefreshContent>(Callback_RefreshContent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MessageTip_MessageFinish>(Callback_FinishMessage);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Message>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestUnreadMessage();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MessageNew_RefreshContent>(Callback_RefreshContent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MessageTip_MessageFinish>(Callback_FinishMessage);
	}

	private void Callback_RefreshContent(List<MessageProcess> listMessage)
	{
		ClearComponent();
		UpdateUI(listMessage);
	}

	private void Callback_FinishMessage(int messageId)
	{
		if (_listMessage == null)
		{
			return;
		}
		for (int i = 0; i < _listMessage.Count; i++)
		{
			if (_listMessage.get_Item(i).MessageId == messageId)
			{
				UIComponent_messageNew in_component = _listMessage.get_Item(i);
				_listMessage.RemoveAt(i);
				GLMisc.ReleaseUIComponent(in_component);
				break;
			}
		}
		if (_listMessage.Count > 0)
		{
			uiGrid_message.Reposition();
		}
		else
		{
			CB_BottomBack();
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listMessage.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listMessage.get_Item(i));
		}
		_listMessage.Clear();
	}

	private void UpdateUI(List<MessageProcess> listMessage)
	{
		if (listMessage != null)
		{
			for (int i = 0; i < listMessage.Count; i++)
			{
				MessageProcess messageProcess = listMessage.get_Item(i);
				CreateComponent(messageProcess.messageId, messageProcess.words, messageProcess.Sender);
			}
		}
		uiGrid_message.Reposition();
	}

	private void CreateComponent(int messageId, string words, GameData_CharacterSMSSender messageData)
	{
		if (messageData != null)
		{
			UIComponent_messageNew uIComponent = GLMisc.GetUIComponent<UIComponent_messageNew>(Name_UIComponent.UIComponent_messageNew, uiTrans_addto);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(messageId, words, messageData);
				_listMessage.Add(uIComponent);
			}
		}
	}
}

using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Message : UIController<MessageModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_SelectOption>(CallBack_SelectOption);
		Singleton<SignalManager>.Get().Subscribe<Signal_Message_Finish>(CallBack_FinishMessage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Message_CheckGift>(CallBack_CheckGift);
		Singleton<SignalManager>.Get().Subscribe<Signal_Message_CheckPic>(CallBack_CheckPic);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_SelectOption>(CallBack_SelectOption);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Message_Finish>(CallBack_FinishMessage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Message_CheckGift>(CallBack_CheckGift);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Message_CheckPic>(CallBack_CheckPic);
	}

	public void RP_RequestUnreadMessage()
	{
		FlushData_RefreshUnreadMessage();
	}

	public void RP_RequestFinishMessage()
	{
		FlushData_RefreshFinishMessage();
	}

	public void RP_StartPlayCurrent()
	{
		FlushData_RefreshChatInfo();
	}

	public void RP_RefreshGift()
	{
		FlushData_RefreshGiftInfo();
	}

	public void RP_RefreshPic()
	{
		FlushData_RefreshPicInfo();
	}

	public void RP_GetGift()
	{
		if (Singleton<ShortMessageManager>.Get().InEditor)
		{
			if (Model.Gift != null && Model.Gift.gift != null && Model.Gift.gift.reward != 0 && Model.Gift.gift.state == 1)
			{
				int reward = Model.Gift.gift.reward;
				if (Model.Gift == null || Model.Gift.gift == null)
				{
					Model.Gift.gift.state = 2;
				}
				if (MonoSingleton<UIMgr>.Valid())
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_MessageGift });
				}
				CallBack_SelectOption(Singleton<ShortMessageManager>.Get().StepId, MessageOptionType.Get, reward);
			}
		}
		else
		{
			if (Model.Gift == null || Model.Gift.gift == null || Model.Gift.gift.reward == 0 || Model.Gift.gift.state != 1)
			{
				return;
			}
			int giftIndex = Model.Gift.gift.reward;
			MessageProcess current = Singleton<ShortMessageManager>.Get().Current;
			if (current == null || !current.Valid())
			{
				return;
			}
			Singleton<ShortMessageManager>.Get().Proto_GetMessageGift(current.messageId, giftIndex, () =>
			{
				if (Model.Gift == null || Model.Gift.gift == null)
				{
					Model.Gift.gift.state = 2;
				}
				if (MonoSingleton<UIMgr>.Valid())
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_MessageGift });
				}
				CallBack_SelectOption(Singleton<ShortMessageManager>.Get().StepId, MessageOptionType.Get, giftIndex);
			}, () =>
			{
				CallBack_SelectOption(Singleton<ShortMessageManager>.Get().StepId, MessageOptionType.Get, giftIndex);
			});
		}
	}

	private void CallBack_SelectOption(int stepId, MessageOptionType option, int index)
	{
		if (option.Equals(MessageOptionType.Select))
		{
			GameTimer.Create(0.6f, null, () =>
			{
				SelectOption(stepId, option, index);
			});
		}
		else
		{
			SelectOption(stepId, option, index);
		}
	}

	private void SelectOption(int stepId, MessageOptionType option, int index)
	{
		if (Singleton<ShortMessageManager>.Get().InEditor)
		{
			Singleton<ShortMessageManager>.Get().LaunchEventOption(option, index);
			return;
		}
		MessageProcess current = Singleton<ShortMessageManager>.Get().Current;
		if (current != null && current.Valid())
		{
			Singleton<ShortMessageManager>.Get().Proto_UpdateMessageStep(current.messageId, stepId, option, index, () =>
			{
				Singleton<ShortMessageManager>.Get().LaunchEventOption(option, index);
			}, null);
		}
	}

	private void CallBack_FinishMessage()
	{
		if (Singleton<ShortMessageManager>.Get().InEditor)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_EnableClose>()?.Invoke(enabled: false);
			return;
		}
		MessageProcess current = Singleton<ShortMessageManager>.Get().Current;
		if (current != null && current.Valid() && !current.finish)
		{
			Singleton<ShortMessageManager>.Get().Proto_FinishMessage(current.messageId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Message_EnableClose>()?.Invoke(enabled: false);
			}, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Message_EnableClose>()?.Invoke(enabled: false);
			});
		}
	}

	private void CallBack_CheckGift(MessageData_Dialog messageData)
	{
		Model.Gift = messageData;
		if (messageData != null && messageData.gift != null && messageData.gift.state == 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageGift });
		}
	}

	private void CallBack_CheckPic(MessageData_Dialog messageData)
	{
		Model.Pic = messageData;
		if (messageData != null && !string.IsNullOrEmpty(messageData.pic))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessagePic });
		}
	}

	private void FlushData_RefreshUnreadMessage()
	{
		List<MessageProcess> unreadDailyMessage = Singleton<ShortMessageManager>.Get().GetUnreadDailyMessage();
		Singleton<SignalManager>.Get().Find<Signal_Flush_MessageNew_RefreshContent>()?.Invoke(unreadDailyMessage);
	}

	private void FlushData_RefreshFinishMessage()
	{
		Dictionary<int, List<GameData_CharacterSMS>> finishDailyMessage = Singleton<ShortMessageManager>.Get().GetFinishDailyMessage();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshHistory>()?.Invoke(finishDailyMessage);
	}

	private void FlushData_RefreshChatInfo()
	{
		MessageProcess current = Singleton<ShortMessageManager>.Get().Current;
		if (current != null && current.Valid())
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_EnableClose>()?.Invoke(current.Data.type == 1);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshChatInfo>()?.Invoke(current.Sender);
		}
	}

	private void FlushData_RefreshGiftInfo()
	{
		if (Model.Gift != null && Model.Gift.gift != null && Model.Gift.gift.state == 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshGift>()?.Invoke(Model.Gift);
		}
	}

	private void FlushData_RefreshPicInfo()
	{
		if (Model.Pic != null && !string.IsNullOrEmpty(Model.Pic.pic))
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Message_RefreshPic>()?.Invoke(Model.Pic);
		}
	}
}

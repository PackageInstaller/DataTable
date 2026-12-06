using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_PlayerInfo : UIController<PlayerInfoModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_PlayerInfo_SetPortraitSuccess>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Subscribe<Signal_PlayerInfo_SetShowBuddySuccess>(CallBack_RefreshShowBuddy);
		Singleton<SignalManager>.Get().Subscribe<Signal_PlayerInfo_RenameSuccess>(CallBack_RefreshName);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_PlayerInfo_SetPortraitSuccess>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_PlayerInfo_SetShowBuddySuccess>(CallBack_RefreshShowBuddy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_PlayerInfo_RenameSuccess>(CallBack_RefreshName);
	}

	public void RP_RequestData()
	{
		Player current = Model.Current;
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshBaseInfo>()?.Invoke(current);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshSign>()?.Invoke(current.Sign);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshPortrait>()?.Invoke(Model.GetCurrentPortrait(), Model.GetCurrentBox());
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshCharacterBg>()?.Invoke(current.Cover);
		Buddy[] showBuddyList = GetShowBuddyList();
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_ShowBuddy>()?.Invoke(showBuddyList);
		current.CheckPlayerPortraitExpire();
	}

	private Buddy[] GetShowBuddyList()
	{
		List<Buddy> list = new List<Buddy>();
		Buddy[] collection = Model.Current.BuddySubSystem.Collection;
		if (collection != null)
		{
			for (int i = 0; i < collection.Length; i++)
			{
				list.Add(collection[i]);
			}
		}
		if (list.Count > 0)
		{
			list.Sort((Buddy x, Buddy y) => (x.Power == y.Power) ? (y.ID - x.ID) : (y.Power - x.Power));
		}
		Buddy[] array = new Buddy[Player.SHOW_BUDDY_SLOT_MAX];
		for (int num = 0; num < array.Length; num++)
		{
			if (num < list.Count)
			{
				array[num] = list.get_Item(num);
			}
			else
			{
				array[num] = null;
			}
		}
		return array;
	}

	public void RP_GotoRename()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_EditName });
	}

	public void RP_OpenPopSetPortrait()
	{
	}

	public void RP_SetShowBuddy()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PlayerInfo_EditShowBuddy });
	}

	public void RP_SubmitSign(string sign)
	{
		string url = Proto_Player_setSign.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setSign proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Model.Current.Sign = sign;
				Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshSign>()?.Invoke(sign);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_EditSign });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					"UI_Set_Success",
					string.Empty
				});
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, sign);
	}

	public void RP_SetCover(int id)
	{
		string url = Proto_Player_setCover.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_setCover proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Model.Current.Cover = id;
				CommonUI.ShowFloatText(GLMisc.StringText("UI_PlayerInfo_SetCoverSuccess"));
				Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshCharacterBg>()?.Invoke(Model.Current.Cover);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id);
	}

	public void RP_SwitchChacterBg()
	{
		CommonUI.OpenSelectCharacter((Model.Current.Cover == 0) ? 1 : Model.Current.Cover, (int id) =>
		{
			if (id > 0)
			{
				RP_SetCover(id);
			}
		});
	}

	private void CallBack_RefreshPortrait()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshPortrait>()?.Invoke(Model.GetCurrentPortrait(), Model.GetCurrentBox());
	}

	private void CallBack_RefreshShowBuddy()
	{
		Player current = Model.Current;
		Buddy[] array = new Buddy[Player.SHOW_BUDDY_SLOT_MAX];
		for (int i = 0; i < current.ShowBuddys.Length; i++)
		{
			if (i < array.Length)
			{
				array[i] = current.BuddySubSystem.GetBuddy(current.ShowBuddys[i]);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_ShowBuddy>()?.Invoke(array);
	}

	private void CallBack_RefreshName()
	{
		Player current = Model.Current;
		Singleton<SignalManager>.Get().Find<Signal_Flush_PlayerInfo_RefreshName>()?.Invoke(current.Name);
	}
}

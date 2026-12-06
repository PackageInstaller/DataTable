using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_FriendDetail : UIController<FriendDetailModel>
{
	public ProtoData_Friend__brief Brief
	{
		get
		{
			return Model.Brief;
		}
		set
		{
			Model.Brief = value;
		}
	}

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void SearchAndSetBrief(string code, Action succeess)
	{
		Singleton<FriendManager>.Get().Proto_Friend_searchUser(code, (ProtoData_Friend__brief brief) =>
		{
			if (brief != null)
			{
				Brief = brief;
				succeess?.Invoke();
			}
		});
	}

	public void RP_AddFriend()
	{
		if (Model.Brief.user_id == Singleton<PlayerManager>.Get().Master.UserID)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_Friend_Self"));
			return;
		}
		if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListFriend, Model.Brief.user_id))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_Friend_Already"));
			return;
		}
		if (Singleton<FriendManager>.Get().ListFriend.Count >= GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_NUM_MAX))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText11"));
			return;
		}
		Singleton<FriendManager>.Get().Proto_Friend_AddFriend(Model.Brief.user_id, () =>
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText16"));
		});
	}

	public void RP_RemoveFriend(Action action)
	{
		if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListFriend, Model.Brief.user_id))
		{
			Singleton<FriendManager>.Get().Proto_Friend_DeleteFriend(Model.Brief.user_id, () =>
			{
				action?.Invoke();
				CommonUI.ShowFloatText(GLMisc.StringText("UI_Friend_RemoveAlready"));
			});
		}
	}

	public void RP_Refuse()
	{
		if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListApply, Model.Brief.user_id))
		{
			Singleton<FriendManager>.Get().Proto_Friend_AgreeFriendApply(agree: false, Model.Brief.user_id, () =>
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Friend_RefuseAlready"));
			});
		}
	}

	public void RP_Agree()
	{
		if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListApply, Model.Brief.user_id))
		{
			Singleton<FriendManager>.Get().Proto_Friend_AgreeFriendApply(agree: true, Model.Brief.user_id, () =>
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Friend_AgreeAlready"));
				Singleton<FriendManager>.Get().AddNewFriend(Model.Brief);
			});
		}
	}

	public void RP_SetBlackList()
	{
		if (Singleton<FriendManager>.Get().InList(Singleton<FriendManager>.Get().ListBlack, Model.Brief.user_id))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText34"));
			return;
		}
		List<int> list = new List<int> { Model.Brief.user_id };
		Singleton<FriendManager>.Get().Proto_Friend_AddBlackList(list, () =>
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText34"));
		});
	}
}

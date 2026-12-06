using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_friend : UIComponentBase
{
	[Header("基础信息")]
	public UILabel label_name;

	public UILabel label_level;

	public UILabel label_offline;

	public UI2DSprite sprite_portrait;

	public UI2DSprite sprite_box;

	[Header("按钮组")]
	public Transform trans_getStamina;

	public Transform trans_getStaminaMask;

	public Transform trans_giveStamina;

	public Transform trans_giveStaminaMask;

	public Transform trans_refuse;

	public Transform trans_accept;

	public Transform trans_black;

	public Transform trans_add;

	public Transform trans_blackMove;

	public Transform trans_selected;

	private Action _clickAction;

	private ProtoData_Friend__brief _Friend__Brief;

	public override void Reset()
	{
		_clickAction = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_clickAction?.Invoke();
	}

	public void RefreshData(ProtoData_Friend__brief friendData, Action click = null)
	{
		_clickAction = click;
		_Friend__Brief = friendData;
		if (_Friend__Brief != null)
		{
			RefreshBaseInfo(friendData);
			RefreshGiveStamina(isShow: false, isMask: false);
			RefreshGetStamina(isShow: false, isMask: false);
			RefreshRefuse(isShow: false);
			RefreshAccept(isShow: false);
			RefreshBlack(isShow: false);
			RefreshAddFriend(isShow: false);
			RefreshBlackMove(isShow: false);
			RefreshSelected(isSelect: false);
		}
	}

	private void RefreshBaseInfo(ProtoData_Friend__brief friendData)
	{
		GLMisc.SetText(label_name, friendData.user_name);
		GLMisc.SetText(label_level, friendData.lvl.ToString());
		long time = Misc.GetTimestamp() - friendData.last_login_at / 1000;
		GLMisc.SetText(label_offline, Misc.GetTimeLine(time));
		GLMisc.SetPlayerPortrait(sprite_portrait, friendData.portrait_0, sprite_box, friendData.portrait_1);
	}

	public void RefreshGiveStamina(bool isShow, bool isMask)
	{
		GLMisc.SetActive(trans_giveStamina, isShow);
		GLMisc.SetActive(trans_giveStaminaMask, isMask);
	}

	public void RefreshGetStamina(bool isShow, bool isMask)
	{
		GLMisc.SetActive(trans_getStamina, isShow);
		GLMisc.SetActive(trans_getStaminaMask, isMask);
	}

	public void RefreshRefuse(bool isShow)
	{
		GLMisc.SetActive(trans_refuse, isShow);
	}

	public void RefreshAccept(bool isShow)
	{
		GLMisc.SetActive(trans_accept, isShow);
	}

	public void RefreshBlack(bool isShow)
	{
		GLMisc.SetActive(trans_black, isShow);
	}

	public void RefreshAddFriend(bool isShow)
	{
		GLMisc.SetActive(trans_add, isShow);
	}

	public void RefreshBlackMove(bool isShow)
	{
		GLMisc.SetActive(trans_blackMove, isShow);
	}

	public void RefreshSelected(bool isSelect)
	{
		GLMisc.SetActive(trans_selected, isSelect);
	}

	public void CB_ClickHeadBtn()
	{
		if (_Friend__Brief != null)
		{
			CommonUI.ShowFriendDetail(_Friend__Brief.user_code);
		}
	}

	public void CB_ClickGiveStaminaBtn()
	{
		if (_Friend__Brief.send_gift == 1)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText19"));
			return;
		}
		Singleton<FriendManager>.Get().proto_Friend__sendGift(_Friend__Brief.user_id, () =>
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText18"));
		});
	}

	public void CB_ClickGetStaminaBtn()
	{
		Singleton<FriendManager>.Get().proto_Friend__receiveGift(new List<int> { _Friend__Brief.user_id }, () =>
		{
		});
	}

	public void CB_ClickRefuseBtn()
	{
		if (_Friend__Brief != null)
		{
			Singleton<FriendManager>.Get().Proto_Friend_AgreeFriendApply(agree: false, _Friend__Brief.user_id, () =>
			{
			});
		}
	}

	public void CB_ClickAcceptBtn()
	{
		if (_Friend__Brief != null)
		{
			Singleton<FriendManager>.Get().Proto_Friend_AgreeFriendApply(agree: true, _Friend__Brief.user_id, () =>
			{
			});
		}
	}

	public void CB_ClickBlackBtn()
	{
		if (_Friend__Brief != null)
		{
			Singleton<FriendManager>.Get().Proto_Friend_AddBlackList(new List<int> { _Friend__Brief.user_id }, () =>
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText34"));
			});
		}
	}

	public void CB_ClickAddFriendBtn()
	{
		if (_Friend__Brief != null)
		{
			Singleton<FriendManager>.Get().Proto_Friend_AddFriend(_Friend__Brief.user_id, () =>
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText16"));
			});
		}
	}

	public void CB_ClickBlackMoveBtn()
	{
		if (_Friend__Brief != null)
		{
			Singleton<FriendManager>.Get().Proto_Friend_RemoveBlackList(new List<int> { _Friend__Brief.user_id }, () =>
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText17"));
			});
		}
	}
}

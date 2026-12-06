using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_messageChatSelf : UIComponentBase
{
	private static readonly int CONTEXT_BG_WIDTH_INCRE = 78;

	private static readonly int CONTEXT_BG_HEIGHT_INCRE = 32;

	private static readonly int EMO_BG_WIDTH = 272;

	private static readonly int EMO_BG_HEIGHT = 242;

	private static readonly int GIFT_BG_WIDTH = 496;

	private static readonly int GIFT_BG_HEIGHT = 202;

	private static readonly string EMO_PATH = "Message/Emo";

	private static readonly string PLAYER_NAME_SIGN = "{#PLAYERNAME}";

	private static readonly string PLAYER_PORT_SIGN = "{#PLAYERPORT}";

	private static readonly string PLAYER_PORTRAIT = "PlayerPort";

	public UI2DSprite uiSprite_portrait;

	public UILabel uiLabel_name;

	public GameObject uiObj_context;

	public UILabel uiLabel_context;

	public UI2DSprite uiSprite_bg;

	public GameObject uiObj_emo;

	public UITexture uiTexture_emo;

	public GameObject uiObj_gift;

	public UILabel uiLabel_giftDesc;

	public UILabel uiLabel_state;

	public UIWidget uiWidget_gift;

	private MessageData_Dialog _data;

	private UICtrl_MessageChatList _list;

	public override void Reset()
	{
		_data = null;
		_list = null;
	}

	public void RefreshData(MessageData_Dialog messageData, UICtrl_MessageChatList list, bool showAnim)
	{
		if (messageData != null)
		{
			_data = messageData;
			_list = list;
			RefreshInfo(messageData.name, messageData.portrait);
			GLMisc.SetActive(uiObj_context, in_enable: false);
			GLMisc.SetActive(uiObj_emo, in_enable: false);
			GLMisc.SetActive(uiObj_gift, in_enable: false);
			if (messageData.gift != null && messageData.gift.state > 0)
			{
				RefreshGift(messageData.gift);
				PlayGiftShow(showAnim);
			}
			else if (!string.IsNullOrEmpty(messageData.emo))
			{
				RefreshEmo(messageData.emo);
				PlayEmoShow(showAnim);
			}
			else
			{
				RefreshContext(messageData.context);
				PlayContextShow(showAnim);
			}
		}
	}

	public void RefreshInfo(string name, string portrait)
	{
		string newValue = Singleton<PlayerManager>.Get().Master.Name;
		string newValue2 = PLAYER_PORTRAIT + Singleton<PlayerManager>.Get().Master.Sex;
		uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(portrait.Replace(PLAYER_PORT_SIGN, newValue2));
		name = Localization.Get(name);
		uiLabel_name.text = name.Replace(PLAYER_NAME_SIGN, newValue);
	}

	public void RefreshContext(string context)
	{
		string newValue = Singleton<PlayerManager>.Get().Master.Name;
		context = Localization.Get(context);
		context = context.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_BACKSLASH, "\\");
		context = context.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_COMMA, ",");
		context = context.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_QUOT, "\"");
		uiLabel_context.text = context.Replace(PLAYER_NAME_SIGN, newValue);
		uiSprite_bg.height = uiLabel_context.height + 32;
	}

	public void RefreshEmo(string emo)
	{
		uiTexture_emo.mainTexture = GLMisc.LoadUITexture(emo, EMO_PATH);
	}

	public void RefreshGift(MessageData_Gift gift)
	{
		if (gift != null)
		{
			string newValue = Singleton<PlayerManager>.Get().Master.Name;
			string text = Localization.Get(gift.key);
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_BACKSLASH, "\\");
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_COMMA, ",");
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_QUOT, "\"");
			uiLabel_giftDesc.text = text.Replace(PLAYER_NAME_SIGN, newValue);
			if (gift.state == 2)
			{
				uiLabel_state.text = Localization.Get("UI_Message_GotGift");
				uiWidget_gift.alpha = 0.5f;
			}
			else
			{
				uiLabel_state.text = Localization.Get("UI_Message_GetGift");
				uiWidget_gift.alpha = 1f;
			}
		}
	}

	private void PlayContextShow(bool showAnim)
	{
		int width = uiLabel_context.width;
		int height = uiLabel_context.height;
		if (showAnim)
		{
			TweenWidth tweenWidth = TweenWidth.Begin(uiSprite_bg, ShortMessageManager.MESSAGE_BUBBLE_DURATION, width + CONTEXT_BG_WIDTH_INCRE);
			TweenHeight tweenHeight = TweenHeight.Begin(uiSprite_bg, ShortMessageManager.MESSAGE_BUBBLE_DURATION, height + CONTEXT_BG_HEIGHT_INCRE);
			tweenWidth.method = UITweener.Method.EaseOut;
			tweenHeight.method = UITweener.Method.EaseOut;
			tweenWidth.SetOnFinished(() =>
			{
				if (uiObj_context != null)
				{
					GLMisc.SetActive(uiObj_context, in_enable: true);
				}
				if (_list != null)
				{
					_list.ResetPosition();
				}
			});
		}
		else
		{
			uiSprite_bg.width = width + CONTEXT_BG_WIDTH_INCRE;
			uiSprite_bg.height = height + CONTEXT_BG_HEIGHT_INCRE;
			GLMisc.SetActive(uiObj_context, in_enable: true);
			if (_list != null)
			{
				_list.ResetPosition();
			}
		}
	}

	private void PlayEmoShow(bool showAnim)
	{
		if (showAnim)
		{
			TweenWidth tweenWidth = TweenWidth.Begin(uiSprite_bg, ShortMessageManager.MESSAGE_BUBBLE_DURATION, EMO_BG_WIDTH);
			TweenHeight tweenHeight = TweenHeight.Begin(uiSprite_bg, ShortMessageManager.MESSAGE_BUBBLE_DURATION, EMO_BG_HEIGHT);
			tweenWidth.method = UITweener.Method.EaseOut;
			tweenHeight.method = UITweener.Method.EaseOut;
			tweenWidth.SetOnFinished(() =>
			{
				if (uiObj_emo != null)
				{
					GLMisc.SetActive(uiObj_emo, in_enable: true);
				}
				if (_list != null)
				{
					_list.ResetPosition();
				}
			});
		}
		else
		{
			uiSprite_bg.width = EMO_BG_WIDTH;
			uiSprite_bg.height = EMO_BG_HEIGHT;
			GLMisc.SetActive(uiObj_emo, in_enable: true);
			if (_list != null)
			{
				_list.ResetPosition();
			}
		}
	}

	private void PlayGiftShow(bool showAnim)
	{
		if (showAnim)
		{
			TweenWidth tweenWidth = TweenWidth.Begin(uiSprite_bg, ShortMessageManager.MESSAGE_BUBBLE_DURATION, GIFT_BG_WIDTH);
			TweenHeight tweenHeight = TweenHeight.Begin(uiSprite_bg, ShortMessageManager.MESSAGE_BUBBLE_DURATION, GIFT_BG_HEIGHT);
			tweenWidth.method = UITweener.Method.EaseOut;
			tweenHeight.method = UITweener.Method.EaseOut;
			tweenWidth.SetOnFinished(() =>
			{
				if (uiObj_gift != null)
				{
					GLMisc.SetActive(uiObj_gift, in_enable: true);
				}
				if (_list != null)
				{
					_list.ResetPosition();
				}
			});
		}
		else
		{
			uiSprite_bg.width = GIFT_BG_WIDTH;
			uiSprite_bg.height = GIFT_BG_HEIGHT;
			GLMisc.SetActive(uiObj_gift, in_enable: true);
			if (_list != null)
			{
				_list.ResetPosition();
			}
		}
	}
}

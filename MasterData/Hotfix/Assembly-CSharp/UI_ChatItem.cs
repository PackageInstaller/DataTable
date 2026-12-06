using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class UI_ChatItem : MonoBehaviour
{
	public Transform _childLeft;

	public UI2DSprite _spriteHeadLeft;

	public UI2DSprite _spriteFrameLeft;

	public UILabel _uiLabelLevelLeft;

	public UILabel _uiLabelNameLeft;

	public UILabel _uiLabelContentLeft;

	public UILabel _uiLabelTimeLeft;

	public Transform _childRight;

	public UI2DSprite _spriteHeadRight;

	public UI2DSprite _spriteFrameRight;

	public UILabel _uiLabelLevelRight;

	public UILabel _uiLabelContentRight;

	public UILabel _uiLabelTimeRight;

	public void RefreshSelfChatItem(ChatData chatData)
	{
		GLMisc.SetActive(_childLeft, in_enable: false);
		GLMisc.SetActive(_childRight, in_enable: true);
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		GLMisc.SetPlayerPortrait(_spriteHeadRight, master.Portrait_headId, _spriteFrameRight, master.Portrait_boxId);
		GLMisc.SetText(_uiLabelLevelRight, master.Level.ToString());
		string text = FilterChatContent(chatData.msgContent);
		_uiLabelContentRight.width = GetChatLabelWidth(_uiLabelContentRight.trueTypeFont, text);
		GLMisc.SetText(_uiLabelContentRight, text);
		string chatTimeLine = GetChatTimeLine(isOnline: false, chatData.sendTime);
		GLMisc.SetText(_uiLabelTimeRight, chatTimeLine);
	}

	public void RefreshFriendChatItem(ChatData chatData, ProtoData_Friend__brief chatPlayerData)
	{
		GLMisc.SetActive(_childLeft, in_enable: true);
		GLMisc.SetActive(_childRight, in_enable: false);
		string text = FilterChatContent(chatData.msgContent);
		_uiLabelContentLeft.width = GetChatLabelWidth(_uiLabelContentLeft.trueTypeFont, text);
		GLMisc.SetText(_uiLabelContentLeft, text);
		string chatTimeLine = GetChatTimeLine(isOnline: false, chatData.sendTime);
		GLMisc.SetText(_uiLabelTimeLeft, chatTimeLine);
	}

	public void RefreshWorldPlayerChatItem(ChatData chatData)
	{
		GLMisc.SetActive(_childLeft, in_enable: true);
		GLMisc.SetActive(_childRight, in_enable: false);
		GLMisc.SetPlayerPortrait(_spriteHeadLeft, chatData._headId, _spriteFrameLeft, chatData._boxId);
		GLMisc.SetText(_uiLabelNameLeft, chatData.userName);
		GLMisc.SetText(_uiLabelLevelLeft, chatData.level.ToString());
		string text = FilterChatContent(chatData.msgContent);
		_uiLabelContentLeft.width = GetChatLabelWidth(_uiLabelContentLeft.trueTypeFont, text);
		GLMisc.SetText(_uiLabelContentLeft, text);
		string chatTimeLine = GetChatTimeLine(isOnline: false, chatData.sendTime);
		GLMisc.SetText(_uiLabelTimeLeft, chatTimeLine);
	}

	private string FilterChatContent(string content)
	{
		return MonoSingleton<VGMain>.Get().CheckAndReplaceBlackWords(content);
	}

	private string GetChatTimeLine(bool isOnline, ulong time)
	{
		long time2 = Misc.GetTimestamp() - long.Parse(time.ToString());
		string empty = string.Empty;
		if (isOnline)
		{
			return Localization.Get("Code_UI_OnlineText");
		}
		return Misc.GetTimeLine(time2);
	}

	private int GetChatLabelWidth(Font font, string str)
	{
		return GLMisc.GetStringWidthByFont(font, str, 30);
	}
}

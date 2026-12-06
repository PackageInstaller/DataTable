using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UIComponent_messageNew : UIComponentBase
{
	public UI2DSprite uiSprite_from;

	public UILabel uiLabel_name;

	public UILabel uiLabel_content;

	private int _messageId;

	public int MessageId => _messageId;

	public override void Reset()
	{
		_messageId = 0;
	}

	public override void DoClick()
	{
		base.DoClick();
		Singleton<SignalManager>.Get().Find<Signal_Message_ReadDaily>()?.Invoke(_messageId);
	}

	public void RefreshData(int messageId, string words, GameData_CharacterSMSSender senderData)
	{
		if (senderData != null)
		{
			_messageId = messageId;
			uiSprite_from.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(senderData.icon);
			uiLabel_name.text = senderData.name;
			words = Localization.Get(words);
			words = words.Replace("{#PLAYERNAME}", Singleton<PlayerManager>.Get().Master.Name);
			words = words.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_BACKSLASH, "\\");
			words = words.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_COMMA, ",");
			words = words.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_QUOT, "\"");
			(string, bool) subString = GLMisc.GetSubString(words, 20);
			if (subString.Item2)
			{
				uiLabel_content.text = subString.Item1 + "...";
			}
			else
			{
				uiLabel_content.text = subString.Item1;
			}
		}
	}
}

using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.UI;

public class UIPop_MessageGift : UIBase
{
	private static readonly string PLAYER_NAME_SIGN = "{#PLAYERNAME}";

	public UILabel uiLabel_sender;

	public UI2DSprite uiSprite_gift;

	public UILabel uiLabel_brief;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshGift>(CallBack_RefreshGiftInfo);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Message>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RefreshGift();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshGift>(CallBack_RefreshGiftInfo);
	}

	public void CB_Click()
	{
		_ctrl.RP_GetGift();
	}

	private void CallBack_RefreshGiftInfo(MessageData_Dialog giftData)
	{
		if (giftData != null && giftData.gift != null && giftData.gift.state != 0)
		{
			name = Localization.Get(name);
			uiLabel_sender.text = giftData.name;
			uiSprite_gift.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(giftData.portrait);
			string newValue = Singleton<PlayerManager>.Get().Master.Name;
			string text = Localization.Get(giftData.gift.key);
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_BACKSLASH, "\\");
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_COMMA, ",");
			text = text.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_QUOT, "\"");
			uiLabel_brief.text = text.Replace(PLAYER_NAME_SIGN, newValue);
		}
	}
}

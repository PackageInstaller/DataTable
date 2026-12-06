using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIOverlay_MessageDaily : UIBase
{
	public GameObject uiObj_nodeDetail;

	public GameObject uiObj_nodeBrief;

	public UI2DSprite uiSprite_from;

	public UILabel uiLabel_name;

	public UILabel uiLabel_content;

	private int _messageId;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MessageTip_NewMessage>(CallBack_RefreshMessage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MessageTip_MessageChecked>(CallBack_MessageChecked);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MessageTip_EnableOverlayMessage>(CallBack_EnableVisible);
		_messageId = 0;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MessageTip_NewMessage>(CallBack_RefreshMessage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MessageTip_MessageChecked>(CallBack_MessageChecked);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MessageTip_EnableOverlayMessage>(CallBack_EnableVisible);
	}

	public void CB_Click()
	{
		if (_messageId > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Message_CheckDetail>()?.Invoke(_messageId);
		}
	}

	private void CallBack_RefreshMessage(MessageProcess message)
	{
		if (message == null || !message.Valid())
		{
			return;
		}
		_messageId = message.messageId;
		if (message.check)
		{
			GLMisc.SetActive(uiObj_nodeDetail, in_enable: false);
			GLMisc.SetActive(uiObj_nodeBrief, in_enable: true);
			return;
		}
		GLMisc.SetActive(uiObj_nodeDetail, in_enable: true);
		GLMisc.SetActive(uiObj_nodeBrief, in_enable: false);
		uiSprite_from.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(message.Sender.icon);
		uiLabel_name.text = message.Sender.name;
		(string, bool) subString = GLMisc.GetSubString(Localization.Get(message.words).Replace("{#PLAYERNAME}", Singleton<PlayerManager>.Get().Master.Name).Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_BACKSLASH, "\\")
			.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_COMMA, ",")
			.Replace(ShortMessageManager.MESSAGE_DIALOG_KMO_QUOT, "\""), 10);
		if (subString.Item2)
		{
			uiLabel_content.text = subString.Item1 + "...";
		}
		else
		{
			uiLabel_content.text = subString.Item1;
		}
	}

	private void CallBack_MessageChecked()
	{
		GLMisc.SetActive(uiObj_nodeDetail, in_enable: false);
		GLMisc.SetActive(uiObj_nodeBrief, in_enable: true);
	}

	private void CallBack_EnableVisible(bool enabled)
	{
		UIWidget component = uiObj_UIContent.GetComponent<UIWidget>();
		if (component != null)
		{
			component.alpha = (enabled ? 1 : 0);
		}
		else
		{
			GLMisc.SetActive(uiObj_UIContent, enabled);
		}
	}
}

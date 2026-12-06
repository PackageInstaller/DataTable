using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UIPop_MessageStory : UIBase
{
	public UI2DSprite uiSprite_from;

	private MessageProcess _message;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MessageStory_RefreshData>(CallBack_RefreshMessage);
		GLMisc.StopSfxVoice();
		Singleton<PlayerManager>.Get().Master.ShowGirlSystem.Toggle = false;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MessageStory_RefreshData>(CallBack_RefreshMessage);
		Singleton<PlayerManager>.Get().Master.ShowGirlSystem.Toggle = true;
	}

	public void CB_Click()
	{
		Singleton<SignalManager>.Get().Find<Signal_Message_ReadStory>()?.Invoke(_message);
		closeMe();
	}

	private void CallBack_RefreshMessage(MessageProcess message)
	{
		if (message != null && message.Valid())
		{
			_message = message;
			uiSprite_from.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(message.Sender.icon);
		}
	}
}

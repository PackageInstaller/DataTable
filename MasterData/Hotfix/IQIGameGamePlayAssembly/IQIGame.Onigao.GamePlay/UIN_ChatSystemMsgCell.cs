using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatSystemMsgCell : UIBaseNode
{
	protected class UIB_UIN_ChatSystemMsgCell
	{
		public ExText text_Time { get; protected set; }

		public ExText text { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Time", out var value);
			text_Time = value;
			__binding.TryGetVariableValue<ExText>("text", out var value2);
			text = value2;
		}
	}

	protected UIB_UIN_ChatSystemMsgCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatSystemMsgCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(SChatPOD chatPod)
	{
		string text = Singleton<GameServerModule>.Instance.GetDateTime(chatPod.time.SecToMilliTimestamp()).ToString("yyyy-MM-dd HH:mm:ss");
		ui.text_Time.text = text;
		ui.text.text = chatPod.content;
		Show();
	}
}

using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Festival : UIBaseNode
{
	protected class UIB_UIN_Festival
	{
		public ExImage image { get; protected set; }

		public ExText text_Name { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value2);
			text_Name = value2;
		}
	}

	protected UIB_UIN_Festival ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Festival();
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

	public void Show(SignInDayData signInData)
	{
		ui.text_Name.text = signInData.cfgSignIn.HolidayName;
		if (!string.IsNullOrEmpty(signInData.cfgSignIn.HolidayPopBg))
		{
			SetImageSprite(ui.image, signInData.cfgSignIn.HolidayPopBg_fullPath);
		}
		Show();
	}
}

using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MainChangeTime : UIBaseNode
{
	protected class UIB_UIN_MainChangeTime
	{
		public ExButtonBack btnClose { get; protected set; }

		public ExButton btn2Day { get; protected set; }

		public ExButton btn2Night { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExButton>("btn2Day", out var value2);
			btn2Day = value2;
			__binding.TryGetVariableValue<ExButton>("btn2Night", out var value3);
			btn2Night = value3;
		}
	}

	protected UIB_UIN_MainChangeTime ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MainChangeTime();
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
		ui.btnClose.onClick.AddListener(OnClickBtnClose);
		ui.btn2Day.onClick.AddListener(OnClickBtn2Day);
		ui.btn2Night.onClick.AddListener(OnClickBtn2Night);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnClose()
	{
		Hide();
	}

	private void OnClickBtn2Day()
	{
		GameScenePlayUtil.SetTime(SceneTime.Day);
		Hide();
	}

	private void OnClickBtn2Night()
	{
		GameScenePlayUtil.SetTime(SceneTime.Night);
		Hide();
	}
}

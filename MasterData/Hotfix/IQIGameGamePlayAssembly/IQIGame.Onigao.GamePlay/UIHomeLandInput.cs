using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIHomeLandInput : UIEntityWindow
{
	protected class UIB_UIHomeLandInput
	{
		public Joystick joystick { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<Joystick>("joystick", out var value);
			joystick = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHomeLandInput",
		parentPath = "HomeLand",
		layer = EUILayer.LowerNormal,
		businessType = 1
	};

	private Action<JoystickData> _onTouchMoveCallback;

	private Action _onTouchUpCallback;

	private bool _isPressingJoystick;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHomeLandInput ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIHomeLandInput();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.joystick.onTouchMove += OnTouchMove;
		ui.joystick.onTouchUp += OnTouchUp;
	}

	protected override void OnHide()
	{
		ui.joystick.onTouchUp -= OnTouchUp;
		ui.joystick.onTouchMove -= OnTouchMove;
		if (_isPressingJoystick)
		{
			OnTouchUp();
		}
		_onTouchMoveCallback = null;
		_onTouchUpCallback = null;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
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

	public void AddJoystickListener(Action<JoystickData> onTouchMove, Action onTouchUp)
	{
		_onTouchMoveCallback = onTouchMove;
		_onTouchUpCallback = onTouchUp;
	}

	private void OnTouchMove(JoystickData data)
	{
		_isPressingJoystick = true;
		_onTouchMoveCallback?.Invoke(data);
	}

	private void OnTouchUp()
	{
		_isPressingJoystick = false;
		_onTouchUpCallback?.Invoke();
	}
}

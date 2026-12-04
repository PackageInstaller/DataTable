using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMiniGameInput : UIEntityWindow
{
	protected class UIB_UIMiniGameInput
	{
		public Joystick joystick { get; protected set; }

		public GameObject cautionNode { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<Joystick>("joystick", out var value);
			joystick = value;
			__binding.TryGetVariableValue<GameObject>("cautionNode", out var value2);
			cautionNode = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMiniGameInput",
		layer = EUILayer.LowerNormal,
		businessType = 1
	};

	private Action<JoystickData> _onTouchMoveCallback;

	private Action _onTouchUpCallback;

	private bool _isPressingJoystick;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMiniGameInput ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMiniGameInput();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		ui.cautionNode.SetActive(value: false);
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
		_onTouchMoveCallback = null;
		_onTouchUpCallback = null;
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

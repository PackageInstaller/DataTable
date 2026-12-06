using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using InControl;
using UnityEngine;

public class WorldTargetInput_editorJoyStickSupport : MonoBehaviour
{
	private class Button
	{
		public ControlButton button;

		public InputControl control;

		public bool lastState;
	}

	private class Axis
	{
		public ControlAxis axis;

		public TwoAxisInputControl control;

		public double x;

		public double y;
	}

	public static float Circle1R = 0.1f;

	public static float Circle2R = 0.7f;

	private InputDevice _device;

	private Axis[] _axises = new Axis[2];

	private ControlAxisDegree _lastLeftAxisDegree;

	private Button[] _buttons = new Button[16];

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
		if (InputManager.ActiveDevice != null)
		{
			if (_device != InputManager.ActiveDevice)
			{
				_device = InputManager.ActiveDevice;
				_buttons[0] = new Button
				{
					button = ControlButton.A,
					control = _device.Action1
				};
				_buttons[1] = new Button
				{
					button = ControlButton.B,
					control = _device.Action2
				};
				_buttons[2] = new Button
				{
					button = ControlButton.Y,
					control = _device.Action3
				};
				_buttons[3] = new Button
				{
					button = ControlButton.X,
					control = _device.Action4
				};
				_buttons[4] = new Button
				{
					button = ControlButton.RB,
					control = _device.RightBumper
				};
				_buttons[7] = new Button
				{
					button = ControlButton.RT,
					control = _device.RightTrigger
				};
				_buttons[8] = new Button
				{
					button = ControlButton.RS,
					control = _device.LeftBumper
				};
				_buttons[9] = new Button
				{
					button = ControlButton.LS,
					control = _device.LeftTrigger
				};
				_buttons[10] = new Button
				{
					button = ControlButton.U,
					control = _device.DPadUp
				};
				_buttons[11] = new Button
				{
					button = ControlButton.D,
					control = _device.DPadDown
				};
				_buttons[12] = new Button
				{
					button = ControlButton.L,
					control = _device.DPadLeft
				};
				_buttons[13] = new Button
				{
					button = ControlButton.R,
					control = _device.DPadRight
				};
				_buttons[14] = new Button
				{
					button = ControlButton.Start,
					control = _device.Start
				};
				_buttons[15] = new Button
				{
					button = ControlButton.Menu,
					control = _device.Command
				};
				_axises[0] = new Axis
				{
					axis = ControlAxis.Left,
					control = _device.LeftStick
				};
				_axises[1] = new Axis
				{
					axis = ControlAxis.Right,
					control = _device.RightStick
				};
			}
			if (_device != null)
			{
				updateLeftAxis();
				updateButton();
			}
		}
	}

	private void updateLeftAxis()
	{
		Axis axis = _axises[0];
		double num = Math.Round(axis.control.X, 2);
		double num2 = Math.Round(axis.control.Y, 2);
		if (num == axis.x && num2 == axis.y)
		{
			return;
		}
		Vector2 dir = new Vector2((float)num, (float)num2);
		float magnitude = dir.magnitude;
		if (magnitude <= Circle1R)
		{
			if (_lastLeftAxisDegree != ControlAxisDegree.Circle1)
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(0, ControlAxisDegree.Circle1, Vector2.zero, Vector2.zero, Vector2.zero);
				_lastLeftAxisDegree = ControlAxisDegree.Circle1;
			}
		}
		else if (magnitude < Circle2R)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(0, ControlAxisDegree.Circle2, dir, Vector2.zero, Vector2.zero);
			_lastLeftAxisDegree = ControlAxisDegree.Circle2;
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatLStickMove>()?.Invoke(0, ControlAxisDegree.Circle3, dir, Vector2.zero, Vector2.zero);
			_lastLeftAxisDegree = ControlAxisDegree.Circle3;
		}
		axis.x = num;
		axis.y = num2;
	}

	private void updateButton()
	{
		for (int i = 0; i < 16; i++)
		{
			Button button = _buttons[i];
			if (button == null)
			{
				continue;
			}
			InputControl control = button.control;
			if (button.lastState == (bool)control)
			{
				continue;
			}
			int button2 = (int)button.button;
			if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsInCityFade())
			{
				continue;
			}
			if ((bool)control)
			{
				if (button2 == 10 || button2 == 11)
				{
					if (!Singleton<TutorialManager>.Get().IsControlDisable(button2))
					{
						Singleton<SignalManager>.Get().Find<Signal_UI_ClickSwitchButton>()?.Invoke((button2 == 10) ? 1 : 2);
					}
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Input__CombatKeyPress>()?.Invoke(0, button2);
				}
			}
			else if (button2 != 10 && button2 != 11)
			{
				Singleton<SignalManager>.Get().Find<Signal_Input__CombatKeyRelease>()?.Invoke(0, button2);
			}
			button.lastState = control;
		}
	}
}

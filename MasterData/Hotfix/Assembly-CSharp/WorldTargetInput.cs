using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.UI;
using UnityEngine;

public class WorldTargetInput : MonoBehaviour
{
	private class Player : IDisposable
	{
		private int _index;

		private Character _target;

		private DInputDeviceWrapper _device;

		public bool BindEnable { private get; set; } = true;

		public Character Target
		{
			get
			{
				if (!BindEnable)
				{
					return null;
				}
				return _target;
			}
			set
			{
				if (value == null && _target != null && _device != null)
				{
					_device.NowStatusInterrput();
				}
				_target = value;
			}
		}

		public Player(int index)
		{
			_index = index;
			if (index == 0)
			{
				_device = new DInputDeviceWrapper_unityTouch(_index);
			}
		}

		public void Dispose()
		{
			if (_device != null)
			{
				_device.Dispose();
			}
		}

		public void UpdateMe()
		{
			if (_device != null)
			{
				_device.UpdateMe();
			}
		}

		public Vector2 GetAxisDir(ControlAxis axisName)
		{
			if (_device != null)
			{
				return _device.GetAxisDir();
			}
			return Vector2.zero;
		}

		public void ForceRefreshStatus()
		{
			if (_device != null)
			{
				_device.ForceRefreshStatus();
			}
		}

		public void NowStatusInterrput()
		{
			if (_device != null)
			{
				_device.NowStatusInterrput();
			}
		}
	}

	private Player[] _players = new Player[2];

	private bool _canInput = true;

	private Player Main => _players[0];

	public void ShowVirtualInput(bool value)
	{
		if (MonoSingleton<VrJoyStick>.Valid())
		{
			MonoSingleton<VrJoyStick>.Get().EnableJoystick(value);
		}
	}

	public Character GetPlayerTarget(int index)
	{
		return _players[index]?.Target;
	}

	public Vector2 GetPlayerAxis(ControlAxis axisName, Character target)
	{
		for (int i = 0; i < _players.Length; i++)
		{
			if (_players[i]?.Target == target)
			{
				return _players[i].GetAxisDir(axisName);
			}
		}
		return Vector2.zero;
	}

	public Vector2 GetControlAxis(ControlAxis axisName, Character target)
	{
		if (MonoSingleton<VrJoyStick>.Valid())
		{
			return MonoSingleton<VrJoyStick>.Get().LatestDir.normalized;
		}
		return GetPlayerAxis(axisName, target);
	}

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__RefreshAxis>(Callback_InputRefreshAxis);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__Enable>(Callback_InputEnable);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__VirtualControlEnable>(Callback_VirtualInputEnable);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__TargetChange>(Callback_InputTargetChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__TargetBindEnable>(Callback_InputTargetBindEnable);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__CameraTransformChange>(Callback_WorldCameraChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__InterruptLStickMove>(Callback_InterruptLStickMove);
		_players[0] = new Player(0);
		_players[1] = new Player(1);
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: false);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__RefreshAxis>(Callback_InputRefreshAxis);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__Enable>(Callback_InputEnable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__VirtualControlEnable>(Callback_VirtualInputEnable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__TargetChange>(Callback_InputTargetChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__TargetBindEnable>(Callback_InputTargetBindEnable);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__CameraTransformChange>(Callback_WorldCameraChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__InterruptLStickMove>(Callback_InterruptLStickMove);
	}

	private void Update()
	{
		for (int i = 0; i < _players.Length; i++)
		{
			UpdatePlayer(_players[i]);
		}
		CanInput();
	}

	public bool CanInput()
	{
		return _canInput;
	}

	private void UpdatePlayer(Player player)
	{
		player?.UpdateMe();
	}

	private void Callback_InputRefreshAxis()
	{
		for (int i = 0; i < _players.Length; i++)
		{
			_players[i]?.ForceRefreshStatus();
		}
	}

	private void Callback_InputEnable(bool enable)
	{
		_canInput = enable;
		if (!_canInput)
		{
			for (int i = 0; i < _players.Length; i++)
			{
				_players[i]?.NowStatusInterrput();
			}
		}
	}

	private void Callback_VirtualInputEnable(bool enable)
	{
	}

	private void Callback_InputTargetChange(int index, Character target)
	{
		Player player = _players[index];
		if (player != null)
		{
			player.Target = target;
		}
	}

	private void Callback_InputTargetBindEnable(int index, bool enable)
	{
		Player player = _players[index];
		if (player != null)
		{
			player.BindEnable = enable;
			if (enable)
			{
				ReleaseLongPressIfAny();
			}
		}
	}

	public static void ReleaseLongPressIfAny()
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null && validCombater.CurState != null && validCombater.CurState is DCombaterStateAttack { AttackType: 10 })
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatLongRelease>()?.Invoke(0);
		}
	}

	private void Callback_WorldTargetChange(Character target)
	{
		Main.Target = target;
	}

	private void Callback_WorldCameraChange()
	{
		for (int i = 0; i < _players.Length; i++)
		{
			_players[i]?.ForceRefreshStatus();
		}
	}

	private void Callback_InterruptLStickMove()
	{
		for (int i = 0; i < _players.Length; i++)
		{
			_players[i]?.NowStatusInterrput();
		}
	}
}

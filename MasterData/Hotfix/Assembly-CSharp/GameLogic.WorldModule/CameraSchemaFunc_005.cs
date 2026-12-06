using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_005 : CameraSchemaFunc
{
	private float _maxCharFov = 20f;

	private Character[] _targets = new Character[2];

	public override void Init(WorldCameraRouter router, CameraPath[] paths)
	{
		base.Init(router, paths);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__TargetChange>(Callback_InputTargetChange);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__TargetChange>(Callback_WorldTargetChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__TargetChange>(Callback_InputTargetChange);
	}

	public override void ParseParam(string extraParam)
	{
		if (!string.IsNullOrEmpty(extraParam))
		{
			string[] array = extraParam.Split(';');
			if (array.Length != 0 && float.TryParse(array[0], out var result))
			{
				_maxCharFov = result;
			}
		}
	}

	public override void CalcPhase1(Transform targetTrans, ref Vector3 pos, ref Vector3 dir)
	{
		if (_targets[0] != null && _targets[1] != null)
		{
			Vector3 position = MonoSingleton<WorldCameraCradle>.Get().Position;
			Vector3 onNormal = MonoSingleton<WorldCameraCradle>.Get().Rotation * Vector3.forward;
			onNormal.y = 0f;
			Vector3 vector = _targets[0].Position - position;
			vector.y = 0f;
			Vector3 lhs = Vector3.Project(vector, onNormal);
			Vector3 vector2 = _targets[1].Position - position;
			vector2.y = 0f;
			Vector3 rhs = Vector3.Project(vector2, onNormal);
			bool flag = Vector3.Dot(lhs, rhs) < 0f;
			if (flag)
			{
				SwapTargets();
			}
			CheckAndAimTargets(_targets, _maxCharFov, ref pos, ref dir);
			if (flag)
			{
				SwapTargets();
			}
		}
		else if (_targets[0] != null)
		{
			pos = _targets[0].Position;
		}
		else if (_targets[1] != null)
		{
			pos = _targets[1].Position;
		}
	}

	private void SwapTargets()
	{
		Character character = _targets[0];
		_targets[0] = _targets[1];
		_targets[1] = character;
	}

	private void Callback_WorldTargetChange(Character target)
	{
		_targets[0] = target;
	}

	private void Callback_InputTargetChange(int index, Character target)
	{
		_targets[index] = target;
	}
}

using Gameplay.Modules.BigWorld.Tools.ModelComponents;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager.MonoUpdateHosts;

public class FloatCompUpdateDelegateData : MonoUpdateDelegateDataBase<FloatComponent>
{
	public Transform Transform;

	public Vector3 StartPosition;

	public float Speed;

	public float Amplitude;

	public override void OnReset()
	{
		Transform = null;
		StartPosition = Vector3.zero;
		Speed = 0f;
		Amplitude = 0f;
	}

	public override void InitData(FloatComponent comp)
	{
		Transform = comp.transform;
		StartPosition = Transform.position;
		Amplitude = comp.amplitude;
	}
}

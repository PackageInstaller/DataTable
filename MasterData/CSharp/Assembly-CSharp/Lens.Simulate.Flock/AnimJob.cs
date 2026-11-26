using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Simulate.Flock;

public struct AnimJob : IJobParallelFor
{
	public Bounds bounds;

	public Vector3 rot;

	public SteerSetting steerSetting;

	public LandSetting landSetting;

	public NativeSlice<AnimState> states;

	public NativeSlice<Matrix4x4> matrices;

	public NativeSlice<uint> animStates;

	public void Execute(int index)
	{
		AnimState value = states.get_Item(index);
		value.UpdateMove(steerSetting);
		if (value.landing)
		{
			value.UpdateLand(steerSetting, landSetting);
		}
		Matrix4x4 identity = Matrix4x4.identity;
		Vector3 pos = value.curPos + bounds.center;
		Quaternion q = value.curRot * Quaternion.Euler(rot);
		identity.SetTRS(pos, q, value.curScale);
		matrices.set_Item(index, identity);
		animStates.set_Item(index, (uint)value.curAnimState);
		states.set_Item(index, value);
	}
}

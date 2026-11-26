using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Simulate.Boid;

public struct AnimJob : IJobParallelFor
{
	[ReadOnly]
	public NativeSlice<AnimState> statesRead;

	public int unitCount;

	public int groupID;

	public Bounds bounds;

	public Quaternion rot;

	public Quaternion oriAreaRot;

	public Quaternion curAreaRot;

	public SteerSetting steer;

	public SplineStruct spline;

	public NativeSlice<AnimState> states;

	public NativeSlice<Matrix4x4> matrices;

	public NativeSlice<Matrix4x4> matricesPrev;

	public void Execute(int index)
	{
		AnimState value = states.get_Item(index);
		Quaternion rottest = Quaternion.RotateTowards(oriAreaRot, curAreaRot, 20f);
		value.Update(unitCount, steer, spline, statesRead, groupID, rottest);
		Matrix4x4 identity = Matrix4x4.identity;
		Quaternion q = value.curRot * rot;
		identity.SetTRS(value.curPos, q, value.curScale);
		matrices.get_Item(index);
		matricesPrev.set_Item(index, matrices.get_Item(index));
		matrices.set_Item(index, identity);
		states.set_Item(index, value);
	}
}

using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public struct AnimationBakedData
{
	public MyVector3 position;

	public MyVector3 scale;

	public MyVector3 colorTop;

	public MyVector3 colorBottom;

	public float alpha;

	public float flash;

	public float time;

	public MyColor darkenColor;

	public MyColor sweepColor;

	public float sweepValue;

	public float sweepWidth;

	public float sweepInterval;

	public MyColor mainColor;

	public MyVector3 rotation;

	public MyQuaternion quaternion;
}

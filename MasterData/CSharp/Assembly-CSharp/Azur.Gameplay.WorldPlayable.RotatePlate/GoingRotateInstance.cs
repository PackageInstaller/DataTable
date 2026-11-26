using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable.RotatePlate;

internal class GoingRotateInstance : IClass
{
	internal ERotatePlateCircle circle;

	internal int rotatePosCount;

	internal float rotateAngle;

	internal float curRotatedAngle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		circle = ERotatePlateCircle.None;
		rotatePosCount = 0;
		rotateAngle = 0f;
		curRotatedAngle = 0f;
	}
}

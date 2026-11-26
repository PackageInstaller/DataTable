namespace Lens.Gameplay.Tools;

public class TwoFinger : Finger
{
	public int finger1;

	public int finger2;

	public float startDistance;

	public float fingerDistance;

	public float deltaDistance;

	public void UpdataDistance(float distance)
	{
		if (phase == EPhaseType.Began)
		{
			startDistance = distance;
			fingerDistance = distance;
		}
		deltaDistance = distance - fingerDistance;
		fingerDistance = distance;
	}

	public void UpdataDeltaDistance(float delta)
	{
		fingerDistance += delta;
		if (phase == EPhaseType.Began)
		{
			startDistance = fingerDistance;
		}
		deltaDistance = delta;
	}

	public void Reset()
	{
		gesture = EGestureType.None;
		phase = EPhaseType.Began;
		go = null;
	}

	public override Gesture GetGesture(Gesture gesture = null)
	{
		gesture = base.GetGesture(gesture);
		gesture.deltaPinch = deltaDistance;
		return gesture;
	}
}

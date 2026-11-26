using UnityEngine;

namespace Lens.Gameplay.Tools;

public class Finger : BaseFinger
{
	public EPhaseType phase;

	public EGestureType gesture;

	public bool safeLongTapStarted;

	public bool safeLongTapExceeded;

	public void UpdatePosition(Vector2 pos)
	{
		if (phase == EPhaseType.Began)
		{
			startPosition = pos;
			position = pos;
		}
		deltaPosition = pos - position;
		position = pos;
	}

	public void UpdataActionTime(float curTime)
	{
		if (phase == EPhaseType.Began)
		{
			startActionTime = curTime;
			actionTime = 0f;
		}
		deltaTime = curTime - startActionTime - actionTime;
		actionTime = curTime - startActionTime;
	}
}

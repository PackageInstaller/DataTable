using UnityEngine;

public class SmoothHotBehaviour : HotBehaviour
{
	public float curTime { get; private set; }

	public float deltaTime { get; private set; }

	public override void FixedUpdate()
	{
		if (curTime <= 0f)
		{
			curTime = Time.timeSinceLevelLoad;
			return;
		}
		deltaTime = Time.timeSinceLevelLoad - curTime;
		curTime = Time.timeSinceLevelLoad;
		SmoothUpdate(deltaTime);
	}

	protected virtual void SmoothUpdate(float deltaTime)
	{
	}
}

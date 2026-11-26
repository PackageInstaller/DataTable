using UnityEngine;

namespace Lens.RenderPipeline;

public class SceneTweenLoopMotion : SceneTween
{
	public enum Axial
	{
		X = 1,
		Y,
		Z
	}

	public float loopRange = 1f;

	public float loopTime = 2f;

	private Vector3 curPos;

	public Axial axial;

	private float startTime;

	private bool isFront = true;

	private void Start()
	{
		curPos = transform.localPosition;
		startTime = Time.time;
	}

	private float offset()
	{
		float num = (Time.time - startTime) / loopTime;
		if (num >= 1f)
		{
			isFront = !isFront;
			startTime = Time.time;
			num = 0f;
		}
		num = (isFront ? num : (1f - num));
		return Mathf.SmoothStep(0f, loopRange, num);
	}

	private void Update()
	{
		switch (axial)
		{
		case Axial.X:
			transform.localPosition = new Vector3(curPos.x + offset(), curPos.y, curPos.z);
			break;
		case Axial.Y:
			transform.localPosition = new Vector3(curPos.x, curPos.y + offset(), curPos.z);
			break;
		case Axial.Z:
			transform.localPosition = new Vector3(curPos.x, curPos.y, curPos.z + offset());
			break;
		}
	}
}

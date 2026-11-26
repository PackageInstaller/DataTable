using UnityEngine;

namespace Lens.RenderPipeline;

public class SceneTweenRotate : SceneTween
{
	public enum Axial
	{
		X = 1,
		Y,
		Z
	}

	public enum RandomObj
	{
		On = 1,
		Off
	}

	public float speed = 200f;

	public Axial axial;

	public RandomObj RandomNumf;

	private float randomNum;

	private void Start()
	{
		if (RandomNumf == RandomObj.On)
		{
			randomNum = Random.Range(0f, 360f);
			switch (axial)
			{
			case Axial.X:
				transform.localEulerAngles = new Vector3(randomNum, 0f, 0f);
				break;
			case Axial.Y:
				transform.localEulerAngles = new Vector3(0f, randomNum, 0f);
				break;
			case Axial.Z:
				transform.localEulerAngles = new Vector3(0f, 0f, randomNum);
				break;
			}
		}
	}

	private void Update()
	{
		switch (axial)
		{
		case Axial.X:
			_ = transform.localEulerAngles;
			transform.Rotate(Time.deltaTime * speed, 0f, 0f);
			break;
		case Axial.Y:
			_ = transform.localEulerAngles;
			transform.Rotate(0f, Time.deltaTime * speed, 0f);
			break;
		case Axial.Z:
			_ = transform.localEulerAngles;
			transform.Rotate(0f, 0f, Time.deltaTime * speed);
			break;
		}
	}

	public void ChangeSpeed(float speed)
	{
		this.speed = speed;
	}
}

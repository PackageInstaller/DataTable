using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class BounceObject : MonoBehaviour
{
	public AnimationCurve MoveCurve_y;

	public float Amplitude = 1f;

	public float Speed = 1f;

	public float Delay;

	private float _beginTime;

	private float _beginY;

	private void Start()
	{
		_beginTime = Time.time;
		_beginY = transform.localPosition.y;
	}

	private void Update()
	{
		if (!(Time.time < _beginTime + Delay))
		{
			float num = (Time.time - (_beginTime + Delay)) * Speed;
			float time = num - (float)(int)num;
			float num2 = MoveCurve_y.Evaluate(time) * Amplitude;
			GLMisc.SetLocalY(transform, _beginY + num2);
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class RandomBetweenTwoCurves : MonoBehaviour
{
	[Serializable]
	public class RandomParam
	{
		public string paramName;

		public AnimationCurve param1 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public AnimationCurve param2 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
	}

	public float duration = 1f;

	[NonReorderable]
	public List<RandomParam> randomParams = new List<RandomParam>();

	public Renderer renderer;

	private MaterialPropertyBlock props;

	private float timer;

	private float random = 1f;

	private void OnEnable()
	{
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
		random = UnityEngine.Random.value;
	}

	private void Update()
	{
		if (!renderer)
		{
			return;
		}
		timer += Time.deltaTime;
		if (timer / duration >= 1f)
		{
			timer = 0f;
			random = UnityEngine.Random.value;
		}
		props.Clear();
		foreach (RandomParam randomParam in randomParams)
		{
			float value = Mathf.Lerp(randomParam.param1.Evaluate(timer / duration), randomParam.param2.Evaluate(timer / duration), random);
			props.SetFloat(randomParam.paramName, value);
		}
		renderer.AZSetPropertyBlock("RandomBetweenTwoCurves", props);
	}
}

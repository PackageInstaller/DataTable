using UnityEngine;

public class TweenMatAlpha : UITweener
{
	[Range(0f, 1f)]
	public float from = 1f;

	[Range(0f, 1f)]
	public float to = 1f;

	private Material _mat;

	private Color _color;

	public float alpha
	{
		get
		{
			return _color.a;
		}
		set
		{
			_color.a = value;
			if (_mat != null)
			{
				_mat.color = _color;
			}
		}
	}

	private void Awake()
	{
		Renderer componentInChildren = GetComponentInChildren<Renderer>();
		if (componentInChildren != null)
		{
			_mat = componentInChildren.material;
			_color = _mat.color;
		}
	}

	protected override void OnUpdate(float factor, bool isFinished)
	{
		alpha = Mathf.Lerp(from, to, factor);
	}

	public static TweenMatAlpha Begin(GameObject go, float duration, float alpha)
	{
		TweenMatAlpha tweenMatAlpha = UITweener.Begin<TweenMatAlpha>(go, duration);
		tweenMatAlpha.from = tweenMatAlpha.alpha;
		tweenMatAlpha.to = alpha;
		if (duration <= 0f)
		{
			tweenMatAlpha.Sample(1f, isFinished: true);
			tweenMatAlpha.enabled = false;
		}
		return tweenMatAlpha;
	}
}

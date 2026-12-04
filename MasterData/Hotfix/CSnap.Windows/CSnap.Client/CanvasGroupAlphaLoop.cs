using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupAlphaLoop : UIComponentBase
{
	[Header("循环设置")]
	[Tooltip("控制 alpha 变化速率的曲线")]
	[SerializeField]
	private AnimationCurve alphaCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Tooltip("循环周期（秒）")]
	[SerializeField]
	private float duration = 2f;

	[Tooltip("是否自动开始循环")]
	[SerializeField]
	private bool playOnStart = true;

	[Tooltip("是否反向循环")]
	[SerializeField]
	private bool reverse;

	private CanvasGroup canvasGroup;

	private float timer;

	private bool isPlaying;

	public override void Init()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			Debug.LogError("CanvasGroupAlphaLoop 需要 CanvasGroup 组件！");
			enabled = false;
		}
		else
		{
			timer = 0f;
			isPlaying = playOnStart;
			canvasGroup.alpha = (reverse ? 1f : 0f);
		}
	}

	public override void OnOpen()
	{
		AddUpdate();
	}

	public override void OnClose()
	{
		RemoveUpdate();
	}

	public void TestOnUpdate()
	{
		OnUpdate();
	}

	protected override void OnUpdate()
	{
		if (isPlaying && !(duration <= 0f))
		{
			timer += Time.deltaTime;
			if (timer > duration)
			{
				timer = 0f;
			}
			float num = Mathf.Clamp01(timer / duration);
			float alpha = alphaCurve.Evaluate(reverse ? (1f - num) : num);
			canvasGroup.alpha = alpha;
		}
	}

	public void Play()
	{
		isPlaying = true;
	}

	public void Stop()
	{
		isPlaying = false;
	}

	public void ResetLoop()
	{
		timer = 0f;
		canvasGroup.alpha = (reverse ? 1f : 0f);
	}

	public void SetDuration(float newDuration)
	{
		duration = Mathf.Max(0f, newDuration);
	}

	public void SetReverse(bool isReverse)
	{
		reverse = isReverse;
		ResetLoop();
	}
}

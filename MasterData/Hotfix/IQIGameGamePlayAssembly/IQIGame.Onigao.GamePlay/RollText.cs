using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class RollText : ExText
{
	[SerializeField]
	[Min(0f)]
	[Tooltip("从当前值滚动到目标值的游戏时间（秒），受时间缩放影响，0 表示立即完成。")]
	private float _duration = 0.3f;

	private long current { get; set; }

	private long target { get; set; }

	private long start { get; set; }

	private float elapsed { get; set; }

	public void SetTarget(long value)
	{
		if (value > target)
		{
			start = current;
			target = Math.Max(current, value);
			elapsed = 0f;
			if (_duration <= 0f)
			{
				Complete();
			}
		}
	}

	public void ResetTo0()
	{
		current = 0L;
		target = current;
		start = current;
		elapsed = 0f;
		text = current.ToString();
	}

	private void Update()
	{
		if (current >= target)
		{
			return;
		}
		if (_duration <= 0f)
		{
			Complete();
			return;
		}
		elapsed = Math.Min(_duration, elapsed + Time.deltaTime);
		if (elapsed >= _duration)
		{
			Complete();
			return;
		}
		double num = (double)elapsed / (double)_duration;
		long val = start + (long)Math.Floor((double)(target - start) * num);
		current = Math.Min(target, Math.Max(current, val));
		text = current.ToString();
	}

	private void Complete()
	{
		current = target;
		start = current;
		elapsed = 0f;
		text = current.ToString();
	}
}

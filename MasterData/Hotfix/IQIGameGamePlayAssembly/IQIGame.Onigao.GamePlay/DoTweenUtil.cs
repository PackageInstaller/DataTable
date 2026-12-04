using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public static class DoTweenUtil
{
	public static async UniTask PlayAsync(this Tween tween, CancellationToken cancel)
	{
		new CancellationTokenSource();
		uint nTimer = 0u;
		try
		{
			float num = tween.Duration();
			nTimer = Singleton<TimerManager>.Instance.StartOneTimer(num + 0.1f);
			UniTask uniTask = nTimer.AwaitTimer();
			UniTask uniTask2 = tween.SetAutoKill(autoKillOnCompletion: true).ToUniTask(TweenCancelBehaviour.Kill, cancel);
			await UniTask.WhenAny(uniTask, uniTask2);
		}
		catch (OperationCanceledException)
		{
			tween?.Kill();
		}
		finally
		{
			if (nTimer != 0)
			{
				Singleton<TimerManager>.Instance.StopTimer(nTimer);
			}
		}
	}
}

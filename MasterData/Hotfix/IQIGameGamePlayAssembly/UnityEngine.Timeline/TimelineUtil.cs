using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

public static class TimelineUtil
{
	public class TimelineContext
	{
		public double time;

		public bool pause;

		public bool unscaleTime;

		public bool startWithCurrent;

		public CancellationToken cancellation;

		public void Reset()
		{
		}
	}

	private static List<TimelineContext> paramPool = new List<TimelineContext>();

	public static async UniTask PlayAsync(this PlayableDirector playableDirector, BehaviorFeatureComp behavior = null, bool unscaleTime = false, bool startWithCurrent = false, CancellationToken cancellation = default(CancellationToken), bool timeout = true)
	{
		cancellation.ThrowIfCancellationRequested();
		UniTaskCompletionSource tcs = new UniTaskCompletionSource();
		CancellationTokenSource rTimeoutCancel = (timeout ? new CancellationTokenSource() : null);
		CancellationTokenRegistration registration = default;
		try
		{
			playableDirector.stopped += OnStopped;
			registration = cancellation.Register(() =>
			{
				tcs.TrySetCanceled(cancellation);
			});
			if (tcs.Task.Status == UniTaskStatus.Pending)
			{
				playableDirector.time = 0.0;
				if ((bool)behavior)
				{
					behavior.PlayTimelineAsset((TimelineAsset)playableDirector.playableAsset);
				}
				else
				{
					playableDirector.Play();
				}
			}
			if (timeout && tcs.Task.Status == UniTaskStatus.Pending)
			{
				TimelinePlayTimeout(playableDirector.duration, rTimeoutCancel.Token, () =>
				{
					if ((bool)playableDirector && tcs.Task.Status == UniTaskStatus.Pending)
					{
						playableDirector.Stop();
					}
				}).Forget();
			}
			await tcs.Task;
		}
		finally
		{
			playableDirector.stopped -= OnStopped;
			registration.Dispose();
			if (rTimeoutCancel != null)
			{
				try
				{
					rTimeoutCancel.Cancel();
				}
				finally
				{
					rTimeoutCancel.Dispose();
				}
			}
		}
		void OnStopped(PlayableDirector director)
		{
			tcs.TrySetResult();
		}
	}

	private static async UniTaskVoid TimelinePlayTimeout(double time, CancellationToken timeoutCancel, Action cancelAction)
	{
		float interval = (float)time + 0.1f;
		uint nTimerGuid = Singleton<TimerManager>.Instance.StartOneTimer(interval);
		using (timeoutCancel.Register(() =>
		{
			Singleton<TimerManager>.Instance.StopTimer(nTimerGuid);
		}))
		{
			await nTimerGuid.AwaitTimer();
		}
		if (!timeoutCancel.IsCancellationRequested)
		{
			cancelAction?.Invoke();
		}
	}

	public static async UniTask PlayBack(this PlayableDirector playableDirector, bool unscaleTime = false, bool startWithCurrent = false, CancellationToken cancellation = default(CancellationToken))
	{
		playableDirector.initialTime = 1.0;
		double duration = playableDirector.duration;
		if (!startWithCurrent)
		{
			playableDirector.time = 0.0;
		}
		playableDirector.Evaluate();
		try
		{
			await UniTask.Yield();
			if (cancellation.IsCancellationRequested)
			{
				throw new OperationCanceledException(cancellation);
			}
			while (playableDirector.time < duration)
			{
				float num = (unscaleTime ? Time.unscaledDeltaTime : Time.deltaTime);
				playableDirector.time += num;
				if (playableDirector.time > duration)
				{
					playableDirector.time = duration;
				}
				playableDirector.Evaluate();
				await UniTask.Yield();
				if (cancellation.IsCancellationRequested)
				{
					throw new OperationCanceledException(cancellation);
				}
			}
		}
		finally
		{
			playableDirector.Stop();
		}
	}

	public static TimelineContext GetParam()
	{
		if (paramPool.Count > 0)
		{
			List<TimelineContext> list = paramPool;
			int index = list.Count - 1;
			TimelineContext result = list.get_Item(index);
			paramPool.RemoveAt(paramPool.Count - 1);
			return result;
		}
		TimelineContext timelineContext = new TimelineContext();
		timelineContext.Reset();
		return timelineContext;
	}

	public static void PutToPool(this TimelineContext context)
	{
		if (paramPool.Count < 16)
		{
			context.Reset();
			paramPool.Add(context);
		}
	}

	public static async UniTask PlayAsyncWithParam(this PlayableDirector playableDirector, TimelineContext context)
	{
		if (context == null)
		{
			return;
		}
		playableDirector.initialTime = 1.0;
		double duration = playableDirector.duration;
		if (!context.startWithCurrent)
		{
			context.time = 0.0;
		}
		playableDirector.time = context.time;
		playableDirector.Evaluate();
		try
		{
			await UniTask.Yield();
			if (context.cancellation.IsCancellationRequested)
			{
				throw new OperationCanceledException(context.cancellation);
			}
			while (context.time < duration)
			{
				if (!context.pause)
				{
					float num = (context.unscaleTime ? Time.unscaledDeltaTime : Time.deltaTime);
					context.time += num;
					if (context.time > duration)
					{
						context.time = duration;
					}
					playableDirector.time = context.time;
					playableDirector.Evaluate();
				}
				await UniTask.Yield();
				if (context.cancellation.IsCancellationRequested)
				{
					throw new OperationCanceledException(context.cancellation);
				}
			}
		}
		finally
		{
			playableDirector.Stop();
		}
	}

	public static async UniTask RewindAsync(this PlayableDirector playableDirector, bool unscaleTime = false, bool startWithCurrent = false, CancellationToken cancellation = default(CancellationToken))
	{
		double duration = playableDirector.duration;
		playableDirector.initialTime = -1.0;
		if (!startWithCurrent)
		{
			playableDirector.time = duration;
		}
		playableDirector.Evaluate();
		try
		{
			await UniTask.Yield();
			if (cancellation.IsCancellationRequested)
			{
				throw new OperationCanceledException(cancellation);
			}
			while (playableDirector.time > 0.0)
			{
				float num = (unscaleTime ? Time.unscaledDeltaTime : Time.deltaTime);
				playableDirector.time -= num;
				if (playableDirector.time < 0.0)
				{
					playableDirector.time = 0.0;
				}
				playableDirector.Evaluate();
				await UniTask.Yield(cancellation);
				if (cancellation.IsCancellationRequested)
				{
					throw new OperationCanceledException(cancellation);
				}
			}
		}
		finally
		{
			playableDirector.Stop();
		}
	}

	public static void GetOutputs(this TimelineAsset asset, bool includeMarkerTrack, List<PlayableBinding> outputs)
	{
		if (asset == null)
		{
			return;
		}
		List<TrackAsset> list = ListPool<TrackAsset>.Get();
		asset.GetOutputTracks(includeMarkerTrack, list);
		foreach (TrackAsset item in list)
		{
			outputs.AddRange(item.outputs);
		}
		ListPool<TrackAsset>.Put(list);
	}

	public static void GetOutputTracks(this TimelineAsset asset, bool includeMarkerTrack, List<TrackAsset> outputs)
	{
		if (asset == null)
		{
			return;
		}
		foreach (TrackAsset outputTrack in asset.GetOutputTracks())
		{
			if (includeMarkerTrack || (object)outputTrack != asset.markerTrack)
			{
				outputs.Add(outputTrack);
			}
		}
	}
}

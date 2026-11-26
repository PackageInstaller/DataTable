using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PoolDictFrameTask<TKey, TPool>
{
	public delegate void DGUpdateDict(TPool pool);

	private readonly Dictionary<TKey, TPool> poolDic;

	private readonly DGUpdateDict UpdateDictAction;

	private CancellationTokenSource cts_FrameUpdateFreeList;

	private int frameCount_FrameUpdateFreeListTask;

	private readonly List<TKey> frame_keys = new List<TKey>();

	private readonly Func<bool> yieldWhen;

	private const int MaxYieldFrames = 8;

	private int yieldFrames;

	public PoolDictFrameTask(Dictionary<TKey, TPool> poolDic, DGUpdateDict updateDictAction, Func<bool> yieldWhen = null)
	{
		this.poolDic = poolDic;
		UpdateDictAction = updateDictAction;
		this.yieldWhen = yieldWhen;
	}

	public void TryStartFrameUpdateFreeListTask(bool force = false)
	{
		if (force || cts_FrameUpdateFreeList == null || (frameCount_FrameUpdateFreeListTask != 0 && frameCount_FrameUpdateFreeListTask < Time.frameCount - 1))
		{
			Stop();
			cts_FrameUpdateFreeList = new CancellationTokenSource();
			FrameUpdateFreeListTask(cts_FrameUpdateFreeList).Forget();
		}
	}

	public void Stop()
	{
		if (cts_FrameUpdateFreeList != null)
		{
			cts_FrameUpdateFreeList.Cancel();
			cts_FrameUpdateFreeList.Dispose();
			cts_FrameUpdateFreeList = null;
		}
		frameCount_FrameUpdateFreeListTask = 0;
		frame_keys.Clear();
		yieldFrames = 0;
	}

	private async UniTaskVoid FrameUpdateFreeListTask(CancellationTokenSource cts)
	{
		int currentIndex = 0;
		while (!cts.Token.IsCancellationRequested)
		{
			if (poolDic.Count == 0)
			{
				await UniTask.DelayFrame(1, PlayerLoopTiming.LastUpdate, cts.Token);
				continue;
			}
			if (yieldWhen != null && yieldWhen())
			{
				if (yieldFrames < 8)
				{
					yieldFrames++;
					frameCount_FrameUpdateFreeListTask = Time.frameCount;
					await UniTask.DelayFrame(1, PlayerLoopTiming.LastUpdate, cts.Token);
					continue;
				}
				yieldFrames = 0;
			}
			else
			{
				yieldFrames = 0;
			}
			frameCount_FrameUpdateFreeListTask = Time.frameCount;
			frame_keys.Clear();
			foreach (TKey key2 in poolDic.Keys)
			{
				frame_keys.Add(key2);
			}
			currentIndex %= frame_keys.Count;
			int num = Mathf.Min(frame_keys.Count, 5);
			int num2 = currentIndex + num;
			int num3 = currentIndex;
			while (num3 < num2)
			{
				if (cts.Token.IsCancellationRequested)
				{
					return;
				}
				if (frame_keys.Count == 0)
				{
					break;
				}
				int index = num3 % frame_keys.Count;
				TKey key = frame_keys.get_Item(index);
				poolDic.TryGetValue(key, out var value);
				if (value == null)
				{
					frame_keys.RemoveAt(index);
					poolDic.Remove(key);
				}
				else
				{
					UpdateDictAction(value);
					num3++;
				}
			}
			currentIndex = num2;
			await UniTask.DelayFrame(1, PlayerLoopTiming.LastUpdate, cts.Token);
		}
	}
}

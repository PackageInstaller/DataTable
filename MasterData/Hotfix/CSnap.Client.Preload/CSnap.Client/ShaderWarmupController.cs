using System;
using System.Collections;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Performance;
using UnityEngine;

namespace CSnap.Client;

public class ShaderWarmupController
{
	private const float FRAME_BUDGET_GAMEPLAY = 8f;

	private const float FRAME_BUDGET_LOADING = 100f;

	private const int MIN_BATCH_SIZE = 4;

	private const int MAX_BATCH_SIZE = 512;

	private const float BATCH_GROWTH_FACTOR = 1.5f;

	private const float TIMEOUT_DURATION = 15f;

	private bool enableTimeout = true;

	public IEnumerator WarmupAsync(ShaderVariantCollection[] collections, Action<float> onProgress, bool loadingMode = true)
	{
		MonoSingleton<QualityManager>.Instance.BeginMainThreadHighPerformance();
		enableTimeout = false;
		enableTimeout = false;
		if (collections == null || collections.Length == 0)
		{
			onProgress?.Invoke(1f);
			yield break;
		}
		int totalVariantCount = 0;
		foreach (ShaderVariantCollection shaderVariantCollection in collections)
		{
			if (shaderVariantCollection != null)
			{
				totalVariantCount += shaderVariantCollection.variantCount;
			}
		}
		if (totalVariantCount == 0)
		{
			onProgress?.Invoke(1f);
			yield break;
		}
		float timeBudgetMs = (loadingMode ? 100f : 8f);
		if ((SystemInfo.systemMemorySize < 3000) & loadingMode)
		{
			timeBudgetMs = 33f;
		}
		UnityEngine.Debug.Log(string.Format("[ShaderWarmup] Start. Variants: {0}, Mode: {1}, Budget: {2}ms", totalVariantCount, loadingMode ? "Loading (Fast)" : "Gameplay (Smooth)", timeBudgetMs));
		float totalStartTime = Time.realtimeSinceStartup;
		int totalProcessedCount = 0;
		int currentBatchSize = ((!loadingMode) ? 1 : 4);
		Stopwatch frameTimer = new Stopwatch();
		frameTimer.Start();
		long elapsedMilliseconds = frameTimer.ElapsedMilliseconds;
		bool isTimedOut = false;
		foreach (ShaderVariantCollection svc in collections)
		{
			if (isTimedOut)
			{
				break;
			}
			if (svc == null || svc.isWarmedUp)
			{
				continue;
			}
			int variantsInSvc = svc.variantCount;
			int processedInSvc = 0;
			while (processedInSvc < variantsInSvc)
			{
				if (enableTimeout && Time.realtimeSinceStartup - totalStartTime > 15f)
				{
					UnityEngine.Debug.LogWarning($"[ShaderWarmup] Timeout triggered after {15f}s! Processed {totalProcessedCount}/{totalVariantCount}. Aborting remaining variants.");
					isTimedOut = true;
					break;
				}
				int num = variantsInSvc - processedInSvc;
				int num2 = Mathf.Min(currentBatchSize, num);
				long elapsedMilliseconds2 = frameTimer.ElapsedMilliseconds;
				if (loadingMode && (float)num < (float)currentBatchSize * 1.2f && (float)(elapsedMilliseconds2 - elapsedMilliseconds) < timeBudgetMs * 0.2f)
				{
					num2 = num;
				}
				svc.WarmUpProgressively(num2);
				long elapsedMilliseconds3 = frameTimer.ElapsedMilliseconds;
				long num3 = elapsedMilliseconds3 - elapsedMilliseconds2;
				processedInSvc += num2;
				totalProcessedCount += num2;
				long frameAccumulatedMs = elapsedMilliseconds3 - elapsedMilliseconds;
				if ((float)frameAccumulatedMs < timeBudgetMs)
				{
					if ((float)num3 < timeBudgetMs * 0.2f && currentBatchSize < 512)
					{
						currentBatchSize = Mathf.Max(currentBatchSize + 1, (int)((float)currentBatchSize * 1.5f));
					}
					continue;
				}
				onProgress?.Invoke((float)totalProcessedCount / (float)totalVariantCount);
				yield return null;
				elapsedMilliseconds = frameTimer.ElapsedMilliseconds;
				if ((float)frameAccumulatedMs > timeBudgetMs * 1.5f)
				{
					currentBatchSize = Mathf.Max((!loadingMode) ? 1 : 4, (int)((float)currentBatchSize * 0.6f));
				}
			}
		}
		frameTimer.Stop();
		onProgress?.Invoke(1f);
		float num4 = Time.realtimeSinceStartup - totalStartTime;
		MonoSingleton<QualityManager>.Instance.EndMainThreadHighPerformance();
		UnityEngine.Debug.Log($"[ShaderWarmup] Finish. Cost: {num4:F3}s. Avg speed: {(float)totalVariantCount / num4:F1} variants/sec");
	}
}

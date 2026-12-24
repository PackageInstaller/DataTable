namespace YIUIFramework
{
	public static class YIUIMatchUIElementHelper
	{
		public static async ETTask<YIUIAsyncMatchResult> MatchAsync<TData, TItem>(IReadOnlyList<TData> data, PooledUIElementCollection<TItem> items, Action<TData, TItem, int> setData, RectTransform parent, CancellationToken cancellationToken = default(CancellationToken)) where TItem : UIBase
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return YIUIAsyncMatchResult.Canceled;
			}
			TData[] data2 = CopyData(data);
			AsyncMatchRequest request = items.BeginMatch(cancellationToken);
			return await MatchPooledCoreAsync(data2, items, request, setData, parent, append: false);
		}

		public static async ETTask<YIUIAsyncMatchResult> AppendAsync<TData, TItem>(IReadOnlyList<TData> data, PooledUIElementCollection<TItem> items, Action<TData, TItem, int> setData, RectTransform parent, CancellationToken cancellationToken = default(CancellationToken)) where TItem : UIBase
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return YIUIAsyncMatchResult.Canceled;
			}
			TData[] data2 = CopyData(data);
			AsyncMatchRequest request = items.BeginMatch(cancellationToken);
			return await MatchPooledCoreAsync(data2, items, request, setData, parent, append: true);
		}

		private static async ETTask<YIUIAsyncMatchResult> MatchPooledCoreAsync<TData, TItem>(TData[] data, PooledUIElementCollection<TItem> items, AsyncMatchRequest request, Action<TData, TItem, int> setData, RectTransform parent, bool append) where TItem : UIBase
		{
			int maxConcurrentAcquisitions = items.MaxConcurrentAcquisitions;
			if (maxConcurrentAcquisitions > 1)
			{
				return await MatchPooledConcurrentCoreAsync(data, items, request, setData, parent, append, maxConcurrentAcquisitions);
			}
			int initialCount = items.Count;
			int startIndex = (append ? initialCount : 0);
			int targetCount = (append ? (initialCount + data.Length) : data.Length);
			int additionCount = Math.Max(0, targetCount - initialCount);
			List<PooledObject<TItem>> additions = new List<PooledObject<TItem>>(additionCount);
			try
			{
				for (int i = 0; i < additionCount; i++)
				{
					PooledObject<TItem> item;
					try
					{
						item = await items.AcquireAsync(request.CancellationToken);
					}
					catch (OperationCanceledException) when (!request.IsCurrent)
					{
						return request.GetInterruptedResult();
					}
					additions.Add(item);
					if (TryGetStoppedResult(request, parent, out var result))
					{
						return result;
					}
					item.Instance.OwnerGameObject.SetActive(value: false);
					if (TryGetStoppedResult(request, parent, out result))
					{
						return result;
					}
				}
				for (int j = 0; j < data.Length; j++)
				{
					if (TryGetStoppedResult(request, parent, out var result2))
					{
						return result2;
					}
					int num = startIndex + j;
					TItem val = ((num < initialCount) ? items[num] : additions[num - initialCount].Instance);
					SetParent(val, parent);
					if (TryGetStoppedResult(request, parent, out result2))
					{
						return result2;
					}
					setData(data[j], val, num);
					if (TryGetStoppedResult(request, parent, out result2))
					{
						return result2;
					}
					val.OwnerGameObject.SetActive(value: true);
					if (TryGetStoppedResult(request, parent, out result2))
					{
						return result2;
					}
				}
				if (TryGetStoppedResult(request, parent, out var result3))
				{
					return result3;
				}
				items.Commit(additions, targetCount);
				return YIUIAsyncMatchResult.Committed;
			}
			finally
			{
				try
				{
					ReleasePooledObjects(additions);
				}
				finally
				{
					request.Complete();
				}
			}
		}

		private static async ETTask<YIUIAsyncMatchResult> MatchPooledConcurrentCoreAsync<TData, TItem>(TData[] data, PooledUIElementCollection<TItem> items, AsyncMatchRequest request, Action<TData, TItem, int> setData, RectTransform parent, bool append, int maxConcurrency) where TItem : UIBase
		{
			int initialCount = items.Count;
			int startIndex = (append ? initialCount : 0);
			int targetCount = (append ? (initialCount + data.Length) : data.Length);
			int additionCount = Math.Max(0, targetCount - initialCount);
			List<PooledObject<TItem>> additions = new List<PooledObject<TItem>>(additionCount);
			ETTask<PooledObject<TItem>>[] acquisitions = new ETTask<PooledObject<TItem>>[additionCount];
			int startedCount = 0;
			int awaitedCount = 0;
			try
			{
				for (int i = 0; i < additionCount; i++)
				{
					for (; startedCount < additionCount && startedCount - i < maxConcurrency; startedCount++)
					{
						acquisitions[startedCount] = AcquireInactiveAsync(items, request, parent);
					}
					awaitedCount = i + 1;
					PooledObject<TItem> item;
					try
					{
						item = await acquisitions[i];
					}
					catch (OperationCanceledException) when (!request.IsCurrent)
					{
						return request.GetInterruptedResult();
					}
					additions.Add(item);
					if (TryGetStoppedResult(request, parent, out var result))
					{
						return result;
					}
				}
				for (int j = 0; j < data.Length; j++)
				{
					if (TryGetStoppedResult(request, parent, out var result2))
					{
						return result2;
					}
					int num = startIndex + j;
					TItem val = ((num < initialCount) ? items[num] : additions[num - initialCount].Instance);
					SetParent(val, parent);
					if (TryGetStoppedResult(request, parent, out result2))
					{
						return result2;
					}
					setData(data[j], val, num);
					if (TryGetStoppedResult(request, parent, out result2))
					{
						return result2;
					}
					val.OwnerGameObject.SetActive(value: true);
					if (TryGetStoppedResult(request, parent, out result2))
					{
						return result2;
					}
				}
				if (TryGetStoppedResult(request, parent, out var result3))
				{
					return result3;
				}
				items.Commit(additions, targetCount);
				return YIUIAsyncMatchResult.Committed;
			}
			finally
			{
				try
				{
					for (int k = awaitedCount; k < startedCount; k++)
					{
						ReleaseWhenAcquiredAsync(acquisitions[k]).Coroutine();
					}
					ReleasePooledObjects(additions);
				}
				finally
				{
					request.Complete();
				}
			}
		}

		private static async ETTask<PooledObject<TItem>> AcquireInactiveAsync<TItem>(PooledUIElementCollection<TItem> items, AsyncMatchRequest request, RectTransform parent) where TItem : UIBase
		{
			PooledObject<TItem> result = await items.AcquireAsync(request.CancellationToken);
			if (TryGetStoppedResult(request, parent, out var _))
			{
				return result;
			}
			try
			{
				result.Instance.OwnerGameObject.SetActive(value: false);
			}
			catch
			{
				result.Release();
				throw;
			}
			return result;
		}

		private static async ETTask ReleaseWhenAcquiredAsync<TItem>(ETTask<PooledObject<TItem>> acquisition) where TItem : class
		{
			try
			{
				(await acquisition).Release();
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception exception)
			{
				Log.LogError(exception, "未使用的池化对象获取或释放失败，类型：" + typeof(TItem).FullName);
			}
		}

		private static void SetParent<TItem>(TItem item, RectTransform parent) where TItem : UIBase
		{
			item.OwnerRectTransform.SetParent(parent, worldPositionStays: false);
		}

		private static void ReleasePooledObjects<TItem>(List<PooledObject<TItem>> items) where TItem : class
		{
			for (int i = 0; i < items.Count; i++)
			{
				items[i].Release();
			}
			items.Clear();
		}

		private static TData[] CopyData<TData>(IReadOnlyList<TData> data)
		{
			if (data.Count == 0)
			{
				return Array.Empty<TData>();
			}
			TData[] array = new TData[data.Count];
			for (int i = 0; i < data.Count; i++)
			{
				array[i] = data[i];
			}
			return array;
		}

		private static bool TryGetStoppedResult(AsyncMatchRequest request, RectTransform parent, out YIUIAsyncMatchResult result)
		{
			if (WrappersManagerImpl.IsPatched(1656))
			{
				return WrappersManagerImpl.GetPatch(1656).__Gen_Wrap_305(request, parent, out result);
			}
			if (!request.IsCurrent)
			{
				result = request.GetInterruptedResult();
				return true;
			}
			if (parent == null)
			{
				result = YIUIAsyncMatchResult.Canceled;
				return true;
			}
			result = YIUIAsyncMatchResult.Committed;
			return false;
		}

		public static void MatchUIElement<T, K>(List<T> data, List<K> itemList, Func<int, K> createFunc, RectTransform parent = null) where K : UIBase, IUIElement<T>
		{
			MatchUIElementCore(data, itemList, createFunc, parent, (T d, K item, int i) =>
			{
				item.SetData(d, i);
			});
		}

		public static void MatchUIElement<T, K>(List<T> data, List<K> itemList, Func<int, K> createFunc, Action<T, K, int> setDataAction, RectTransform parent = null) where K : UIBase
		{
			MatchUIElementCore(data, itemList, createFunc, parent, setDataAction);
		}

		public static void MatchUIElement<T, K>(List<T> data, List<K> itemList, Func<int, K> createFunc, Action<int> showAction, Action<int> hideAction) where K : IUIElement<T>
		{
			if (createFunc == null)
			{
				return;
			}
			int count = itemList.Count;
			int num = Mathf.Max(data.Count, count);
			for (int i = 0; i < num; i++)
			{
				if (i >= data.Count)
				{
					hideAction?.Invoke(i);
					continue;
				}
				if (i >= count)
				{
					itemList.Add(createFunc(i));
				}
				showAction?.Invoke(i);
				K val = itemList[i];
				if (val != null)
				{
					T data2 = data[i];
					val.SetData(data2, i);
				}
			}
		}

		public static void PlayElementsAnim<T>(IReadOnlyList<T> elements, RectTransform parent, UIAnimationAdapter.UIAnimEvent animEvent) where T : UIBase
		{
			PlayElementsAnimAsync(elements, parent, animEvent).Coroutine();
		}

		public static async ETTask PlayElementsAnimAsync<T>(IReadOnlyList<T> elements, RectTransform parent, UIAnimationAdapter.UIAnimEvent animEvent) where T : UIBase
		{
			YIUIMatchUIElementSlot yIUIMatchUIElementSlot = ((parent == null) ? null : parent.GetComponent<YIUIMatchUIElementSlot>());
			if (yIUIMatchUIElementSlot == null || yIUIMatchUIElementSlot.MultipleElementAnimEventSetting == null || !yIUIMatchUIElementSlot.MultipleElementAnimEventSetting.TryGetValue(animEvent, out var value))
			{
				return;
			}
			List<ETTask> v;
			using (VGame.Core.Pool.ListPool<ETTask>.Get(out v))
			{
				foreach (T element in elements)
				{
					if (element != null && !(element.OwnerGameObject == null))
					{
						int siblingIndex = element.OwnerRectTransform.GetSiblingIndex();
						element.SetAnimEventOverrideDelayFrame(animEvent, value.DelayFrame + siblingIndex * value.IntervalFrame);
						v.Add(element.PlayAllAnimEvent(animEvent));
					}
				}
				await ETTaskHelper.WaitAll(v);
			}
		}

		private static void MatchUIElementCore<T, K>(List<T> data, List<K> itemList, Func<int, K> createFunc, RectTransform parent, Action<T, K, int> setData) where K : UIBase
		{
			if (createFunc == null)
			{
				return;
			}
			int count = data.Count;
			int count2 = itemList.Count;
			int num = Mathf.Max(count, count2);
			for (int i = 0; i < num; i++)
			{
				if (i >= count)
				{
					itemList[i]?.OwnerGameObject?.SetActive(value: false);
					continue;
				}
				if (i >= count2)
				{
					K val = createFunc(i);
					if (parent != null)
					{
						val.OwnerRectTransform.SetParent(parent, worldPositionStays: false);
					}
					itemList.Add(val);
				}
				itemList[i].OwnerGameObject?.SetActive(value: true);
				setData?.Invoke(data[i], itemList[i], i);
			}
		}
	}
}

namespace YIUIFramework
{
	public class AnimationToDOTweenPlayer
	{
		private readonly Transform transformRoot;

		private AnimationDoTweenBakedRefs bakedRefs;

		private DOTweenAnimClipAsset currentAsset;

		private int curAnimEntryIndex = -1;

		private CurveSetter[][] entryCurveSetters;

		private CurvePointSetter[][] entryPointSetters;

		private CurveSetter[] curTickCurveSetters;

		private CurvePointSetter[] curTickPointSetters;

		private int[] pointNextIndex = Array.Empty<int>();

		private static readonly DOGetter<float> getter = () => 0f;

		private readonly DOSetter<float> tickSetterCache;

		private float duration;

		private Tweener tweener;

		private bool skipStartupTick;

		public Tween CurTweener
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2169))
				{
					return WrappersManagerImpl.GetPatch(2169).__Gen_Wrap_387(this);
				}
				return tweener;
			}
		}

		public AnimationToDOTweenPlayer(Transform transformRoot)
		{
			this.transformRoot = transformRoot;
			tickSetterCache = OnTick;
		}

		public void OnInit(Dictionary<string, AnimMappingItem> animationMappings)
		{
			if (WrappersManagerImpl.IsPatched(1692))
			{
				WrappersManagerImpl.GetPatch(1692).__Gen_Wrap_12(this, animationMappings);
				return;
			}
			bakedRefs = ((transformRoot != null) ? transformRoot.GetComponent<AnimationDoTweenBakedRefs>() : null);
			int num = 0;
			if (animationMappings != null)
			{
				foreach (KeyValuePair<string, AnimMappingItem> animationMapping in animationMappings)
				{
					AnimMappingItem value = animationMapping.Value;
					if (value == null || value.playMode != AnimPlayMode.DOTween)
					{
						continue;
					}
					DOTweenAnimClipAsset dotweenAnimAsset = value.dotweenAnimAsset;
					if (!(dotweenAnimAsset == null))
					{
						int num2 = dotweenAnimAsset.dtCurverPointData?.Count ?? 0;
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
			}
			EnsureCapacity(ref pointNextIndex, num);
			BuildEntrySetters();
		}

		private void BuildEntrySetters()
		{
			if (WrappersManagerImpl.IsPatched(1693))
			{
				WrappersManagerImpl.GetPatch(1693).__Gen_Wrap_11(this);
			}
			else
			{
				if (bakedRefs == null || bakedRefs.animEntries == null)
				{
					return;
				}
				int num = bakedRefs.animEntries.Length;
				entryCurveSetters = new CurveSetter[num][];
				entryPointSetters = new CurvePointSetter[num][];
				for (int i = 0; i < num; i++)
				{
					DOTweenAnimClipAsset asset = bakedRefs.animEntries[i].asset;
					if (asset == null)
					{
						continue;
					}
					int[] bakedCurveSetterHashes = asset.bakedCurveSetterHashes;
					if (bakedCurveSetterHashes != null && bakedCurveSetterHashes.Length != 0)
					{
						CurveSetter[] array = new CurveSetter[bakedCurveSetterHashes.Length];
						for (int j = 0; j < bakedCurveSetterHashes.Length; j++)
						{
							int num2 = bakedCurveSetterHashes[j];
							if (num2 != 0)
							{
								AnimSetterRegistry.TryGetByHash(num2, out array[j]);
							}
						}
						entryCurveSetters[i] = array;
					}
					int[] bakedPointSetterHashes = asset.bakedPointSetterHashes;
					if (bakedPointSetterHashes == null || bakedPointSetterHashes.Length == 0)
					{
						continue;
					}
					CurvePointSetter[] array2 = new CurvePointSetter[bakedPointSetterHashes.Length];
					for (int k = 0; k < bakedPointSetterHashes.Length; k++)
					{
						int num3 = bakedPointSetterHashes[k];
						if (num3 != 0)
						{
							AnimSetterRegistry.TryGetPointByHash(num3, out array2[k]);
						}
					}
					entryPointSetters[i] = array2;
				}
			}
		}

		public void Play(DOTweenAnimClipAsset asset)
		{
			if (WrappersManagerImpl.IsPatched(1696))
			{
				WrappersManagerImpl.GetPatch(1696).__Gen_Wrap_12(this, asset);
			}
			else
			{
				if (asset == null || asset.duration <= 0f)
				{
					return;
				}
				currentAsset = asset;
				curAnimEntryIndex = GetAnimationClipAssetIndex(asset);
				if (curAnimEntryIndex < 0)
				{
					if (bakedRefs == null)
					{
						UnityEngine.Debug.LogError(transformRoot?.name + " - BakedRefs脚本不存在，无法DoTween播放！", asset);
					}
					else
					{
						UnityEngine.Debug.LogError(transformRoot?.name + " - Baked的Target组件/GO 丢失，请检查DOTween烘焙BakedRefs脚本", asset);
					}
				}
				curTickCurveSetters = ((curAnimEntryIndex >= 0 && entryCurveSetters != null) ? entryCurveSetters[curAnimEntryIndex] : null);
				curTickPointSetters = ((curAnimEntryIndex >= 0 && entryPointSetters != null) ? entryPointSetters[curAnimEntryIndex] : null);
				int num = asset.dtCurverPointData?.Count ?? 0;
				if (num > 0)
				{
					Array.Clear(pointNextIndex, 0, num);
				}
				if (tweener == null || !tweener.IsActive())
				{
					duration = asset.duration;
					tweener = DOTween.To(getter, tickSetterCache, duration, duration).SetEase(Ease.Linear).SetAutoKill(autoKillOnCompletion: false);
					return;
				}
				if (!Mathf.Approximately(duration, asset.duration))
				{
					duration = asset.duration;
					tweener.ChangeValues(0f, duration, duration);
				}
				skipStartupTick = true;
				tweener.Restart();
				skipStartupTick = false;
			}
		}

		private void OnTick(float t)
		{
			if (WrappersManagerImpl.IsPatched(2170))
			{
				WrappersManagerImpl.GetPatch(2170).__Gen_Wrap_16(this, t);
			}
			else
			{
				if (skipStartupTick || currentAsset == null)
				{
					return;
				}
				CurveSetter[] array = curTickCurveSetters;
				if (array != null)
				{
					List<DoTweenAnimCurveData> dtCurveData = currentAsset.dtCurveData;
					UnityEngine.Object[] array2 = ((curAnimEntryIndex >= 0) ? bakedRefs.animEntries[curAnimEntryIndex].curveTargets : null);
					int num = dtCurveData?.Count ?? 0;
					if (num > array.Length)
					{
						num = array.Length;
					}
					for (int i = 0; i < num; i++)
					{
						CurveSetter curveSetter = array[i];
						if (curveSetter != null)
						{
							UnityEngine.Object obj = ((array2 != null && i < array2.Length) ? array2[i] : null);
							if (!(obj == null))
							{
								curveSetter(obj, dtCurveData[i].curve.Evaluate(t));
							}
						}
					}
				}
				CurvePointSetter[] array3 = curTickPointSetters;
				if (array3 == null)
				{
					return;
				}
				List<DoTweenAnimCurvePointData> dtCurverPointData = currentAsset.dtCurverPointData;
				UnityEngine.Object[] array4 = ((curAnimEntryIndex >= 0) ? bakedRefs.animEntries[curAnimEntryIndex].pointTargets : null);
				int num2 = dtCurverPointData?.Count ?? 0;
				if (num2 > array3.Length)
				{
					num2 = array3.Length;
				}
				for (int j = 0; j < num2; j++)
				{
					CurvePointSetter curvePointSetter = array3[j];
					if (curvePointSetter == null)
					{
						continue;
					}
					DoTweenAnimCurvePointData doTweenAnimCurvePointData = dtCurverPointData[j];
					if (doTweenAnimCurvePointData.times == null || doTweenAnimCurvePointData.values == null)
					{
						continue;
					}
					UnityEngine.Object obj2 = ((array4 != null && j < array4.Length) ? array4[j] : null);
					if (!(obj2 == null))
					{
						int num3 = ((doTweenAnimCurvePointData.times.Length < doTweenAnimCurvePointData.values.Length) ? doTweenAnimCurvePointData.times.Length : doTweenAnimCurvePointData.values.Length);
						int k;
						for (k = pointNextIndex[j]; k < num3 && doTweenAnimCurvePointData.times[k] <= t; k++)
						{
							curvePointSetter(obj2, doTweenAnimCurvePointData.values[k]);
						}
						pointNextIndex[j] = k;
					}
				}
			}
		}

		private int GetAnimationClipAssetIndex(DOTweenAnimClipAsset asset)
		{
			if (WrappersManagerImpl.IsPatched(1697))
			{
				return WrappersManagerImpl.GetPatch(1697).__Gen_Wrap_53(this, asset);
			}
			if (bakedRefs == null)
			{
				return -1;
			}
			AnimationDoTweenBakedRefs.AssetEntry[] animEntries = bakedRefs.animEntries;
			if (animEntries == null)
			{
				return -1;
			}
			for (int i = 0; i < animEntries.Length; i++)
			{
				if ((object)animEntries[i].asset == asset)
				{
					return i;
				}
			}
			return -1;
		}

		private static void EnsureCapacity<T>(ref T[] arr, int needed)
		{
			if (arr == null)
			{
				arr = ((needed > 0) ? new T[needed] : Array.Empty<T>());
			}
			else if (arr.Length < needed)
			{
				arr = new T[needed];
			}
		}

		public void Stop()
		{
			if (WrappersManagerImpl.IsPatched(2171))
			{
				WrappersManagerImpl.GetPatch(2171).__Gen_Wrap_11(this);
			}
			else if (tweener != null && tweener.IsActive())
			{
				TweenExtensions.Pause(tweener);
			}
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2172))
			{
				WrappersManagerImpl.GetPatch(2172).__Gen_Wrap_11(this);
				return;
			}
			if (tweener != null)
			{
				if (tweener.IsActive())
				{
					tweener.Kill();
				}
				tweener = null;
			}
			currentAsset = null;
			curAnimEntryIndex = -1;
			curTickCurveSetters = null;
			curTickPointSetters = null;
			entryCurveSetters = null;
			entryPointSetters = null;
			bakedRefs = null;
		}
	}
}

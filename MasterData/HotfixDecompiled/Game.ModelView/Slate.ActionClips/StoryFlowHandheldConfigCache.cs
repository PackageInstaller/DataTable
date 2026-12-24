namespace Slate.ActionClips
{
	internal sealed class StoryFlowHandheldConfigCache
	{
		private int _cachedConfigId;

		private StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset _cachedConfigAsset;

		private string _cachedPrefabKey;

		private GameObject _cachedPrefab;

		private string _cachedObjectAnimKey;

		private AnimationClip _cachedObjectAnim;

		private string _cachedOverrideAnimKey;

		private AnimationClip _cachedOverrideAnim;

		public unsafe StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset ResolveByConfigId(int handheldId)
		{
			int num = 7;
			StoryFlowHandheldConfig value = default;
			StoryFlowHandheldConfig? storyFlowHandheldConfig = default;
			AnimationClip objectAnimation = default;
			GameObject gameObject = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 手持物配表行未就绪（isReady = false），配表ID = "), (string)(handheldId.ToString()))), (UnityEngine.Object)(null));
					return ((StoryFlowHandheldConfigCache)(this)).CacheFailedConfig((handheldId));
				case 0:
					obj2 = StoryFlowHandheldConfigCache.LoadAsset<AnimationClip>((string)(value.handOverrideAssetKey));
					goto IL_020b;
				case 1:
					num = ((_cachedConfigId == handheldId) ? 2 : 8);
					break;
				case 10:
					return default;
				default:
					num = ((handheldId <= 0) ? 10 : 1);
					break;
				case 2:
					return _cachedConfigAsset;
				case 3:
					num = ((!storyFlowHandheldConfig.Value.isReady) ? 6 : 9);
					break;
				case 8:
					storyFlowHandheldConfig = StoryFlowSequencerConfigManager.GetHandheldConfig((handheldId));
					num = ((!storyFlowHandheldConfig.HasValue) ? 4 : 3);
					break;
				case 4:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 手持物配表行不存在，配表ID = "), (string)(handheldId.ToString()))), (UnityEngine.Object)(null));
					return ((StoryFlowHandheldConfigCache)(this)).CacheFailedConfig((handheldId));
				case 5:
					objectAnimation = StoryFlowHandheldConfigCache.LoadAsset<AnimationClip>((string)(value.objectAnimationAssetKey));
					if (((StoryFlowHandheldConfig*)((nint)(&value)))->handOverrideTargets == StoryFlowHandOverrideTargets.None)
					{
						obj2 = null;
						goto IL_020b;
					}
					num = 0;
					break;
				case 11:
					return ((StoryFlowHandheldConfigCache)(this)).CacheFailedConfig((handheldId));
				case 9:
					value = storyFlowHandheldConfig.Value;
					gameObject = StoryFlowHandheldConfigCache.LoadAsset<GameObject>((string)(value.prefabAssetKey));
					num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 5 : 11);
					break;
				case 12:
					{
						AnimationClip handOverrideAnimation = (AnimationClip)obj;
						StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset = new StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset(gameObject, objectAnimation, handOverrideAnimation, value.anchorName, value.positionOffset, value.rotationOffset, value.localScale, ((StoryFlowHandheldConfig*)((nint)(&value)))->handOverrideTargets, (byte)(1) != 0);
						_cachedConfigId = handheldId;
						_cachedConfigAsset = resolvedHandheldAsset;
						return resolvedHandheldAsset;
					}
					IL_020b:
					obj = obj2;
					num = 12;
					break;
				}
			}
		}

		private StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset CacheFailedConfig(int handheldId)
		{
			_cachedConfigId = handheldId;
			_cachedConfigAsset = default;
			return default;
		}

		public unsafe StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset ResolveByAddressable(string prefabAddressableId, string objectAnimationAddressableId, string handOverrideAddressableId, string anchorName, Vector3 positionOffset, Vector3 rotationOffset, Vector3 localScale, StoryFlowHandOverrideTargets overrideTargets)
		{
			int num = 2;
			GameObject gameObject = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					return default;
				case 3:
					obj2 = StoryFlowHandheldConfigCache.LoadCached<AnimationClip>(ref _cachedOverrideAnimKey, ref _cachedOverrideAnim, (string)(handOverrideAddressableId));
					goto IL_00ad;
				case 1:
					if (string.IsNullOrEmpty(anchorName))
					{
						goto IL_00a2;
					}
					if (overrideTargets == StoryFlowHandOverrideTargets.None)
					{
						obj2 = null;
						goto IL_00ad;
					}
					num = 3;
					break;
				default:
					gameObject = StoryFlowHandheldConfigCache.LoadCached<GameObject>(ref _cachedPrefabKey, ref _cachedPrefab, (string)(prefabAddressableId));
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00a2;
				case 4:
					{
						AnimationClip handOverrideAnimation = (AnimationClip)obj;
						return new StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset(gameObject, StoryFlowHandheldConfigCache.LoadCached<AnimationClip>(ref _cachedObjectAnimKey, ref _cachedObjectAnim, (string)(objectAnimationAddressableId)), handOverrideAnimation, anchorName, positionOffset, rotationOffset, localScale, overrideTargets, (byte)(1) != 0);
					}
					IL_00a2:
					num = 0;
					break;
					IL_00ad:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		private static T LoadCached<T>(ref string cachedKey, ref T cachedAsset, string key) where T : UnityEngine.Object
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			if (string.Equals(cachedKey, key, (StringComparison)(4)))
			{
				return cachedAsset;
			}
			cachedKey = key;
			cachedAsset = StoryFlowSequencerResourceManager.LoadSync<T>(key);
			if ((UnityEngine.Object)(cachedAsset) == (UnityEngine.Object)(null))
			{
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 手持物资产加载失败，资源ID = "), (string)(key))), (UnityEngine.Object)(null));
			}
			return cachedAsset;
		}

		private static T LoadAsset<T>(string key) where T : UnityEngine.Object
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			T val = StoryFlowSequencerResourceManager.LoadSync<T>(key);
			if ((UnityEngine.Object)(val) == (UnityEngine.Object)(null))
			{
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 手持物资产加载失败，资源ID = "), (string)(key))), (UnityEngine.Object)(null));
			}
			return val;
		}
	}
}

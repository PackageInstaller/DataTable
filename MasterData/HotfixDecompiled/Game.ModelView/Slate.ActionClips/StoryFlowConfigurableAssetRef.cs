namespace Slate.ActionClips
{
	[Serializable]
	public abstract class StoryFlowConfigurableAssetRef<TAsset> where TAsset : UnityEngine.Object
	{
		[Tooltip("配表 ID：从配表下拉选择（配表是唯一真值）；直填资源 ID：一次性资产免填表")]
		public StoryFlowAssetRefSource assetSource;

		[Tooltip("所属通道配表 ID；下拉列表来自配表（只列已就绪配置）")]
		public int configId;

		[Tooltip("资产的 addressable 资源 ID；资产来源为直填模式时使用")]
		public string addressableId = "";

		[NonSerialized]
		private string _cachedKey;

		[NonSerialized]
		private TAsset _cachedAsset;

		protected virtual string ConfigIdFieldLabel => "配表ID";

		protected bool IsConfigMode => assetSource == (StoryFlowAssetRefSource)(0);

		protected bool IsAddressableMode => assetSource == (StoryFlowAssetRefSource)ExprUtility.Xor((-2097817526), (-2097817525));

		public bool isConfigDriven => IsConfigMode;

		public bool isConfigured
		{
			get
			{
				if (!IsConfigMode)
				{
					return (string.IsNullOrEmpty(addressableId) ? 1 : 0) == 0;
				}
				return (uint)configId > (uint)ExprUtility.Multiply((-1691519837), (0));
			}
		}

		public string displaySummary
		{
			get
			{
				if (IsConfigMode)
				{
					if (configId == 0)
					{
						return "未配置";
					}
					return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("表#"), (string)(configId.ToString()));
				}
				if (!string.IsNullOrEmpty(addressableId))
				{
					return addressableId;
				}
				return "未配置";
			}
		}

		private void CopyConfigAssetKey()
		{
			string text = ResolveConfigAssetKey(null, configId);
			if (!string.IsNullOrEmpty(text))
			{
				GUIUtility.systemCopyBuffer = (string)(text);
			}
		}

		protected virtual IEnumerable ConfigOptions()
		{
			return null;
		}

		protected abstract string ResolveConfigAssetKey(GameObject modelActor, int configId);

		public TAsset ResolveAsset()
		{
			return ResolveAsset(null);
		}

		public TAsset ResolveAsset(GameObject modelActor)
		{
			string text;
			if (IsAddressableMode)
			{
				text = (string.IsNullOrEmpty(addressableId) ? null : addressableId);
			}
			else
			{
				text = ResolveConfigAssetKey(modelActor, configId);
			}
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if ((UnityEngine.Object)(_cachedAsset) != (UnityEngine.Object)(null) && string.Equals(_cachedKey, text, (StringComparison)(4)))
			{
				return _cachedAsset;
			}
			_cachedKey = text;
			_cachedAsset = StoryFlowSequencerResourceManager.LoadSync<TAsset>(text);
			if ((UnityEngine.Object)(_cachedAsset) == (UnityEngine.Object)(null))
			{
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow 资产加载失败，资源ID = "), (string)(text))), (UnityEngine.Object)(null));
			}
			return _cachedAsset;
		}

		public void InvalidateCache()
		{
			_cachedKey = null;
			_cachedAsset = null;
		}

		public void AppendDependencyKey(List<string> lstRes)
		{
			AppendDependencyKey(null, lstRes);
		}

		public void AppendDependencyKey(GameObject modelActor, List<string> lstRes)
		{
			if (IsAddressableMode)
			{
				if (!string.IsNullOrEmpty(addressableId) && !lstRes.Contains(addressableId))
				{
					lstRes.Add(addressableId);
				}
			}
			else
			{
				CollectConfigDependencyKeys(modelActor, lstRes);
			}
		}

		protected virtual void CollectConfigDependencyKeys(GameObject modelActor, List<string> lstRes)
		{
			string text = ResolveConfigAssetKey(modelActor, configId);
			if (!string.IsNullOrEmpty(text) && !lstRes.Contains(text))
			{
				lstRes.Add(text);
			}
		}

		protected static IEnumerable BuildOptions<TOption>(IReadOnlyList<TOption> options, Func<TOption, int> idSelector, Func<TOption, string> nameSelector)
		{
			List<ValueDropdownItem<int>> list = new List<ValueDropdownItem<int>>(options.Count);
			for (int i = 0; i < options.Count; i += 1)
			{
				list.Add(new ValueDropdownItem<int>(nameSelector(options[i]), idSelector(options[i])));
			}
			return list;
		}
	}
}

namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowActorPolymorphicConfig<TParams> where TParams : class, new()
	{
		[UnityEngine.Header("通用配置")]
		public TParams defaultConfig = new TParams();

		[UnityEngine.Header("配置覆写【+号不新增只展开，展开后先选Key再Add】【优先级：角色>体型>性格>通用】")]
		public StoryFlowSerializableDictionary<IPCharacterEnum, TParams> characterConfigs = new StoryFlowSerializableDictionary<IPCharacterEnum, TParams>();

		public StoryFlowSerializableDictionary<EBodyType, TParams> bodyTypeConfigs = new StoryFlowSerializableDictionary<EBodyType, TParams>();

		public StoryFlowSerializableDictionary<CharacterNature, TParams> characterNatureConfigs = new StoryFlowSerializableDictionary<CharacterNature, TParams>();

		[Tooltip("勾选后四层覆写配置的资产全部进入 Cutscene 预载清单（多体型资产必开）；未勾选只预载当前生效层。仅对有外部资产的通道生效")]
		public bool allCfgPreload;

		public TParams Resolve(Transform clipTransform)
		{
			if (defaultConfig == null)
			{
				defaultConfig = new TParams();
			}
			StoryFlowActorPolymorphicIdentity storyFlowActorPolymorphicIdentity = StoryFlowActorIdentityResolver.Resolve((Transform)(clipTransform));
			if (storyFlowActorPolymorphicIdentity.hasActorIdentity)
			{
				if (characterConfigs != null && characterConfigs.TryGetValue(storyFlowActorPolymorphicIdentity.ipCharacter, out var value) && value != null)
				{
					return value;
				}
				if (storyFlowActorPolymorphicIdentity.bodyType != EBodyType.None && bodyTypeConfigs != null && bodyTypeConfigs.TryGetValue(storyFlowActorPolymorphicIdentity.bodyType, out var value2) && value2 != null)
				{
					return value2;
				}
				if (characterNatureConfigs != null && characterNatureConfigs.TryGetValue(storyFlowActorPolymorphicIdentity.nature, out var value3) && value3 != null)
				{
					return value3;
				}
			}
			return defaultConfig;
		}

		public void CollectPreloadDependencies(Transform clipTransform, List<string> lstRes, Action<bool, TParams> collectParams)
		{
			if (collectParams == null)
			{
				return;
			}
			if (allCfgPreload)
			{
				CollectOnePreloadLayer((byte)(1) != 0, defaultConfig, collectParams);
				if (characterConfigs != null)
				{
					foreach (KeyValuePair<IPCharacterEnum, TParams> item in (IEnumerable<KeyValuePair<IPCharacterEnum, TParams>>)characterConfigs)
					{
						CollectOnePreloadLayer((byte)(0) != 0, item.Value, collectParams);
					}
				}
				if (bodyTypeConfigs != null)
				{
					foreach (KeyValuePair<EBodyType, TParams> item2 in (IEnumerable<KeyValuePair<EBodyType, TParams>>)bodyTypeConfigs)
					{
						CollectOnePreloadLayer((byte)(0) != 0, item2.Value, collectParams);
					}
				}
				if (characterNatureConfigs == null)
				{
					return;
				}
				{
					foreach (KeyValuePair<CharacterNature, TParams> item3 in (IEnumerable<KeyValuePair<CharacterNature, TParams>>)characterNatureConfigs)
					{
						CollectOnePreloadLayer((byte)(0) != 0, item3.Value, collectParams);
					}
					return;
				}
			}
			CollectOnePreloadLayer((byte)(1) != 0, Resolve(clipTransform), collectParams);
		}

		private static void CollectOnePreloadLayer(bool isOwningActorLayer, TParams parameters, Action<bool, TParams> collectParams)
		{
			if (parameters != null)
			{
				collectParams(isOwningActorLayer, parameters);
			}
		}
	}
}

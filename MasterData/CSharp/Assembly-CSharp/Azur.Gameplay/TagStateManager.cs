using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay;

public class TagStateManager : Singleton<TagStateManager>
{
	private class CachedTagStateData
	{
		public List<GameplayTag> ownedTags;

		public List<GameplayTag> canBeCanceledByTags;

		public List<GameplayTag> dependenceTags;

		public List<GameplayTag> blockedByTags;

		public List<GameplayTag> waitTags;

		public int prority;

		public CachedTagStateData(TagStateData sourceData)
		{
			ownedTags = new List<GameplayTag>(sourceData.ownedTags);
			canBeCanceledByTags = new List<GameplayTag>(sourceData.canBeCanceledByTags);
			dependenceTags = new List<GameplayTag>(sourceData.dependenceTags);
			blockedByTags = new List<GameplayTag>(sourceData.blockedByTags);
			waitTags = new List<GameplayTag>(sourceData.waitTags);
			prority = sourceData.prority;
		}

		public TagStateData ToTagStateData()
		{
			TagStateData tagStateData = ScriptableObject.CreateInstance<TagStateData>();
			tagStateData.ownedTags = ownedTags;
			tagStateData.canBeCanceledByTags = canBeCanceledByTags;
			tagStateData.dependenceTags = dependenceTags;
			tagStateData.blockedByTags = blockedByTags;
			tagStateData.waitTags = waitTags;
			tagStateData.prority = prority;
			return tagStateData;
		}
	}

	private const string STATE_PATH_ROOT = "Config/Gameplay/State/{0}.asset";

	private static GlobalTagContainer m_globalTags;

	private static Dictionary<string, TagStateData> m_registeredData = new Dictionary<string, TagStateData>();

	private static HashSet<TagState> m_createdState = new HashSet<TagState>();

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_globalTags = ClassManager.Get<GlobalTagContainer>();
		m_globalTags.Init();
	}

	public static TagState CreateState(string stateName)
	{
		if (!m_registeredData.TryGetValue(stateName, out var value))
		{
			string address = $"Config/Gameplay/State/{stateName}.asset";
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TagStateData>(address, EAssetOperationModule.None);
			if (!assetOperation.IsValid)
			{
				assetOperation.Dispose();
				return null;
			}
			value = new CachedTagStateData(assetOperation.GetAsset<TagStateData>()).ToTagStateData();
			m_registeredData.Add(stateName, value);
			assetOperation.Dispose();
		}
		TagState tagState = ClassManager.Get<TagState>();
		m_createdState.Add(tagState);
		tagState.Init(value, m_globalTags);
		return tagState;
	}

	public static void ReleaseState(TagState state)
	{
		state.Deactive();
		m_createdState.Remove(state);
		ClassManager.Free(state);
	}

	public static void AddGlobalTag(string tag)
	{
		m_globalTags.AddTag(tag, Singleton<TagStateManager>.p_instance);
	}

	public static void RemoveGlobalTag(string tag)
	{
		m_globalTags.RemoveTag(tag, Singleton<TagStateManager>.p_instance);
	}
}

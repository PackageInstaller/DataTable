using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Managers.Avatar;

public class AvatarManager : Singleton<AvatarManager>
{
	public class AvatarInitialOptions : Options
	{
		public Action onCompletedHandler;
	}

	private Generator generator;

	public override void Initialize(Options options = null)
	{
		AssetIndexer.LoadAsyncIndexer((options as AvatarInitialOptions).onCompletedHandler);
		base.Initialize(options);
	}

	public static void RefreshWardrobe(DynamicCharacterAvatar avatar, string oldWardrobeName, string newWardrobeName)
	{
		if (!string.IsNullOrEmpty(oldWardrobeName))
		{
			string ws = "";
			foreach (KeyValuePair<string, TextRecipe> wardrobeRecipe in avatar.WardrobeRecipes)
			{
				if (wardrobeRecipe.Value.name == oldWardrobeName)
				{
					ws = wardrobeRecipe.Key;
				}
			}
			avatar.ClearSlot(ws);
		}
		if (!string.IsNullOrEmpty(newWardrobeName) && AssetIndexer.Instance.HasAsset<WardrobeRecipe>(newWardrobeName))
		{
			WardrobeRecipe asset = AssetIndexer.Instance.GetAsset<WardrobeRecipe>(newWardrobeName);
			avatar.SetSlot(asset);
		}
		avatar.BuildCharacter(RestoreDNA: false, skipBundleCheck: true);
	}

	public static void ClearWardrobe(DynamicCharacterAvatar avatar)
	{
		avatar.ClearSlots();
		avatar.BuildCharacter(RestoreDNA: false, skipBundleCheck: true);
	}

	public static AnimatorConfig CreateAnimatorConfig()
	{
		return ScriptableObject.CreateInstance(typeof(AnimatorConfig)) as AnimatorConfig;
	}

	public static void RemoveWardrobeAddListener(DynamicCharacterAvatar avatar, UnityAction<AvatarData, WardrobeRecipe> action)
	{
		avatar.WardrobeAdded.RemoveListener(action);
	}

	public static void RemoveWardrobeRemoveListener(DynamicCharacterAvatar avatar, UnityAction<AvatarData, WardrobeRecipe> action)
	{
		avatar.WardrobeRemoved.RemoveListener(action);
	}
}

using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class RenderTextureManager : MonoBehaviour
{
	private Dictionary<AvatarData, RenderTexture> allCharacters;

	private RenderTexture anyRT;

	private int updatingCount;

	public void OnCreated(AvatarData avatarData)
	{
		RenderTexture firstRenderTexture = avatarData.GetFirstRenderTexture();
		if (!(firstRenderTexture == null))
		{
			if (allCharacters == null)
			{
				allCharacters = new Dictionary<AvatarData, RenderTexture>();
			}
			allCharacters.Add(avatarData, firstRenderTexture);
			anyRT = firstRenderTexture;
			if (!enabled)
			{
				enabled = true;
			}
		}
	}

	public void OnUpdate(AvatarData avatarData)
	{
		if (updatingCount > 0)
		{
			updatingCount--;
		}
		RenderTexture firstRenderTexture = avatarData.GetFirstRenderTexture();
		if (!(firstRenderTexture == null))
		{
			if (allCharacters == null)
			{
				allCharacters = new Dictionary<AvatarData, RenderTexture>();
			}
			allCharacters.set_Item(avatarData, firstRenderTexture);
			anyRT = firstRenderTexture;
			if (!enabled)
			{
				enabled = true;
			}
		}
	}

	public void OnDestroyed(AvatarData avatarData)
	{
		if (allCharacters != null && allCharacters.TryGetValue(avatarData, out var value))
		{
			allCharacters.Remove(avatarData);
			if (anyRT == value)
			{
				anyRT = null;
			}
		}
	}

	public void Update()
	{
		if (updatingCount > 0)
		{
			return;
		}
		if (anyRT == null)
		{
			if (allCharacters == null || allCharacters.Count <= 0)
			{
				enabled = false;
				return;
			}
			Dictionary<AvatarData, RenderTexture>.Enumerator enumerator = allCharacters.GetEnumerator();
			while (enumerator.MoveNext())
			{
				anyRT = enumerator.Current.Value;
				if (anyRT != null)
				{
					break;
				}
			}
			if (anyRT == null)
			{
				enabled = false;
				return;
			}
		}
		if (!anyRT.IsCreated())
		{
			RebuildAllTextures();
		}
	}

	private void RebuildAllTextures()
	{
		if (allCharacters == null)
		{
			return;
		}
		updatingCount = allCharacters.Count;
		foreach (KeyValuePair<AvatarData, RenderTexture> allCharacter in allCharacters)
		{
			allCharacter.Key.Dirty(dnaDirty: false, textureDirty: true, meshDirty: false, additionalSkeletonDirty: false);
		}
	}
}

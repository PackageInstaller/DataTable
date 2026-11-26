using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class PartSerializeData
{
	public AvatarPartHashList avatarPartMap = new AvatarPartHashList();

	public Action<PartAsset.PartType, PartAsset.LodLv> updatePartAction;

	public Action updateAllPartAction;

	public bool IsAllLoaded()
	{
		foreach (KeyValuePair<string, AvatarPart> item in avatarPartMap)
		{
			if (!item.Value.isLoaded || item.Value.isLoading)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAllExistsLod()
	{
		foreach (KeyValuePair<string, AvatarPart> item in avatarPartMap)
		{
			if (!item.Value.isLoaded)
			{
				return false;
			}
		}
		return true;
	}

	public void Reset()
	{
		avatarPartMap.Clear();
	}
}

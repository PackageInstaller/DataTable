using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class Generator : GeneratorBuiltin
{
	public override void Awake()
	{
		base.Awake();
	}

	public override void addDirty(AvatarData avatarToAdd)
	{
		if (!gameObject.activeInHierarchy)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Adding Dirty UMA to a Generator that is not an active scene object, UMA generators must be active scene objects!", gameObject);
				Debug.LogError("UMA Data ", avatarToAdd.gameObject);
			}
		}
		else
		{
			base.addDirty(avatarToAdd);
		}
	}
}

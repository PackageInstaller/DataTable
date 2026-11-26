using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class UMABoneCleaner : MonoBehaviour
{
	private List<string> KillBones = new List<string>();

	private List<Transform> AllExceptions = new List<Transform>();

	private List<UMAJiggleBoneListing> removalRegister = new List<UMAJiggleBoneListing>();

	private AvatarData uMAData;

	private DynamicCharacterAvatar avatar;

	public void Awake()
	{
		avatar = gameObject.GetComponentInChildren<DynamicCharacterAvatar>();
		avatar.CharacterBegun.AddListener(CleanBones);
	}

	protected void OnDisable()
	{
		avatar.CharacterBegun.RemoveListener(CleanBones);
	}

	public void CleanBones(AvatarData avatarData)
	{
		uMAData = gameObject.GetComponentInChildren<AvatarData>();
		List<UMAJiggleBoneListing> list = new List<UMAJiggleBoneListing>();
		KillBones = new List<string>();
		AllExceptions = new List<Transform>();
		foreach (UMAJiggleBoneListing item in removalRegister)
		{
			if (avatar.GetWardrobeItemName(item.carrierSlot) != item.recipe)
			{
				KillBones.Add(item.boneName);
				list.Add(item);
				AllExceptions.AddRange(item.exceptions);
			}
		}
		foreach (UMAJiggleBoneListing item2 in list)
		{
			removalRegister.Remove(item2);
		}
		foreach (UMAJiggleBoneListing item3 in removalRegister)
		{
			KillBones.Remove(item3.boneName);
		}
		list.Clear();
		ProcessBones(gameObject.transform, AllExceptions);
	}

	private void ProcessBones(Transform transform, List<Transform> Exceptions)
	{
		foreach (Transform item in transform)
		{
			if (!Exceptions.Contains(item))
			{
				if (KillBones.Contains(item.gameObject.name))
				{
					RecursivelyRemoveChildBones(item, Exceptions);
					Object.DestroyImmediate(item.gameObject);
				}
				else
				{
					ProcessBones(item, Exceptions);
				}
			}
		}
	}

	private void RecursivelyRemoveChildBones(Transform transform, List<Transform> Exceptions)
	{
		uMAData.skeleton.RemoveBone(AvatarUtils.StringToHash(transform.name));
		foreach (Transform item in transform)
		{
			if (!Exceptions.Contains(item))
			{
				RecursivelyRemoveChildBones(item, Exceptions);
			}
		}
	}

	public void RegisterJiggleBone(UMAJiggleBoneListing boneListing)
	{
		foreach (UMAJiggleBoneListing item in removalRegister)
		{
			if (item.recipe == boneListing.recipe)
			{
				return;
			}
		}
		removalRegister.Add(boneListing);
	}
}

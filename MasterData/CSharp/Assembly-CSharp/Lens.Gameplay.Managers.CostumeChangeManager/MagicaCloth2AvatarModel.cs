using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.Avatar;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class MagicaCloth2AvatarModel : AvatarModelBase
{
	public override string modelName => "MagicaCloth2AvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public MagicaCloth2SerializeData magicaData => sData.magicaCloth2;

	public override void OnInitialize()
	{
		UpdateMagicaClothActive();
		UpdateAllMagicaCloth();
	}

	public override void OnDestroy()
	{
		foreach (MagicaCloth2AvatarPart value in magicaData.clothPartMap.Values)
		{
			value.ReleaseRes();
		}
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		switch (eve)
		{
		case EAvatarEvent.PartUpdated:
		{
			PartUpdatedMessage partUpdatedMessage = message as PartUpdatedMessage;
			UpdateMagicaCloth(partUpdatedMessage.part.partName);
			break;
		}
		case EAvatarEvent.AllPartCleared:
			ClearAllMagicaCloth();
			break;
		case EAvatarEvent.BoneInitialized:
			UpdateAllMagicaCloth();
			break;
		}
	}

	public void SetMagicaClothActive(bool isActive)
	{
		if (magicaData.isActive != isActive)
		{
			magicaData.isActive = isActive;
			if (isInit)
			{
				UpdateMagicaClothActive();
			}
		}
	}

	public void UpdateMagicaClothActive()
	{
		foreach (MagicaCloth2Data value in magicaData.clothMap.Values)
		{
			value.component.enabled = magicaData.isActive;
		}
		foreach (MagicaCloth2Collider value2 in magicaData.colliderMap.Values)
		{
			value2.component.enabled = magicaData.isActive;
		}
	}

	public void UpdateAllMagicaCloth()
	{
		AvatarPartHashList avatarPartMap = sData.part.avatarPartMap;
		foreach (KeyValuePair<string, MagicaCloth2AvatarPart> item in magicaData.clothPartMap)
		{
			if (avatarPartMap.TryGetValue(item.Key, out var value) && value.isUpdateBone)
			{
				value.isUpdateBone = false;
				item.Value.UpdateBone();
			}
		}
	}

	private void UpdateMagicaCloth(string partName)
	{
		if (!magicaData.isActive)
		{
			return;
		}
		MagicaCloth2AvatarPartHashList clothPartMap = magicaData.clothPartMap;
		if (!clothPartMap.TryGetValue(partName, out var value))
		{
			value = new MagicaCloth2AvatarPart(avatar, partName);
			value.UpdateMagicaCloth(sData.isSync);
			if (value.isValid)
			{
				sData.magicaCloth.isActive = false;
				clothPartMap.Add(value);
			}
		}
		else
		{
			value.UpdateMagicaCloth(sData.isSync);
		}
	}

	public ColliderComponent[] GetMagicaClothColliders(int[] nameHashs)
	{
		ColliderComponent[] array = new ColliderComponent[nameHashs.Length];
		for (int i = 0; i < nameHashs.Length; i++)
		{
			array[i] = GetMagicaClothCollider(nameHashs[i]);
		}
		return array;
	}

	public ColliderComponent GetMagicaClothCollider(int nameHash)
	{
		if (magicaData.colliderMap.TryGetValue(nameHash, out var value))
		{
			return value.component;
		}
		return null;
	}

	public T GetMagicaClothCollider<T>(int nameHash) where T : ColliderComponent
	{
		return GetMagicaClothCollider(nameHash) as T;
	}

	public T PickMagicaClothCollider<T, TAsset>(TAsset data) where T : ColliderComponent where TAsset : MagicaCloth2ColliderAsset
	{
		T val = GetMagicaClothCollider<T>(data.nodeHash);
		if (!val)
		{
			val = AddMagicaClothCollider<T>(data);
		}
		return val;
	}

	public T AddMagicaClothCollider<T>(MagicaCloth2ColliderAsset colliderAsset) where T : ColliderComponent
	{
		MagicaCloth2ColliderHashList colliderMap = magicaData.colliderMap;
		if (!colliderMap.ContainsKey(colliderAsset.nodeHash) && avatar.GetBone(colliderAsset.parentNameHash, out var _))
		{
			if (BiologyUtility.IsConnected(target))
			{
				return null;
			}
			T val = MagicaCloth2Utility.AssembleCollider<T>(new GameObject(colliderAsset.nodeName), colliderAsset, avatar.GetBone);
			val.enabled = magicaData.isActive;
			MagicaCloth2Collider value = new MagicaCloth2Collider
			{
				nameHash = colliderAsset.nodeHash,
				component = val
			};
			colliderMap.Add(value);
			return val;
		}
		return null;
	}

	public void RemoveMagicaClothCollider(int nameHash)
	{
		MagicaCloth2ColliderHashList colliderMap = magicaData.colliderMap;
		if (colliderMap.TryGetValue(nameHash, out var value))
		{
			colliderMap.Remove(nameHash);
			BiologyUtility.DestroyGameObject(value.component.gameObject);
		}
	}

	public MagicaCloth AddMagicaClothComponent(MagicaCloth2ComponentAsset componentAsset, float blendWeight)
	{
		MagicaCloth2DataHashList clothMap = magicaData.clothMap;
		if (!clothMap.ContainsKey(componentAsset.nodeHash))
		{
			if (BiologyUtility.IsConnected(target))
			{
				return null;
			}
			GameObject gameObject = new GameObject(componentAsset.nodeName);
			gameObject.transform.Reset(target.transform, isResetScale: true);
			MagicaCloth magicaCloth = gameObject.AddComponent<MagicaCloth>();
			magicaCloth.enabled = magicaData.isActive;
			MagicaCloth2Data value = new MagicaCloth2Data
			{
				nameHash = componentAsset.nodeHash,
				component = magicaCloth,
				defBlendWeight = blendWeight
			};
			clothMap.Add(value);
			return magicaCloth;
		}
		return null;
	}

	public void RemoveMagicaClothComponent(int nameHash)
	{
		MagicaCloth2DataHashList clothMap = magicaData.clothMap;
		if (clothMap.TryGetValue(nameHash, out var value))
		{
			clothMap.Remove(nameHash);
			BiologyUtility.DestroyGameObject(value.component.gameObject);
		}
	}

	public void ClearAllMagicaCloth()
	{
		foreach (MagicaCloth2AvatarPart value in magicaData.clothPartMap.Values)
		{
			value.Dispose();
		}
	}
}

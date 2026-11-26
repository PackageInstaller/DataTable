using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class MagicaClothAvatarModel : AvatarModelBase
{
	public override string modelName => "MagicaClothAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public MagicaClothSerializeData magicaData => sData.magicaCloth;

	public override void OnInitialize()
	{
		UpdateMagicaClothActive();
		UpdateAllMagicaCloth();
	}

	public override void OnDestroy()
	{
		foreach (MagicaClothAvatarPart value in magicaData.clothPartMap.Values)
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
			UpdateMagicaClothActive();
		}
	}

	private void UpdateMagicaClothActive()
	{
		foreach (MagicaClothData value in magicaData.clothMap.Values)
		{
			value.component.enabled = magicaData.isActive;
		}
		foreach (MagicaClothCollider value2 in magicaData.colliderMap.Values)
		{
			value2.component.enabled = magicaData.isActive;
		}
	}

	public void UpdateMagicaCloth(string partName)
	{
		if (magicaData.isActive)
		{
			MagicaClothAvatarPartHashList clothPartMap = magicaData.clothPartMap;
			if (!clothPartMap.TryGetValue(partName, out var value))
			{
				value = new MagicaClothAvatarPart(avatar, partName);
				clothPartMap.Add(value);
			}
			value.UpdateMagicaCloth(sData.isSync);
		}
	}

	public void ClearAllMagicaCloth()
	{
		foreach (MagicaClothAvatarPart value in magicaData.clothPartMap.Values)
		{
			value.Dispose();
		}
	}

	public T AddMagicaClothCollider<T>(ColliderComponentAsset colliderComponentAsset) where T : ColliderComponent
	{
		MagicaClothColliderHashList colliderMap = magicaData.colliderMap;
		BoneTransformHashList boneMap = sData.bone.boneMap;
		if (!colliderMap.ContainsKey(colliderComponentAsset.nodeHash) && boneMap.TryGetValue(colliderComponentAsset.parentNameHash, out var value))
		{
			if (BiologyUtility.IsConnected(target))
			{
				return null;
			}
			GameObject gameObject = BiologyUtility.CreateGameObject(colliderComponentAsset.nodeName);
			gameObject.transform.SetParent(value.transform);
			gameObject.transform.localPosition = colliderComponentAsset.pos;
			gameObject.transform.localRotation = colliderComponentAsset.qua;
			T val = gameObject.AddComponent<T>();
			val.enabled = magicaData.isActive;
			MagicaClothCollider value2 = new MagicaClothCollider
			{
				nameHash = colliderComponentAsset.nodeHash,
				component = val
			};
			colliderMap.Add(value2);
			return val;
		}
		return null;
	}

	public void RemoveMagicaClothCollider(int nameHash)
	{
		MagicaClothColliderHashList colliderMap = magicaData.colliderMap;
		if (colliderMap.TryGetValue(nameHash, out var value))
		{
			colliderMap.Remove(nameHash);
			BiologyUtility.DestroyGameObject(value.component.gameObject);
		}
	}

	public T AddMagicaClothComponent<T>(BaseClothComponentAsset boneClothComponentAsset, float blendWeight) where T : BaseCloth
	{
		MagicaClothDataHashList clothMap = magicaData.clothMap;
		if (!clothMap.ContainsKey(boneClothComponentAsset.nodeHash))
		{
			if (BiologyUtility.IsConnected(target))
			{
				return null;
			}
			GameObject gameObject = new GameObject(boneClothComponentAsset.nodeName);
			gameObject.transform.Reset(target.transform, isResetScale: true);
			T val = gameObject.AddComponent<T>();
			val.enabled = magicaData.isActive;
			MagicaClothData value = new MagicaClothData
			{
				nameHash = boneClothComponentAsset.nodeHash,
				component = val
			};
			val.BlendWeight = blendWeight * magicaData.blendWeight;
			clothMap.Add(value);
			return val;
		}
		return null;
	}

	public void RemoveMagicaClothComponent(int nameHash)
	{
		MagicaClothDataHashList clothMap = magicaData.clothMap;
		if (clothMap.TryGetValue(nameHash, out var value))
		{
			clothMap.Remove(nameHash);
			BiologyUtility.DestroyGameObject(value.component.gameObject);
		}
	}

	public void UpdateAllMagicaCloth()
	{
		if (!magicaData.isActive)
		{
			return;
		}
		AvatarPartHashList avatarPartMap = sData.part.avatarPartMap;
		foreach (KeyValuePair<string, MagicaClothAvatarPart> item in magicaData.clothPartMap)
		{
			if (avatarPartMap.TryGetValue(item.Key, out var value) && value.isUpdateBone)
			{
				value.isUpdateBone = false;
				item.Value.UpdateBone();
			}
		}
	}
}

using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using Lens.Gameplay.Managers.Avatar;
using MagicaCloth2;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2AvatarPart
{
	public BiologyAvatar avatar;

	public string partName;

	public AssetOperation handle;

	public MagicaCloth2Asset magicaCloth2Asset;

	[NonSerialized]
	private PartAsset.LodLv m_appliedLodLv = PartAsset.LodLv.None;

	public bool isValid => magicaCloth2Asset;

	public MagicaCloth2AvatarPart(BiologyAvatar avatar, string partName)
	{
		this.avatar = avatar;
		this.partName = partName;
	}

	public void UpdateBone()
	{
		if ((bool)magicaCloth2Asset)
		{
			UpdateMagicaCloth(magicaCloth2Asset);
		}
	}

	public void UpdateMagicaCloth(bool isSync = false)
	{
		if ((bool)magicaCloth2Asset)
		{
			UpdateMagicaCloth(magicaCloth2Asset);
		}
		else
		{
			if (!Application.isPlaying)
			{
				return;
			}
			string text = "Character/MagicaCloth2/ast_" + partName + ".asset";
			if (!AzurAssets.CheckLocationValid(text))
			{
				return;
			}
			if (!handle.IsValid)
			{
				if (isSync)
				{
					handle = AssetManager.Instance.LoadAssetSync<MagicaCloth2Asset>(text, EAssetOperationModule.Battle);
					LoadCompletedPart(handle);
				}
				else
				{
					avatar.magicaCloth2.BeginAssemble();
					handle = AssetManager.Instance.LoadAssetAsync<MagicaCloth2Asset>(text, EAssetOperationModule.Battle, LoadCompletedPart, (LoadPriority)avatar.assetLoadPriority);
				}
			}
			else
			{
				LoadCompletedPart(handle);
			}
		}
	}

	private void LoadCompletedPart(AssetOperation handle)
	{
		if (handle.IsDone)
		{
			UpdateMagicaCloth(handle.GetAsset<MagicaCloth2Asset>());
			avatar.magicaCloth2.EndAssemble();
		}
	}

	private void UpdateMagicaCloth(MagicaCloth2Asset magicaCloth2Asset)
	{
		this.magicaCloth2Asset = magicaCloth2Asset;
		PartAsset.LodLv lodLv = (avatar.data.part.avatarPartMap.TryGetValue(partName, out var value) ? value.practicalLodLv : PartAsset.LodLv.None);
		bool rebuild = lodLv != PartAsset.LodLv.None && m_appliedLodLv != lodLv;
		if (magicaCloth2Asset.magicaCapsuleColliderDatas != null)
		{
			MagicaCloth2CapsuleColliderAsset[] magicaCapsuleColliderDatas = magicaCloth2Asset.magicaCapsuleColliderDatas;
			foreach (MagicaCloth2CapsuleColliderAsset magicaCloth2CapsuleColliderAsset in magicaCapsuleColliderDatas)
			{
				if (magicaCloth2CapsuleColliderAsset == null)
				{
					Debug.LogError($"{magicaCloth2Asset} has null MagicaCloth2CapsuleColliderData");
				}
				else
				{
					UpdateMagicaCloth2CapsuleCollider(magicaCloth2CapsuleColliderAsset);
				}
			}
		}
		if (magicaCloth2Asset.magicaSphereColliderDatas != null)
		{
			MagicaCloth2SphereColliderAsset[] magicaSphereColliderDatas = magicaCloth2Asset.magicaSphereColliderDatas;
			foreach (MagicaCloth2SphereColliderAsset magicaCloth2SphereColliderAsset in magicaSphereColliderDatas)
			{
				if (magicaCloth2SphereColliderAsset == null)
				{
					Debug.LogError($"{magicaCloth2Asset} has null MagicaCloth2SphereColliderData");
				}
				else
				{
					UpdateMagicaCloth2SphereCollider(magicaCloth2SphereColliderAsset);
				}
			}
		}
		if (magicaCloth2Asset.magicaPlaneColliderDatas != null)
		{
			MagicaCloth2PlaneColliderAsset[] magicaPlaneColliderDatas = magicaCloth2Asset.magicaPlaneColliderDatas;
			foreach (MagicaCloth2PlaneColliderAsset magicaCloth2PlaneColliderAsset in magicaPlaneColliderDatas)
			{
				if (magicaCloth2PlaneColliderAsset == null)
				{
					Debug.LogError($"{magicaCloth2Asset} has null MagicaCloth2PlaneColliderData");
				}
				else
				{
					UpdateMagicaCloth2PlaneCollider(magicaCloth2PlaneColliderAsset);
				}
			}
		}
		if (magicaCloth2Asset.magicaCloth2ComponentDatas != null)
		{
			MagicaCloth2ComponentAsset[] magicaCloth2ComponentDatas = magicaCloth2Asset.magicaCloth2ComponentDatas;
			foreach (MagicaCloth2ComponentAsset magicaCloth2ComponentAsset in magicaCloth2ComponentDatas)
			{
				if ((bool)magicaCloth2ComponentAsset)
				{
					UpdateMagicaCloth2Component(magicaCloth2ComponentAsset, rebuild);
				}
				else
				{
					Debug.LogError($"{magicaCloth2Asset} has null MagicaCloth2ComponentData");
				}
			}
		}
		if (lodLv != PartAsset.LodLv.None)
		{
			m_appliedLodLv = lodLv;
		}
	}

	public void RemoveMagicaCloth()
	{
		if ((bool)magicaCloth2Asset)
		{
			if (magicaCloth2Asset.magicaCapsuleColliderDatas != null)
			{
				MagicaCloth2CapsuleColliderAsset[] magicaCapsuleColliderDatas = magicaCloth2Asset.magicaCapsuleColliderDatas;
				foreach (MagicaCloth2CapsuleColliderAsset magicaCloth2CapsuleColliderAsset in magicaCapsuleColliderDatas)
				{
					avatar.magicaCloth2Model.RemoveMagicaClothCollider(magicaCloth2CapsuleColliderAsset.nodeHash);
				}
			}
			if (magicaCloth2Asset.magicaPlaneColliderDatas != null)
			{
				MagicaCloth2PlaneColliderAsset[] magicaPlaneColliderDatas = magicaCloth2Asset.magicaPlaneColliderDatas;
				foreach (MagicaCloth2PlaneColliderAsset magicaCloth2PlaneColliderAsset in magicaPlaneColliderDatas)
				{
					avatar.magicaCloth2Model.RemoveMagicaClothCollider(magicaCloth2PlaneColliderAsset.nodeHash);
				}
			}
			if (magicaCloth2Asset.magicaSphereColliderDatas != null)
			{
				MagicaCloth2SphereColliderAsset[] magicaSphereColliderDatas = magicaCloth2Asset.magicaSphereColliderDatas;
				foreach (MagicaCloth2SphereColliderAsset magicaCloth2SphereColliderAsset in magicaSphereColliderDatas)
				{
					avatar.magicaCloth2Model.RemoveMagicaClothCollider(magicaCloth2SphereColliderAsset.nodeHash);
				}
			}
			if ((bool)magicaCloth2Asset)
			{
				MagicaCloth2ComponentAsset[] magicaCloth2ComponentDatas = magicaCloth2Asset.magicaCloth2ComponentDatas;
				foreach (MagicaCloth2ComponentAsset magicaCloth2ComponentAsset in magicaCloth2ComponentDatas)
				{
					avatar.magicaCloth2Model.RemoveMagicaClothComponent(magicaCloth2ComponentAsset.nodeHash);
				}
			}
			magicaCloth2Asset = null;
		}
		m_appliedLodLv = PartAsset.LodLv.None;
		ReleaseRes();
	}

	public void UpdateMagicaCloth2CapsuleCollider(MagicaCloth2CapsuleColliderAsset data)
	{
		MagicaCloth2Utility.UpdateCapsuleCollider(avatar.magicaCloth2Model.PickMagicaClothCollider<MagicaCapsuleCollider, MagicaCloth2CapsuleColliderAsset>(data), data, avatar.GetBone);
	}

	public void UpdateMagicaCloth2SphereCollider(MagicaCloth2SphereColliderAsset data)
	{
		MagicaCloth2Utility.UpdateSphereCollider(avatar.magicaCloth2Model.PickMagicaClothCollider<MagicaSphereCollider, MagicaCloth2SphereColliderAsset>(data), data, avatar.GetBone);
	}

	public void UpdateMagicaCloth2PlaneCollider(MagicaCloth2PlaneColliderAsset data)
	{
		MagicaCloth2Utility.UpdatePlaneCollider(avatar.magicaCloth2Model.PickMagicaClothCollider<MagicaPlaneCollider, MagicaCloth2PlaneColliderAsset>(data), data, avatar.GetBone);
	}

	public void UpdateMagicaCloth2Component(MagicaCloth2ComponentAsset data, bool rebuild = false)
	{
		MagicaCloth magicaCloth = avatar.magicaCloth2.GetMagicaCloth2Component(data.nodeHash);
		if ((bool)magicaCloth & rebuild)
		{
			bool enabled = magicaCloth.enabled;
			bool isUIParameterOverride = magicaCloth.isUIParameterOverride;
			float blendWeight = magicaCloth.SerializeData.blendWeight;
			float localInertia = magicaCloth.SerializeData.inertiaConstraint.localInertia;
			magicaCloth.enabled = false;
			avatar.magicaCloth2Model.RemoveMagicaClothComponent(data.nodeHash);
			magicaCloth = avatar.magicaCloth2Model.AddMagicaClothComponent(data, data.clothSerializeData.blendWeight);
			if ((bool)magicaCloth)
			{
				magicaCloth.enabled = enabled;
				magicaCloth.isUIParameterOverride = isUIParameterOverride;
				if (isUIParameterOverride)
				{
					magicaCloth.SerializeData.blendWeight = blendWeight;
					magicaCloth.SerializeData.inertiaConstraint.localInertia = localInertia;
				}
			}
		}
		if (!magicaCloth)
		{
			magicaCloth = avatar.magicaCloth2Model.AddMagicaClothComponent(data, data.clothSerializeData.blendWeight);
		}
		if ((bool)magicaCloth)
		{
			MagicaCloth2Utility.ApplyMagicaCloth2Component(magicaCloth, data, avatar.GetBone, avatar.magicaCloth2Model.GetMagicaClothCollider);
			avatar.magicaCloth2.SetDefaultBlendWeight(data.nodeHash, data.clothSerializeData.blendWeight);
			avatar.magicaCloth2.ApplyWeights();
		}
	}

	public void Dispose()
	{
		RemoveMagicaCloth();
	}

	public void ReleaseRes()
	{
		handle.Dispose();
	}
}

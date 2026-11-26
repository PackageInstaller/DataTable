using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaClothAvatarPart
{
	public BiologyAvatar avatar;

	public string partName;

	public AssetOperation handle;

	public MagicaClothAsset magicaClothAsset;

	public MagicaClothAvatarPart(BiologyAvatar avatar, string partName)
	{
		this.avatar = avatar;
		this.partName = partName;
	}

	public void UpdateBone()
	{
		if (!(magicaClothAsset == null))
		{
			UpdateMagicaCloth(magicaClothAsset);
		}
	}

	public void UpdateMagicaCloth(bool isSync = false)
	{
		if ((bool)magicaClothAsset)
		{
			UpdateMagicaCloth(magicaClothAsset);
		}
		else
		{
			if (!Application.isPlaying)
			{
				return;
			}
			string text = "Character/MagicaCloth/ast_" + partName + ".asset";
			if (!AzurAssets.CheckLocationValid(text))
			{
				return;
			}
			if (!handle.IsValid)
			{
				if (isSync)
				{
					handle = AssetManager.Instance.LoadAssetSync<MagicaClothAsset>(text, EAssetOperationModule.Battle);
					LoadCompletedPart(handle);
				}
				else
				{
					handle = AssetManager.Instance.LoadAssetAsync<MagicaClothAsset>(text, EAssetOperationModule.Battle, LoadCompletedPart, (LoadPriority)avatar.assetLoadPriority);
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
			UpdateMagicaCloth(handle.GetAsset<MagicaClothAsset>());
		}
	}

	private void UpdateMagicaCloth(MagicaClothAsset magicaClothAsset)
	{
		this.magicaClothAsset = magicaClothAsset;
		if (!magicaClothAsset)
		{
			return;
		}
		if (magicaClothAsset.magicaCapsuleColliderDatas != null)
		{
			CapsuleColliderComponentAsset[] magicaCapsuleColliderDatas = magicaClothAsset.magicaCapsuleColliderDatas;
			foreach (CapsuleColliderComponentAsset capsuleColliderComponentAsset in magicaCapsuleColliderDatas)
			{
				if (capsuleColliderComponentAsset == null)
				{
					MJLog.LogError("{0} has null CapsuleColliderData", magicaClothAsset);
				}
				else
				{
					UpdateCapsuleCollider(capsuleColliderComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaPlaneColliderDatas != null)
		{
			PlaneColliderComponentAsset[] magicaPlaneColliderDatas = magicaClothAsset.magicaPlaneColliderDatas;
			foreach (PlaneColliderComponentAsset planeColliderComponentAsset in magicaPlaneColliderDatas)
			{
				if (planeColliderComponentAsset == null)
				{
					MJLog.LogError("{0} has null PlaneColliderData", magicaClothAsset);
				}
				else
				{
					UpdatePlaneCollider(planeColliderComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaSphereColliderDatas != null)
		{
			SphereColliderComponentAsset[] magicaSphereColliderDatas = magicaClothAsset.magicaSphereColliderDatas;
			foreach (SphereColliderComponentAsset sphereColliderComponentAsset in magicaSphereColliderDatas)
			{
				if (sphereColliderComponentAsset == null)
				{
					MJLog.LogError("{0} has null SphereColliderData", magicaClothAsset);
				}
				else
				{
					UpdateSphereCollider(sphereColliderComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaBoneClothDatas != null)
		{
			BoneClothComponentAsset[] magicaBoneClothDatas = magicaClothAsset.magicaBoneClothDatas;
			foreach (BoneClothComponentAsset boneClothComponentAsset in magicaBoneClothDatas)
			{
				if (boneClothComponentAsset == null)
				{
					MJLog.LogError("{0} has null BoneClothData", magicaClothAsset);
				}
				else
				{
					UpdateMagicBoneCloth(boneClothComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaBoneSpringDatas == null)
		{
			return;
		}
		BoneSpringComponentAsset[] magicaBoneSpringDatas = magicaClothAsset.magicaBoneSpringDatas;
		foreach (BoneSpringComponentAsset boneSpringComponentAsset in magicaBoneSpringDatas)
		{
			if (boneSpringComponentAsset == null)
			{
				MJLog.LogError("{0} has null BoneSpringData", magicaClothAsset);
			}
			else
			{
				UpdateMagicBoneSpring(boneSpringComponentAsset);
			}
		}
	}

	public void RemoveMagicaCloth()
	{
		if ((bool)magicaClothAsset)
		{
			if (magicaClothAsset.magicaCapsuleColliderDatas != null)
			{
				CapsuleColliderComponentAsset[] magicaCapsuleColliderDatas = magicaClothAsset.magicaCapsuleColliderDatas;
				foreach (CapsuleColliderComponentAsset capsuleColliderComponentAsset in magicaCapsuleColliderDatas)
				{
					avatar.magicaClothModel.RemoveMagicaClothCollider(capsuleColliderComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaPlaneColliderDatas != null)
			{
				PlaneColliderComponentAsset[] magicaPlaneColliderDatas = magicaClothAsset.magicaPlaneColliderDatas;
				foreach (PlaneColliderComponentAsset planeColliderComponentAsset in magicaPlaneColliderDatas)
				{
					avatar.magicaClothModel.RemoveMagicaClothCollider(planeColliderComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaSphereColliderDatas != null)
			{
				SphereColliderComponentAsset[] magicaSphereColliderDatas = magicaClothAsset.magicaSphereColliderDatas;
				foreach (SphereColliderComponentAsset sphereColliderComponentAsset in magicaSphereColliderDatas)
				{
					avatar.magicaClothModel.RemoveMagicaClothCollider(sphereColliderComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaBoneClothDatas != null)
			{
				BoneClothComponentAsset[] magicaBoneClothDatas = magicaClothAsset.magicaBoneClothDatas;
				foreach (BoneClothComponentAsset boneClothComponentAsset in magicaBoneClothDatas)
				{
					avatar.magicaClothModel.RemoveMagicaClothComponent(boneClothComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaBoneSpringDatas != null)
			{
				BoneSpringComponentAsset[] magicaBoneSpringDatas = magicaClothAsset.magicaBoneSpringDatas;
				foreach (BoneSpringComponentAsset boneSpringComponentAsset in magicaBoneSpringDatas)
				{
					avatar.magicaClothModel.RemoveMagicaClothComponent(boneSpringComponentAsset.nodeHash);
				}
			}
			magicaClothAsset = null;
		}
		ReleaseRes();
	}

	public void UpdateMagicBoneCloth(BoneClothComponentAsset data)
	{
		MagicaBoneCloth magicaBoneCloth = avatar.magicaCloth.GetMagicaClothComponent<MagicaBoneCloth>(data.nodeHash);
		if (magicaBoneCloth == null)
		{
			magicaBoneCloth = avatar.magicaClothModel.AddMagicaClothComponent<MagicaBoneCloth>(data, data.userBlendWeight);
			magicaBoneCloth.ClothData = data.clothData;
			magicaBoneCloth.MeshData = data.meshData;
			magicaBoneCloth.ClothSelection = data.selectionData;
			magicaBoneCloth.Params = data.clothParams.Clone();
			magicaBoneCloth.ClothTarget.Connection = data.connectionMode;
			magicaBoneCloth.ClothTarget.SameSurfaceAngle = data.sameSurfaceAngle;
			magicaBoneCloth.UpdateMode = PhysicsTeam.TeamUpdateMode.Normal;
			magicaBoneCloth.magicClothType = data.magicClothType;
		}
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		magicaBoneCloth.enabled = false;
		if (data.useTranHashList == null || !avatar.GetBones(data.useTranHashList, out var trans))
		{
			return;
		}
		list.AddRange(trans);
		if (data.rootTranHashList == null || !avatar.GetBones(data.rootTranHashList, out var trans2))
		{
			return;
		}
		list2.AddRange(trans2);
		if (data.colliderHashList == null)
		{
			return;
		}
		magicaBoneCloth.TeamData.ColliderList.Clear();
		ColliderComponent[] magicaClothColliders = avatar.magicaCloth.GetMagicaClothColliders(data.colliderHashList);
		magicaBoneCloth.TeamData.ColliderList.AddRange(magicaClothColliders);
		magicaBoneCloth.AddBoneData(data.useTranPosList, data.useTranQuaList, data.useTranScaleList);
		magicaBoneCloth.AddBone(list2, list);
		if (data.worldInfluenceHash != 0 && avatar.GetBone(data.worldInfluenceHash, out var tran) && tran != null)
		{
			magicaBoneCloth.Params.SetInfluenceTarget(tran);
		}
		magicaBoneCloth.CreateVerifyData();
		if (!avatar.data.magicaCloth.isActive)
		{
			return;
		}
		Define.Error error = magicaBoneCloth.VerifyData();
		if (error == Define.Error.None)
		{
			if (avatar.magicaClothActive)
			{
				magicaBoneCloth.enabled = true;
			}
		}
		else
		{
			MJLog.LogError("MagicClothError: {0}, {1}", data.nodeName, error.ToString());
		}
	}

	public void UpdateMagicBoneSpring(BoneSpringComponentAsset data)
	{
		MagicaBoneSpring magicaBoneSpring = avatar.magicaCloth.GetMagicaClothComponent<MagicaBoneSpring>(data.nodeHash);
		if (magicaBoneSpring == null)
		{
			magicaBoneSpring = avatar.magicaClothModel.AddMagicaClothComponent<MagicaBoneSpring>(data, data.userBlendWeight);
			magicaBoneSpring.ClothData = data.clothData;
			magicaBoneSpring.MeshData = data.meshData;
			magicaBoneSpring.Params = data.clothParams.Clone();
			magicaBoneSpring.UpdateMode = PhysicsTeam.TeamUpdateMode.Normal;
			magicaBoneSpring.magicClothType = data.magicClothType;
			data.clothParams = data.clothParams;
			data.cullingMode = data.cullingMode;
		}
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		if (data.useTranHashList != null && avatar.GetBones(data.useTranHashList, out var trans))
		{
			list.AddRange(trans);
		}
		if (data.rootTranHashList != null && avatar.GetBones(data.rootTranHashList, out var trans2))
		{
			list2.AddRange(trans2);
		}
		magicaBoneSpring.AddBoneData(data.useTranPosList, data.useTranQuaList, data.useTranScaleList);
		magicaBoneSpring.AddBone(list2, list);
		if (data.worldInfluenceHash != 0 && avatar.GetBone(data.worldInfluenceHash, out var tran))
		{
			magicaBoneSpring.Params.SetInfluenceTarget(tran);
		}
		magicaBoneSpring.CreateVerifyData();
	}

	public void UpdateCapsuleCollider(CapsuleColliderComponentAsset data)
	{
		if (avatar.magicaCloth.GetMagicaClothCollider<MagicaCapsuleCollider>(data.nodeHash) == null)
		{
			MagicaCapsuleCollider magicaCapsuleCollider = avatar.magicaClothModel.AddMagicaClothCollider<MagicaCapsuleCollider>(data);
			magicaCapsuleCollider.Center = data.center;
			magicaCapsuleCollider.AxisMode = data.axis;
			magicaCapsuleCollider.Length = data.length;
			magicaCapsuleCollider.StartRadius = data.startRadius;
			magicaCapsuleCollider.EndRadius = data.endRadius;
		}
	}

	public void UpdateSphereCollider(SphereColliderComponentAsset data)
	{
		if (avatar.magicaCloth.GetMagicaClothCollider<MagicaSphereCollider>(data.nodeHash) == null)
		{
			MagicaSphereCollider magicaSphereCollider = avatar.magicaClothModel.AddMagicaClothCollider<MagicaSphereCollider>(data);
			magicaSphereCollider.Center = data.center;
			magicaSphereCollider.Radius = data.radius;
		}
	}

	public void UpdatePlaneCollider(PlaneColliderComponentAsset data)
	{
		if (avatar.magicaCloth.GetMagicaClothCollider<MagicaPlaneCollider>(data.nodeHash) == null)
		{
			avatar.magicaClothModel.AddMagicaClothCollider<MagicaPlaneCollider>(data).Center = data.center;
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

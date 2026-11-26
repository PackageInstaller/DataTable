using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaClothPartData
{
	public BiologyData biologyData;

	public string partName;

	public AssetOperation handle;

	public MagicaClothAsset magicaClothAsset;

	public MagicaClothPartData(BiologyData biologyData, string partName)
	{
		this.biologyData = biologyData;
		this.partName = partName;
	}

	public void UpdateBone()
	{
		if ((bool)magicaClothAsset)
		{
			UpdateMagicaCloth(magicaClothAsset);
		}
	}

	public void UpdateMagicaCloth(bool isSync = false)
	{
		if (!Application.isPlaying || !AssetManager.Instance.HasAsset("Character/MagicaCloth/ast_" + partName + ".asset"))
		{
			return;
		}
		if (!handle.IsValid)
		{
			if (isSync)
			{
				handle = AssetManager.Instance.LoadAssetSync<MagicaClothAsset>("Character/MagicaCloth/ast_" + partName + ".asset", EAssetOperationModule.Battle);
				LoadCompletedPart(handle);
			}
			else
			{
				handle = AssetManager.Instance.LoadAssetAsync<MagicaClothAsset>("Character/MagicaCloth/ast_" + partName + ".asset", EAssetOperationModule.Battle, LoadCompletedPart);
			}
		}
		else
		{
			LoadCompletedPart(handle);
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
		if (magicaClothAsset.magicaCapsuleColliderDatas != null)
		{
			CapsuleColliderComponentAsset[] magicaCapsuleColliderDatas = magicaClothAsset.magicaCapsuleColliderDatas;
			foreach (CapsuleColliderComponentAsset capsuleColliderComponentAsset in magicaCapsuleColliderDatas)
			{
				if (capsuleColliderComponentAsset == null)
				{
					Debug.LogError($"{magicaClothAsset} has null CapsuleColliderData");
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
					Debug.LogError($"{magicaClothAsset} has null PlaneColliderData");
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
					Debug.LogError($"{magicaClothAsset} has null SphereColliderData");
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
					Debug.LogError($"{magicaClothAsset} has null BoneClothData");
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
				Debug.LogError($"{magicaClothAsset} has null BoneSpringData");
			}
			else
			{
				UpdateMagicBoneSpring(boneSpringComponentAsset);
			}
		}
	}

	public void RemoveMagicaCloth()
	{
		if (magicaClothAsset != null)
		{
			if (magicaClothAsset.magicaCapsuleColliderDatas != null)
			{
				CapsuleColliderComponentAsset[] magicaCapsuleColliderDatas = magicaClothAsset.magicaCapsuleColliderDatas;
				foreach (CapsuleColliderComponentAsset capsuleColliderComponentAsset in magicaCapsuleColliderDatas)
				{
					biologyData.RemoveMagicaClothCollider(capsuleColliderComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaPlaneColliderDatas != null)
			{
				PlaneColliderComponentAsset[] magicaPlaneColliderDatas = magicaClothAsset.magicaPlaneColliderDatas;
				foreach (PlaneColliderComponentAsset planeColliderComponentAsset in magicaPlaneColliderDatas)
				{
					biologyData.RemoveMagicaClothCollider(planeColliderComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaSphereColliderDatas != null)
			{
				SphereColliderComponentAsset[] magicaSphereColliderDatas = magicaClothAsset.magicaSphereColliderDatas;
				foreach (SphereColliderComponentAsset sphereColliderComponentAsset in magicaSphereColliderDatas)
				{
					biologyData.RemoveMagicaClothCollider(sphereColliderComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaBoneClothDatas != null)
			{
				BoneClothComponentAsset[] magicaBoneClothDatas = magicaClothAsset.magicaBoneClothDatas;
				foreach (BoneClothComponentAsset boneClothComponentAsset in magicaBoneClothDatas)
				{
					biologyData.RemoveMagicaClothComponent(boneClothComponentAsset.nodeHash);
				}
			}
			if (magicaClothAsset.magicaBoneSpringDatas != null)
			{
				BoneSpringComponentAsset[] magicaBoneSpringDatas = magicaClothAsset.magicaBoneSpringDatas;
				foreach (BoneSpringComponentAsset boneSpringComponentAsset in magicaBoneSpringDatas)
				{
					biologyData.RemoveMagicaClothComponent(boneSpringComponentAsset.nodeHash);
				}
			}
			magicaClothAsset = null;
		}
		if (handle.IsValid)
		{
			handle.Dispose();
			handle = default;
		}
	}

	public void UpdateMagicBoneCloth(BoneClothComponentAsset data)
	{
		MagicaBoneCloth magicaBoneCloth = biologyData.GetMagicaClothComponent<MagicaBoneCloth>(data.nodeHash);
		if (magicaBoneCloth == null)
		{
			magicaBoneCloth = biologyData.AddMagicaClothComponent<MagicaBoneCloth>(data, data.userBlendWeight);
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
		if (data.useTranHashList == null || !biologyData.GetBones(data.useTranHashList, out var trans))
		{
			return;
		}
		list.AddRange(trans);
		if (data.rootTranHashList == null || !biologyData.GetBones(data.rootTranHashList, out var trans2))
		{
			return;
		}
		list2.AddRange(trans2);
		if (data.colliderHashList == null)
		{
			return;
		}
		magicaBoneCloth.TeamData.ColliderList.Clear();
		magicaBoneCloth.TeamData.ColliderList.AddRange(biologyData.GetMagicaClothColliders(data.colliderHashList));
		magicaBoneCloth.AddBoneData(data.useTranPosList, data.useTranQuaList, data.useTranScaleList);
		magicaBoneCloth.AddBone(list2, list);
		if (data.worldInfluenceHash != 0 && biologyData.GetBone(data.worldInfluenceHash, out var tran) && tran != null)
		{
			magicaBoneCloth.Params.SetInfluenceTarget(tran);
		}
		magicaBoneCloth.CreateVerifyData();
		if (!biologyData.useMagicaCloth)
		{
			return;
		}
		Define.Error error = magicaBoneCloth.VerifyData();
		if (error == Define.Error.None)
		{
			if (biologyData.magicaClothActive)
			{
				magicaBoneCloth.enabled = true;
			}
		}
		else
		{
			Debug.LogErrorFormat("MagicClothError: {0}, {1}", data.nodeName, error.ToString());
		}
	}

	public void UpdateMagicBoneSpring(BoneSpringComponentAsset data)
	{
		MagicaBoneSpring magicaBoneSpring = biologyData.GetMagicaClothComponent<MagicaBoneSpring>(data.nodeHash);
		if (magicaBoneSpring == null)
		{
			magicaBoneSpring = biologyData.AddMagicaClothComponent<MagicaBoneSpring>(data, data.userBlendWeight);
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
		if (data.useTranHashList != null && biologyData.GetBones(data.useTranHashList, out var trans))
		{
			list.AddRange(trans);
		}
		if (data.rootTranHashList != null && biologyData.GetBones(data.rootTranHashList, out var trans2))
		{
			list2.AddRange(trans2);
		}
		magicaBoneSpring.AddBoneData(data.useTranPosList, data.useTranQuaList, data.useTranScaleList);
		magicaBoneSpring.AddBone(list2, list);
		if (data.worldInfluenceHash != 0 && biologyData.GetBone(data.worldInfluenceHash, out var tran))
		{
			magicaBoneSpring.Params.SetInfluenceTarget(tran);
		}
		magicaBoneSpring.CreateVerifyData();
	}

	public void UpdateCapsuleCollider(CapsuleColliderComponentAsset data)
	{
		if (biologyData.GetMagicaClothCollider<MagicaCapsuleCollider>(data.nodeHash) == null)
		{
			MagicaCapsuleCollider magicaCapsuleCollider = biologyData.AddMagicaClothCollider<MagicaCapsuleCollider>(data);
			magicaCapsuleCollider.Center = data.center;
			magicaCapsuleCollider.AxisMode = data.axis;
			magicaCapsuleCollider.Length = data.length;
			magicaCapsuleCollider.StartRadius = data.startRadius;
			magicaCapsuleCollider.EndRadius = data.endRadius;
		}
	}

	public void UpdateSphereCollider(SphereColliderComponentAsset data)
	{
		if (biologyData.GetMagicaClothCollider<MagicaSphereCollider>(data.nodeHash) == null)
		{
			MagicaSphereCollider magicaSphereCollider = biologyData.AddMagicaClothCollider<MagicaSphereCollider>(data);
			magicaSphereCollider.Center = data.center;
			magicaSphereCollider.Radius = data.radius;
		}
	}

	public void UpdatePlaneCollider(PlaneColliderComponentAsset data)
	{
		if (biologyData.GetMagicaClothCollider<MagicaPlaneCollider>(data.nodeHash) == null)
		{
			biologyData.AddMagicaClothCollider<MagicaPlaneCollider>(data).Center = data.center;
		}
	}

	public void Dispose()
	{
		RemoveMagicaCloth();
	}
}

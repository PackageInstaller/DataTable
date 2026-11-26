using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[ExecuteAlways]
public abstract class BaseRootMono : MonoBehaviour
{
	public abstract void UpdateMagicBoneCloth(BoneClothComponentAsset data);

	public abstract void UpdateCapsuleCollider(CapsuleColliderComponentAsset data);

	public abstract void UpdateSphereCollider(SphereColliderComponentAsset data);

	public abstract void UpdatePlaneCollider(PlaneColliderComponentAsset data);

	public abstract void UpdateMagicBoneSpring(BoneSpringComponentAsset data);

	public abstract MagicaClothAsset GetMagicaClothAsset();

	public void InitMagicaCloth()
	{
		MagicaClothAsset magicaClothAsset = GetMagicaClothAsset();
		if (magicaClothAsset == null)
		{
			return;
		}
		if (magicaClothAsset.magicaCapsuleColliderDatas != null)
		{
			for (int i = 0; i < magicaClothAsset.magicaCapsuleColliderDatas.Length; i++)
			{
				CapsuleColliderComponentAsset capsuleColliderComponentAsset = magicaClothAsset.magicaCapsuleColliderDatas[i];
				if (capsuleColliderComponentAsset != null)
				{
					UpdateCapsuleCollider(capsuleColliderComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaSphereColliderDatas != null)
		{
			for (int j = 0; j < magicaClothAsset.magicaSphereColliderDatas.Length; j++)
			{
				SphereColliderComponentAsset sphereColliderComponentAsset = magicaClothAsset.magicaSphereColliderDatas[j];
				if (sphereColliderComponentAsset != null)
				{
					UpdateSphereCollider(sphereColliderComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaPlaneColliderDatas != null)
		{
			for (int k = 0; k < magicaClothAsset.magicaPlaneColliderDatas.Length; k++)
			{
				PlaneColliderComponentAsset planeColliderComponentAsset = magicaClothAsset.magicaPlaneColliderDatas[k];
				if (planeColliderComponentAsset != null)
				{
					UpdatePlaneCollider(planeColliderComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaBoneClothDatas != null)
		{
			for (int l = 0; l < magicaClothAsset.magicaBoneClothDatas.Length; l++)
			{
				BoneClothComponentAsset boneClothComponentAsset = magicaClothAsset.magicaBoneClothDatas[l];
				if (boneClothComponentAsset != null)
				{
					UpdateMagicBoneCloth(boneClothComponentAsset);
				}
			}
		}
		if (magicaClothAsset.magicaBoneSpringDatas == null)
		{
			return;
		}
		for (int m = 0; m < magicaClothAsset.magicaBoneSpringDatas.Length; m++)
		{
			BoneSpringComponentAsset boneSpringComponentAsset = magicaClothAsset.magicaBoneSpringDatas[m];
			if (boneSpringComponentAsset != null)
			{
				UpdateMagicBoneSpring(boneSpringComponentAsset);
			}
		}
	}

	public abstract void UpdateMagicClothComponent(MagicaCloth2ComponentAsset data);

	public abstract void UpdateCapsuleCollider(MagicaCloth2CapsuleColliderAsset data);

	public abstract void UpdateSphereCollider(MagicaCloth2SphereColliderAsset data);

	public abstract void UpdatePlaneCollider(MagicaCloth2PlaneColliderAsset data);

	public abstract MagicaCloth2Asset GetMagicaCloth2Asset();

	public bool InitMagicaCloth2()
	{
		MagicaCloth2Asset magicaCloth2Asset = GetMagicaCloth2Asset();
		if (magicaCloth2Asset == null)
		{
			return false;
		}
		if (magicaCloth2Asset.magicaCapsuleColliderDatas != null)
		{
			for (int i = 0; i < magicaCloth2Asset.magicaCapsuleColliderDatas.Length; i++)
			{
				MagicaCloth2CapsuleColliderAsset magicaCloth2CapsuleColliderAsset = magicaCloth2Asset.magicaCapsuleColliderDatas[i];
				if (magicaCloth2CapsuleColliderAsset != null)
				{
					UpdateCapsuleCollider(magicaCloth2CapsuleColliderAsset);
				}
			}
		}
		if (magicaCloth2Asset.magicaSphereColliderDatas != null)
		{
			for (int j = 0; j < magicaCloth2Asset.magicaSphereColliderDatas.Length; j++)
			{
				MagicaCloth2SphereColliderAsset magicaCloth2SphereColliderAsset = magicaCloth2Asset.magicaSphereColliderDatas[j];
				if (magicaCloth2SphereColliderAsset != null)
				{
					UpdateSphereCollider(magicaCloth2SphereColliderAsset);
				}
			}
		}
		if (magicaCloth2Asset.magicaPlaneColliderDatas != null)
		{
			for (int k = 0; k < magicaCloth2Asset.magicaPlaneColliderDatas.Length; k++)
			{
				MagicaCloth2PlaneColliderAsset magicaCloth2PlaneColliderAsset = magicaCloth2Asset.magicaPlaneColliderDatas[k];
				if (magicaCloth2PlaneColliderAsset != null)
				{
					UpdatePlaneCollider(magicaCloth2PlaneColliderAsset);
				}
			}
		}
		if (magicaCloth2Asset.magicaCloth2ComponentDatas != null)
		{
			for (int l = 0; l < magicaCloth2Asset.magicaCloth2ComponentDatas.Length; l++)
			{
				MagicaCloth2ComponentAsset magicaCloth2ComponentAsset = magicaCloth2Asset.magicaCloth2ComponentDatas[l];
				if (magicaCloth2ComponentAsset != null)
				{
					UpdateMagicClothComponent(magicaCloth2ComponentAsset);
				}
			}
		}
		return true;
	}
}

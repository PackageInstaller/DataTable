using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Performance;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class MagicaBoneClothLogicSocket : EntityActorLogicSocket
{
	public MagicaBoneController magicaBoneController;

	private bool hasMagicaBoneCloth;

	protected override void OnInit()
	{
	}

	protected override void OnShutDown()
	{
		magicaBoneController = null;
		if (hasMagicaBoneCloth && QualityManager.HasInit)
		{
			MonoSingleton<QualityManager>.Instance.OnMagicaBoneClothFlagsChanged -= OnMagicaBoneClothFlagsChanged;
		}
	}

	public void OnAvatarLoadComplete(AssetLogicLoader logicLoader)
	{
		if (!(logicLoader is BaseMeshLoader baseMeshLoader) || !(baseMeshLoader.AvatarMesh != null))
		{
			return;
		}
		if (baseMeshLoader.AvatarMesh.name.Contains("_3P"))
		{
			hasMagicaBoneCloth = false;
			return;
		}
		Transform transform = baseMeshLoader.AvatarMesh.transform;
		magicaBoneController = transform.transform.GetComponentInChildren<MagicaBoneController>();
		if (magicaBoneController == null)
		{
			magicaBoneController = transform.gameObject.AddComponent<MagicaBoneController>();
			magicaBoneController.InitController();
		}
		if (magicaBoneController != null)
		{
			hasMagicaBoneCloth = true;
			QualityManager instance = MonoSingleton<QualityManager>.Instance;
			instance.OnMagicaBoneClothFlagsChanged += OnMagicaBoneClothFlagsChanged;
			OnMagicaBoneClothFlagsChanged(instance.EnableMagicaBoneCloth);
		}
	}

	public void OnCameraOwnerChanged(uint oldEntityId, uint newEntityId)
	{
		if (Entity != null)
		{
			MagicaBoneClothFlags enableMagicaBoneCloth = MonoSingleton<QualityManager>.Instance.EnableMagicaBoneCloth;
			bool isCameraOwnerEntity = newEntityId == Entity.ID;
			CheckFlags(enableMagicaBoneCloth, isCameraOwnerEntity);
		}
	}

	private void OnMagicaBoneClothFlagsChanged(MagicaBoneClothFlags flag)
	{
		bool isCameraOwnerEntity = CameraUtil.IsCameraOwnerEntity(World, Entity.ID);
		CheckFlags(flag, isCameraOwnerEntity);
	}

	private void CheckFlags(MagicaBoneClothFlags flag, bool isCameraOwnerEntity)
	{
		flag = MagicaBoneClothFlags.Enable;
		switch (flag)
		{
		case MagicaBoneClothFlags.Disable:
			SetMagicaBoneCloth(EMagicaBoneType.All, enable: false);
			break;
		case MagicaBoneClothFlags.Only1P:
			SetMagicaBoneCloth(EMagicaBoneType.All, isCameraOwnerEntity);
			break;
		case MagicaBoneClothFlags.Enable:
			if (isCameraOwnerEntity)
			{
				SetMagicaBoneCloth(EMagicaBoneType.All, enable: true);
				break;
			}
			SetMagicaBoneCloth(EMagicaBoneType.Hair, enable: true);
			SetMagicaBoneCloth(EMagicaBoneType.Cloth, enable: false);
			break;
		}
	}

	public void OnRespawn()
	{
		if (magicaBoneController != null)
		{
			magicaBoneController.ResetMagica();
		}
	}

	private void SetMagicaBoneCloth(EMagicaBoneType targetBoneType, bool enable)
	{
		if (magicaBoneController != null)
		{
			magicaBoneController.SetMagicaBoneCloth(targetBoneType, enable);
		}
	}
}
